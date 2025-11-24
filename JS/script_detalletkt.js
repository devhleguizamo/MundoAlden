// ==============================
// Config / Globals
// ==============================

// Preferimos variables globales inyectadas desde la vista:
//   window.ticketClave       -> MessageId/CLAVE del ticket
//   window.currentUser       -> correo / usuario actual
//   window.globalCorreo      -> alias para correo actual (opcional)
//   window.btnreasignacion   -> booleano real (true/false)

// Default defensivo:
if (typeof window.btnreasignacion === 'undefined' || window.btnreasignacion === null) {
    window.btnreasignacion = false;
}

// ==============================
// Helpers
// ==============================
function getGlobalClave() {
    return (window.ticketClave || '').trim();
}
function getGlobalUser() {
    // contempla currentUser o globalCorreo
    return (window.currentUser || window.globalCorreo || '').trim();
}

// Fallback: intenta leer la clave desde el DOM o querystring si no hay global
(function bootstrapClaveFallback() {
    if (getGlobalClave()) return;
    const layoutEl = document.getElementById('ticket-layout');
    if (!layoutEl) return;

    let claveFromAttr = layoutEl.dataset?.clave || '';
    if (!claveFromAttr.trim()) {
        const qs = new URLSearchParams(location.search);
        claveFromAttr = qs.get('messageId') || qs.get('clave') || '';
        if (layoutEl.dataset) layoutEl.dataset.clave = claveFromAttr;
    }
    if (!window.ticketClave && claveFromAttr) {
        window.ticketClave = claveFromAttr;
    }
})();

function getClave() {
    return getGlobalClave();
}

function escapeHtml(s) {
    return (s || '').replace(/[&<>"']/g, m => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#039;'
    }[m]));
}

function normalizeStatusForUI(raw) {
    if (!raw) return '';
    const s = raw.trim().toLowerCase();
    if (s.includes('abierto')) return 'open';
    if (s.includes('proceso') || s.includes('progreso')) return 'in-progress';
    if (s.includes('resuelto')) return 'resolved';
    if (s.includes('cerrado') || s.includes('cerrada')) return 'closed';
    return s;
}

const statusMap = {
    "open": { text: "ABIERTO", cls: "status-open" },
    "in-progress": { text: "EN PROGRESO", cls: "status-in-progress" },
    "resolved": { text: "RESUELTO", cls: "status-resolved" },
    "closed": { text: "CERRADO", cls: "status-closed" }
};

function guessIcon(contentType, fileName = '') {
    const ext = (fileName.split('.').pop() || '').toLowerCase();
    if (contentType?.includes('image') || ['png', 'jpg', 'jpeg', 'gif', 'webp'].includes(ext)) return 'fa-regular fa-image';
    if (['pdf'].includes(ext)) return 'fa-regular fa-file-pdf';
    if (['xls', 'xlsx', 'csv'].includes(ext)) return 'fa-regular fa-file-excel';
    if (['doc', 'docx'].includes(ext)) return 'fa-regular fa-file-word';
    if (['zip', 'rar', '7z'].includes(ext)) return 'fa-regular fa-file-zipper';
    return 'fa-regular fa-file';
}

async function fetchJson(url, opts) {
    // merge defensivo para mantener Accept si el caller no lo pone
    const o = opts ? { ...opts } : {};
    o.headers = o.headers ? { 'Accept': 'application/json', ...o.headers } : { 'Accept': 'application/json' };
    const r = await fetch(url, o);
    if (!r.ok) throw new Error(`HTTP ${r.status}`);
    return r.json();
}

// --- Helpers para identificar “mi” mensaje (estilo WhatsApp)
function extractEmail(str = "") {
    const s = (str || "").trim();
    if (/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(s)) return s.toLowerCase(); // simple
    const m = s.match(/<([^>]+)>/); // Nombre <correo@dominio>
    if (m && m[1]) return m[1].toLowerCase();
    const m2 = s.match(/([A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,})/i); // busca un correo dentro del string
    if (m2 && m2[1]) return m2[1].toLowerCase();
    return s.toLowerCase();
}
function isMineMessage(authorRaw) {
    const me = extractEmail(getGlobalUser());
    const author = extractEmail(authorRaw);
    return me && author && me === author;
}

// ==============================
// Estado
// ==============================
let headerData = null;   // Tickets_Historico
let chatData = [];       // Tickets_Detalle
let fileData = [];       // Tickets_Archivos
let filesToSend = [];

// Polling (6s visible, 15s oculto)
const POLL_MS_FOREGROUND = 6000;
const POLL_MS_BACKGROUND = 15000;

let _lastChatSignature = '';
let _chatFetchController = null;
let _chatPollTimer = null;

let _lastFileSignature = '';
let _filePollTimer = null;

// ==============================
// Firmas
// ==============================
function computeChatSignature(items) {
    if (!Array.isArray(items) || items.length === 0) return `len:0`;
    const last = items[items.length - 1];
    const key = (last.ID || last.Id || last.Fecha || last.FECHA || last.CreatedAt || '').toString();
    return `len:${items.length}|last:${key}`;
}

function computeFileSignature(items) {
    if (!Array.isArray(items) || items.length === 0) return 'len:0';
    const last = items[items.length - 1];
    const key = (last.ID || last.Id || last.CreatedAt || last.FECHA || '').toString();
    return `len:${items.length}|last:${key}`;
}

