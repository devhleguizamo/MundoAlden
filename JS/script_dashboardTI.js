// ==========================
//   STATE
// ==========================
let tickets = [];
let misTickets = []; // 🔹 NUEVO: para almacenar "Mis Tickets"
let userSucursales = []; // 🔹 NUEVO: para almacenar sucursales del usuario
let currentView = 'todos'; // 🔹 NUEVO: controla qué vista está activa
let currentTicketId = null;
let autoRefreshInterval = null;
let autoRefreshEnabled = true;
const REFRESH_INTERVAL = 30000;
let ticketsPorSucursal = new Map(); // 🔹 NUEVO: Mapa para tickets por sucursal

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

const ticketArea = document.getElementById('ticket-area');
const ticketCategory = document.getElementById('ticket-category');

const statusFilter = document.getElementById('status-filter');
const dateFilter = document.getElementById('date-filter');
const applyFiltersBtn = document.getElementById('apply-filters');
const clearFiltersBtn = document.getElementById('clear-filters');
const searchTicketsInput = document.getElementById('search-tickets');

const metricOpen = document.getElementById('metric-open');
const metricInProgress = document.getElementById('metric-in-progress');
const metricResolved = document.getElementById('metric-resolved');
const metricClosed = document.getElementById('metric-closed');
const metricEscalated = document.getElementById('metric-escalated');

// 🔹 NUEVO: Referencias a las pestañas
const tabButtons = document.querySelectorAll('.tab-btn');

// ==========================
//   HELPERS
// ==========================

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
//   SUCURSALES DINÁMICAS - NUEVAS FUNCIONES
// ==========================

