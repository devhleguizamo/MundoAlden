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
const metricEscalated = document.getElementById('metric-escalated');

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
    if (s.includes("escalado")) return "escalated";

    return s;
}

function statusKeyToLabel(key) {
    switch (key) {
        case 'open': return 'ABIERTO';
        case 'in-progress': return 'EN PROGRESO';
        case 'resolved': return 'RESUELTO';
        case 'closed': return 'CERRADO';
        case 'escalated': return 'ESCALADO';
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
//   LOOKUPS (ÁREAS, CATEGORÍAS)
// ==========================
async function fetchAreas() {
    const r = await fetch('/Tickets/GetAreas', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar áreas');
    return r.json();
}

async function fetchCategorias() {
    const r = await fetch('/Tickets/GetCategorias', { headers: { 'Accept': 'application/json' } });
    if (!r.ok) throw new Error('Error al cargar categorías');
    return r.json();
}

// Función normal para select simple (usado en Áreas)
function fillSelect(selectEl, items, valueKey, textKey, placeholder = 'Selecciona una opción') {
    selectEl.innerHTML = `<option value="" disabled selected>${placeholder}</option>`;

    if (!Array.isArray(items)) {
        console.error('fillSelect esperaba un array pero recibió:', items);
        return;
    }

    items.forEach(it => {
        const opt = document.createElement('option');
        const val = valueKey ? it[valueKey] : it;
        const txt = textKey ? it[textKey] : it;
        opt.value = (val ?? '').toString();
        opt.textContent = (txt ?? '').toString();
        selectEl.appendChild(opt);
    });
}

// Función especial para categorías con optgroups (usado en Categorías)
function fillSelectWithOptgroups(selectEl, items, valueKey, textKey, placeholder = 'Selecciona una opción') {
    if (!selectEl) return;

    selectEl.innerHTML = '';

    // Opción placeholder
    const ph = document.createElement('option');
    ph.value = '';
    ph.disabled = true;
    ph.selected = true;
    ph.textContent = placeholder;
    selectEl.appendChild(ph);

    if (!Array.isArray(items)) {
        console.error('fillSelectWithOptgroups esperaba un array pero recibió:', items);
        return;
    }

    let currentGroup = null;

    items.forEach(it => {
        const val = valueKey ? it[valueKey] : it;
        const txt = textKey ? it[textKey] : it;
        const rawVal = (val ?? '').toString();
        const rawLbl = (txt ?? '').toString();

        // Detectar si es categoría principal (sin espacios al inicio) o subcategoría (con 2 espacios)
        const isCategory = !rawVal.startsWith('  ');

        if (isCategory) {
            // Es una CATEGORÍA PRINCIPAL -> crear optgroup
            currentGroup = document.createElement('optgroup');
            currentGroup.label = rawLbl.trim();
            selectEl.appendChild(currentGroup);
        } else {
            // Es una SUBCATEGORÍA -> agregar como option dentro del grupo
            if (!currentGroup) {
                // Si no hay grupo, crear uno por defecto
                currentGroup = document.createElement('optgroup');
                currentGroup.label = 'OTRAS';
                selectEl.appendChild(currentGroup);
            }

            const opt = document.createElement('option');
            opt.value = rawVal;                    // Mantiene espacios originales
            opt.textContent = rawLbl.trimLeft();   // Sin espacios para mostrar
            currentGroup.appendChild(opt);
        }
    });
}

async function preloadLookupOptions() {
    try {
        const [areas, categorias] = await Promise.all([fetchAreas(), fetchCategorias()]);
        fillSelect(ticketArea, areas, 'area', 'area', 'Selecciona un área');
        fillSelectWithOptgroups(ticketCategory, categorias, 'Categoria', 'Categoria', 'Selecciona una categoría'); // ✅ CORRECTO
    } catch (e) {
        console.error('Error cargando lookups:', e);
    }
}

// ==========================
//   FETCH DATA FROM SERVER
// ==========================
async function loadTicketsFromServer(silent = false) {
    const sucursal = (window.globalSucursal || 'No existe la sucursal').trim();
    try {
        const resp = await fetch(`/Tickets/GetTickets?Sucursal=${encodeURIComponent(sucursal)}`, {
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
            const uiStatus = normalizeStatusForUI(row.Estatus);

            return {
                id: row.Id,
                title: row.Titulo || `Ticket ${row.Id}`,
                client: row.Cliente || '',
                status: uiStatus,
                rawStatus: row.Estatus || '',
                dateText: row.FechaTexto || '--/--/----',
                dateISO: row.FechaISO || '',
                description: row.Descripcion || '',
                area: row.Area || '',
                category: row.Categoria || ''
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
            "closed": { text: "CERRADO", cls: "status-closed" },
            "escalated": { text: "ESCALADO", cls: "status-escalated" }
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
        } else if (t.status === "escalated") {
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
    // Obtener la fecha de hoy en formato ISO (YYYY-MM-DD)
    const todayISO = new Date().toISOString().split('T')[0];

    // Contadores
    const countByStatus = {
        open: 0,
        "in-progress": 0,
        resolved: 0,      // Cerrados HOY
        closed: 0,        // Total cerrados
        escalated: 0
    };

    list.forEach(t => {
        const st = t.status;
        const dt = (t.dateISO || '').slice(0, 10); // 🔹 Extrae solo YYYY-MM-DD

        // Contar por estatus
        if (st === 'open') countByStatus.open++;
        if (st === 'in-progress') countByStatus["in-progress"]++;
        if (st === 'escalated') countByStatus.escalated++;

        // 🔹 Para CERRADOS: total + hoy
        if (st === 'closed') {
            countByStatus.closed++; // Total histórico

            // Si fue cerrado HOY
            if (dt === todayISO) {
                countByStatus.resolved++; // "Resueltos Hoy"
            }
        }
    });

    // Actualizar métricas en el DOM
    metricOpen.textContent = countByStatus["open"];
    metricInProgress.textContent = countByStatus["in-progress"];
    metricResolved.textContent = countByStatus["resolved"]; // 🔹 Cerrados HOY
    metricClosed.textContent = countByStatus["closed"];     // Total cerrados

    if (metricEscalated) {
        metricEscalated.textContent = countByStatus["escalated"];
    }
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
    preloadLookupOptions();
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
    ticketStatus.value = t.status || 'EN PROGRESO';

    preloadLookupOptions().then(() => {
        if (t.area) ticketArea.value = t.area;
        if (t.category) ticketCategory.value = t.category;
    });

    ticketModal.classList.add('open');

    // Pausar auto-refresh mientras el modal está abierto
    stopAutoRefresh();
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
    const categoria = ticketCategory.value;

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
                const response = await fetch('/Tickets/ActualizarEstatus', {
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
        const urlDetalle = `/Tickets/Detalle?messageId=${encodeURIComponent(messageId)}&correo=${encodeURIComponent(window.globalCorreo)}&btnreasignacion=${encodeURIComponent(window.btnreasignacion)}`;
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