// ==============================
// Scroll helpers
// ==============================
function isNearBottom(el, px = 80) {
    if (!el) return true;
    return (el.scrollHeight - el.scrollTop - el.clientHeight) <= px;
}

function scrollToBottom() {
    const box = document.getElementById('chat-scroll');
    if (!box) return;
    box.scrollTop = box.scrollHeight;
}

function getPollInterval() {
    return document.visibilityState === 'visible'
        ? POLL_MS_FOREGROUND
        : POLL_MS_BACKGROUND;
}

// ==============================
// Endpoints backend
// ==============================
const API = {
    obtenerHeader: c => `/Tickets/ObtenerDatosHeader?clave=${encodeURIComponent(c)}`,
    getMensajes: c => `/Tickets/GetMensajes?clave=${encodeURIComponent(c)}`,
    responder: `/Tickets/Responder`,
    getArchivos: c => `/Tickets/GetArchivos?clave=${encodeURIComponent(c)}`,
    subirArchivo: `/Tickets/SubirArchivo`,
    // Descarga de archivos (AttachmentId preferente; si no, por ID)
    descargar: (attachmentId, id) => {
        if (attachmentId) return `/Tickets/DescargarArchivo?attachmentId=${encodeURIComponent(attachmentId)}`;
        if (id != null) return `/Tickets/DescargarArchivo?id=${encodeURIComponent(id)}`;
        return "#";
    },
    // Cerrar ticket
    cerrar: `/Tickets/CerrarTicket`
};

// ==============================
// COMPOSER LOCK (bloqueo por estatus)
// ==============================
function isTicketClosed() {
    const raw = headerData?.ESTATUS ?? headerData?.status ?? '';
    return normalizeStatusForUI(String(raw)) === 'closed';
}

function setComposerEnabled(enabled) {
    const ta = document.getElementById('msg-input');
    const sendBtn = document.getElementById('btn-send');
    const attachBtn = document.getElementById('btn-attach');
    const fileInput = document.getElementById('file-input');
    const composer = document.querySelector('.chat-composer');
    const btnReasignar = document.getElementById('btn-reasignar');
    const btnCerrar = document.getElementById('btn-cerrar');

    const disable = !enabled;

    if (ta) {
        ta.disabled = disable;
        ta.style.opacity = disable ? '0.6' : '1';
        ta.style.cursor = disable ? 'not-allowed' : 'text';
        ta.title = disable ? 'Ticket cerrado: no se pueden enviar mensajes.' : '';
    }
    if (sendBtn) {
        sendBtn.disabled = disable;
        sendBtn.style.opacity = disable ? '0.6' : '1';
        sendBtn.style.cursor = disable ? 'not-allowed' : 'pointer';
        sendBtn.title = disable ? 'Ticket cerrado: no se pueden enviar mensajes.' : '';
    }
    if (attachBtn) {
        attachBtn.disabled = disable;
        attachBtn.style.opacity = disable ? '0.6' : '1';
        attachBtn.style.cursor = disable ? 'not-allowed' : 'pointer';
        attachBtn.title = disable ? 'Ticket cerrado: no se pueden adjuntar archivos.' : '';
    }
    if (fileInput) {
        fileInput.disabled = disable;
    }
    if (composer) {
        composer.style.pointerEvents = disable ? 'none' : 'auto';
        composer.style.filter = disable ? 'grayscale(0.2)' : 'none';
    }

    if (btnReasignar) {
        btnReasignar.disabled = disable;
        btnReasignar.style.opacity = disable ? '0.6' : '1';
        btnReasignar.style.cursor = disable ? 'not-allowed' : 'pointer';
        btnReasignar.title = disable ? 'Ticket cerrado: no se puede reasignar.' : 'Reasignar ticket';
    }

    if (btnCerrar) {
        btnCerrar.disabled = disable;
        btnCerrar.style.opacity = disable ? '0.6' : '1';
        btnCerrar.style.cursor = disable ? 'not-allowed' : 'pointer';
        btnCerrar.title = disable ? 'Ticket cerrado' : 'Cerrar ticket';
    }
}

// ==============================
// Botón Reasignar (visibilidad)
// ==============================
function configurarVisibilidadBtnReasignar() {
    const btn = document.getElementById('btn-reasignar');
    if (!btn) return;

    if (typeof window.btnreasignacion === 'boolean') {
        btn.style.display = window.btnreasignacion ? 'inline-flex' : 'none';
        return;
    }

    if (typeof window.btnreasignacion === 'string' && window.btnreasignacion.trim() !== '') {
        btn.style.display = (window.btnreasignacion.toLowerCase() === 'true') ? 'inline-flex' : 'none';
        return;
    }

    const qsVal = new URLSearchParams(location.search).get('btnreasignacion');
    const mostrar = (qsVal || '').toLowerCase() === 'true';
    btn.style.display = mostrar ? 'inline-flex' : 'none';
}

