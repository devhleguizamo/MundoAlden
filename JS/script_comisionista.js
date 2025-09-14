document.addEventListener("DOMContentLoaded", async () => {
    try {
        // ⚡ Pasamos marca y sucursal desde variables globales
        const response = await fetch(`/Comisiones/ObtenerFiltros?marca=${window.marca}&sucursal=${window.sucursal}`);
        if (!response.ok) throw new Error("Error al obtener datos de filtros");

        const data = await response.json();

        // ===== Llenar VENDEDOR =====
        const vendedorSelect = document.querySelector(".vendedor");
        vendedorSelect.innerHTML = '<option value="">Todos</option>';
        data.vendedores.forEach(vend => {
            vendedorSelect.innerHTML += `<option value="${vend}">${vend}</option>`;
        });

        //// ===== Llenar ESTATUS =====
        //const estatusSelect = document.querySelector(".estatus");
        //estatusSelect.innerHTML = '<option value="todos">Todos</option>';
        //data.estatus.forEach(est => {
        //    estatusSelect.innerHTML += `<option value="${est}">${est}</option>`;
        //});

    } catch (error) {
        console.error("Error cargando filtros:", error);
    }
});


//  = = = FUNCION PARA APLICAR FILTRO  = = = 
document.getElementById("filtroForm").addEventListener("submit", async (e) => {
    e.preventDefault();

    mostrarCargando();

    const requestData = {
        marca: window.marca,
        sucursal: window.sucursal,
        vendedor: document.querySelector(".vendedor").value,
        ejercicio: document.querySelector(".ejercicio").value,
        periodo: document.querySelector(".periodo").value,
        vin: document.querySelector(".vin").value.trim(),
        estatus: document.querySelector(".estatus").value
    };

    try {
        const response = await fetch('/Comisiones/ObtenerVistaDinamica', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: JSON.stringify(requestData)
        });

        if (!response.ok) throw new Error("Error al obtener la tabla filtrada");

        const data = await response.json();
        if (!data.success) throw new Error(data.message || "Error en los datos");

        llenarTabla(data.encabezados, data.registros);
    } catch (error) {
        console.error("Error aplicando filtro:", error);
        mostrarError(error.message);
    } finally {
        ocultarCargando();
    }
});









// ======================= VARIABLES GLOBALES =======================
let conceptosDisponibles = [];
let vendedoresDisponibles = [];
let vendedorPrincipal = window.user || "";

// ======================= INICIAR VISTA =======================
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

