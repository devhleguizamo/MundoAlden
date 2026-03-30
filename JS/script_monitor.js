// Variables globales
let autoRefreshInterval = null;
let currentData = [];

// Función principal para cargar datos
async function loadData() {
    const loadingElement = document.getElementById('loading');
    const tableContainer = document.getElementById('tableContainer');
    const errorContainer = document.getElementById('errorContainer');
    const tableBody = document.getElementById('tableBody');

    // Mostrar loading y ocultar otros elementos
    loadingElement.style.display = 'block';
    tableContainer.style.display = 'none';
    errorContainer.style.display = 'none';
    errorContainer.innerHTML = '';

    try {
        // Realizar la solicitud fetch al controlador
        const response = await fetch('/Acceso/MonitorCandados', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify({
                filtro: 'xpAntesAfectar' // Puedes enviar parámetros si es necesario
            })
        });

        if (!response.ok) {
            throw new Error(`Error HTTP: ${response.status}`);
        }

        const data = await response.json();
        currentData = data;

        // Actualizar la tabla
        updateTable(data);

        // Actualizar timestamp
        updateLastUpdate();

        // Mostrar la tabla
        loadingElement.style.display = 'none';
        tableContainer.style.display = 'block';

    } catch (error) {
        console.error('Error al cargar datos:', error);
        loadingElement.style.display = 'none';

        // Mostrar mensaje de error
        errorContainer.innerHTML = `
            <div class="error-message">
                <strong>Error al cargar los datos:</strong> ${error.message}<br>
                <small>Intenta nuevamente en unos momentos.</small>
            </div>
        `;
        errorContainer.style.display = 'block';
    }
}

// Función para actualizar la tabla con los datos
function updateTable(data) {
    const tableBody = document.getElementById('tableBody');

    if (!data || data.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="9" class="no-data">
                    No hay datos de candados disponibles
                </td>
            </tr>
        `;
        return;
    }

    let html = '';

    data.forEach(item => {
        const statusClass = item.Estatus === 'Activo' ? 'status-active' : 'status-inactive';
        const statusText = item.Estatus === 'Activo' ? 'Activo' : 'Inactivo';

        html += `
            <tr>
                <td>${item.ID || ''}</td>
                <td>${item.Nombre || ''}</td>
                <td>${item.ModuloID || ''}</td>
                <td>${item.Usuario || ''}</td>
                <td>${item.Estacion || ''}</td>
                <td>${formatDateTime(item.Sucursal || item.FechaHoraInicio)}</td>
                <td>${formatDateTime(item.FechaHoraFin)}</td>
                <td>
                    <span class="status-indicator ${statusClass}"></span>
                    ${statusText}
                </td>
                <td class="timestamp">${formatDateTime(item.UltimaActualizacion)}</td>
            </tr>
        `;
    });

    tableBody.innerHTML = html;
}

// Función para formatear fecha y hora
function formatDateTime(dateString) {
    if (!dateString) return '-';

    try {
        const date = new Date(dateString);
        if (isNaN(date.getTime())) return dateString;

        return date.toLocaleString('es-MX', {
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit'
        });
    } catch (error) {
        return dateString;
    }
}

// Función para actualizar el timestamp de última actualización
function updateLastUpdate() {
    const now = new Date();
    const formattedDate = now.toLocaleString('es-MX', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit'
    });

    document.getElementById('lastUpdate').textContent =
        `Última actualización: ${formattedDate}`;
}

// Función para filtrar la tabla
function filterTable() {
    const filterModulo = document.getElementById('filterModulo').value.toLowerCase();
    const filterUsuario = document.getElementById('filterUsuario').value.toLowerCase();
    const filterEstacion = document.getElementById('filterEstacion').value.toLowerCase();

    const filteredData = currentData.filter(item => {
        const moduloMatch = !filterModulo ||
            (item.ModuloID && item.ModuloID.toLowerCase().includes(filterModulo));
        const usuarioMatch = !filterUsuario ||
            (item.Usuario && item.Usuario.toLowerCase().includes(filterUsuario));
        const estacionMatch = !filterEstacion ||
            (item.Estacion && item.Estacion.toLowerCase().includes(filterEstacion));

        return moduloMatch && usuarioMatch && estacionMatch;
    });

    updateTable(filteredData);
}

// Función para alternar el auto-refresh
function toggleAutoRefresh() {
    const autoRefreshCheckbox = document.getElementById('autoRefresh');

    if (autoRefreshCheckbox.checked) {
        // Iniciar auto-refresh cada 30 segundos
        autoRefreshInterval = setInterval(loadData, 30000);
        console.log('Auto-refresh activado: cada 30 segundos');
    } else {
        // Detener auto-refresh
        if (autoRefreshInterval) {
            clearInterval(autoRefreshInterval);
            autoRefreshInterval = null;
            console.log('Auto-refresh desactivado');
        }
    }
}

// Función para inicializar el monitor
function initializeMonitor() {
    // Cargar datos iniciales
    loadData();

    // Configurar evento para actualizar con F5
    document.addEventListener('keydown', (event) => {
        if (event.key === 'F5' || (event.ctrlKey && event.key === 'r')) {
            event.preventDefault();
            loadData();
        }
    });

    // Cargar datos cada vez que la ventana gane foco
    window.addEventListener('focus', loadData);

    console.log('Monitor de candados inicializado');
}

// Inicializar cuando el DOM esté cargado
document.addEventListener('DOMContentLoaded', initializeMonitor);