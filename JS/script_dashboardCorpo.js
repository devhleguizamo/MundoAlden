// ==========================
//   STATE
// ==========================
let tickets = [];
let currentTicketId = null;
let autoRefreshInterval = null;
let autoRefreshEnabled = true;
const REFRESH_INTERVAL = 30000; // 30 segundos (puedes ajustarlo)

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

// 🔹 NUEVOS selects
const ticketArea = document.getElementById('ticket-area');
const ticketCategory = document.getElementById('ticket-category');

const statusFilter = document.getElementById('status-filter');
const dateFilter = document.getElementById('date-filter');
const applyFiltersBtn = document.getElementById('apply-filters');
const clearFiltersBtn = document.getElementById('clear-filters');
const searchTicketsInput = document.getElementById('search-tickets');

// métricas
const metricOpen = document.getElementById('metric-open');
const metricInProgress = document.getElementById('metric-in-progress');
const metricResolved = document.getElementById('metric-resolved');
const metricClosed = document.getElementById('metric-closed');

// ==========================
//   HELPERS
// ==========================

// Normaliza el estatus de la BD ("ABIERTO", "EN PROCESO", etc.) a nuestros keys para CSS
function normalizeStatusForUI(rawStatus) {
    if (!rawStatus) return "";
    const s = rawStatus.trim().toLowerCase();
    if (s.includes("abierto")) return "open";
    if (s.includes("proceso") || s.includes("progreso")) return "in-progress";
    if (s.includes("resuelto")) return "resolved";
    if (s.includes("cerrado") || s.includes("cerrada")) return "closed";
    return s;
}