// Función principal para cargar y mostrar la vista
function cargarVistaDinamica() {
    mostrarCargando();

    const requestData = {
        marca: window.marca,
        sucursal: window.sucursal
    };

    fetch('/Comisiones/ObtenerVistaDinamica', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(requestData)
    })
        .then(response => {
            if (!response.ok) throw new Error('Error en la respuesta del servidor');
            return response.json();
        })
        .then(data => {
            if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');
            llenarTabla(data.encabezados, data.registros);
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ======================= TABLA =======================
function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = '';

    // Obtener índices de todas las columnas necesarias
    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
    const indiceVendedor = encabezados.findIndex(enc => enc.toUpperCase() === 'VENDEDOR');
    const indiceEmpresa = encabezados.findIndex(enc => enc.toUpperCase() === 'EMPRESA');
    const indiceSucursal = encabezados.findIndex(enc => enc.toUpperCase() === 'SUCURSAL');
    const indiceEjercicio = encabezados.findIndex(enc => enc.toUpperCase() === 'EJERCICIO');
    const indicePeriodo = encabezados.findIndex(enc => enc.toUpperCase() === 'PERIODO');
    const indiceProceso = encabezados.findIndex(enc => enc.toUpperCase() === 'PROCESO');
    const indiceMovimiento = encabezados.findIndex(enc => enc.toUpperCase() === 'MOVIMIENTO');
    const indiceFolio = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceConcepto = encabezados.findIndex(enc => enc.toUpperCase() === 'CONCEPTO');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        return;
    }

    // colgroup dinámico
    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => colgroup.appendChild(document.createElement('col')));
    colgroup.appendChild(document.createElement('col')); // Detalle
    colgroup.appendChild(document.createElement('col')); // Compartir
    colgroup.appendChild(document.createElement('col')); // Acción
    tabla.appendChild(colgroup);

    // thead
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach(encabezado => {
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });

    ['Detalle', 'Compartir', 'Acción'].forEach(texto => {
        const th = document.createElement('th');
        th.textContent = texto;
        trHead.appendChild(th);
    });

    thead.appendChild(trHead);

    // tbody
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length + 3;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach(registro => {
            const tr = document.createElement('tr');

            registro.forEach((valor, index) => {
                const td = document.createElement('td');
                if (index === indiceEstatus) {
                    td.className = 'estatus-td';
                    const spanEstatus = document.createElement('span');
                    spanEstatus.className = `estatus ${valor.toLowerCase().replace(' ', '-')}`;
                    spanEstatus.textContent = valor;
                    td.appendChild(spanEstatus);
                } else {
                    td.textContent = valor || '';
                }
                tr.appendChild(td);
            });

            const vin = registro[indiceVIN];
            const vendedor = indiceVendedor !== -1 ? registro[indiceVendedor] : "";

            // Obtener todos los datos adicionales del registro
            const datosAdicionales = {
                empresa: indiceEmpresa !== -1 ? registro[indiceEmpresa] : "",
                sucursalRegistro: indiceSucursal !== -1 ? registro[indiceSucursal] : "",
                ejercicio: indiceEjercicio !== -1 ? registro[indiceEjercicio] : "",
                periodo: indicePeriodo !== -1 ? registro[indicePeriodo] : "",
                proceso: indiceProceso !== -1 ? registro[indiceProceso] : "",
                movimiento: indiceMovimiento !== -1 ? registro[indiceMovimiento] : "",
                folio: indiceFolio !== -1 ? registro[indiceFolio] : "",
                concepto: indiceConcepto !== -1 ? registro[indiceConcepto] : "",
                vendedor: vendedor // Agregar el vendedor principal también
            };

            // Botón Detalle
            const tdDetalle = document.createElement('td');
            const botonDetalle = document.createElement('button');
            botonDetalle.className = 'btn btn-link p-0';
            const img = document.createElement('img');
            img.src = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAACXBIWXMAAAsTAAALEwEAmpwYAAAD40lEQVR4nO3Zy0/UQBwH8Po4+peYdECjiTEEkUi8GS/GgzGYeJQDFyC+sh7UlAMawIi2QHyAIhAjKuryNoKGl09Ag4q8BN2syIq4CMx8TbvozgK7W9tpjQmTzK38+vvs/GamzEjSSltpKy1u2+bBWllDNtFoF1HpT6Ix8F3W6J09lVjz+/mEYmwnKvUvfi7ib1Q6JnmwWnIleZU2x0pG7zmNyCtsR05eG3JSr9KueM8vIEocR8gqcuIlsruKQetmKOpkKGxnyG5g2FwaH0DcQBhls/Cyw03AvbdAbT9Q8wao7gMqehjKXjBcesZQzCHOPGbIbWU4+ZDB08xwpIEhqy4qotQxBF/zDR+AxgHA+y6EuGUBEWMkSh1B8C95NAS0DEYi/nYk+Hg7y11A8C94MgLbCD5e5n0XEHzwjlFERZgtJz5eVp0LCD5w9xhiIsyMRGJxOF52vQsIPujzcdhGpF41t7yS0AbZKRTQ8xmmELHKKavePIBoDEIBr30wjaiJg0gtiywn4gag3w9hCLObnSQS8O4L/hphd7OTRAIGJmAJYWezk0QChibhCoI4BRgJwBUEcQrw8RtcQRCnAONTcAVBnAL4puEKInFhf5A1OisU4P8BVxDpNQwJKp0nKs0VCpgIQjgi4z7DxhKGrZcZdlUyZHoZijr0kaAnbCe/GDA5A+GITSVLPx+2XGI4eBdVwgGBGQhHZHqjfBOplMkajgoFTP2EI4gHb4HyV8CxFiCZ/9xWKSMa9goDfJ+FYwjvwpyo7IVxTMMhPq0/h3VCANOzsIS43gPjnEifpHriZhDJ3EjIKg4JAQTnYAmx71Y4xo1ecyNxrBn8KNQJAczMwxIi6XI4RtuQuXIqfxkGyBodFQKYnYclxAZuqdTng5k5UdvPjYBGZ4QA5igsIVLKwjH0RM1M7Oo+B0ZgnsISIv1OOEZRt7nV6VQrB1CpVwyAwRLiQnc4mbRrDL2+2IjmQSDFiVWI6gALCH0ib+MSSr8dHdE2DOPEgluBxoXtAzrAKqKyD0jgYu24xnC+K1Qyfb5Q2eS3A9v55EPl02TrhI4/XtcTtYM42xGJIJoLlyD8BcfFp6FE7Y4EX05kmZ58hSHpSuQ1leWzUjNXTNG6/mtneBm+BpfOCf3HOHCbGUus/v+AXjr7axgKOoDOj6iQgFWyRotsI/RLPqLRFqsIY/cdxYVAEMpkEMpEEIp/GopvGsrYFJTRAJThAJShSSgDEzj+3o+0Py8XiTCuWVXaudw1a9RufNPTm7YmIQQh/mnzYLU+kSMQGi2Q/qvmiUTIKv0u/XfNYyDyiUqDskpP/+t0hLRfrgRtRolH8E8AAAAASUVORK5CYII=";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";
            botonDetalle.onclick = function () {
                const url = `/Comisiones/Comisionista_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}`;
                window.location.href = url;
            };
            botonDetalle.appendChild(img);
            tdDetalle.appendChild(botonDetalle);

            // Botón Compartir - modificar el onclick para pasar los datos adicionales
            const tdCompartir = document.createElement('td');
            const btnCompartir = document.createElement('button');
            btnCompartir.className = 'btn-icon';
            btnCompartir.onclick = function () {
                document.getElementById('modalOverlay').style.display = 'flex';
                cargarConceptosYVendedores(vin);

                // Guardar los datos adicionales en el modal para usarlos después
                document.getElementById('modalOverlay').dataset.datosAdicionales = JSON.stringify(datosAdicionales);

                obtenerUtilidadVIN(vin, datosAdicionales);

                // 👇 limpiar y poner al vendedor principal
                const vendedoresList = document.getElementById('vendedoresList');
                vendedoresList.innerHTML = '';
                if (vendedor) {
                    agregarFilaVendedorPrincipal(vendedor);
                }
            };
            const imgCompartir = document.createElement('img');
            imgCompartir.src = "https://img.icons8.com/external-those-icons-flat-those-icons/24/external-Users-users-those-icons-flat-those-icons.png";
            imgCompartir.alt = "Compartir";
            btnCompartir.appendChild(imgCompartir);
            tdCompartir.appendChild(btnCompartir);

            // Botón Acción
            const tdAccion = document.createElement('td');
            const btnAccion = document.createElement('button');
            btnAccion.textContent = '⚡';
            btnAccion.className = 'btn btn-secondary';
            btnAccion.onclick = function () {
                alert(`Acción ejecutada para VIN: ${vin}`);
            };
            tdAccion.appendChild(btnAccion);

            tr.appendChild(tdDetalle);
            tr.appendChild(tdCompartir);
            tr.appendChild(tdAccion);

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);
}

