/* ==========================
   DATA DEMO
========================== */
let tickets = [
    {
        id: 101,
        title: "Error en el sistema de facturación",
        client: "Empresa A",
        status: "open",
        priority: "high",
        date: "2025-10-25",
        description: "Los usuarios no pueden generar facturas desde el módulo de ventas."
    },
    {
        id: 102,
        title: "Solicitud de nuevo reporte",
        client: "Empresa B",
        status: "in-progress",
        priority: "medium",
        date: "2025-10-24",
        description: "Necesitan un reporte personalizado de ventas por región."
    },
    {
        id: 103,
        title: "Problema de acceso",
        client: "Cliente Individual",
        status: "resolved",
        priority: "high",
        date: "2025-10-23",
        description: "El usuario no puede acceder a su cuenta después del reset de contraseña."
    },
    {
        id: 104,
        title: "Actualización de información de contacto",
        client: "Empresa C",
        status: "closed",
        priority: "low",
        date: "2025-10-22",
        description: "Cambio en la información de contacto del administrador del sistema."
    },
    {
        id: 105,
        title: "Error en cálculo de impuestos",
        client: "Empresa A",
        status: "open",
        priority: "high",
        date: "2025-10-21",
        description: "El sistema no está calculando correctamente los impuestos para ventas internacionales."
    }
];

// state
let currentTicketId = null;

// DOM refs
const ticketsTableBody = document.getElementById('tickets-table-body');
const ticketModal = document.getElementById('ticket-modal');
const modalTitle = document.getElementById('modal-title');
const modalSub = document.getElementById('modal-sub');
const closeModalBtn = document.getElementById('close-modal-btn');
const cancelTicketBtn = document.getElementById('cancel-ticket');
const saveTicketBtn = document.getElementById('save-ticket');
const newTicketBtn = document.getElementById('new-ticket-btn');

const ticketForm = document.getElementById('ticket-form');
const ticketTitle = document.getElementById('ticket-title');
const ticketDesc = document.getElementById('ticket-description');
const ticketClient = document.getElementById('ticket-client');
const ticketPriority = document.getElementById('ticket-priority');
const ticketStatus = document.getElementById('ticket-status');

const statusFilter = document.getElementById('status-filter');
const priorityFilter = document.getElementById('priority-filter');
const dateFilter = document.getElementById('date-filter');
const applyFiltersBtn = document.getElementById('apply-filters');
const clearFiltersBtn = document.getElementById('clear-filters');
const searchTicketsInput = document.getElementById('search-tickets');

// RENDER TABLE
function renderTicketsTable(list = tickets) {
    ticketsTableBody.innerHTML = '';

    if (!list.length) {
        ticketsTableBody.innerHTML = `
        <tr>
            <td colspan="7" style="text-align:center; padding:40px 16px; color:var(--text-dim); font-size:13px;">
                <div style="display:flex; flex-direction:column; align-items:center; gap:12px;">
                    <i class="fas fa-inbox" style="font-size:32px; color:var(--text-muted);"></i>
                    <div>No se encontraron tickets con los criterios actuales.</div>
                </div>
            </td>
        </tr>`;
        return;
    }

    list.forEach(t => {
        const d = new Date(t.date);
        const dd = String(d.getDate()).padStart(2, '0');
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const yyyy = d.getFullYear();
        const formattedDate = dd + '/' + mm + '/' + yyyy;

        // status badge map
        const statusMap = {
            "open": { text: "Abierto", cls: "status-open" },
            "in-progress": { text: "En Progreso", cls: "status-in-progress" },
            "resolved": { text: "Resuelto", cls: "status-resolved" },
            "closed": { text: "Cerrado", cls: "status-closed" }
        };

        const prioMap = {
            "high": { text: "Alta", cls: "prio-high" },
            "medium": { text: "Media", cls: "prio-medium" },
            "low": { text: "Baja", cls: "prio-low" },
        };

        const statusInfo = statusMap[t.status] || { text: t.status, cls: "" };
        const prioInfo = prioMap[t.priority] || { text: t.priority, cls: "" };

        const row = document.createElement('tr');
        row.innerHTML = `
            <td><span class="ticket-id">#${t.id}</span></td>
            <td>
                <div class="ticket-title">${t.title}</div>
                <div class="ticket-desc">${t.description}</div>
            </td>
            <td>${t.client}</td>
            <td><span class="status-pill ${statusInfo.cls}">${statusInfo.text}</span></td>
            <td>
                <div class="priority-cell ${prioInfo.cls}">
                    <span class="prio-dot"></span>
                    <span>${prioInfo.text}</span>
                </div>
            </td>
            <td>${formattedDate}</td>
            <td class="actions-cell">
                <button class="icon-btn edit-ticket" title="Editar" data-id="${t.id}">
                    <i class="fas fa-edit"></i>
                </button>
                <button class="icon-btn delete-ticket" title="Eliminar" data-id="${t.id}">
                    <i class="fas fa-trash"></i>
                </button>
            </td>
        `;
        ticketsTableBody.appendChild(row);
    });

    document.querySelectorAll('.edit-ticket').forEach(btn => {
        btn.addEventListener('click', e => {
            const id = parseInt(e.currentTarget.getAttribute('data-id'), 10);
            openEditModal(id);
        });
    });

    document.querySelectorAll('.delete-ticket').forEach(btn => {
        btn.addEventListener('click', e => {
            const id = parseInt(e.currentTarget.getAttribute('data-id'), 10);
            deleteTicket(id);
        });
    });
}

