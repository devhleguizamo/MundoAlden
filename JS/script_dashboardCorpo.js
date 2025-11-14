// ==========================
//   STATE
// ==========================
let tickets = [];
let currentTicketId = null;
let autoRefreshInterval = null;
let autoRefreshEnabled = true;
const REFRESH_INTERVAL = 30000; // 30 segundos

// ==========================
//   DOM REFS
// ==========================
const ticketsTableBody = document.getElementById('tickets-table-body');
const ticketModal = document.getElementById('ticket-modal');
const modalTitle = document.getElementById('modal-title');
const modalSub = document.getElementById('modal-sub');
const closeModalBtn = document.getElementById('close-modal-btn');
const cancelTicketBtn = document.getElementById('cancel-ticket');
const saveTicketBtn = document.getElementById('save-ticket');
const newTicketBtn = document.getElementById('new-ticket-btn');
const refreshBtn = document.getElementById('refresh-table-btn');

const ticketForm = document.getElementById('ticket-form');
const ticketTitle = document.getElementById('ticket-title');
const ticketDesc = document.getElementById('ticket-description');
const ticketClient = document.getElementById('ticket-client');
const ticketStatus = document.getElementById('ticket-status');

// Selects de área / categoría
const ticketArea = document.getElementById('ticket-area');
const ticketCategory = document.getElementById('ticket-category');

// Filtros
const statusFilter = document.getElementById('status-filter');
const dateFilter = document.getElementById('date-filter');
const applyFiltersBtn = document.getElementById('apply-filters');
const clearFiltersBtn = document.getElementById('clear-filters');
const searchTicketsInput = document.getElementById('search-tickets');

// Métricas
const metricOpen = document.getElementById('metric-open');
const metricInProgress = document.getElementById('metric-in-progress');
const metricResolved = document.getElementById('metric-resolved'); // Resueltos Hoy
const metricClosed = document.getElementById('metric-closed');

// Card "Resueltos Hoy" (para click)
const cardResueltosHoy = document.getElementById('card-resueltos-hoy');

// ==========================
//   FUNCIONES PARA ARCHIVOS ADJUNTOS
// ==========================

/**
 * Carga y muestra los archivos adjuntos de un ticket
 * @param {string} clave - La clave/messageId del ticket
 */