// ======================= MODAL =======================
document.getElementById('closeModal').onclick = () => {
    document.getElementById('modalOverlay').style.display = 'none';
};
document.getElementById('modalOverlay').onclick = (e) => {
    if (e.target.id === 'modalOverlay') {
        document.getElementById('modalOverlay').style.display = 'none';
    }
};

// ======================= MANEJO VENDEDORES =======================
const vendedoresList = document.getElementById('vendedoresList');
document.getElementById('agregarVendedor').addEventListener('click', () => {
    const div = document.createElement('div');
    div.className = 'vendedor-row';
    div.innerHTML = `
        ${crearSelectVendedores(obtenerVendedoresSeleccionados())}
        <input type="number" step="0.01" placeholder="%" class="porcentaje">
        <input type="number" step="0.01" placeholder="Importe" class="importe">
        <button type="button" class="btn-eliminar">x</button>
    `;
    vendedoresList.appendChild(div);
    div.querySelector('.btn-eliminar').addEventListener('click', () => div.remove());
});

// ======================= OBTENER UTILIDAD =======================
function obtenerUtilidadVIN(vin, datosAdicionales = {}) {
    const detalleComision = document.getElementById('detalleComision');
    if (detalleComision) detalleComision.innerHTML = 'Cargando utilidad...';

    const requestData = {
        vin,
        marca: window.marca,
        sucursal: window.sucursal,
        empresa: datosAdicionales.empresa,
        ejercicio: datosAdicionales.ejercicio,
        periodo: datosAdicionales.periodo,
        proceso: datosAdicionales.proceso
    };

    fetch('/Comisiones/ObtenerVistaDetalle', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(requestData)
    })
        .then(response => {
            if (!response.ok) throw new Error('Error en la respuesta del servidor');
            return response.json();
        })
        .then(data => {
            if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');
            const utilidad = calcularUtilidadDesdeData(data);

            // Obtener vendedor principal del modal
            const vendedorPrincipalModal = vendedoresList.querySelector('.vendedor-principal .nombre')?.value || window.user || '';

            mostrarDetallesEnModal(vin, utilidad, vendedorPrincipalModal, datosAdicionales);
        })
        .catch(error => {
            console.error('Error al obtener utilidad:', error);
            if (detalleComision) {
                detalleComision.innerHTML = `
                    <strong>VIN:</strong> ${vin}<br>
                    <strong>Utilidad:</strong> Error al cargar
                `;
            }
        });
}