// ==============================
// Render header
// ==============================
function renderHeader() {
    if (!headerData) return;

    const stKey = normalizeStatusForUI(headerData.ESTATUS || headerData.status || '');
    const stInfo = statusMap[stKey] || { text: (headerData.ESTATUS || '—'), cls: '' };

    const suc = headerData.SUCURSAL || '—';
    const usr = headerData.USUARIO || headerData.FromAddress || '—';
    const asign = headerData.ASIGNADO || '—';
    const inicio = headerData.INICIO || headerData.ReceivedDateTime || '—';
    const folio = headerData.ID || headerData.FOLIO || '—';
    const body = headerData.SOLICITUD || headerData.BodyPreview || '—';

    const folioEl = document.getElementById('h-folio');
    const statEl = document.getElementById('h-status');
    if (folioEl) folioEl.textContent = folio;
    if (statEl) {
        statEl.textContent = stInfo.text;
        statEl.className = `status-pill ${stInfo.cls || ''}`;
    }

    const sSuc = document.getElementById('m-sucursal');
    const sUsr = document.getElementById('m-usuario');
    const sAsig = document.getElementById('m-asignado');
    const sIni = document.getElementById('m-inicio');
    const sFolio = document.getElementById('m-folio');
    const sSol = document.getElementById('m-solicitud');

    if (sSuc) sSuc.textContent = suc;
    if (sUsr) sUsr.textContent = usr;
    if (sAsig) sAsig.textContent = asign;
    if (sIni) sIni.textContent = inicio;
    if (sFolio) sFolio.textContent = folio;
    if (sSol) sSol.textContent = body;
}

// ==============================
// Render chat
// ==============================
function renderChat() {
    const chatBox = document.getElementById('chat-scroll');
    if (!chatBox) return;

    chatBox.innerHTML = '';

    if (!chatData.length) {
        chatBox.innerHTML = `
      <div style="text-align:center;font-size:12px;color:var(--text-dim);margin-top:20px;">
        <i class="fa-regular fa-message"></i>
        <div>Sin mensajes todavía en este ticket.</div>
      </div>`;
        return;
    }

    chatData.forEach(m => {
        const autor = (m.USUARIO || m.Autor || 'Usuario').trim();
        const texto = m.RESPUESTA || m.Mensaje || '';
        const fecha = m.FECHA || m.Fecha || m.CreatedAt || '';

        const mine = isMineMessage(autor);
        const sideClass = mine ? 'right' : 'left';
        const bubbleClass = 'msg' + (mine ? ' me' : '');

        const wrap = document.createElement('div');
        wrap.className = `msg-wrap ${sideClass}`;

        const bubble = document.createElement('div');
        bubble.className = bubbleClass;
        bubble.innerHTML = `
      <div class="msg-header">
        <span class="author">${escapeHtml(autor)}</span>
        ${fecha ? `<span class="msg-timestamp">${escapeHtml(fecha)}</span>` : ''}
      </div>
      <div class="msg-text">${escapeHtml(texto)}</div>
    `;

        wrap.appendChild(bubble);
        chatBox.appendChild(wrap);
    });

    scrollToBottom();
}

// ==============================
// Render archivos
// ==============================
function renderFiles() {
    const list = document.getElementById('files-list');
    if (!list) return;

    list.innerHTML = '';

    if (!fileData.length) {
        list.innerHTML = `
      <div style="text-align:center;font-size:12px;color:var(--text-dim);width:100%;padding:20px 0;">
        <i class="fa-regular fa-folder-open"></i>
        <div>Sin archivos adjuntos.</div>
      </div>`;
        return;
    }

    fileData.forEach(f => {
        const icon = guessIcon(f.ContentType, f.FileName);
        const sizeKB = typeof f.SizeBytes === 'number'
            ? `${(f.SizeBytes / 1024).toFixed(1)} KB`
            : '';
        const fecha = f.CreatedAt || '';
        const dlUrl = API.descargar(f.AttachmentId, f.ID);

        const row = document.createElement('div');
        row.className = 'file-row';
        row.innerHTML = `
      <div class="file-icon"><i class="${icon}"></i></div>
      <div class="file-info">
        <div class="file-name" title="${escapeHtml(f.FileName || 'Archivo')}">
          ${escapeHtml(f.FileName || 'Archivo')}
        </div>
        <div class="file-meta">
          <span>${escapeHtml(f.ContentType || '')}</span>
          <span>${escapeHtml(sizeKB)}</span>
          <span>${escapeHtml(fecha)}</span>
        </div>
      </div>
      <div class="file-actions">
        <a href="${dlUrl}" target="_blank" title="Descargar">
          <i class="fa-solid fa-download"></i> Descargar
        </a>
      </div>
    `;
        list.appendChild(row);
    });
}

// ==============================
// LOADERS
// ==============================
async function loadHeaderData() {
    const c = getClave();
    if (!c) return;

    const data = await fetchJson(API.obtenerHeader(c));
    const candidate = (data && typeof data === 'object') ? (data.ticket ?? data) : {};
    headerData = candidate || {};

    renderHeader();
    setComposerEnabled(!isTicketClosed());
}

// Chat con firma + abort + respeto del scroll
async function loadChatData({ silent = false } = {}) {
    const c = getClave();
    if (!c) return;

    if (_chatFetchController) _chatFetchController.abort();
    _chatFetchController = new AbortController();

    try {
        const data = await fetchJson(API.getMensajes(c), { signal: _chatFetchController.signal });
        const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : []);
        const newSig = computeChatSignature(items);

        if (newSig !== _lastChatSignature) {
            const chatBox = document.getElementById('chat-scroll');
            const shouldStickBottom = isNearBottom(chatBox);

            chatData = items;
            renderChat();

            if (shouldStickBottom) scrollToBottom();
            _lastChatSignature = newSig;

            if (!silent) mostrarNotificacion('Nuevo mensaje', 'info');
        }
    } catch (err) {
        if (err?.name !== 'AbortError') {
            console.warn('[loadChatData] error:', err);
        }
    } finally {
        _chatFetchController = null;
    }
}

