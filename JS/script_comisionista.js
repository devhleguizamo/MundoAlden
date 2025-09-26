document.addEventListener("DOMContentLoaded", async () => {
    try {
        // ⚡ Pasamos marca y sucursal desde variables globales
        console.log("Marca:", window.marca, "Sucursal:", window.sucursal);

        const response = await fetch(`/Comisiones/ObtenerFiltros?marca=${window.marca}&sucursal=${window.sucursal}`);
        if (!response.ok) throw new Error("Error al obtener datos de filtros");

        const data = await response.json();
        console.log("Respuesta filtros:", data);

        // 🚨 Validar si el servidor respondió con error
        if (data.error) {
            alert("No se pudieron cargar los filtros: " + data.error);
            console.error("Error del servidor:", data.error);
            return;
        }

        // ===== Llenar VENDEDOR =====
        const vendedorSelect = document.querySelector(".vendedor");
        if (vendedorSelect) {
            vendedorSelect.innerHTML = '<option value="">Todos</option>';

            if (Array.isArray(data.vendedores)) {
                data.vendedores.forEach(vend => {
                    vendedorSelect.innerHTML += `<option value="${vend}">${vend}</option>`;
                });
            } else {
                console.warn("No se recibieron vendedores en la respuesta.");
            }
        } else {
            console.warn("No se encontró el select .vendedor en el DOM.");
        }

        // ===== Llenar ESTATUS ===== (descomentar si lo usas)
        /*
        const estatusSelect = document.querySelector(".estatus");
        if (estatusSelect) {
            estatusSelect.innerHTML = '<option value="todos">Todos</option>';

            if (Array.isArray(data.estatus)) {
                data.estatus.forEach(est => {
                    estatusSelect.innerHTML += `<option value="${est}">${est}</option>`;
                });
            } else {
                console.warn("No se recibieron estatus en la respuesta.");
            }
        } else {
            console.warn("No se encontró el select .estatus en el DOM.");
        }
        */

    } catch (error) {
        console.error("Error cargando filtros:", error);
        alert("Ocurrió un error al cargar los filtros. Revisa la consola para más detalles.");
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
    const indiceProceso = encabezados.findIndex(enc => enc.toUpperCase() === 'PROCESO'); // 👈 se oculta
    const indiceMovimiento = encabezados.findIndex(enc => enc.toUpperCase() === 'MOVIMIENTO');
    const indiceFolio = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceConcepto = encabezados.findIndex(enc => enc.toUpperCase() === 'CONCEPTO');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        return;
    }

    // colgroup dinámico (ocultamos PROCESO)
    const colgroup = document.createElement('colgroup');
    encabezados.forEach((_, index) => {
        if (index === indiceProceso) return; // 👈 excluir PROCESO
        colgroup.appendChild(document.createElement('col'));
    });
    colgroup.appendChild(document.createElement('col')); // Detalle
    colgroup.appendChild(document.createElement('col')); // Compartir
    colgroup.appendChild(document.createElement('col')); // Ajuste
    tabla.appendChild(colgroup);

    // thead (ocultamos PROCESO)
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach((encabezado, index) => {
        if (index === indiceProceso) return; // 👈 excluir PROCESO
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });

    ['Detalle', 'Compartir', 'Ajuste'].forEach(texto => {
        const th = document.createElement('th');
        th.textContent = texto;
        trHead.appendChild(th);
    });

    thead.appendChild(trHead);

    // tbody
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    // === Contadores de estatus ===
    const contadores = {
        ACEPTO: 0,
        PENDIENTE: 0,
        REVISION: 0,
        VACIO: 0,
        ESPERA: 0,
        "PEND-AUTORIZAR": 0,
        ENVIADA: 0,
        REVALIDAR: 0,
        "EN VALIDACION": 0
    };


    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = (encabezados.length - 1) + 3; // 👈 -1 porque ocultamos PROCESO
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach(registro => {
            const tr = document.createElement('tr');

            registro.forEach((valor, index) => {
                if (index === indiceProceso) return; // 👈 ocultar PROCESO

                const td = document.createElement('td');
                if (index === indiceEstatus) {
                    td.className = 'estatus-td';
                    const spanEstatus = document.createElement('span');
                    spanEstatus.className = `estatus ${valor.toLowerCase().replace(' ', '-')}`;
                    spanEstatus.textContent = valor;
                    td.appendChild(spanEstatus);

                    // Contadores
                    if (contadores.hasOwnProperty(valor.toUpperCase())) {
                        contadores[valor.toUpperCase()]++;
                    }
                } else {
                    td.textContent = valor || '';
                }
                tr.appendChild(td);
            });

            const vin = registro[indiceVIN];
            const vendedor = indiceVendedor !== -1 ? registro[indiceVendedor] : "";

            // Datos adicionales (sí conserva PROCESO aunque esté oculto)
            const datosAdicionales = {
                empresa: indiceEmpresa !== -1 ? registro[indiceEmpresa] : "",
                sucursalRegistro: indiceSucursal !== -1 ? registro[indiceSucursal] : "",
                ejercicio: indiceEjercicio !== -1 ? registro[indiceEjercicio] : "",
                periodo: indicePeriodo !== -1 ? registro[indicePeriodo] : "",
                proceso: indiceProceso !== -1 ? registro[indiceProceso] : "", // 👈 se mantiene para lógica
                movimiento: indiceMovimiento !== -1 ? registro[indiceMovimiento] : "",
                folio: indiceFolio !== -1 ? registro[indiceFolio] : "",
                concepto: indiceConcepto !== -1 ? registro[indiceConcepto] : "",
                vendedor: vendedor
            };

            // === Botón Detalle ===
            const tdDetalle = document.createElement('td');
            const botonDetalle = document.createElement('button');
            botonDetalle.className = 'btn btn-link p-0';
            const img = document.createElement('img');
            img.src = "https://img.icons8.com/pulsar-gradient/48/view-file.png";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";
            botonDetalle.onclick = function () {
                const movimiento = datosAdicionales.movimiento || '';
                const folio = datosAdicionales.folio || '';
                const concepto = datosAdicionales.concepto || '';

                const url = `/Comisiones/Comisionista_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}&vendedor=${encodeURIComponent(vendedor)}&movimiento=${encodeURIComponent(movimiento)}&folio=${encodeURIComponent(folio)}&concepto=${encodeURIComponent(concepto)}`;
                window.location.href = url;
            };
            botonDetalle.appendChild(img);
            tdDetalle.appendChild(botonDetalle);

            // === Botón Compartir ===
            const tdCompartir = document.createElement('td');
            const btnCompartir = document.createElement('button');
            btnCompartir.className = 'btn-icon';
            btnCompartir.style.cssText = `
                border: none;
                outline: none;
                background: none;
                background-color: transparent;
                cursor: pointer;
                padding: 2px 3px;
                margin: 0;
                border-radius: 4px;
                transition: background-color 0.2s ease;
            `;

            btnCompartir.addEventListener('mouseenter', function () {
                this.style.backgroundColor = '#ffeb3b';
            });
            btnCompartir.addEventListener('mouseleave', function () {
                this.style.backgroundColor = 'transparent';
            });
            btnCompartir.addEventListener('mousedown', function () {
                this.style.backgroundColor = '#ffd600';
            });
            btnCompartir.addEventListener('mouseup', function () {
                this.style.backgroundColor = '#ffeb3b';
            });

            btnCompartir.onclick = function () {
                cargarConceptosYVendedores(vin);
                document.getElementById('modalOverlay').dataset.datosAdicionales = JSON.stringify(datosAdicionales);
                obtenerUtilidadVIN(vin, datosAdicionales);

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

            // === Botón Ajuste ===
            const tdAjuste = document.createElement('td');
            const btnAjuste = document.createElement('button');
            btnAjuste.className = 'btn btn-secondary';

            const imgAjuste = document.createElement('img');
            imgAjuste.src = "https://img.icons8.com/color/48/services--v1.png";
            imgAjuste.alt = "Ajuste";
            imgAjuste.style.width = '24px';
            imgAjuste.style.height = '24px';

            btnAjuste.appendChild(imgAjuste);
            btnAjuste.onclick = function () {
                validarAjusteComision(vin, datosAdicionales.folio, vendedor, datosAdicionales, window.marca, window.sucursal);
            };

            btnAjuste.style.border = 'none';
            btnAjuste.style.outline = 'none';
            btnAjuste.style.background = 'transparent';
            btnAjuste.style.cursor = 'pointer';

            tdAjuste.appendChild(btnAjuste);

            tr.appendChild(tdDetalle);
            tr.appendChild(tdCompartir);
            tr.appendChild(tdAjuste);

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);

    // === Mostrar contadores de estatus junto al filtro ===
    actualizarContadoresEstatus(contadores);
}

// Función para actualizar los contadores en el DOM
function actualizarContadoresEstatus(contadores) {
    let contenedor = document.getElementById("contadoresEstatus");

    if (!contenedor) {
        contenedor = document.createElement("div");
        contenedor.id = "contadoresEstatus";
        contenedor.className = "contadores-estatus-compacto";
        document.querySelector(".filtro").appendChild(contenedor);
    }

    contenedor.innerHTML = `
        <span class="chip estatus pendiente">PENDIENTE: ${contadores.PENDIENTE}</span>
        <span class="chip estatus enviada">ENVIADA: ${contadores.ENVIADA}</span>
        <span class="chip estatus revalidar">REVALIDAR: ${contadores.REVALIDAR}</span>
        <span class="chip estatus en-validacion">VALIDACIÓN: ${contadores["EN VALIDACION"]}</span>
    `;

    // Estilos básicos de los chips
    contenedor.querySelectorAll(".chip").forEach(chip => {
        chip.style.display = "inline-block";
        chip.style.fontSize = "12px";
        chip.style.padding = "2px 6px";
        chip.style.marginRight = "4px";
        chip.style.borderRadius = "12px";
    });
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

// ======================= MANEJO VENDEDORES (MEJORADO) =======================
const vendedoresList = document.getElementById('vendedoresList');

// Función mejorada para agregar vendedor con cálculo en tiempo real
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

    // ⚡ NUEVO: Agregar cálculo en tiempo real para el modal de compartir
    const porcentajeInput = div.querySelector('.porcentaje');
    const importeInput = div.querySelector('.importe');

    [porcentajeInput, importeInput].forEach(input => {
        input.addEventListener('input', () => calcularComisionCompartir(div));
        input.addEventListener('keyup', () => calcularComisionCompartir(div));
        input.addEventListener('change', () => calcularComisionCompartir(div));
    });

    div.querySelector('.btn-eliminar').addEventListener('click', () => div.remove());
});

// ======================= CÁLCULO TIEMPO REAL MODAL COMPARTIR =======================
function calcularComisionCompartir(row) {
    const porcentajeInput = row.querySelector('.porcentaje');
    const importeInput = row.querySelector('.importe');

    if (!porcentajeInput || !importeInput) return;

    // Obtener la utilidad del modal principal
    const datosCompletos = JSON.parse(document.getElementById('modalOverlay').dataset.datosCompletos || '{}');
    const utilidad = datosCompletos.utilidad || 0;

    const porcentaje = parseFloat(porcentajeInput.value) || 0;
    const importe = parseFloat(importeInput.value) || 0;

    // Manejar utilidades negativas para el cálculo de comisión
    const utilidadParaCalculo = Math.abs(utilidad); // Convertir a positiva
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comision = utilidad < 0 ? -comisionBase : comisionBase; // Aplicar signo original;

    // Mostrar la comisión calculada en la fila
    let spanComision = row.querySelector('.comision-calculada');
    if (!spanComision) {
        spanComision = document.createElement('span');
        spanComision.className = 'comision-calculada';
        spanComision.style.cssText = `
            display: inline-block;
            margin-left: 10px;
            padding: 2px 8px;
            background-color: #e3f2fd;
            color: #1976d2;
            border-radius: 4px;
            font-size: 12px;
            font-weight: bold;
        `;
        importeInput.parentNode.appendChild(spanComision);
    }

    if (porcentaje > 0 || importe > 0) {  // ← CAMBIO PRINCIPAL AQUÍ
        spanComision.textContent = `Comisión: $${comision.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
        spanComision.style.display = 'inline-block';
    } else {
        spanComision.style.display = 'none';
    }
}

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
        proceso: datosAdicionales.proceso,
        folio: datosAdicionales.folio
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

            const utilidad = data.utilidadExistente; // ← puede venir null o decimal

            if (utilidad === null) {
                mostrarMensajeNoUtilidad();
                if (detalleComision) detalleComision.innerHTML = "";
                return; // ← aquí se corta y NO abre el modal
            }

            // Solo se abre si existe utilidad - SIN vendedor principal
            mostrarDetallesEnModal(vin, utilidad, datosAdicionales);
            document.getElementById('modalOverlay').style.display = 'flex';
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

function mostrarDetallesEnModal(vin, utilidad, datosAdicionales = {}) {
    const detalleComision = document.getElementById('detalleComision');
    if (!detalleComision) return;

    // Limpiar lista de vendedores al abrir el modal
    vendedoresList.innerHTML = '';

    // Llenar contenido del modal - SIN mostrar vendedor
    detalleComision.innerHTML = `
        <strong>VIN:</strong> ${vin}<br>
        <strong>Sucursal:</strong> ${datosAdicionales.sucursalRegistro || ''}<br>
        <strong>Utilidad:</strong> ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
    `;

    // Guardar los datos completos en el modal
    document.getElementById('modalOverlay').dataset.datosCompletos = JSON.stringify({
        ...datosAdicionales,
        vin,
        utilidad
    });

    // Abrir modal
    document.getElementById('modalOverlay').style.display = 'flex';
}

// ======================= MENSAJE SIN UTILIDAD =======================
function mostrarMensajeNoUtilidad() {
    const existente = document.getElementById('mensajeNoUtilidad');
    if (existente) existente.remove();

    const mensaje = document.createElement('div');
    mensaje.id = 'mensajeNoUtilidad';
    mensaje.innerHTML = `
        <div class="mensaje-container">
            <p>No existe una utilidad calculada</p>
        </div>
    `;
    document.body.appendChild(mensaje);

    // Desaparece automáticamente a los 3s
    setTimeout(() => mensaje.remove(), 3000);
}

// ======================= ESTILO MENSAJE =======================
const style = document.createElement('style');
style.textContent = `
    #mensajeNoUtilidad {
        position: fixed;
        top: 20px;
        right: 20px;
        background: #fff;
        border: 1px solid #ddd;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        padding: 15px 20px;
        font-family: Arial, sans-serif;
        font-size: 14px;
        color: #333;
        z-index: 2000;
        animation: fadeInOut 3s ease forwards;
    }

    #mensajeNoUtilidad p {
        margin: 0;
        font-weight: 500;
    }

    @keyframes fadeInOut {
        0% { opacity: 0; transform: translateY(-10px); }
        10% { opacity: 1; transform: translateY(0); }
        90% { opacity: 1; transform: translateY(0); }
        100% { opacity: 0; transform: translateY(-10px); }
    }
`;
document.head.appendChild(style);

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

// ======================= FUNCIÓN ELIMINADA =======================
// Se eliminó agregarFilaVendedorPrincipal() ya que no se usa

function obtenerVendedoresSeleccionados() {
    const selects = vendedoresList.querySelectorAll('.nombre');
    const seleccionados = [];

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

// ======================= BOTÓN GUARDAR COMISIÓN (MODIFICADO) =======================
document.getElementById('guardarComision').addEventListener('click', () => {
    const estadoProceso = document.getElementById('estadoProceso');
    const spinnerContainer = document.getElementById('spinnerContainer');
    const guardarBtn = document.getElementById('guardarComision');

    spinnerContainer.style.display = 'block';
    estadoProceso.style.display = 'block';
    guardarBtn.disabled = true;

    const datosCompletos = JSON.parse(document.getElementById('modalOverlay').dataset.datosCompletos || '{}');
    const {
        vin,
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
    let exitos = [];

    vendedoresRows.forEach((row) => {
        const nombreInput = row.querySelector('.nombre');
        const porcentajeInput = row.querySelector('.porcentaje');
        const importeInput = row.querySelector('.importe');

        let nombre = '';

        if (nombreInput) {
            if (nombreInput.tagName === 'SELECT') {
                if (nombreInput.selectedIndex > 0) {
                    nombre = nombreInput.options[nombreInput.selectedIndex].text.trim();
                }
            }
        }

        const porcentaje = porcentajeInput ? parseFloat(porcentajeInput.value) || 0 : 0;
        const importe = importeInput ? parseFloat(importeInput.value) || 0 : 0;

        if (!nombre || nombre === 'Seleccionar vendedor') {
            pendientes--;
            if (pendientes === 0) finalizarProceso();
            return;
        }

        // Manejar utilidades negativas para el cálculo de comisión
        const utilidadParaCalculo = Math.abs(utilidad); // Convertir a positiva
        const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
        const comision = utilidad < 0 ? -comisionBase : comisionBase; // Aplicar signo original

        fetch('/Comisiones/GuardarDistribucion', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams({
                Comisionista: window.user,
                Vendedor: nombre,
                VIN: vin,
                utilidad: utilidad || 0,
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
                VendedorPrincipal: '' // Ya no hay vendedor principal
            })
        })
            .then(response => response.json())
            .then(data => {
                pendientes--;
                if (!data.success) {
                    errores.push(`❌ Vendedor ${nombre}: ${data.message}`);
                } else {
                    exitos.push(`✅ Vendedor ${nombre}: Guardado correctamente`);
                }
                if (pendientes === 0) finalizarProceso();
            })
            .catch(err => {
                pendientes--;
                errores.push(`❌ Vendedor ${nombre}: Error en la petición - ${err.message}`);
                if (pendientes === 0) finalizarProceso();
            });
    });

    function finalizarProceso() {
        ocultarSpinner(estadoProceso, guardarBtn);

        if (errores.length === 0) {
            // Todos OK
            mostrarExitoPopup(exitos.join('\n'));
            document.getElementById('modalOverlay').style.display = 'none';
        } else if (exitos.length === 0) {
            // Todos fallaron
            mostrarErrorPopup('Ningún registro fue insertado:\n' + errores.join('\n'));
        } else {
            // Mixto
            mostrarErrorPopup(
                '⚠️ Algunos registros tuvieron problemas:\n\n' +
                'EXITOSOS:\n' + exitos.join('\n') + '\n\n' +
                'ERRORES:\n' + errores.join('\n')
            );
        }
    }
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

// ======================= FUNCIONES DE AJUSTE DE COMISIÓN =======================

function validarAjusteComision(vin, folio, vendedor, datosAdicionales = {}, marca, sucursal) {
    fetch('/Comisiones/ValidarAjusteComision', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify({ vin, folio, vendedor, marca, sucursal })
    })
        .then(r => r.json())
        .then(data => {
            if (!data.success) {
                mostrarMensajeAjuste(data.message || "Comisión en proceso");
                return;
            }
            mostrarModalAjuste(data, datosAdicionales);
        })
        .catch(err => {
            console.error("Error en validación ajuste:", err);
            mostrarMensajeAjuste("Error al validar ajuste");
        });
}

// ======================= MODAL DE AJUSTE CON CÁLCULO TIEMPO REAL =======================
function mostrarModalAjuste(data, datosAdicionales = {}) {
    const detalleAjuste = document.getElementById('detalleAjuste');
    if (!detalleAjuste) return;

    let utilidad = 0;
    if (data.utilidad !== undefined && data.utilidad !== null && !isNaN(data.utilidad)) {
        utilidad = Number(data.utilidad);
    }

    detalleAjuste.innerHTML = `
        <strong>VIN:</strong> ${data.vin}<br>
        <strong>Sucursal:</strong> ${window.sucursal}<br>
        <strong>Utilidad:</strong> ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
    `;

    // Mostrar el nombre del vendedor principal
    document.getElementById('nombreVendedor').textContent = data.vendedor || datosAdicionales.vendedor || '';

    // Limpiar inputs
    document.getElementById('porcentajeAjuste').value = '';
    document.getElementById('importeAjuste').value = '';

    // Limpiar visualización de comisión anterior si existe
    const comisionAnterior = document.getElementById('comisionCalculadaAjuste');
    if (comisionAnterior) {
        comisionAnterior.remove();
    }

    // Guardar todos los datos necesarios en el dataset del modal
    const modalAjuste = document.getElementById('modalAjusteOverlay');
    modalAjuste.dataset.datosAjuste = JSON.stringify({
        vin: data.vin,
        folio: data.folio || datosAdicionales.folio,
        vendedor: data.vendedor || datosAdicionales.vendedor,
        movimiento: data.movimiento || datosAdicionales.movimiento,
        concepto: data.concepto || datosAdicionales.concepto,
        marca: data.marca || datosAdicionales.marca || window.marca,
        sucursal: data.sucursal || datosAdicionales.sucursal || window.sucursal,
        utilidad: utilidad,
        comision: data.comision || datosAdicionales.comision || 0,
        empresa: data.empresa || datosAdicionales.empresa,
        sucursalRegistro: data.sucursalRegistro || datosAdicionales.sucursalRegistro,
        ejercicio: data.ejercicio || datosAdicionales.ejercicio,
        periodo: data.periodo || datosAdicionales.periodo,
        proceso: data.proceso || datosAdicionales.proceso
    });

    modalAjuste.style.display = 'flex';

    // ⚡ IMPORTANTE: Inicializar el cálculo en tiempo real después de mostrar el modal
    setTimeout(() => {
        inicializarCalculoTiempoRealAjuste();
    }, 100);
}

// ======================= CÁLCULO TIEMPO REAL PARA MODAL DE AJUSTE =======================
function calcularComisionTiempoRealAjuste() {
    const porcentajeInput = document.getElementById('porcentajeAjuste');
    const importeInput = document.getElementById('importeAjuste');
    const modalAjuste = document.getElementById('modalAjusteOverlay');

    // Obtener la utilidad guardada en el modal
    const datosAjuste = JSON.parse(modalAjuste.dataset.datosAjuste || '{}');
    const utilidad = datosAjuste.utilidad || 0;

    // Obtener valores actuales
    const porcentaje = parseFloat(porcentajeInput.value) || 0;
    const importe = parseFloat(importeInput.value) || 0;

    // Calcular comisión
    // Manejar utilidades negativas para el cálculo de comisión
    const utilidadParaCalculo = Math.abs(utilidad); // Convertir a positiva
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comisionCalculada = utilidad < 0 ? -comisionBase : comisionBase; // Aplicar signo original

    // Mostrar el resultado
    actualizarVisualizacionComisionAjuste(comisionCalculada, utilidad, porcentaje, importe);
}

function actualizarVisualizacionComisionAjuste(comision, utilidad, porcentaje, importe) {
    let contenedorComision = document.getElementById('comisionCalculadaAjuste');

    // Si no existe el contenedor, lo creamos
    if (!contenedorComision) {
        contenedorComision = document.createElement('div');
        contenedorComision.id = 'comisionCalculadaAjuste';
        contenedorComision.style.cssText = `
            background-color: #f8f9fa;
            border: 2px solid #007bff;
            border-radius: 8px;
            padding: 15px;
            margin-top: 15px;
            font-family: Arial, sans-serif;
        `;

        // Insertar después del último input
        const importeInput = document.getElementById('importeAjuste');
        importeInput.parentNode.insertBefore(contenedorComision, importeInput.nextSibling);
    }

    // Crear el desglose del cálculo
    let desglose = '';
    if (porcentaje > 0 && importe > 0) {
        desglose = `
            <div style="font-size: 12px; color: #6c757d; margin-top: 8px;">
                <strong>Desglose:</strong><br>
                • Porcentaje: ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2 })} × ${porcentaje}% = ${(utilidad * (porcentaje / 100)).toLocaleString('en-US', { minimumFractionDigits: 2 })}<br>
                • Importe fijo: ${importe.toLocaleString('en-US', { minimumFractionDigits: 2 })}<br>
                • Total: ${(utilidad * (porcentaje / 100)).toLocaleString('en-US', { minimumFractionDigits: 2 })} + ${importe.toLocaleString('en-US', { minimumFractionDigits: 2 })} = ${comision.toLocaleString('en-US', { minimumFractionDigits: 2 })}
            </div>
        `;
    } else if (porcentaje > 0) {
        desglose = `
            <div style="font-size: 12px; color: #6c757d; margin-top: 8px;">
                <strong>Cálculo:</strong> ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2 })} × ${porcentaje}% = ${comision.toLocaleString('en-US', { minimumFractionDigits: 2 })}
            </div>
        `;
    } else if (importe > 0) {
        desglose = `
            <div style="font-size: 12px; color: #6c757d; margin-top: 8px;">
                <strong>Importe fijo:</strong> ${comision.toLocaleString('en-US', { minimumFractionDigits: 2 })}
            </div>
        `;
    }

    // Actualizar el contenido
    contenedorComision.innerHTML = `
        <div style="text-align: center;">
            <h4 style="margin: 0 0 10px 0; color: #007bff;">Comisión Calculada</h4>
            <div style="font-size: 24px; font-weight: bold; color: #28a745;">
                ${comision.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
            </div>
            ${desglose}
        </div>
    `;

    // Si la comisión es 0, ocultar el contenedor
    if (comision === 0) {
        contenedorComision.style.display = 'none';
    } else {
        contenedorComision.style.display = 'block';
    }
}

function inicializarCalculoTiempoRealAjuste() {
    const porcentajeInput = document.getElementById('porcentajeAjuste');
    const importeInput = document.getElementById('importeAjuste');

    if (porcentajeInput) {
        // Eventos para detectar cambios en tiempo real
        porcentajeInput.addEventListener('input', calcularComisionTiempoRealAjuste);
        porcentajeInput.addEventListener('keyup', calcularComisionTiempoRealAjuste);
        porcentajeInput.addEventListener('change', calcularComisionTiempoRealAjuste);
    }

    if (importeInput) {
        // Eventos para detectar cambios en tiempo real
        importeInput.addEventListener('input', calcularComisionTiempoRealAjuste);
        importeInput.addEventListener('keyup', calcularComisionTiempoRealAjuste);
        importeInput.addEventListener('change', calcularComisionTiempoRealAjuste);
    }
}

// Eventos de cierre del modal
document.getElementById('closeAjusteModal').onclick = () => {
    document.getElementById('modalAjusteOverlay').style.display = 'none';
};

document.getElementById('modalAjusteOverlay').onclick = (e) => {
    if (e.target.id === 'modalAjusteOverlay') {
        document.getElementById('modalAjusteOverlay').style.display = 'none';
    }
};

// ======================= FUNCIONES DE MENSAJES =======================

// Función para mensajes de éxito (Verde)
function mostrarMensajeExito(mensaje) {
    const div = document.createElement('div');
    div.className = "mensaje-ajuste mensaje-exito";
    div.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background-color: #4CAF50;
        color: white;
        padding: 15px 20px;
        border-radius: 5px;
        box-shadow: 0 2px 10px rgba(0,0,0,0.2);
        z-index: 10000;
        font-family: Arial, sans-serif;
        max-width: 300px;
    `;
    div.innerHTML = `<p style="margin: 0;">${mensaje}</p>`;
    document.body.appendChild(div);

    setTimeout(() => div.remove(), 3000);
}