// FILTERS + SEARCH
function applyFilters() {
    const st = statusFilter.value;
    const pr = priorityFilter.value;
    const dt = dateFilter.value;
    const q = searchTicketsInput.value.trim().toLowerCase();

    let out = tickets.slice();

    if (st !== 'all') out = out.filter(t => t.status === st);
    if (pr !== 'all') out = out.filter(t => t.priority === pr);
    if (dt) out = out.filter(t => t.date === dt);
    if (q) {
        out = out.filter(t => {
            const blob = `${t.id} ${t.title} ${t.description} ${t.client}`.toLowerCase();
            return blob.includes(q);
        });
    }

    renderTicketsTable(out);
}

function clearFilters() {
    statusFilter.value = 'all';
    priorityFilter.value = 'all';
    dateFilter.value = '';
    searchTicketsInput.value = '';
    renderTicketsTable();
}

// MODAL HELPERS
function openNewTicketModal() {
    currentTicketId = null;
    modalTitle.textContent = 'Nuevo Ticket';
    modalSub.textContent = 'Captura la información del incidente / requerimiento';
    ticketForm.reset();
    ticketModal.classList.add('open');
}

function openEditModal(id) {
    const t = tickets.find(x => x.id === id);
    if (!t) return;

    currentTicketId = id;
    modalTitle.textContent = 'Editar Ticket';
    modalSub.textContent = 'Actualiza los datos del ticket seleccionado';

    ticketTitle.value = t.title;
    ticketDesc.value = t.description;
    ticketClient.value = t.client;
    ticketPriority.value = t.priority;
    ticketStatus.value = t.status;

    ticketModal.classList.add('open');
}

function closeModal() {
    ticketModal.classList.remove('open');
}

// SAVE / DELETE
function saveTicket() {
    const title = ticketTitle.value.trim();
    const desc = ticketDesc.value.trim();
    const client = ticketClient.value.trim();
    const prio = ticketPriority.value;
    const stat = ticketStatus.value;

    if (!title || !desc || !client) {
        alert('Por favor completa todos los campos obligatorios.');
        return;
    }

    if (currentTicketId) {
        // update
        const idx = tickets.findIndex(t => t.id === currentTicketId);
        if (idx !== -1) {
            tickets[idx] = {
                ...tickets[idx],
                title,
                description: desc,
                client,
                priority: prio,
                status: stat
            };
        }
    } else {
        // create
        const newId = Math.max(...tickets.map(t => t.id)) + 1;
        tickets.unshift({
            id: newId,
            title,
            description: desc,
            client,
            priority: prio,
            status: stat,
            date: new Date().toISOString().split('T')[0]
        });
    }

    renderTicketsTable();
    closeModal();
}

function deleteTicket(id) {
    if (!confirm('¿Eliminar este ticket?')) return;
    tickets = tickets.filter(t => t.id !== id);
    renderTicketsTable();
}

// EVENT LISTENERS
applyFiltersBtn.addEventListener('click', applyFilters);
clearFiltersBtn.addEventListener('click', clearFilters);
searchTicketsInput.addEventListener('input', applyFilters);
newTicketBtn.addEventListener('click', openNewTicketModal);
closeModalBtn.addEventListener('click', closeModal);
cancelTicketBtn.addEventListener('click', closeModal);
saveTicketBtn.addEventListener('click', saveTicket);

window.addEventListener('click', e => {
    if (e.target === ticketModal) closeModal();
});

// INIT
renderTicketsTable();