function calcularUtilidadDesdeData(data) {
    const encabezados = data.encabezados;
    const registros = data.registros;

    const indiceGASTO = encabezados.findIndex(enc => enc.toUpperCase() === 'GASTO');
    const indicePRECIO = encabezados.findIndex(enc => enc.toUpperCase() === 'PRECIO');
    const indiceCOSTO = encabezados.findIndex(enc => enc.toUpperCase() === 'COSTO');

    let totalGasto = 0, totalPrecio = 0, totalCosto = 0;
    registros.forEach(registro => {
        if (indiceGASTO !== -1) totalGasto += parseFloat(registro[indiceGASTO]) || 0;
        if (indicePRECIO !== -1) totalPrecio += parseFloat(registro[indicePRECIO]) || 0;
        if (indiceCOSTO !== -1) totalCosto += parseFloat(registro[indiceCOSTO]) || 0;
    });

    return totalPrecio - totalCosto - totalGasto;
}

function mostrarDetallesEnModal(vin, utilidad, vendedor, datosAdicionales = {}) {
    const detalleComision = document.getElementById('detalleComision');
    if (detalleComision) {
        detalleComision.innerHTML = `
            <strong>VIN:</strong> ${vin}<br>
            <strong>Vendedor:</strong> ${vendedor}<br>
            <strong>Sucursal:</strong> ${datosAdicionales.sucursalRegistro || ''}<br>
            <strong>Utilidad:</strong> ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        `;

        // Guardar los datos completos en el modal para usarlos al guardar
        document.getElementById('modalOverlay').dataset.datosCompletos = JSON.stringify({
            ...datosAdicionales,
            vin,
            vendedor,
            utilidad
        });
    }
}

// ======================= CARGAR CONCEPTOS Y VENDEDORES =======================
function cargarConceptosYVendedores(vin) {
    // Cargar vendedores
    fetch(`/Comisiones/ObtenerVendedores?marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`)
        .then(r => r.json())
        .then(data => {
            if (data.success) vendedoresDisponibles = data.vendedores;
        })
        .catch(err => console.error('Error vendedores:', err));
}