// Archivos con firma (para evitar re-render innecesario)
async function loadFileData({ silent = false } = {}) {
    const c = getClave();
    if (!c) return;

    try {
        const data = await fetchJson(API.getArchivos(c));
        const items = Array.isArray(data?.items) ? data.items : (Array.isArray(data) ? data : []);
        const newSig = computeFileSignature(items);

        if (newSig !== _lastFileSignature) {
            fileData = items;
            renderFiles();
            _lastFileSignature = newSig;

            // Si quisieras toast:
            // if (!silent) mostrarNotificacion('Nuevo archivo adjunto', 'info');
        }
    } catch (err) {
        console.warn('[loadFileData] error:', err);
    }
}

// ==============================
// Auto-Refresh (polling chat + archivos)
// ==============================
function startChatAutoRefresh() {
    stopChatAutoRefresh();

    const tick = async () => {
        await loadChatData({ silent: true });
        _chatPollTimer = setTimeout(tick, getPollInterval());
    };

    _chatPollTimer = setTimeout(tick, getPollInterval());
}

function stopChatAutoRefresh() {
    if (_chatPollTimer) {
        clearTimeout(_chatPollTimer);
        _chatPollTimer = null;
    }
    if (_chatFetchController) {
        _chatFetchController.abort();
        _chatFetchController = null;
    }
}

function startFilesAutoRefresh() {
    stopFilesAutoRefresh();

    const tick = async () => {
        await loadFileData({ silent: true });
        _filePollTimer = setTimeout(tick, getPollInterval());
    };

    _filePollTimer = setTimeout(tick, getPollInterval());
}

function stopFilesAutoRefresh() {
    if (_filePollTimer) {
        clearTimeout(_filePollTimer);
        _filePollTimer = null;
    }
}

// Reajusta intervalos al cambiar visibilidad
document.addEventListener('visibilitychange', () => {
    if (_chatPollTimer || _filePollTimer) {
        startChatAutoRefresh();
        startFilesAutoRefresh();
    }
});

// Limpieza antes de salir
window.addEventListener('beforeunload', () => {
    stopChatAutoRefresh();
    stopFilesAutoRefresh();
});

// ==============================
// Archivos pendientes (UI)
// ==============================
function updatePendingFilesUI() {
    const pendingEl = document.getElementById('pending-files');
    if (!pendingEl) return;

    if (filesToSend.length === 0) {
        pendingEl.textContent = '';
        return;
    }
    pendingEl.textContent = `${filesToSend.length} archivo(s) listo(s) para enviar.`;
}

// ==============================
// Envío de mensaje + adjuntos
// ==============================
async function sendUpdate() {
    if (isTicketClosed()) {
        mostrarNotificacion('Ticket cerrado: no se pueden enviar mensajes ni adjuntar archivos.', 'error');
        return;
    }

    const ta = document.getElementById('msg-input');
    if (!ta) return;

    const txt = ta.value.trim();
    const hasFiles = filesToSend.length > 0;
    const c = getClave();
    const user = getGlobalUser();

    if (!c) {
        alert('No hay clave del ticket.');
        return;
    }
    if (!txt && !hasFiles) return;

    // 1) Insertar mensaje
    if (txt) {
        const payload = { CLAVE: c, USUARIO: user, RESPUESTA: txt };
        await fetch(API.responder, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        }).catch(() => { });
    }

    // 2) Subir archivos
    if (hasFiles) {
        const fd = new FormData();
        fd.append('clave', c);
        filesToSend.forEach((f) => {
            fd.append('files', f, f.name);
        });

        let uploadOk = false;
        try {
            const r = await fetch(`${API.subirArchivo}?clave=${encodeURIComponent(c)}`, {
                method: 'POST',
                body: fd
            });

            if (!r.ok) {
                const contentType = r.headers.get('content-type');
                let errorMsg = '';
                if (contentType && contentType.includes('application/json')) {
                    const data = await r.json();
                    errorMsg = data.msg || data.message || 'Error desconocido';
                } else {
                    errorMsg = await r.text();
                }
                throw new Error(`HTTP ${r.status}: ${errorMsg}`);
            }

            const data = await r.json();
            if (!data.ok) throw new Error(data.msg || 'Error al procesar los archivos');

            uploadOk = true;
        } catch (e) {
            let userMsg = 'No se pudieron subir los archivos.';
            const msg = e.message || '';
            if (msg.includes('413')) {
                userMsg = 'Los archivos son demasiado grandes. El límite es 100MB por archivo.';
            } else if (msg.includes('SQL')) {
                userMsg = 'Error de base de datos. Contacta al administrador.';
            } else if (msg) {
                userMsg = `Error: ${msg}`;
            }
            alert(userMsg);
        }

        if (uploadOk) {
            filesToSend = [];
            updatePendingFilesUI();
            const fileInput = document.getElementById('file-input');
            if (fileInput) fileInput.value = '';
        }
    }

    ta.value = '';
    await loadFileData();              // refresca inmediatamente archivos
    await loadChatData({ silent: true });
    scrollToBottom();
}