async function loadTicketFiles(clave) {
    const archivosSection = document.getElementById('archivos-section');
    const archivosContainer = document.getElementById('archivos-container');
    const archivosEmpty = document.getElementById('archivos-empty');
    const archivosList = document.getElementById('archivos-list');

    if (!archivosSection || !archivosList) {
        console.warn('Elementos de archivos no encontrados en el DOM');
        return;
    }

    try {
        // Hacer la petición al servidor
        const response = await fetch(`/Tickets/GetArchivos?clave=${encodeURIComponent(clave)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!response.ok) {
            console.error('Error al cargar archivos:', response.status);
            archivosSection.style.display = 'none';
            return;
        }

        const data = await response.json();
        const archivos = data.items || [];

        // Si no hay archivos, ocultar la sección
        if (archivos.length === 0) {
            archivosSection.style.display = 'none';
            return;
        }

        // Mostrar la sección y ocultar el mensaje vacío
        archivosSection.style.display = 'block';
        if (archivosEmpty) archivosEmpty.style.display = 'none';

        // Limpiar la lista
        archivosList.innerHTML = '';

        // Renderizar cada archivo
        archivos.forEach(archivo => {
            const archivoItem = createFileItem(archivo);
            archivosList.appendChild(archivoItem);
        });

    } catch (error) {
        console.error('Error al cargar archivos:', error);
        archivosSection.style.display = 'none';
    }
}

/**
 * Crea el elemento HTML para un archivo
 * @param {object} archivo - Objeto con los datos del archivo
 * @returns {HTMLElement} El elemento del archivo
 */
function createFileItem(archivo) {
    const item = document.createElement('div');
    item.className = 'archivo-item';

    // Determinar el ícono según el tipo de archivo
    const icon = getFileIcon(archivo.ContentType || archivo.FileName);

    // Formatear el tamaño
    const size = formatFileSize(archivo.SizeBytes || 0);

    // Preparar IDs seguros
    const attachmentId = archivo.AttachmentId || '';
    const fileId = archivo.ID || 0;

    item.innerHTML = `
        <div class="archivo-icon">
            <i class="fas ${icon}"></i>
        </div>
        <div class="archivo-info">
            <div class="archivo-name" title="${escapeHtml(archivo.FileName || 'archivo')}">
                ${escapeHtml(archivo.FileName || 'archivo')}
            </div>
            <div class="archivo-meta">
                ${size} • ${archivo.CreatedAt || ''}
            </div>
        </div>
        <div class="archivo-actions">
            <button class="archivo-btn download-btn" data-attachment-id="${attachmentId}" data-file-id="${fileId}" title="Descargar">
                <i class="fas fa-download"></i>
            </button>
        </div>
    `;

    // Agregar event listener al botón de descarga
    const downloadBtn = item.querySelector('.download-btn');
    downloadBtn.addEventListener('click', function (e) {
        e.preventDefault();
        e.stopPropagation();

        const attId = this.getAttribute('data-attachment-id');
        const fId = this.getAttribute('data-file-id');

        downloadFile(attId, parseInt(fId) || 0);
    });

    return item;
}

/**
 * Determina el ícono apropiado según el tipo de archivo
 * @param {string} contentTypeOrFilename - ContentType o nombre del archivo
 * @returns {string} Clase del ícono de FontAwesome
 */
function getFileIcon(contentTypeOrFilename) {
    if (!contentTypeOrFilename) return 'fa-file';

    const str = contentTypeOrFilename.toLowerCase();

    // Imágenes
    if (str.includes('image') || /\.(jpg|jpeg|png|gif|bmp|svg|webp)$/i.test(str)) {
        return 'fa-file-image';
    }
    // PDFs
    if (str.includes('pdf') || str.endsWith('.pdf')) {
        return 'fa-file-pdf';
    }
    // Word
    if (str.includes('word') || str.includes('msword') || /\.(doc|docx)$/i.test(str)) {
        return 'fa-file-word';
    }
    // Excel
    if (str.includes('excel') || str.includes('spreadsheet') || /\.(xls|xlsx)$/i.test(str)) {
        return 'fa-file-excel';
    }
    // PowerPoint
    if (str.includes('powerpoint') || str.includes('presentation') || /\.(ppt|pptx)$/i.test(str)) {
        return 'fa-file-powerpoint';
    }
    // Archivos comprimidos
    if (/\.(zip|rar|7z|tar|gz)$/i.test(str)) {
        return 'fa-file-zipper';
    }
    // Código
    if (/\.(js|html|css|json|xml|sql|cs|java|py)$/i.test(str)) {
        return 'fa-file-code';
    }
    // Texto
    if (str.includes('text') || str.endsWith('.txt')) {
        return 'fa-file-lines';
    }
    // Video
    if (str.includes('video') || /\.(mp4|avi|mov|wmv|flv)$/i.test(str)) {
        return 'fa-file-video';
    }
    // Audio
    if (str.includes('audio') || /\.(mp3|wav|ogg|m4a)$/i.test(str)) {
        return 'fa-file-audio';
    }

    // Default
    return 'fa-file';
}

/**
 * Formatea el tamaño del archivo en formato legible
 * @param {number} bytes - Tamaño en bytes
 * @returns {string} Tamaño formateado
 */
function formatFileSize(bytes) {
    if (bytes === 0) return '0 B';

    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));

    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

/**
 * Descarga un archivo
 * @param {string} attachmentId - ID del attachment
 * @param {number} id - ID del registro
 */
function downloadFile(attachmentId, id) {
    // Construir los parámetros
    let params = [];

    if (attachmentId && attachmentId !== 'null' && attachmentId !== '' && attachmentId !== 'undefined') {
        params.push(`attachmentId=${encodeURIComponent(attachmentId)}`);
    }

    if (id && id !== 0) {
        params.push(`id=${id}`);
    }

    if (params.length === 0) {
        alert('No se puede descargar el archivo: faltan parámetros');
        return;
    }

    // Construir URL completa
    const url = `/Tickets/DescargarArchivo?${params.join('&')}`;

    // Crear un enlace temporal y hacer click en él
    const link = document.createElement('a');
    link.href = url;
    link.download = ''; // Esto sugiere al navegador que descargue
    link.style.display = 'none';

    document.body.appendChild(link);
    link.click();

    // Limpiar
    setTimeout(() => {
        document.body.removeChild(link);
    }, 100);
}

// ==========================
//   HELPERS
// ==========================

// Normaliza el estatus de la BD a claves internas
// Solo trabajamos con: 'open', 'in-progress', 'closed'
function normalizeStatusForUI(rawStatus) {
    if (!rawStatus) return "";
    const s = rawStatus.trim().toLowerCase();

    if (s.includes("abierto")) return "open";
    if (s.includes("proceso") || s.includes("progreso")) return "in-progress";
    if (s.includes("cerrado") || s.includes("cerrada") || s.includes("resuelto")) return "closed";

    return s; // fallback por si viene algo raro
}

// Mapea clave interna -> etiqueta BD
function statusKeyToLabel(key) {
    switch (key) {
        case 'open': return 'ABIERTO';
        case 'in-progress': return 'EN PROGRESO';
        case 'closed': return 'CERRADO';
        default: return key || '';
    }
}

function escapeHtml(str) {
    return (str || '')
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

// ==========================
//   HELPERS CATEGORÍAS
// ==========================
function isTypeLabel(v) {
    // Tipos vienen sin los 2 espacios; subtipos con 2 espacios
    return !(v || '').startsWith('  ');
}

function stripLeft(v) {
    return (v || '').replace(/^\s+/, '');
}

function normalizeCategoriaForDB(v) {
    // Para BD mandamos sin espacios de indentación
    return stripLeft(v || '');
}

// ==========================
//   AUTO-REFRESH
// ==========================
function startAutoRefresh() {
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
    }

    autoRefreshInterval = setInterval(() => {
        if (autoRefreshEnabled && !ticketModal.classList.contains('open')) {
            loadTicketsFromServer(true); // silencioso
        }
    }, REFRESH_INTERVAL);
}

function stopAutoRefresh() {
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
        autoRefreshInterval = null;
    }
}

function toggleAutoRefresh() {
    autoRefreshEnabled = !autoRefreshEnabled;

    if (autoRefreshEnabled) {
        startAutoRefresh();
        showNotification('Auto-actualización activada', 'success');
    } else {
        stopAutoRefresh();
        showNotification('Auto-actualización pausada', 'info');
    }
}

// Notificación sutil
function showNotification(message, type = 'info') {
    const existing = document.querySelector('.auto-refresh-notification');
    if (existing) existing.remove();

    const notification = document.createElement('div');
    notification.className = `auto-refresh-notification ${type}`;
    notification.innerHTML = `
        <i class="fas fa-${type === 'success' ? 'check-circle' : 'info-circle'}"></i>
        <span>${message}</span>
    `;

    document.body.appendChild(notification);

    setTimeout(() => notification.classList.add('show'), 10);

    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => notification.remove(), 300);
    }, 2000);
}

// ==========================
//   LOOKUPS ÁREAS / CATEGORÍAS
// ==========================
let __cachedAreas = [];
let __cachedCategorias = [];

async function fetchAreas() {
    const r = await fetch('/Tickets/GetAreas', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar áreas');
    const data = await r.json();

    return (Array.isArray(data) ? data : [])
        .map(x => {
            const raw = x || {};
            const value = (raw.area ?? raw.Area ?? '').toString().trim();
            const label = value;
            return value ? { value, label } : null;
        })
        .filter(Boolean);
}

async function fetchCategorias() {
    const r = await fetch('/Tickets/GetCategorias', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar categorías');
    const data = await r.json();

    return (Array.isArray(data) ? data : [])
        .map(x => {
            const raw = x || {};
            const value = (raw.Categoria ?? raw.categoria ?? '').toString(); // NO trim, conserva espacios
            const label = value;
            const trimmed = value.trim();
            return trimmed ? { value, label } : null;
        })
        .filter(Boolean);
}

function fillSelectNormalized(selectEl, items, placeholder = 'Selecciona una opción') {
    if (!selectEl) return;
    const prev = selectEl.value;
    selectEl.innerHTML = `<option value="" disabled selected>${placeholder}</option>`;
    items.forEach(it => {
        const opt = document.createElement('option');
        opt.value = it.value;
        opt.textContent = it.label;
        selectEl.appendChild(opt);
    });
    if (items.some(i => i.value === prev)) {
        selectEl.value = prev;
    }
}

// Categorías con optgroups
function fillCategoriasSelectWithOptgroups(selectEl, items, placeholder = 'Selecciona una categoría') {
    if (!selectEl) return;

    selectEl.innerHTML = '';
    const ph = document.createElement('option');
    ph.value = '';
    ph.disabled = true;
    ph.selected = true;
    ph.textContent = placeholder;
    selectEl.appendChild(ph);

    let currentGroup = null;

    items.forEach(it => {
        const rawVal = it.value;
        const rawLbl = it.label;

        if (isTypeLabel(rawVal)) {
            // TIPO
            currentGroup = document.createElement('optgroup');
            currentGroup.label = stripLeft(rawLbl);
            currentGroup.setAttribute('data-type', 'type');
            selectEl.appendChild(currentGroup);
        } else {
            // SUBTIPO
            if (!currentGroup) {
                currentGroup = document.createElement('optgroup');
                currentGroup.label = 'OTRAS';
                currentGroup.setAttribute('data-type', 'type');
                selectEl.appendChild(currentGroup);
            }
            const opt = document.createElement('option');
            opt.value = rawVal;                  // mantiene espacios
            opt.textContent = stripLeft(rawLbl); // visible sin espacios
            currentGroup.appendChild(opt);
        }
    });
}

function setSelectValueSafe(selectEl, value) {
    if (!selectEl || !value) return;

    const candidates = [
        value.toString(),
        '  ' + value.toString(),
        stripLeft(value.toString())
    ];

    const options = Array.from(selectEl.querySelectorAll('option'));
    let match = null;

    for (const cand of candidates) {
        match = options.find(o =>
            (o.value || '') === cand ||
            stripLeft(o.value || '') === stripLeft(cand) ||
            (o.textContent || '') === stripLeft(cand)
        );
        if (match) break;
    }

    if (match) {
        selectEl.value = match.value;
    } else {
        const opt = document.createElement('option');
        opt.value = value.toString();
        opt.textContent = `${stripLeft(value)} (no catalogada)`;
        selectEl.appendChild(opt);
        selectEl.value = opt.value;
    }
}

async function preloadLookupOptions(areaPreselect = '', categoriaPreselect = '') {
    if (!__cachedAreas.length) __cachedAreas = await fetchAreas();
    if (!__cachedCategorias.length) __cachedCategorias = await fetchCategorias();

    fillSelectNormalized(ticketArea, __cachedAreas, 'Selecciona un área');
    fillCategoriasSelectWithOptgroups(ticketCategory, __cachedCategorias, 'Selecciona una categoría');

    if (areaPreselect) setSelectValueSafe(ticketArea, areaPreselect);
    if (categoriaPreselect) setSelectValueSafe(ticketCategory, categoriaPreselect);
}

// ==========================
//   LOAD TICKETS FROM SERVER
// ==========================
async function loadTicketsFromServer(silent = false) {
    const sucursal = (window.globalSucursal || 'No existe la sucursal').trim();

    try {
        const resp = await fetch(`/Tickets/GetTicketsCORPO?Sucursal=${encodeURIComponent(sucursal)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            if (!silent && ticketsTableBody) {
                ticketsTableBody.innerHTML = `
                    <tr>
                        <td colspan="6" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
                            <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
                                <i class="fas fa-triangle-exclamation" style="font-size:32px; color:var(--danger);"></i>
                                <div>Error al cargar tickets (${resp.status}).</div>
                            </div>
                        </td>
                    </tr>`;
            }
            return;
        }

        const data = await resp.json();

        tickets = (Array.isArray(data) ? data : []).map(row => {
            const uiStatus = normalizeStatusForUI(row.Estatus);

            return {
                id: row.Id,
                clave: row.Clave || '',
                title: row.Titulo || `Ticket ${row.Id}`,
                client: row.Cliente || '',
                status: uiStatus,
                rawStatus: row.Estatus || '',
                dateText: row.FechaTexto || '--/--/----',
                dateISO: row.FechaISO || '',
                description: row.Descripcion || '',
                area: row.Area || row.AREA || '',
                category: row.Categoria || row.CATEGORIA || ''
            };
        });

        renderAll();

        if (silent) {
            // silencioso
        }
    } catch (err) {
        if (!silent && ticketsTableBody) {
            ticketsTableBody.innerHTML = `
                <tr>
                    <td colspan="6" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
                        <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
                            <i class="fas fa-plug-circle-xmark" style="font-size:32px; color:var(--danger);"></i>
                            <div>No fue posible conectarse al servidor.</div>
                            <div style="font-size:12px; color:var(--text-muted);">Reintenta más tarde.</div>
                        </div>
                    </td>
                </tr>`;
        }
    }
}

// ==========================
//   RENDER TABLE
// ==========================
function renderTicketsTable(list = tickets, forceShowAll = false) {
    if (!ticketsTableBody) return;
    ticketsTableBody.innerHTML = '';

    // 🔹 Si no es forzado a mostrar todos, filtrar cerrados automáticamente
    let finalList = list;
    if (!forceShowAll) {
        const st = statusFilter?.value ?? 'all';
        const dt = dateFilter?.value ?? '';
        const q = (searchTicketsInput?.value ?? '').trim().toLowerCase();
        const hasFilters = st !== 'all' || dt !== '' || q !== '';

        // Si NO hay filtros aplicados, excluir cerrados
        if (!hasFilters) {
            finalList = list.filter(t => t.status !== 'closed');
        }
    }

    if (!finalList.length) {
        ticketsTableBody.innerHTML = `
            <tr>
                <td colspan="6" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
                    <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
                        <i class="fas fa-inbox" style="font-size:32px; color:var(--text-muted);"></i>
                        <div>No se encontraron tickets con los criterios actuales.</div>
                    </div>
                </td>
            </tr>`;
        return;
    }

    finalList.forEach(t => {
        const statusMap = {
            "open": { text: "ABIERTO", cls: "status-open" },
            "in-progress": { text: "EN PROGRESO", cls: "status-in-progress" },
            "closed": { text: "CERRADO", cls: "status-closed" }
        };

        const statusInfo = statusMap[t.status] || {
            text: t.rawStatus || t.status || '—',
            cls: ""
        };

        let actionsHtml = "";

        if (t.status === "in-progress" || t.status === "closed") {
            actionsHtml = `
                <button class="icon-btn view-ticket" title="Ver ticket" data-id="${t.id}">
                    <i class="fas fa-eye"></i>
                </button>`;
        } else {
            actionsHtml = `
                <button class="icon-btn edit-ticket" title="Editar" data-id="${t.id}">
                    <i class="fas fa-edit"></i>
                </button>`;
        }

        const row = document.createElement('tr');
        row.innerHTML = `
            <td><span class="ticket-id">#${t.id ?? ''}</span></td>
            <td>
                <div class="ticket-title">${escapeHtml(t.title || '')}</div>
                <div class="ticket-desc">${escapeHtml(t.description || '')}</div>
            </td>
            <td>${escapeHtml(t.client || '')}</td>
            <td><span class="status-pill ${statusInfo.cls}">${statusInfo.text}</span></td>
            <td>${t.dateText}</td>
            <td class="actions-cell">${actionsHtml}</td>
        `;

        ticketsTableBody.appendChild(row);
    });

    // Listeners dinámicos
    document.querySelectorAll('.edit-ticket').forEach(btn => {
        btn.addEventListener('click', e => {
            const id = parseInt(e.currentTarget.getAttribute('data-id'), 10);
            openEditModal(id);
        });
    });

    document.querySelectorAll('.view-ticket').forEach(btn => {
        btn.addEventListener('click', e => {
            const id = parseInt(e.currentTarget.getAttribute('data-id'), 10);
            viewTicket(id);
        });
    });
}

// ==========================
//   RENDER METRICS
// ==========================
// "Resueltos Hoy" = tickets con estatus CERRADO cuya fecha es HOY
function renderMetrics() {
    if (!metricOpen || !metricInProgress || !metricResolved || !metricClosed) return;

    if (!Array.isArray(tickets) || tickets.length === 0) {
        metricOpen.textContent = '0';
        metricInProgress.textContent = '0';
        metricResolved.textContent = '0';
        metricClosed.textContent = '0';
        return;
    }

    const todayISO = new Date().toISOString().split('T')[0];

    let totalOpen = 0;
    let totalInProgress = 0;
    let totalClosed = 0;
    let closedToday = 0;

    tickets.forEach(t => {
        const st = t.status;
        const dt = (t.dateISO || '').slice(0, 10);

        if (st === 'open') totalOpen++;
        if (st === 'in-progress') totalInProgress++;
        if (st === 'closed') {
            totalClosed++;
            if (dt === todayISO) {
                closedToday++;
            }
        }
    });

    metricOpen.textContent = totalOpen;
    metricInProgress.textContent = totalInProgress;
    metricResolved.textContent = closedToday; // Card "Resueltos Hoy"
    metricClosed.textContent = totalClosed;   // Total cerrados histórico
}

// ==========================
//   FILTERS + SEARCH
// ==========================
function applyFilters() {
    const st = statusFilter?.value ?? 'all';
    const dt = dateFilter?.value ?? '';
    const q = (searchTicketsInput?.value ?? '').trim().toLowerCase();

    let out = tickets.slice();

    if (st !== 'all') out = out.filter(t => t.status === st);
    if (dt) out = out.filter(t => t.dateISO === dt);

    if (q) {
        out = out.filter(t => {
            const blob = `${t.id} ${t.title} ${t.description} ${t.client}`.toLowerCase();
            return blob.includes(q);
        });
    }

    renderTicketsTable(out);
    renderMetrics(); // métricas siempre globales
}

function clearFilters() {
    if (statusFilter) statusFilter.value = 'all';
    if (dateFilter) dateFilter.value = '';
    if (searchTicketsInput) searchTicketsInput.value = '';
    renderAll();
}

// ==========================
//   MODAL HELPERS
// ==========================
function openNewTicketModal() {
    currentTicketId = null;
    modalTitle.textContent = 'Nuevo Ticket';
    modalSub.textContent = 'Captura la información del incidente / requerimiento';
    ticketForm.reset();

    preloadLookupOptions('', '').then(() => {
        if (ticketArea) ticketArea.value = '';
        if (ticketCategory) ticketCategory.value = '';
    });

    ticketModal.classList.add('open');
    stopAutoRefresh();
}

function openEditModal(id) {
    const t = tickets.find(x => x.id === id);
    if (!t) return;

    currentTicketId = id;
    modalTitle.textContent = 'Editar Ticket';
    modalSub.textContent = 'Actualiza los datos del ticket seleccionado';

    ticketTitle.value = t.title || '';
    ticketDesc.value = t.description || '';
    ticketClient.value = t.client || '';
    ticketStatus.value = t.status || 'in-progress';

    preloadLookupOptions(t.area || '', t.category || '')
        .finally(() => {
            // Cargar archivos usando la CLAVE
            if (t.clave) {
                loadTicketFiles(t.clave);
            } else {
                // Si no tiene clave, ocultamos la sección
                const archivosSection = document.getElementById('archivos-section');
                if (archivosSection) {
                    archivosSection.style.display = 'none';
                }
            }

            ticketModal.classList.add('open');
            stopAutoRefresh();
        });
}

function closeModal() {
    ticketModal.classList.remove('open');
    if (autoRefreshEnabled) {
        startAutoRefresh();
    }
}

// ==========================
//   SAVE / VIEW
// ==========================
async function saveTicket() {
    const title = ticketTitle.value.trim();
    const desc = ticketDesc.value.trim();
    const client = ticketClient.value.trim();
    const statKey = ticketStatus.value;
    const statLabel = statusKeyToLabel(statKey);
    const area = ticketArea.value;
    const categoria = normalizeCategoriaForDB(ticketCategory.value);

    if (!title || !desc || !client || !statKey || !area || !categoria) {
        alert('Por favor completa todos los campos obligatorios (incluye Área y Categoría).');
        return;
    }

    if (currentTicketId) {
        const idx = tickets.findIndex(t => t.id === currentTicketId);
        if (idx !== -1) {
            tickets[idx] = {
                ...tickets[idx],
                title,
                description: desc,
                client,
                status: statKey,
                rawStatus: statLabel,
                area,
                category: categoria
            };

            const nombreUsuario = window.globalCorreo || 'USUARIO';

            try {
                const response = await fetch('/Tickets/ActualizarEstatusCORPO', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({
                        ID: currentTicketId,
                        ESTATUS: statLabel,
                        CORREO: nombreUsuario,
                        AREA: area,
                        CATEGORIA: categoria
                    })
                });

                if (!response.ok) {
                    console.error('Error al actualizar el ticket en servidor');
                }
            } catch (err) {
                console.error('Error conectando al servidor:', err);
            }
        }
    } else {
        // Solo para pruebas locales: alta en memoria
        const newId = tickets.length ? Math.max(...tickets.map(t => parseInt(t.id || 0, 10))) + 1 : 1;

        tickets.unshift({
            id: newId,
            title,
            description: desc,
            client,
            status: statKey,
            rawStatus: statLabel,
            area,
            category: categoria,
            dateText: new Date().toLocaleDateString('es-MX'),
            dateISO: new Date().toISOString().split('T')[0]
        });
    }

    renderAll();
    closeModal();
}