// ======================= CREAR SELECTS =======================
function crearSelectVendedores(vendedoresExcluidos = []) {
    let options = '<option value="">Seleccionar vendedor</option>';
    vendedoresDisponibles.forEach(vendedor => {
        if (!vendedoresExcluidos.includes(vendedor.nombre)) {
            options += `<option value="${vendedor.id}">${vendedor.nombre}</option>`;
        }
    });
    return `<select class="nombre">${options}</select>`;
}

function agregarFilaVendedorPrincipal(vendedor) {
    const div = document.createElement('div');
    div.className = 'vendedor-row vendedor-principal';
    div.innerHTML = `
        <input type="text" value="${vendedor}" class="nombre" readonly style="background-color: #f0f0f0;">
        <input type="number" step="0.01" placeholder="%" class="porcentaje">
        <input type="number" step="0.01" placeholder="Importe" class="importe">
        <span class="vendedor-principal-label">Principal</span>
    `;
    vendedoresList.appendChild(div);
}

function obtenerVendedoresSeleccionados() {
    const selects = vendedoresList.querySelectorAll('.nombre');
    const seleccionados = [vendedorPrincipal]; // incluir principal

    selects.forEach(select => {
        if (select.tagName === 'SELECT' && select.value) {
            const textoSeleccionado = select.options[select.selectedIndex].text;
            if (textoSeleccionado && textoSeleccionado !== 'Seleccionar vendedor') {
                seleccionados.push(textoSeleccionado);
            }
        }
    });

    return seleccionados;
}

// ======================= AUXILIARES =======================
function mostrarCargando() {
    const contenedor = document.querySelector('.tabla');
    contenedor.innerHTML = '<div class="cargando">Cargando vista...</div>';
}
function ocultarCargando() {
    const cargando = document.querySelector('.cargando');
    if (cargando) cargando.remove();
}
function mostrarError(mensaje) {
    const contenedor = document.querySelector('.tabla');
    contenedor.innerHTML = `<div class="error">${mensaje}</div>`;
}