// Función para mensajes de error (Rojo)
function mostrarMensajeError(mensaje) {
    const div = document.createElement('div');
    div.className = "mensaje-ajuste mensaje-error";
    div.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background-color: #f44336;
        color: white;
        padding: 15px 20px;
        border-radius: 5px;
        box-shadow: 0 2px 10px rgba(0,0,0,0.2);
        z-index: 10000;
        font-family: Arial, sans-serif;
        max-width: 300px;
    `;
    div.innerHTML = `<p style="margin: 0;">${mensaje}</p>`;
    document.body.appendChild(div);

    setTimeout(() => div.remove(), 3000);
}

// Función genérica (mantener por compatibilidad)
function mostrarMensajeAjuste(mensaje) {
    mostrarMensajeError(mensaje); // Por defecto, los mensajes genéricos son de error
}

// ======================= GUARDAR AJUSTE CON CÁLCULO CORRECTO =======================
document.getElementById('guardarAjuste').onclick = () => {
    const porcentaje = parseFloat(document.getElementById('porcentajeAjuste').value) || 0;
    const importe = parseFloat(document.getElementById('importeAjuste').value) || 0;
    const vendedor = document.getElementById('nombreVendedor').textContent;

    // Recuperar datos del dataset del modal (igual que en guardarComision)
    const modalAjuste = document.getElementById('modalAjusteOverlay');
    const datosAjuste = JSON.parse(modalAjuste.dataset.datosAjuste || '{}');

    // Validar que tenemos los datos necesarios
    if (!datosAjuste.vin) {
        mostrarMensajeError("Error: No se encontró la información del VIN");
        return;
    }

    if (!vendedor || vendedor.trim() === '') {
        mostrarMensajeError("Error: No se encontró información del vendedor");
        return;
    }

    if (porcentaje === 0 && importe === 0) {
        mostrarMensajeError("Error: Debe ingresar un porcentaje o importe de ajuste");
        return;
    }

    // Cálculo correcto de la comisión (igual que en guardarComision)
    const utilidad = datosAjuste.utilidad || 0;

    // Manejar utilidades negativas para el cálculo de comisión
    const utilidadParaCalculo = Math.abs(utilidad); // Convertir a positiva
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comisionCalculada = utilidad < 0 ? -comisionBase : comisionBase; // Aplicar signo original

    // Datos para enviar
    const datosEnvio = {
        VIN: datosAjuste.vin,
        Folio: datosAjuste.folio,
        Vendedor: vendedor,
        Movimiento: datosAjuste.movimiento,
        Concepto: datosAjuste.concepto,
        Marca: datosAjuste.marca,
        Sucursal: datosAjuste.sucursal,
        Porcentaje: porcentaje,
        Importe: importe,
        Comision: comisionCalculada, // Usar la comisión calculada, no la original
        Fecha: new Date().toISOString(),
        Comisionista: window.user,
        RegistrosSeleccionados: null,
        utilidad: utilidad,
        // Campos adicionales si los necesitas
        Empresa: datosAjuste.empresa,
        SucursalRegistro: datosAjuste.sucursalRegistro,
        Ejercicio: datosAjuste.ejercicio,
        Periodo: datosAjuste.periodo,
        Proceso: datosAjuste.proceso,
        Ajuste: true // Indica que es un ajuste
    };

    console.log('Datos que se enviarán:', datosEnvio); // Para debug
    console.log('Cálculo de comisión:', {
        utilidad: utilidad,
        porcentaje: porcentaje,
        importe: importe,
        comisionCalculada: comisionCalculada
    });

    fetch('/Comisiones/EnviarComision', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(datosEnvio)
    })
        .then(r => r.json())
        .then(data => {
            if (data.success) {
                mostrarMensajeExito("Ajuste guardado correctamente"); // Mensaje de éxito
                document.getElementById('modalAjusteOverlay').style.display = 'none';
            } else {
                mostrarMensajeError(data.message || "Error al guardar ajuste"); // Mensaje de error
            }
        })
        .catch(err => {
            console.error("Error al enviar ajuste:", err);
            mostrarMensajeError("Error al guardar ajuste"); // Mensaje de error
        });
};