function statusKeyToLabel(key) {
    switch (key) {
        case 'open': return 'ABIERTO';
        case 'in-progress': return 'EN PROGRESO';
        case 'resolved': return 'RESUELTO';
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
//   HELPERS CATEGORÍAS (tipos/subtipos)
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
//   AUTO-REFRESH FUNCTIONS
// ==========================
function startAutoRefresh() {
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
    }

    autoRefreshInterval = setInterval(() => {
        if (autoRefreshEnabled && !ticketModal.classList.contains('open')) {
            console.log('🔄 Auto-refresh: Actualizando tickets...');
            loadTicketsFromServer(true); // true = silencioso, sin mostrar indicadores
        }
    }, REFRESH_INTERVAL);

    console.log(`✅ Auto-refresh activado (cada ${REFRESH_INTERVAL / 1000} segundos)`);
}

function stopAutoRefresh() {
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
        autoRefreshInterval = null;
        console.log('⏸️ Auto-refresh pausado');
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

// Función para mostrar notificaciones sutiles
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
//   LOOKUPS (ÁREAS / CATEGORÍAS) – robusto
// ==========================
let __cachedAreas = [];
let __cachedCategorias = [];

async function fetchAreas() {
    const r = await fetch('/Tickets/GetAreas', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar áreas');
    const data = await r.json();
    // Back devuelve [{ area: "..." }]
    return (Array.isArray(data) ? data : []).map(x => {
        const raw = x || {};
        const value = (raw.area ?? raw.Area ?? '').toString().trim();
        const label = value;
        return value ? { value, label } : null;
    }).filter(Boolean);
}

async function fetchCategorias() {
    const r = await fetch('/Tickets/GetCategorias', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar categorías');
    const data = await r.json();
    // Back devuelve [{ Categoria: "..." }] (subtipos con dos espacios para indent)
    return (Array.isArray(data) ? data : []).map(x => {
        const raw = x || {};
        const value = (raw.Categoria ?? raw.categoria ?? '').toString(); // NO trim
        const label = value;
        const trimmed = value.trim();
        return trimmed ? { value, label } : null;
    }).filter(Boolean);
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

// === NUEVO: categorías con <optgroup> (tipos remarcados e inhabilitados)
function fillCategoriasSelectWithOptgroups(selectEl, items, placeholder = 'Selecciona una categoría') {
    if (!selectEl) return;

    // placeholder
    selectEl.innerHTML = '';
    const ph = document.createElement('option');
    ph.value = '';
    ph.disabled = true;
    ph.selected = true;
    ph.textContent = placeholder;
    selectEl.appendChild(ph);

    let currentGroup = null;

    items.forEach(it => {
        const rawVal = it.value;      // conserva espacios
        const rawLbl = it.label;

        if (isTypeLabel(rawVal)) {
            // Es TIPO → encabezado (no seleccionable)
            currentGroup = document.createElement('optgroup');
            currentGroup.label = stripLeft(rawLbl); // visible sin espacios
            currentGroup.setAttribute('data-type', 'type');
            selectEl.appendChild(currentGroup);
        } else {
            // Es SUBTIPO → opción seleccionable
            if (!currentGroup) {
                // Si viniera un subtipo sin tipo, caemos en "OTRAS"
                currentGroup = document.createElement('optgroup');
                currentGroup.label = 'OTRAS';
                currentGroup.setAttribute('data-type', 'type');
                selectEl.appendChild(currentGroup);
            }
            const opt = document.createElement('option');
            opt.value = rawVal;                   // mantiene los 2 espacios
            opt.textContent = stripLeft(rawLbl);  // visible sin espacios
            currentGroup.appendChild(opt);
        }
    });
}

// Si el valor no existe en el catálogo, lo agrega para no perder selección (tolerante con espacios)
function setSelectValueSafe(selectEl, value) {
    if (!selectEl || !value) return;

    const candidates = [
        value.toString(),
        '  ' + value.toString(),        // por si viene sin espacios pero es un subtipo
        stripLeft(value.toString())     // por si viene con espacios extra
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

    // Áreas normal
    fillSelectNormalized(ticketArea, __cachedAreas, 'Selecciona un área');

    // Categorías con optgroups (tipos remarcados, subtipos seleccionables)
    fillCategoriasSelectWithOptgroups(ticketCategory, __cachedCategorias, 'Selecciona una categoría');

    if (areaPreselect) setSelectValueSafe(ticketArea, areaPreselect);
    if (categoriaPreselect) setSelectValueSafe(ticketCategory, categoriaPreselect);
}

// ==========================
//   FETCH DATA FROM SERVER
// ==========================
async function loadTicketsFromServer(silent = false) {
    const sucursal = (window.globalSucursal || 'No existe la sucursal').trim();
    try {
        const resp = await fetch(`/Tickets/GetTicketsCORPO?Sucursal=${encodeURIComponent(sucursal)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            console.error('Error HTTP al cargar tickets:', resp.status, resp.statusText);
            if (!silent) {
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

        tickets = data.map(row => {
            const uiStatus = normalizeStatusForUI(row.Estatus /* mapeado en el back desde ESTATUS_REASIGNADO */);

            return {
                id: row.Id,
                title: row.Titulo || `Ticket ${row.Id}`,
                client: row.Cliente || '',
                status: uiStatus,
                rawStatus: row.Estatus || '',
                dateText: row.FechaTexto || '--/--/----',
                dateISO: row.FechaISO || '',
                description: row.Descripcion || '',
                // ⬇️ Tomará del back si ya agregaste AREA/CATEGORIA al SELECT; si no, quedarán '' (ver openEditModal)
                area: row.Area || row.AREA || '',
                category: row.Categoria || row.CATEGORIA || ''
            };
        });

        renderAll();

        if (silent) {
            console.log('✨ Tickets actualizados en segundo plano');
        }
    } catch (err) {
        console.error('Excepción fetch tickets:', err);
        if (!silent) {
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
function renderTicketsTable(list = tickets) {
    ticketsTableBody.innerHTML = '';

    if (!list.length) {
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

    list.forEach(t => {
        const statusMap = {
            "open": { text: "ABIERTO", cls: "status-open" },
            "in-progress": { text: "EN PROGRESO", cls: "status-in-progress" },
            "resolved": { text: "RESUELTO", cls: "status-resolved" },
            "closed": { text: "CERRADO", cls: "status-closed" }
        };

        const statusInfo = statusMap[t.status] || {
            text: t.rawStatus || t.status || '—',
            cls: ""
        };

        // Solo mostrar botón de ver para tickets EN PROGRESO, editar para el resto
        let actionsHtml = "";
        if (t.status === "in-progress") {
            actionsHtml = `
        <button class="icon-btn view-ticket" title="Ver ticket" data-id="${t.id}">
          <i class="fas fa-eye"></i>
        </button>`;
        } else if (t.status === "closed") {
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

    // listeners dinámicos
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
function renderMetrics(list = tickets) {
    const countByStatus = { open: 0, "in-progress": 0, resolved: 0, closed: 0 };
    list.forEach(t => { if (countByStatus[t.status] !== undefined) countByStatus[t.status]++; });
    metricOpen.textContent = countByStatus["open"];
    metricInProgress.textContent = countByStatus["in-progress"];
    metricResolved.textContent = countByStatus["resolved"];
    metricClosed.textContent = countByStatus["closed"];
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
    renderMetrics(out);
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
    // Carga catálogos y deja selects en placeholder
    preloadLookupOptions('', '').then(() => {
        ticketArea.value = '';
        ticketCategory.value = '';
    });
    ticketModal.classList.add('open');

    // Pausar auto-refresh mientras el modal está abierto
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

    // ⚠️ El select espera CLAVES ('open', 'in-progress', 'resolved', 'closed'), no etiquetas
    ticketStatus.value = t.status || 'in-progress';

    // Cargar catálogos y preseleccionar valores del ticket (si el tablero ya trae area/categoria)
    preloadLookupOptions(t.area || '', t.category || '')
        .catch(e => console.error('Error cargando lookups:', e))
        .finally(() => {
            ticketModal.classList.add('open');
            stopAutoRefresh();
        });
}

function closeModal() {
    ticketModal.classList.remove('open');

    // Reanudar auto-refresh al cerrar el modal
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
    // En BD queremos la categoría sin los 2 espacios de indentación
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
    renderTicketsTable(tickets);
    renderMetrics(tickets);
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

// Botón de actualización manual
refreshBtn?.addEventListener('click', () => {
    loadTicketsFromServer();
    showNotification('Actualizando tickets...', 'info');
});

window.addEventListener('click', e => {
    if (e.target === ticketModal) closeModal();
});

// Pausar auto-refresh cuando la pestaña no está visible
document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        stopAutoRefresh();
        console.log('⏸️ Pestaña oculta - Auto-refresh pausado');
    } else if (autoRefreshEnabled) {
        startAutoRefresh();
        loadTicketsFromServer(true); // Actualizar inmediatamente al volver
        console.log('▶️ Pestaña visible - Auto-refresh reanudado');
    }
});

// ==========================
//   INIT
// ==========================
loadTicketsFromServer().then(() => {
    // Iniciar auto-refresh después de la carga inicial
    startAutoRefresh();
});