// ======================= BOTÓN GUARDAR COMISIÓN (MODIFICADO CON VENTANAS EMERGENTES) =======================
document.getElementById('guardarComision').addEventListener('click', () => {
    // Obtener elementos de estado (solo para el spinner)
    const estadoProceso = document.getElementById('estadoProceso');
    const spinnerContainer = document.getElementById('spinnerContainer');
    const guardarBtn = document.getElementById('guardarComision');

    // Mostrar spinner de carga
    spinnerContainer.style.display = 'block';
    estadoProceso.style.display = 'block';

    // Deshabilitar botón durante el proceso
    guardarBtn.disabled = true;

    // Obtener todos los datos del modal
    const datosCompletos = JSON.parse(document.getElementById('modalOverlay').dataset.datosCompletos || '{}');
    const {
        vin,
        vendedor: vendedorPrincipal,
        utilidad,
        empresa,
        sucursalRegistro,
        ejercicio,
        periodo,
        proceso,
        movimiento,
        folio,
        concepto
    } = datosCompletos;

    if (!vin) {
        ocultarSpinner(estadoProceso, guardarBtn);
        mostrarErrorPopup('No se pudo obtener el VIN.');
        return;
    }

    const fechaComision = new Date().toISOString();
    const vendedoresRows = document.querySelectorAll('#vendedoresList .vendedor-row');

    if (vendedoresRows.length === 0) {
        ocultarSpinner(estadoProceso, guardarBtn);
        mostrarErrorPopup('No hay vendedores con datos válidos.');
        return;
    }

    let pendientes = vendedoresRows.length;
    let errores = [];

    vendedoresRows.forEach((row, index) => {
        const nombreInput = row.querySelector('.nombre');
        const porcentajeInput = row.querySelector('.porcentaje');
        const importeInput = row.querySelector('.importe');

        let nombre = '';

        if (nombreInput) {
            if (nombreInput.tagName === 'INPUT') {
                // Es el vendedor principal (input readonly)
                nombre = nombreInput.value.trim();
            } else if (nombreInput.tagName === 'SELECT') {
                // Es un vendedor adicional (select)
                if (nombreInput.selectedIndex > 0) {
                    nombre = nombreInput.options[nombreInput.selectedIndex].text.trim();
                }
            }
        }

        const porcentaje = porcentajeInput ? parseFloat(porcentajeInput.value) || 0 : 0;
        const importe = importeInput ? parseFloat(importeInput.value) || 0 : 0;

        if (!nombre || nombre === 'Seleccionar vendedor') {
            pendientes--;
            if (pendientes === 0 && errores.length > 0) {
                ocultarSpinner(estadoProceso, guardarBtn);
                mostrarErrorPopup('Algunos errores ocurrieron:\n' + errores.join('\n'));
            } else if (pendientes === 0) {
                ocultarSpinner(estadoProceso, guardarBtn);
                mostrarExitoPopup();
                document.getElementById('modalOverlay').style.display = 'none';
            }
            return;
        }

        const comision = (utilidad * (porcentaje / 100)) + importe;

        // POST con todos los datos adicionales para ambas tablas
        fetch('/Comisiones/GuardarDistribucion', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams({
                Comisionista: window.user,   // Usuario que ejecuta
                Vendedor: nombre,            // 👈 El vendedor real de cada fila
                VIN: vin,
                Comision: comision,
                Fecha: fechaComision,
                Marca: window.marca || '',
                Sucursal: window.sucursal || '',
                Importe: importe,
                Porcentaje: porcentaje,
                Empresa: empresa || '',
                SucursalRegistro: sucursalRegistro || '',
                Ejercicio: ejercicio || '',
                Periodo: periodo || '',
                Proceso: proceso || '',
                Movimiento: movimiento || '',
                Folio: folio || '',
                Concepto: concepto || '',
                VendedorPrincipal: vendedorPrincipal || ''
            })
        })
            .then(response => response.json())
            .then(data => {
                pendientes--;
                if (!data.success) {
                    errores.push(`Vendedor ${nombre}: ${data.message}`);
                }

                if (pendientes === 0) {
                    ocultarSpinner(estadoProceso, guardarBtn);
                    if (errores.length === 0) {
                        mostrarExitoPopup();
                        document.getElementById('modalOverlay').style.display = 'none';
                    } else {
                        mostrarErrorPopup('Algunos errores ocurrieron:\n' + errores.join('\n'));
                    }
                }
            })
            .catch(err => {
                pendientes--;
                errores.push(`Vendedor ${nombre}: Error en la petición - ${err.message}`);
                console.error(`Error para vendedor ${nombre}:`, err);

                if (pendientes === 0) {
                    ocultarSpinner(estadoProceso, guardarBtn);
                    mostrarErrorPopup('Algunos errores ocurrieron:\n' + errores.join('\n'));
                }
            });
    });
});

// Función para ocultar el spinner
function ocultarSpinner(estadoProceso, guardarBtn) {
    estadoProceso.style.display = 'none';
    guardarBtn.disabled = false;
}