// ==============================
// UI events (composer + drag&drop)
// ==============================
function initComposer() {
    const ta = document.getElementById('msg-input');
    const sendBtn = document.getElementById('btn-send');
    const attachBtn = document.getElementById('btn-attach');
    const fileInput = document.getElementById('file-input');
    const dropHint = document.getElementById('drop-hint');

    if (sendBtn) {
        sendBtn.addEventListener('click', sendUpdate);
    }

    if (ta) {
        ta.addEventListener('keydown', e => {
            if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) {
                e.preventDefault();
                sendUpdate();
            }
        });
    }

    if (attachBtn && fileInput) {
        attachBtn.addEventListener('click', () => fileInput.click());
    }

    if (fileInput) {
        fileInput.addEventListener('change', e => {
            const chosen = Array.from(e.target.files || []);
            if (chosen.length) {
                const map = new Map(filesToSend.map(f => [`${f.name}|${f.size}`, f]));
                chosen.forEach(f => map.set(`${f.name}|${f.size}`, f));
                filesToSend = Array.from(map.values());
            }
            updatePendingFilesUI();
        });
    }

    if (dropHint) {
        ['dragenter', 'dragover', 'dragleave', 'drop'].forEach(eventName => {
            dropHint.addEventListener(eventName, e => { e.preventDefault(); e.stopPropagation(); });
        });
        ['dragenter', 'dragover'].forEach(eventName => {
            dropHint.addEventListener(eventName, () => dropHint.classList.add('dragover'));
        });
        ['dragleave', 'drop'].forEach(eventName => {
            dropHint.addEventListener(eventName, () => dropHint.classList.remove('dragover'));
        });
        dropHint.addEventListener('drop', e => {
            const dropped = Array.from(e.dataTransfer?.files || []);
            if (dropped.length) {
                const map = new Map(filesToSend.map(f => [`${f.name}|${f.size}`, f]));
                dropped.forEach(f => map.set(`${f.name}|${f.size}`, f));
                filesToSend = Array.from(map.values());
                updatePendingFilesUI();
            }
        });
    }

    const composer = document.querySelector('.chat-composer');
    if (composer) {
        ['dragenter', 'dragover', 'dragleave', 'drop'].forEach(eventName => {
            composer.addEventListener(eventName, e => { e.preventDefault(); e.stopPropagation(); });
        });
        composer.addEventListener('drop', e => {
            const dropped = Array.from(e.dataTransfer?.files || []);
            if (dropped.length) {
                const map = new Map(filesToSend.map(f => [`${f.name}|${f.size}`, f]));
                dropped.forEach(f => map.set(`${f.name}|${f.size}`, f));
                filesToSend = Array.from(map.values());
                updatePendingFilesUI();
            }
        });
    }
}

// ==============================
// Toasts
// ==============================
function mostrarNotificacion(mensaje, tipo = 'info') {
    let notif = document.getElementById('notification-toast');
    if (!notif) {
        notif = document.createElement('div');
        notif.id = 'notification-toast';
        notif.className = 'notification-toast';
        document.body.appendChild(notif);
    }
    notif.textContent = mensaje;
    notif.className = `notification-toast notification-${tipo} show`;
    setTimeout(() => notif.classList.remove('show'), 3000);
}

// ==============================
// Modal y funcionalidad de Reasignación
// ==============================
function crearModalReasignacion() {
    const modalHTML = `
    <div id="modal-reasignar" class="modal-overlay" style="display:none;">
      <div class="modal-container">
        <div class="modal-header">
          <h3><i class="fa-solid fa-user-gear"></i> Formulario de Escalación</h3>
          <button class="modal-close" id="close-modal-reasignar">
            <i class="fa-solid fa-times"></i>
          </button>
        </div>
        <div class="modal-body">
          <form id="form-escalacion">
            <div class="form-group">
              <label>Usuario quien reporta:</label>
              <input type="text" id="form-usuario" class="form-input" required />
            </div>
            <div class="form-group">
              <label>Puesto:</label>
              <input type="text" id="form-puesto" class="form-input" required />
            </div>
            <div class="form-group">
              <label>Módulo:</label>
              <select id="form-modulo" class="form-select" required>
                <option value="">-- Seleccione --</option>
              </select>
            </div>
            <div class="form-group">
              <label>Movimiento:</label>
              <select id="form-movimiento" class="form-select" required>
                <option value="">-- Seleccione --</option>
              </select>
            </div>
            <div class="form-group">
              <label>El error sucede al:</label>
              <select id="form-error" class="form-select" required>
                <option value="">-- Seleccione --</option>
              </select>
            </div>
            <div class="form-group">
              <label>Problema y/o error que se reporta:</label>
              <textarea id="form-problema" class="form-textarea" rows="3" required></textarea>
            </div>
            <div class="form-group">
              <label>Acciones para previa solución:</label>
              <textarea id="form-solucion" class="form-textarea" rows="3" required></textarea>
            </div>
            <div class="modal-actions">
              <button type="button" class="btn-cancel" id="btn-cancel-reasignar">Cancelar</button>
              <button type="submit" class="btn-submit">
                <i class="fa-solid fa-paper-plane"></i> ENVIAR
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>`;
    document.body.insertAdjacentHTML('beforeend', modalHTML);
}