async function viewTicket(id) {
    try {
        const resp = await fetch(`/Tickets/ObtenerMessageId?id=${encodeURIComponent(id)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            alert('No se pudo obtener el ticket.');
            return;
        }

        const data = await resp.json();

        if (!data.success) {
            alert(data.message || 'No se encontró el MessageId.');
            return;
        }

        const messageId = data.messageId;
        const urlDetalle = `/Tickets/Detalle?messageId=${encodeURIComponent(messageId)}&correo=${encodeURIComponent(window.globalCorreo)}`;
        window.open(urlDetalle, '_blank');
    } catch (err) {
        console.error('Error en viewTicket:', err);
        alert('Error al intentar abrir el ticket.');
    }
}

// ==========================
//   RENDER ALL
// ==========================
function renderAll() {
    renderTicketsTable(tickets); // La lógica de filtrar cerrados está dentro de renderTicketsTable
    renderMetrics(); // Las métricas se calculan con TODOS los tickets
}

// ==========================
//   EVENT LISTENERS
// ==========================
applyFiltersBtn?.addEventListener('click', applyFilters);
clearFiltersBtn?.addEventListener('click', clearFilters);
searchTicketsInput?.addEventListener('input', applyFilters);

newTicketBtn?.addEventListener('click', openNewTicketModal);
closeModalBtn?.addEventListener('click', closeModal);
cancelTicketBtn?.addEventListener('click', closeModal);
saveTicketBtn?.addEventListener('click', saveTicket);

// Botón actualizar manual
refreshBtn?.addEventListener('click', () => {
    loadTicketsFromServer();
    showNotification('Actualizando tickets...', 'info');
});

// Cerrar modal al hacer click fuera
window.addEventListener('click', e => {
    if (e.target === ticketModal) closeModal();
});

// Pausar auto-refresh cuando la pestaña no está visible
document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        stopAutoRefresh();
    } else if (autoRefreshEnabled) {
        startAutoRefresh();
        loadTicketsFromServer(true); // refresco silencioso al volver
    }
});

// Click en la card "Resueltos Hoy" → muestra solo cerrados hoy
cardResueltosHoy?.addEventListener('click', () => {
    const todayISO = new Date().toISOString().split('T')[0];

    const cerradosHoy = tickets.filter(t =>
        t.status === 'closed' &&
        (t.dateISO || '').slice(0, 10) === todayISO
    );

    renderTicketsTable(cerradosHoy, true); // true = forzar mostrar todos (sin filtrar cerrados)
    // Métricas se quedan globales (no se recalculan con el filtro)
});

// ==========================
//   INIT
// ==========================
loadTicketsFromServer().then(() => {
    startAutoRefresh();
});