// Función para cargar las sucursales del usuario (MODIFICADA)
async function loadUserSucursales() {
    try {
        const usuario = window.globalUser || '';
        if (!usuario) {
            console.warn('No hay usuario disponible para cargar sucursales');
            return [];
        }

        const resp = await fetch(`/Tickets/GetSucursalesUsuario?usuario=${encodeURIComponent(usuario)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            console.error('Error HTTP al cargar sucursales:', resp.status, resp.statusText);
            return [];
        }

        const data = await resp.json();
        userSucursales = Array.isArray(data) ? data : [];

        // Mostrar información en consola
        const sucursalFija = (window.globalSucursal || '').trim();
        console.log('📊 Información de sucursales:');
        console.log('  Sucursal fija:', sucursalFija);
        console.log('  Todas las sucursales:', userSucursales);
        console.log('  Sucursales excluyendo fija:',
            userSucursales.filter(s => s.trim() !== sucursalFija));

        // Mostrar notificación
        if (userSucursales.length > 0) {
            showSucursalesNotification(userSucursales.length);
        }

        // Crear las pestañas dinámicas (excluyendo la sucursal fija)
        createDynamicTabs();


        return userSucursales;
    } catch (err) {
        console.error('Excepción al cargar sucursales:', err);
        return [];
    }
}

// Función para mostrar notificación de sucursales
function showSucursalesNotification(count) {
    const existing = document.querySelector('.auto-refresh-notification');
    if (existing) existing.remove();

    const notification = document.createElement('div');
    notification.className = 'auto-refresh-notification success';
    notification.innerHTML = `
        <i class="fas fa-store"></i>
        <span>${count} sucursales cargadas</span>
    `;

    document.body.appendChild(notification);
    setTimeout(() => notification.classList.add('show'), 10);
    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => notification.remove(), 300);
    }, 2000);
}









// ==========================
//   SUCURSALES DINÁMICAS - MODIFICADA
// ==========================
function createDynamicTabs() {
    const tabsContainer = document.getElementById('tabs-container');
    if (!tabsContainer) return;

    // Obtener la sucursal fija (la que ya se muestra en "Tickets Recientes")
    const sucursalFija = (window.globalSucursal || '').trim();

    console.log('🔍 Sucursal fija (no se creará pestaña):', sucursalFija);
    console.log('📋 Sucursales disponibles:', userSucursales);

    // Mantener las pestañas existentes (Tickets Recientes y Mis Tickets)
    const existingTabs = Array.from(tabsContainer.querySelectorAll('.tab-btn'));

    // Limpiar el contenedor
    tabsContainer.innerHTML = '';

    // Re-agregar las pestañas fijas
    existingTabs.forEach(tab => {
        tabsContainer.appendChild(tab);
    });

    // Contador de pestañas creadas
    let pestañasCreadas = 0;
    let pestañasOmitidas = 0;

    // Agregar las pestañas de sucursales, EXCLUYENDO la sucursal fija
    userSucursales.forEach(sucursal => {
        const sucursalNormalizada = sucursal.trim();

        // VERIFICAR: ¿Esta sucursal es igual a la sucursal fija?
        if (sucursalNormalizada === sucursalFija) {
            console.log(`⏭️  Omitiendo pestaña para "${sucursal}" (ya es la sucursal fija)`);
            pestañasOmitidas++;
            return; // Saltar esta iteración
        }

        // Si NO es la sucursal fija, crear la pestaña
        const tabBtn = document.createElement('button');
        tabBtn.className = 'tab-btn';
        tabBtn.setAttribute('data-tab', `sucursal-${sucursalNormalizada.replace(/\s+/g, '-').toLowerCase()}`);
        tabBtn.setAttribute('data-sucursal', sucursalNormalizada);
        tabBtn.setAttribute('title', `Ver tickets de ${sucursalNormalizada}`);

        tabBtn.innerHTML = `
            <i class="fas fa-store"></i>
            <span>${sucursalNormalizada}</span>
        `;

        // Agregar evento de clic
        tabBtn.addEventListener('click', (e) => {
            const tabName = e.currentTarget.getAttribute('data-tab');
            const sucursalName = e.currentTarget.getAttribute('data-sucursal');
            switchTab(tabName, sucursalName);
        });

        tabsContainer.appendChild(tabBtn);
        pestañasCreadas++;
    });

    // Mostrar información en consola
    console.log(`📊 Resumen: ${pestañasCreadas} pestañas creadas, ${pestañasOmitidas} omitidas`);

    // Mostrar notificación si se omitió alguna
    if (pestañasOmitidas > 0) {
        showTabsNotification(sucursalFija, pestañasOmitidas);
    }
}

// Función para mostrar notificación sobre pestañas omitidas
function showTabsNotification(sucursalOmitida, count) {
    const existing = document.querySelector('.tabs-notification');
    if (existing) existing.remove();

    const notification = document.createElement('div');
    notification.className = 'tabs-notification info';
    notification.innerHTML = `
        <i class="fas fa-info-circle"></i>
        <span>${sucursalOmitida} ya está en "Tickets Recientes"</span>
    `;

    // Insertar después del contenedor de pestañas
    const tabsContainer = document.getElementById('tabs-container');
    if (tabsContainer && tabsContainer.parentNode) {
        tabsContainer.parentNode.insertBefore(notification, tabsContainer.nextSibling);
    }

    // Auto-ocultar después de 3 segundos
    setTimeout(() => {
        if (notification.parentNode) {
            notification.style.opacity = '0';
            notification.style.transform = 'translateY(-10px)';
            setTimeout(() => {
                if (notification.parentNode) {
                    notification.parentNode.removeChild(notification);
                }
            }, 300);
        }
    }, 3000);
}

// Función auxiliar para obtener la sucursal actual del tab
function getCurrentSucursalFromTab() {
    if (!currentView.startsWith('sucursal-')) return null;

    const tabButtons = document.querySelectorAll('.tab-btn');
    for (let btn of tabButtons) {
        if (btn.getAttribute('data-tab') === currentView) {
            return btn.getAttribute('data-sucursal');
        }
    }
    return null;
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
            loadAllTickets(true);

            // Actualizar también todas las sucursales en segundo plano
            updateAllSucursalesInBackground();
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

// Función para actualizar todas las sucursales en segundo plano
async function updateAllSucursalesInBackground() {
    for (const sucursal of userSucursales) {
        try {
            const tickets = await loadTicketsPorSucursal(sucursal, true);
            ticketsPorSucursal.set(sucursal, tickets);
        } catch (error) {
            console.error(`Error actualizando sucursal ${sucursal}:`, error);
        }
    }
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

function fillSelectWithOptgroups(selectEl, items, valueKey, textKey, placeholder = 'Selecciona una opción') {
    if (!selectEl) return;
    selectEl.innerHTML = '';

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

        const isCategory = !rawVal.startsWith('  ');

        if (isCategory) {
            currentGroup = document.createElement('optgroup');
            currentGroup.label = rawLbl.trim();
            selectEl.appendChild(currentGroup);
        } else {
            if (!currentGroup) {
                currentGroup = document.createElement('optgroup');
                currentGroup.label = 'OTRAS';
                selectEl.appendChild(currentGroup);
            }

            const opt = document.createElement('option');
            opt.value = rawVal;
            opt.textContent = rawLbl.trimLeft();
            currentGroup.appendChild(opt);
        }
    });
}

async function preloadLookupOptions() {
    try {
        const [areas, categorias] = await Promise.all([fetchAreas(), fetchCategorias()]);
        fillSelect(ticketArea, areas, 'area', 'area', 'Selecciona un área');
        fillSelectWithOptgroups(ticketCategory, categorias, 'Categoria', 'Categoria', 'Selecciona una categoría');
    } catch (e) {
        console.error('Error cargando lookups:', e);
    }
}

// ==========================
//   FETCH DATA FROM SERVER
// ==========================

// 🔹 NUEVO: Función para cargar "Tickets Recientes" (por sucursal)
async function loadTicketsFromServer(silent = false) {
    const sucursal = (window.globalSucursal || 'No existe la sucursal').trim();
    try {
        const resp = await fetch(`/Tickets/GetTickets?Sucursal=${encodeURIComponent(sucursal)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            console.error('Error HTTP al cargar tickets:', resp.status, resp.statusText);
            if (!silent && currentView === 'todos') {
                showErrorInTable('Error al cargar tickets');
            }
            return;
        }

        const data = await resp.json();
        tickets = data.map(row => mapTicketData(row));

        if (currentView === 'todos') {
            renderAll();
        }

        if (silent) {
            console.log('✨ Tickets recientes actualizados en segundo plano');
        }
    } catch (err) {
        console.error('Excepción fetch tickets:', err);
        if (!silent && currentView === 'todos') {
            showErrorInTable('No fue posible conectarse al servidor');
        }
    }
}

// 🔹 NUEVO: Función para cargar "Mis Tickets" (por correo)
async function loadMisTicketsFromServer(silent = false) {
    const correo = (window.globalCorreo || '').trim();

    if (!correo) {
        console.warn('No hay correo disponible para cargar "Mis Tickets"');
        return;
    }

    try {
        const resp = await fetch(`/Tickets/GetMisTickets?correo=${encodeURIComponent(correo)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            console.error('Error HTTP al cargar mis tickets:', resp.status, resp.statusText);
            if (!silent && currentView === 'mis-tickets') {
                showErrorInTable('Error al cargar tus tickets');
            }
            return;
        }

        const data = await resp.json();
        misTickets = data.map(row => mapTicketData(row));

        if (currentView === 'mis-tickets') {
            renderAll();
        }

        if (silent) {
            console.log('✨ Mis tickets actualizados en segundo plano');
        }
    } catch (err) {
        console.error('Excepción fetch mis tickets:', err);
        if (!silent && currentView === 'mis-tickets') {
            showErrorInTable('No fue posible conectarse al servidor');
        }
    }
}

// 🔹 NUEVO: Función para cargar tickets por sucursal
async function loadTicketsPorSucursal(sucursal, silent = false) {
    try {
        const resp = await fetch(`/Tickets/GetTickets?Sucursal=${encodeURIComponent(sucursal)}`, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!resp.ok) {
            console.error('Error HTTP al cargar tickets de sucursal:', resp.status, resp.statusText);
            if (!silent && currentView.startsWith('sucursal-')) {
                showErrorInTable(`Error al cargar tickets de ${sucursal}`);
            }
            return [];
        }

        const data = await resp.json();
        return data.map(row => mapTicketData(row));
    } catch (err) {
        console.error('Excepción fetch tickets por sucursal:', err);
        if (!silent && currentView.startsWith('sucursal-')) {
            showErrorInTable(`Error al cargar tickets de ${sucursal}`);
        }
        return [];
    }
}

// 🔹 NUEVO: Función auxiliar para mapear datos del ticket
function mapTicketData(row) {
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
}

// 🔹 MODIFICADO: Carga todos los conjuntos de tickets
async function loadAllTickets(silent = false) {
    const promises = [
        loadTicketsFromServer(silent),
        loadMisTicketsFromServer(silent)
    ];

    // Cargar tickets para la sucursal activa actualmente
    if (currentView.startsWith('sucursal-')) {
        const sucursalName = getCurrentSucursalFromTab();
        if (sucursalName) {
            promises.push(
                loadTicketsPorSucursal(sucursalName, silent).then(tickets => {
                    ticketsPorSucursal.set(sucursalName, tickets);
                })
            );
        }
    }

    await Promise.all(promises);

    // Si estamos en la vista de sucursal, actualizar la tabla
    if (currentView.startsWith('sucursal-')) {
        renderAll();
    }
}

// 🔹 NUEVO: Función auxiliar para mostrar errores en la tabla
function showErrorInTable(message) {
    ticketsTableBody.innerHTML = `
        <tr>
          <td colspan="6" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
            <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
              <i class="fas fa-triangle-exclamation" style="font-size:32px; color:var(--danger);"></i>
              <div>${message}</div>
            </div>
          </td>
        </tr>`;
}

// ==========================
//   RENDER TABLE
// ==========================

// 🔹 MODIFICADO: Ahora obtiene los datos según la vista activa
function getCurrentTickets() {
    if (currentView === 'mis-tickets') {
        return misTickets;
    } else if (currentView.startsWith('sucursal-')) {
        const sucursalName = getCurrentSucursalFromTab();
        return ticketsPorSucursal.get(sucursalName) || [];
    } else {
        // 'todos' o cualquier otro
        return tickets;
    }
}

function renderTicketsTable(list = getCurrentTickets()) {
    ticketsTableBody.innerHTML = '';

    if (!list.length) {
        const emptyMessage = getEmptyMessageForCurrentView();
        ticketsTableBody.innerHTML = `
      <tr>
        <td colspan="6" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
          <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
            <i class="fas fa-inbox" style="font-size:32px; color:var(--text-muted);"></i>
            <div>${emptyMessage}</div>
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

        let actionsHtml = "";

        // 🔹 Lógica diferente según la vista activa
        if (currentView === 'mis-tickets') {
            // En "Mis Tickets": PENDIENTE para abiertos, Ver para los demás
            if (t.status === "open") {
                actionsHtml = `
        <span class="pending-badge">
          <i class="fas fa-clock"></i>
          <span>PENDIENTE</span>
        </span>`;
            } else {
                actionsHtml = `
        <button class="icon-btn view-ticket" title="Ver ticket" data-id="${t.id}">
          <i class="fas fa-eye"></i>
        </button>`;
            }
        } else if (currentView.startsWith('sucursal-')) {
            // En "Sucursales": Ver para in-progress/escalated/closed, Editar para los demás
            if (t.status === "in-progress" || t.status === "escalated" || t.status === "closed") {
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
        } else {
            // En "Tickets Recientes": Ver para in-progress/escalated/closed, Editar para los demás
            if (t.status === "in-progress" || t.status === "escalated" || t.status === "closed") {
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

// 🔹 NUEVO: Función para obtener mensaje vacío según la vista
function getEmptyMessageForCurrentView() {
    if (currentView === 'mis-tickets') {
        return 'No tienes tickets asignados.';
    } else if (currentView.startsWith('sucursal-')) {
        const sucursalName = getCurrentSucursalFromTab();
        return `No se encontraron tickets para ${sucursalName}.`;
    } else {
        return 'No se encontraron tickets con los criterios actuales.';
    }
}

// ==========================
//   RENDER METRICS
// ==========================
function renderMetrics(list = getCurrentTickets()) {
    const todayISO = new Date().toISOString().split('T')[0];

    const countByStatus = {
        open: 0,
        "in-progress": 0,
        resolved: 0,
        closed: 0,
        escalated: 0
    };

    list.forEach(t => {
        const st = t.status;
        const dt = (t.dateISO || '').slice(0, 10);

        if (st === 'open') countByStatus.open++;
        if (st === 'in-progress') countByStatus["in-progress"]++;
        if (st === 'escalated') countByStatus.escalated++;

        if (st === 'closed') {
            countByStatus.closed++;
            if (dt === todayISO) {
                countByStatus.resolved++;
            }
        }
    });

    metricOpen.textContent = countByStatus["open"];
    metricInProgress.textContent = countByStatus["in-progress"];
    metricResolved.textContent = countByStatus["resolved"];
    metricClosed.textContent = countByStatus["closed"];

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

    let out = getCurrentTickets().slice();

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
//   TAB SWITCHING - MODIFICADA
// ==========================

// 🔹 MODIFICADA: Función para cambiar entre pestañas
function switchTab(tabName, sucursalName = null) {
    const previousView = currentView;
    currentView = tabName;

    // Actualizar estado visual de las pestañas
    const allTabButtons = document.querySelectorAll('.tab-btn');
    allTabButtons.forEach(btn => {
        if (btn.getAttribute('data-tab') === tabName) {
            btn.classList.add('active');
        } else {
            btn.classList.remove('active');
        }
    });

    // Actualizar título de página
    updatePageTitle();

    // Si cambiamos a una pestaña de sucursal, cargar los tickets
    if (tabName.startsWith('sucursal-') && sucursalName) {
        // Solo cargar si no tenemos datos o si viene de otra vista
        if (!ticketsPorSucursal.has(sucursalName) || !previousView.startsWith('sucursal-')) {
            loadTicketsPorSucursal(sucursalName).then(tickets => {
                ticketsPorSucursal.set(sucursalName, tickets);
                renderAll();
            });
        } else {
            // Ya tenemos los datos, solo renderizar
            renderAll();
        }
    } else {
        // Para las otras pestañas, limpiar filtros y renderizar
        clearFilters();
        renderAll();
    }
}

// 🔹 NUEVO: Actualizar título de página según la vista
function updatePageTitle() {
    let title = 'Dashboard TI';

    if (currentView === 'mis-tickets') {
        title = 'Mis Tickets - Dashboard TI';
    } else if (currentView.startsWith('sucursal-')) {
        const sucursalName = getCurrentSucursalFromTab();
        if (sucursalName) {
            title = `${sucursalName} - Dashboard TI`;
        }
    }

    document.title = title;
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
    stopAutoRefresh();
}

function openEditModal(id) {
    const allTickets = getAllTicketsFromAllSources();
    const t = allTickets.find(x => x.id === id);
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
    stopAutoRefresh();
}

// 🔹 NUEVO: Función para obtener todos los tickets de todas las fuentes
function getAllTicketsFromAllSources() {
    let allTickets = [...tickets, ...misTickets];

    // Agregar tickets de todas las sucursales
    ticketsPorSucursal.forEach(ticketsList => {
        allTickets = [...allTickets, ...ticketsList];
    });

    return allTickets;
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
    const categoria = ticketCategory.value;

    if (!title || !desc || !client || !statKey || !area || !categoria) {
        alert('Por favor completa todos los campos obligatorios (incluye Área y Categoría).');
        return;
    }

    if (currentTicketId) {
        const allTickets = getAllTicketsFromAllSources();
        const idx = allTickets.findIndex(t => t.id === currentTicketId);

        if (idx !== -1) {
            const updatedTicket = {
                ...allTickets[idx],
                title,
                description: desc,
                client,
                status: statKey,
                rawStatus: statLabel,
                area,
                category: categoria
            };

            // Actualizar en el array correspondiente
            const ticketIdx = tickets.findIndex(t => t.id === currentTicketId);
            const misTicketIdx = misTickets.findIndex(t => t.id === currentTicketId);

            if (ticketIdx !== -1) tickets[ticketIdx] = updatedTicket;
            if (misTicketIdx !== -1) misTickets[misTicketIdx] = updatedTicket;

            // También buscar y actualizar en las sucursales
            ticketsPorSucursal.forEach((ticketsList, sucursalKey) => {
                const sucursalTicketIdx = ticketsList.findIndex(t => t.id === currentTicketId);
                if (sucursalTicketIdx !== -1) {
                    ticketsList[sucursalTicketIdx] = updatedTicket;
                }
            });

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

        const newTicket = {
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
        };

        tickets.unshift(newTicket);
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
    renderTicketsTable(getCurrentTickets());
    renderMetrics(getCurrentTickets());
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

refreshBtn?.addEventListener('click', () => {
    loadAllTickets();
    showNotification('Actualizando tickets...', 'info');
});

// 🔹 MODIFICADO: Event listeners para las pestañas (incluye dinámicas)
document.addEventListener('click', (e) => {
    const tabBtn = e.target.closest('.tab-btn');
    if (tabBtn) {
        const tabName = tabBtn.getAttribute('data-tab');
        const sucursalName = tabBtn.getAttribute('data-sucursal');
        if (tabName) {
            switchTab(tabName, sucursalName);
        }
    }
});

window.addEventListener('click', e => {
    if (e.target === ticketModal) closeModal();
});

document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        stopAutoRefresh();
        console.log('⏸️ Pestaña oculta - Auto-refresh pausado');
    } else if (autoRefreshEnabled) {
        startAutoRefresh();
        loadAllTickets(true);
        console.log('▶️ Pestaña visible - Auto-refresh reanudado');
    }
});

// ==========================
//   INIT - MODIFICADA
// ==========================
async function initDashboard() {
    try {
        // 1. Cargar sucursales del usuario
        await loadUserSucursales();

        // 2. Cargar todos los tickets
        await loadAllTickets();

        // 3. Iniciar auto-refresh
        startAutoRefresh();

        // 4. Pre-cargar lookups
        await preloadLookupOptions();

        console.log('✅ Dashboard inicializado correctamente');
    } catch (error) {
        console.error('❌ Error al inicializar dashboard:', error);
    }
}

// Iniciar el dashboard
initDashboard();