async function cargarOpcionesFormulario() {
    try {
        const modulos = await fetchJson('/Tickets/GetModulos');
        const selModulo = document.getElementById('form-modulo');
        if (selModulo && Array.isArray(modulos)) {
            modulos.forEach(m => {
                const opt = document.createElement('option');
                opt.value = m.modulo;
                opt.textContent = m.modulo;
                selModulo.appendChild(opt);
            });
        }

        const movimientos = await fetchJson('/Tickets/GetMovimientos');
        const selMov = document.getElementById('form-movimiento');
        if (selMov && Array.isArray(movimientos)) {
            movimientos.forEach(m => {
                const opt = document.createElement('option');
                opt.value = m.movimiento;
                opt.textContent = m.movimiento;
                selMov.appendChild(opt);
            });
        }

        const errores = await fetchJson('/Tickets/GetErrores');
        const selErr = document.getElementById('form-error');
        if (selErr && Array.isArray(errores)) {
            errores.forEach(e => {
                const opt = document.createElement('option');
                opt.value = e.error;
                opt.textContent = e.error;
                selErr.appendChild(opt);
            });
        }
    } catch (error) {
        console.error('Error cargando opciones del formulario:', error);
    }
}

function abrirModalReasignacion() {
    const modal = document.getElementById('modal-reasignar');
    if (!modal) return;

    const usuarioInput = document.getElementById('form-usuario');
    if (usuarioInput && headerData?.USUARIO) {
        usuarioInput.value = headerData.USUARIO;
    }

    modal.style.display = 'flex';

    const selectModulo = document.getElementById('form-modulo');
    if (selectModulo && selectModulo.options.length <= 1) {
        cargarOpcionesFormulario();
    }
}

function cerrarModalReasignacion() {
    const modal = document.getElementById('modal-reasignar');
    if (!modal) return;
    modal.style.display = 'none';

    const form = document.getElementById('form-escalacion');
    if (form) form.reset();
}