// Función para mostrar ventana emergente de éxito
function mostrarExitoPopup() {
    // Crear overlay para la ventana emergente
    const popupOverlay = document.createElement('div');
    popupOverlay.className = 'popup-overlay';
    popupOverlay.style.cssText = `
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

    // Crear ventana emergente
    const popup = document.createElement('div');
    popup.className = 'success-popup';
    popup.style.cssText = `
        background: white;
        padding: 25px;
        border-radius: 10px;
        text-align: center;
        box-shadow: 0 5px 15px rgba(0, 0, 0, 0.3);
        max-width: 400px;
        width: 80%;
    `;

    // Contenido de la ventana emergente
    popup.innerHTML = `
        <div style="color: #2ecc71; font-size: 40px; margin-bottom: 15px;">✓</div>
        <h3 style="margin: 0 0 15px; color: #2ecc71;">Éxito</h3>
        <p style="margin: 0 0 20px;">Distribución guardada correctamente</p>
        <button id="cerrarPopup" style="
            background: #2ecc71;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 16px;
        ">Aceptar</button>
    `;

    // Agregar al DOM
    popupOverlay.appendChild(popup);
    document.body.appendChild(popupOverlay);

    // Configurar evento para cerrar
    document.getElementById('cerrarPopup').addEventListener('click', function () {
        document.body.removeChild(popupOverlay);
    });

    // Cerrar automáticamente después de 3 segundos
    setTimeout(() => {
        if (document.body.contains(popupOverlay)) {
            document.body.removeChild(popupOverlay);
        }
    }, 3000);
}

// Función para mostrar ventana emergente de error
function mostrarErrorPopup(mensaje) {
    // Crear overlay para la ventana emergente
    const popupOverlay = document.createElement('div');
    popupOverlay.className = 'popup-overlay';
    popupOverlay.style.cssText = `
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

    // Crear ventana emergente
    const popup = document.createElement('div');
    popup.className = 'error-popup';
    popup.style.cssText = `
        background: white;
        padding: 25px;
        border-radius: 10px;
        text-align: center;
        box-shadow: 0 5px 15px rgba(0, 0, 0, 0.3);
        max-width: 500px;
        width: 80%;
    `;

    // Contenido de la ventana emergente
    popup.innerHTML = `
        <div style="color: #e74c3c; font-size: 40px; margin-bottom: 15px;">✗</div>
        <h3 style="margin: 0 0 15px; color: #e74c3c;">Error</h3>
        <p style="margin: 0 0 20px; white-space: pre-line;">${mensaje}</p>
        <button id="cerrarErrorPopup" style="
            background: #e74c3c;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 16px;
        ">Aceptar</button>
    `;

    // Agregar al DOM
    popupOverlay.appendChild(popup);
    document.body.appendChild(popupOverlay);

    // Configurar evento para cerrar
    document.getElementById('cerrarErrorPopup').addEventListener('click', function () {
        document.body.removeChild(popupOverlay);
    });
}










// Función para mostrar estado de éxito
function mostrarExito(estadoProceso, spinnerContainer, successContainer, guardarBtn) {
    spinnerContainer.style.display = 'none';
    successContainer.style.display = 'block';

    // Ocultar después de 2 segundos y cerrar modal
    setTimeout(() => {
        estadoProceso.style.display = 'none';
        document.getElementById('modalOverlay').style.display = 'none';
        guardarBtn.disabled = false;
    }, 2000);
}

// Función para mostrar estado de error
function mostrarError(mensaje, estadoProceso, spinnerContainer, errorContainer, errorMessage, guardarBtn) {
    spinnerContainer.style.display = 'none';
    errorContainer.style.display = 'block';
    errorMessage.textContent = mensaje;

    // Habilitar botón nuevamente
    guardarBtn.disabled = false;

    // Ocultar mensaje de error después de 5 segundos
    setTimeout(() => {
        estadoProceso.style.display = 'none';
    }, 5000);
}



// ======================= FUNCIÓN AUXILIAR PARA DEBUGGING =======================
function debugearVendedores() {
    const vendedoresRows = document.querySelectorAll('#vendedoresList .vendedor-row');
    console.log('=== DEBUG VENDEDORES ===');
    vendedoresRows.forEach((row, index) => {
        const nombreInput = row.querySelector('.nombre');
        const porcentajeInput = row.querySelector('.porcentaje');
        const importeInput = row.querySelector('.importe');

        console.log(`Fila ${index + 1}:`, {
            elementoNombre: nombreInput?.tagName,
            valorNombre: nombreInput?.value || nombreInput?.options?.[nombreInput?.selectedIndex]?.text,
            porcentaje: porcentajeInput?.value,
            importe: importeInput?.value,
            esReadonly: nombreInput?.readOnly
        });
    });
    console.log('=== FIN DEBUG ===');
}