async function enviarFormularioEscalacion(e) {
    e.preventDefault();
    const clave = getClave();
    if (!clave) {
        mostrarModalMensaje('No se pudo obtener la clave del ticket.', 'error');
        return;
    }
    const usuario = document.getElementById('form-usuario').value.trim();
    const puesto = document.getElementById('form-puesto').value.trim();
    const modulo = document.getElementById('form-modulo').value;
    const movimiento = document.getElementById('form-movimiento').value;
    const error = document.getElementById('form-error').value;
    const problema = document.getElementById('form-problema').value.trim();
    const solucion = document.getElementById('form-solucion').value.trim();
    const consecutivo = `${modulo} | ${movimiento} | ${error}`;
    const payload = {
        CLAVE: clave,
        USUARIO: usuario,
        PUESTO: puesto,
        CONSECUTIVO: consecutivo,
        PROBLEMA: problema,
        PRE_SOLUCION: solucion
    };
    try {
        const resp = await fetch('/Tickets/GuardarFormularioEscalacion', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
        const data = await resp.json();
        if (data.success) {
            cerrarModalReasignacion();
            mostrarNotificacion(data.message || 'SE ESCALÓ TU TICKET', 'success');
            await loadHeaderData();
        } else {
            mostrarModalMensaje(data.message || 'Error al guardar el formulario.', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        mostrarModalMensaje('Error al enviar el formulario: ' + error.message, 'error');
    }
}

function mostrarModalMensaje(mensaje, tipo) {
    // Crear overlay
    const overlay = document.createElement('div');
    overlay.id = 'modal-mensaje-overlay';
    overlay.style.cssText = `
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(0, 0, 0, 0.5);
        display: flex;
        justify-content: center;
        align-items: center;
        z-index: 10000;
    `;

    // Crear modal
    const modal = document.createElement('div');
    modal.style.cssText = `
        background-color: white;
        padding: 30px;
        border-radius: 8px;
        box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        max-width: 400px;
        width: 90%;
        text-align: center;
    `;

    // Icono según tipo
    const icono = tipo === 'success' ? '✓' : '⚠';
    const color = tipo === 'success' ? '#28a745' : '#dc3545';

    modal.innerHTML = `
        <div style="font-size: 48px; color: ${color}; margin-bottom: 15px;">${icono}</div>
        <p style="font-size: 16px; color: #333; margin-bottom: 20px; line-height: 1.5;">${mensaje}</p>
        <button id="btn-cerrar-modal-mensaje" style="
            background-color: ${color};
            color: white;
            border: none;
            padding: 10px 30px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 14px;
            font-weight: bold;
        ">Aceptar</button>
    `;

    overlay.appendChild(modal);
    document.body.appendChild(overlay);

    // Evento para cerrar
    document.getElementById('btn-cerrar-modal-mensaje').addEventListener('click', () => {
        document.body.removeChild(overlay);
    });

    // Cerrar al hacer clic fuera del modal
    overlay.addEventListener('click', (e) => {
        if (e.target === overlay) {
            document.body.removeChild(overlay);
        }
    });
}

async function reasignarSimple() {
    const clave = getClave();
    if (!clave) {
        alert('No se pudo obtener la clave del ticket.');
        return;
    }

    try {
        const resp = await fetch('/Tickets/ReasignarTicketSimple', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ CLAVE: clave })
        });
        const data = await resp.json();

        if (data.success) {
            mostrarNotificacion(data.message || 'SE ESCALÓ TU TICKET', 'success');
            await loadHeaderData();
        } else {
            alert(data.message || 'Error al reasignar el ticket.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error al reasignar: ' + error.message);
    }
}

async function handleReasignar() {
    const clave = getClave();
    if (!clave) {
        alert('No se pudo obtener la clave del ticket.');
        return;
    }

    try {
        const validacion = await fetchJson(`/Tickets/ValidarCategoriaEspecial?clave=${encodeURIComponent(clave)}`);
        if (!validacion.success) {
            alert(validacion.message || 'Error al validar la categoría.');
            return;
        }

        if (validacion.esEspecial) {
            abrirModalReasignacion();
        } else {
            const confirmar = confirm('¿Estás seguro de que deseas escalar este ticket?');
            if (confirmar) await reasignarSimple();
        }
    } catch (error) {
        console.error('Error al reasignar:', error);
        alert('Error: ' + error.message);
    }
}

function initReasignacion() {
    crearModalReasignacion();

    const btnReasignar = document.getElementById('btn-reasignar');
    if (btnReasignar) btnReasignar.addEventListener('click', handleReasignar);

    const closeModal = document.getElementById('close-modal-reasignar');
    if (closeModal) closeModal.addEventListener('click', cerrarModalReasignacion);

    const btnCancel = document.getElementById('btn-cancel-reasignar');
    if (btnCancel) btnCancel.addEventListener('click', cerrarModalReasignacion);

    const modal = document.getElementById('modal-reasignar');
    if (modal) {
        modal.addEventListener('click', (e) => {
            if (e.target === modal) cerrarModalReasignacion();
        });
    }

    const form = document.getElementById('form-escalacion');
    if (form) form.addEventListener('submit', enviarFormularioEscalacion);
}

// ==============================
// VISUALIZACIÓN DEL FORMULARIO DE ESCALACIÓN
// ==============================
function crearModalVisualizacion() {
    const modalHTML = `
    <div id="modal-ver-formulario" class="modal-overlay" style="display:none;">
      <div class="modal-container modal-slide-right">
        <div class="modal-header">
          <h3><i class="fa-solid fa-file-lines"></i> Detalles de Escalación</h3>
          <button class="modal-close" id="close-modal-ver">
            <i class="fa-solid fa-times"></i>
          </button>
        </div>
        <div class="modal-body">
          <div class="form-group-view">
            <label>Usuario quien reporta:</label>
            <div class="view-value" id="view-usuario">—</div>
          </div>
          <div class="form-group-view">
            <label>Puesto:</label>
            <div class="view-value" id="view-puesto">—</div>
          </div>
          <div class="form-group-view">
            <label>Módulo | Movimiento | Error:</label>
            <div class="view-value" id="view-consecutivo">—</div>
          </div>
          <div class="form-group-view">
            <label>Problema y/o error que se reporta:</label>
            <div class="view-box" id="view-problema">—</div>
          </div>
          <div class="form-group-view">
            <label>Acciones para previa solución:</label>
            <div class="view-box" id="view-solucion">—</div>
          </div>
          <div class="modal-actions">
            <button type="button" class="btn-cancel" id="btn-close-ver">Cerrar</button>
          </div>
        </div>
      </div>
    </div>`;
    document.body.insertAdjacentHTML('beforeend', modalHTML);
}

function abrirModalVisualizacion(datos) {
    const modal = document.getElementById('modal-ver-formulario');
    if (!modal) return;

    document.getElementById('view-usuario').textContent = datos.USUARIO || '—';
    document.getElementById('view-puesto').textContent = datos.PUESTO || '—';
    document.getElementById('view-consecutivo').textContent = datos.CONSECUTIVO || '—';
    document.getElementById('view-problema').textContent = datos.PROBLEMA || '—';
    document.getElementById('view-solucion').textContent = datos.PRE_SOLUCION || '—';

    modal.style.display = 'flex';

    setTimeout(() => {
        const container = modal.querySelector('.modal-container');
        if (container) container.style.animation = 'slideInRight 0.3s ease forwards';
    }, 10);
}

function cerrarModalVisualizacion() {
    const modal = document.getElementById('modal-ver-formulario');
    if (!modal) return;

    const container = modal.querySelector('.modal-container');
    if (container) {
        container.style.animation = 'slideOutRight 0.3s ease forwards';
        setTimeout(() => { modal.style.display = 'none'; }, 300);
    } else {
        modal.style.display = 'none';
    }
}

async function verificarYMostrarFormulario() {
    const clave = getClave();
    if (!clave) return;

    try {
        const data = await fetchJson(`/Tickets/ObtenerFormularioEscalacion?clave=${encodeURIComponent(clave)}`);

        const btnVerFormulario = document.getElementById('btn-ver-formulario');
        const btnReasignar = document.getElementById('btn-reasignar');

        if (data.success && data.tieneFormulario && data.formulario) {
            if (btnVerFormulario) {
                btnVerFormulario.style.display = 'inline-flex';
                btnVerFormulario.disabled = false;
                btnVerFormulario.style.opacity = '1';
                btnVerFormulario.style.cursor = 'pointer';
                btnVerFormulario.dataset.formulario = JSON.stringify(data.formulario);
                btnVerFormulario.title = 'Ver detalles de la escalación';
            }
        } else {
            if (btnVerFormulario) {
                btnVerFormulario.style.display = 'none';
                btnVerFormulario.disabled = true;
                btnVerFormulario.style.opacity = '0';
            }
        }

        if (data.success && data.reasignado) {
            if (btnReasignar) {
                btnReasignar.disabled = true;
                btnReasignar.style.opacity = '0.5';
                btnReasignar.style.cursor = 'not-allowed';
                btnReasignar.title = 'Este ticket ya fue escalado';
            }
        } else {
            if (btnReasignar) {
                btnReasignar.disabled = false;
                btnReasignar.style.opacity = '1';
                btnReasignar.style.cursor = 'pointer';
                btnReasignar.title = 'Escalar este ticket';
            }
        }
    } catch (error) {
        const btnVerFormulario = document.getElementById('btn-ver-formulario');
        const btnReasignar = document.getElementById('btn-reasignar');

        if (btnVerFormulario) {
            btnVerFormulario.style.display = 'none';
            btnVerFormulario.disabled = true;
        }
        if (btnReasignar) {
            btnReasignar.disabled = false;
            btnReasignar.style.opacity = '1';
            btnReasignar.style.cursor = 'pointer';
            btnReasignar.title = 'Escalar este ticket';
        }
    }
}

function initVisualizacionFormulario() {
    crearModalVisualizacion();

    const btnVer = document.getElementById('btn-ver-formulario');
    if (btnVer) {
        btnVer.addEventListener('click', () => {
            const datosStr = btnVer.dataset.formulario;
            if (datosStr) {
                try {
                    const datos = JSON.parse(datosStr);
                    abrirModalVisualizacion(datos);
                } catch (e) {
                    console.error('Error al parsear datos del formulario:', e);
                }
            }
        });
    }

    const closeBtn = document.getElementById('close-modal-ver');
    if (closeBtn) closeBtn.addEventListener('click', cerrarModalVisualizacion);

    const btnClose = document.getElementById('btn-close-ver');
    if (btnClose) btnClose.addEventListener('click', cerrarModalVisualizacion);

    const modal = document.getElementById('modal-ver-formulario');
    if (modal) {
        modal.addEventListener('click', (e) => {
            if (e.target === modal) cerrarModalVisualizacion();
        });
    }
}

// ==============================
// CERRAR TICKET
// ==============================
async function cerrarTicket() {
    const clave = getClave();
    const user = getGlobalUser();

    if (!clave) {
        mostrarNotificacion('No se pudo obtener la clave del ticket.', 'error');
        return;
    }
    if (!user) {
        mostrarNotificacion('No se identificó el usuario actual.', 'error');
        return;
    }

    if (!confirm('¿Deseas CERRAR este ticket?')) return;

    try {
        const resp = await fetch(API.cerrar, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ CLAVE: clave, USUARIO: user })
        });
        const data = await resp.json();

        if (!data || data.success !== true) {
            throw new Error(data?.message || 'No fue posible cerrar el ticket.');
        }

        headerData = headerData || {};
        headerData.ESTATUS = 'CERRADO';
        headerData.CIERRE = new Date().toISOString();
        renderHeader();
        setComposerEnabled(false);

        mostrarNotificacion('Ticket cerrado correctamente', 'success');

        await Promise.all([
            loadHeaderData(),
            loadChatData({ silent: true }),
            loadFileData({ silent: true })
        ]);
    } catch (err) {
        console.error('[cerrarTicket] Error:', err);
        mostrarNotificacion(`Error al cerrar: ${err.message}`, 'error');
    }
}

function initCerrar() {
    const btn = document.getElementById('btn-cerrar');
    if (!btn) return;
    if (btn.dataset.bound === '1') return;

    btn.addEventListener('click', cerrarTicket);
    btn.dataset.bound = '1';

    if (String(headerData?.ESTATUS || '').toUpperCase() === 'CERRADO') {
        btn.disabled = true;
        btn.style.opacity = '0.6';
        btn.style.cursor = 'not-allowed';
        btn.title = 'Ticket cerrado';
    }
}

// ==============================
// INIT
// ==============================
(async function init() {
    const c = getClave();
    if (!c) {
        alert('No se recibió MessageId/clave del ticket.');
        return;
    }

    initComposer();
    initReasignacion();
    initVisualizacionFormulario();
    initCerrar();
    configurarVisibilidadBtnReasignar();

    try {
        await Promise.all([
            loadHeaderData(),
            loadChatData(),
            loadFileData(),
            verificarYMostrarFormulario()
        ]);

        setComposerEnabled(!isTicketClosed());

        // Polling para chat y archivos
        startChatAutoRefresh();
        startFilesAutoRefresh();
    } catch (err) {
        console.warn('Error cargando datos iniciales', err);

        headerData = {
            ESTATUS: 'ABIERTO',
            SUCURSAL: '—',
            USUARIO: '—',
            ASIGNADO: '—',
            INICIO: '—',
            ID: '—',
            ASUNTO: '—',
            SOLICITUD: '—'
        };
        chatData = [];
        fileData = [];

        renderHeader();
        renderChat();
        renderFiles();

        startChatAutoRefresh();
        startFilesAutoRefresh();
    }
})();
