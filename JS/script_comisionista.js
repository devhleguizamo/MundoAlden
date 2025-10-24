/* =========================================================
   UTILIDADES DE UI (Overlay, Popups, Toasts, Spinner)
   ========================================================= */

// Overlay global (evita duplicados y sombras colgadas)
const OverlayUI = (() => {
    let overlayEl = null;
    const id = 'app-global-overlay';

    const ensure = () => {
        if (!overlayEl) {
            overlayEl = document.createElement('div');
            overlayEl.id = id;
            overlayEl.style.cssText = `
        position: fixed; inset: 0;
        background: rgba(0,0,0,.6);
        display: none; align-items: center; justify-content: center;
        z-index: 10000;
      `;
            document.body.appendChild(overlayEl);
        }
        return overlayEl;
    };

    return {
        show() {
            const el = ensure();
            el.style.display = 'flex';
            document.body.style.overflow = 'hidden';
        },
        hide() {
            if (!overlayEl) return;
            overlayEl.style.display = 'none';
            overlayEl.innerHTML = '';
            document.body.style.overflow = '';
        },
        mount(node) {
            const el = ensure();
            el.innerHTML = '';
            el.appendChild(node);
            this.show();
        },
        getEl() { return ensure(); }
    };
})();

// Popup unificado (error/éxito/info)
function showPopup({ title = 'Mensaje', html = '', type = 'info', acceptText = 'Aceptar', onAccept = null }) {
    // limpiar popups previos
    const prev = document.querySelector('.popup-card');
    if (prev) prev.remove();

    const card = document.createElement('div');
    card.className = 'popup-card';
    card.style.cssText = `
    background: #fff; width: min(520px, 92vw);
    border-radius: 12px; padding: 22px;
    box-shadow: 0 10px 30px rgba(0,0,0,.25);
    font-family: system-ui, -apple-system, Segoe UI, Roboto, Arial;
    color: #222;
  `;

    const colors = {
        error: '#e74c3c',
        success: '#2ecc71',
        info: '#3f51b5'
    };
    const icon = {
        error: '✗',
        success: '✓',
        info: 'ℹ'
    }[type] || 'ℹ';

    card.innerHTML = `
    <div style="display:flex; gap:12px; align-items:center; margin-bottom:12px;">
      <div style="font-size:36px; line-height:1; color:${colors[type] || colors.info}">${icon}</div>
      <h3 style="margin:0; color:${colors[type] || colors.info}">${title}</h3>
    </div>
    <div class="popup-body" style="white-space:pre-line; margin-bottom:18px;">${html}</div>
    <div style="display:flex; justify-content:flex-end; gap:10px;">
      <button class="popup-accept" style="
        background:${colors[type] || colors.info}; color:#fff; border:none;
        padding:10px 18px; border-radius:8px; cursor:pointer; font-weight:600;
      ">${acceptText}</button>
    </div>
  `;

    OverlayUI.mount(card);

    const close = () => OverlayUI.hide();

    card.querySelector('.popup-accept').addEventListener('click', () => {
        if (typeof onAccept === 'function') onAccept();
        close();
    });

    // cerrar con Esc (pero no con clic fuera para que no se pierdan mensajes)
    const onKey = (e) => { if (e.key === 'Escape') { close(); window.removeEventListener('keydown', onKey); } };
    window.addEventListener('keydown', onKey);
}

// Toast rápido (no bloqueante)
function showToastError(msg) {
    const div = document.createElement('div');
    div.className = 'toast-error';
    div.textContent = msg;
    div.style.cssText = `
    position: fixed; top: 20px; right: 20px; z-index: 10005;
    background: #f44336; color: #fff; padding: 12px 14px; border-radius: 8px;
    max-width: 360px; font-family: system-ui, -apple-system, Segoe UI, Roboto, Arial;
    box-shadow: 0 6px 20px rgba(0,0,0,.25);
  `;
    document.body.appendChild(div);
    setTimeout(() => div.remove(), 5000);
}

function showToastSuccess(msg) {
    const div = document.createElement('div');
    div.className = 'toast-success';
    div.textContent = msg;
    div.style.cssText = `
    position: fixed; top: 20px; right: 20px; z-index: 10005;
    background: #4CAF50; color: #fff; padding: 12px 14px; border-radius: 8px;
    max-width: 360px; font-family: system-ui, -apple-system, Segoe UI, Roboto, Arial;
    box-shadow: 0 6px 20px rgba(0,0,0,.25);
  `;
    document.body.appendChild(div);
    setTimeout(() => div.remove(), 4000);
}

// Alias para compatibilidad con otros flujos (ajuste usa estos nombres)
function mostrarMensajeError(msg) { showToastError(msg); }
function mostrarMensajeExito(msg) { showToastSuccess(msg); }


// Spinner inline por id
function setSpinnerVisible(visible, spinnerId = 'spinnerContainer', estadoId = 'estadoProceso') {
    const sp = document.getElementById(spinnerId);
    const es = document.getElementById(estadoId);
    if (sp) sp.style.display = visible ? 'block' : 'none';
    if (es) es.style.display = visible ? 'block' : 'none';
}

/* =========================================================
   HELPERS FETCH (timeout, JSON seguro)
   ========================================================= */

async function fetchJSON(url, opts = {}, timeoutMs = 30000) {
    const controller = new AbortController();
    const to = setTimeout(() => controller.abort(), timeoutMs);

    try {
        const res = await fetch(url, { ...opts, signal: controller.signal });
        if (!res.ok) throw new Error(`HTTP ${res.status} - ${res.statusText}`);
        const data = await res.json().catch(() => { throw new Error('JSON inválido del servidor'); });
        return data;
    } catch (err) {
        if (err.name === 'AbortError') throw new Error('Tiempo de espera agotado');
        throw err;
    } finally {
        clearTimeout(to);
    }
}

/* =========================================================
   INICIALIZACIÓN DE FILTROS
   ========================================================= */

document.addEventListener("DOMContentLoaded", async () => {
    try {
        // Pasamos marca/sucursal de globales
        const marca = window.marca; const sucursal = window.sucursal;

        const data = await fetchJSON(`/Comisiones/ObtenerFiltros?marca=${encodeURIComponent(marca)}&sucursal=${encodeURIComponent(sucursal)}`);

        if (data.error) {
            showPopup({ title: 'Error al cargar filtros', html: String(data.error), type: 'error' });
            console.error("Error del servidor:", data.error);
            return;
        }

        // Vendedores
        const vendedorSelect = document.querySelector(".vendedor");
        if (vendedorSelect) {
            vendedorSelect.innerHTML = '<option value="">Todos</option>';
            if (Array.isArray(data.vendedores)) {
                data.vendedores.forEach(v => { vendedorSelect.innerHTML += `<option value="${v}">${v}</option>`; });
            }
        }

        // Si necesitas estatus, descomenta tu bloque original
    } catch (error) {
        console.error("Error cargando filtros:", error);
        showPopup({ title: 'Error', html: 'Ocurrió un error al cargar los filtros.\n' + (error.message || ''), type: 'error' });
    }
});

/* =========================================================
   CARGA INICIAL DE VISTA
   ========================================================= */

document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

function cargarVistaDinamica() {
    mostrarCargando();
    const requestData = { marca: window.marca, sucursal: window.sucursal };

    fetchJSON('/Comisiones/ObtenerVistaDinamica', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
        body: JSON.stringify(requestData)
    }).then(data => {
        if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');
        llenarTabla(data.encabezados, data.registros);
    }).catch(error => {
        console.error('Error:', error);
        mostrarError(error.message || 'Error al cargar vista');
    }).finally(ocultarCargando);
}

/* =========================================================
   APLICAR FILTRO
   ========================================================= */

document.getElementById("filtroForm").addEventListener("submit", async (e) => {
    e.preventDefault();
    mostrarCargando();

    const requestData = {
        marca: window.marca,
        sucursal: window.sucursal,
        vendedor: document.querySelector(".vendedor")?.value || '',
        ejercicio: document.querySelector(".ejercicio")?.value || '',
        periodo: document.querySelector(".periodo")?.value || '',
        vin: (document.querySelector(".vin")?.value || '').trim(),
        estatus: document.querySelector(".estatus")?.value || ''
    };

    try {
        const data = await fetchJSON('/Comisiones/ObtenerVistaDinamica', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: JSON.stringify(requestData)
        });

        if (!data.success) throw new Error(data.message || "Error en los datos");
        llenarTabla(data.encabezados, data.registros);
    } catch (error) {
        console.error("Error aplicando filtro:", error);
        mostrarError(error.message || 'Error aplicando filtro');
    } finally {
        ocultarCargando();
    }
});

/* =========================================================
   TABLA
   ========================================================= */

function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = '';

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
    const indiceVendedor = encabezados.findIndex(enc => enc.toUpperCase() === 'VENDEDOR');
    const indiceEmpresa = encabezados.findIndex(enc => enc.toUpperCase() === 'EMPRESA');
    const indiceSucursal = encabezados.findIndex(enc => enc.toUpperCase() === 'SUCURSAL');
    const indiceEjercicio = encabezados.findIndex(enc => enc.toUpperCase() === 'EJERCICIO');
    const indicePeriodo = encabezados.findIndex(enc => enc.toUpperCase() === 'PERIODO');
    const indiceProceso = encabezados.findIndex(enc => enc.toUpperCase() === 'PROCESO'); // oculto
    const indiceMovimiento = encabezados.findIndex(enc => enc.toUpperCase() === 'MOVIMIENTO');
    const indiceFolio = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceConcepto = encabezados.findIndex(enc => enc.toUpperCase() === 'CONCEPTO');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN.');
        return;
    }

    const colgroup = document.createElement('colgroup');
    encabezados.forEach((_, idx) => { if (idx !== indiceProceso) colgroup.appendChild(document.createElement('col')); });
    colgroup.appendChild(document.createElement('col')); // Detalle
    colgroup.appendChild(document.createElement('col')); // Compartir
    colgroup.appendChild(document.createElement('col')); // Ajuste
    tabla.appendChild(colgroup);

    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach((enc, idx) => {
        if (idx === indiceProceso) return;
        const th = document.createElement('th'); th.textContent = enc; trHead.appendChild(th);
    });
    ['Detalle', 'Compartir', 'Ajuste'].forEach(t => { const th = document.createElement('th'); th.textContent = t; trHead.appendChild(th); });
    thead.appendChild(trHead);

    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    const contadores = {
        ACEPTO: 0, PENDIENTE: 0, REVISION: 0, VACIO: 0, ESPERA: 0,
        "PEND-AUTORIZAR": 0, ENVIADA: 0, REVALIDAR: 0, "EN VALIDACION": 0
    };

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = (encabezados.length - 1) + 3;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach(registro => {
            const tr = document.createElement('tr');

            registro.forEach((valor, idx) => {
                if (idx === indiceProceso) return;
                const td = document.createElement('td');
                if (idx === indiceEstatus) {
                    td.className = 'estatus-td';
                    const span = document.createElement('span');
                    span.className = `estatus ${String(valor).toLowerCase().replace(' ', '-')}`;
                    span.textContent = valor;
                    td.appendChild(span);
                    if (contadores.hasOwnProperty(String(valor).toUpperCase())) contadores[String(valor).toUpperCase()]++;
                } else {
                    td.textContent = valor ?? '';
                }
                tr.appendChild(td);
            });

            const vin = registro[indiceVIN];
            const vendedor = indiceVendedor !== -1 ? registro[indiceVendedor] : '';

            const datosAdicionales = {
                empresa: indiceEmpresa !== -1 ? registro[indiceEmpresa] : "",
                sucursalRegistro: indiceSucursal !== -1 ? registro[indiceSucursal] : "",
                ejercicio: indiceEjercicio !== -1 ? registro[indiceEjercicio] : "",
                periodo: indicePeriodo !== -1 ? registro[indicePeriodo] : "",
                proceso: indiceProceso !== -1 ? registro[indiceProceso] : "",
                movimiento: indiceMovimiento !== -1 ? registro[indiceMovimiento] : "",
                folio: indiceFolio !== -1 ? registro[indiceFolio] : "",
                concepto: indiceConcepto !== -1 ? registro[indiceConcepto] : "",
                vendedor: vendedor
            };

            // Botón Detalle
            const tdDetalle = document.createElement('td');
            const btnDetalle = document.createElement('button');
            btnDetalle.className = 'btn btn-link p-0';
            const img = document.createElement('img');
            img.src = "https://img.icons8.com/pulsar-gradient/48/view-file.png";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";
            btnDetalle.onclick = function () {
                const { movimiento = '', folio = '', concepto = '' } = datosAdicionales;
                const url = `/Comisiones/Comisionista_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}&vendedor=${encodeURIComponent(vendedor)}&movimiento=${encodeURIComponent(movimiento)}&folio=${encodeURIComponent(folio)}&concepto=${encodeURIComponent(concepto)}`;
                window.location.href = url;
            };
            btnDetalle.appendChild(img);
            tdDetalle.appendChild(btnDetalle);

            // Botón Compartir
            const tdCompartir = document.createElement('td');
            const btnCompartir = document.createElement('button');
            btnCompartir.className = 'btn-icon';
            btnCompartir.style.cssText = `
        border:none; outline:none; background:transparent; cursor:pointer;
        padding:2px 3px; margin:0; border-radius:4px; transition:background-color .2s;
      `;
            btnCompartir.addEventListener('mouseenter', function () { this.style.backgroundColor = '#ffeb3b'; });
            btnCompartir.addEventListener('mouseleave', function () { this.style.backgroundColor = 'transparent'; });
            btnCompartir.addEventListener('mousedown', function () { this.style.backgroundColor = '#ffd600'; });
            btnCompartir.addEventListener('mouseup', function () { this.style.backgroundColor = '#ffeb3b'; });
            btnCompartir.onclick = function () {
                cargarConceptosYVendedores(vin);
                document.getElementById('modalOverlay').dataset.datosAdicionales = JSON.stringify(datosAdicionales);
                obtenerUtilidadVIN(vin, datosAdicionales);
                document.getElementById('vendedoresList').innerHTML = '';
            };
            const imgCompartir = document.createElement('img');
            imgCompartir.src = "https://img.icons8.com/external-those-icons-flat-those-icons/24/external-Users-users-those-icons-flat-those-icons.png";
            imgCompartir.alt = "Compartir";
            btnCompartir.appendChild(imgCompartir);
            tdCompartir.appendChild(btnCompartir);

            // Botón Ajuste
            const tdAjuste = document.createElement('td');
            const btnAjuste = document.createElement('button');
            btnAjuste.className = 'btn btn-secondary';
            const imgAjuste = document.createElement('img');
            imgAjuste.src = "https://img.icons8.com/color/48/services--v1.png";
            imgAjuste.alt = "Ajuste";
            imgAjuste.style.width = '24px'; imgAjuste.style.height = '24px';
            btnAjuste.appendChild(imgAjuste);
            btnAjuste.onclick = function () {
                validarAjusteComision(vin, datosAdicionales.folio, vendedor, datosAdicionales, window.marca, window.sucursal);
            };
            btnAjuste.style.cssText = 'border:none; outline:none; background:transparent; cursor:pointer;';
            tdAjuste.appendChild(btnAjuste);

            tr.appendChild(tdDetalle);
            tr.appendChild(tdCompartir);
            tr.appendChild(tdAjuste);

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);
    actualizarContadoresEstatus(contadores);
}

/* =========================================================
   CONTADORES
   ========================================================= */

function actualizarContadoresEstatus(contadores) {
    let contenedor = document.getElementById("contadoresEstatus");
    if (!contenedor) {
        contenedor = document.createElement("div");
        contenedor.id = "contadoresEstatus";
        contenedor.className = "contadores-estatus-compacto";
        document.querySelector(".filtro")?.appendChild(contenedor);
    }
    contenedor.innerHTML = `
    <span class="chip estatus pendiente">PENDIENTE: ${contadores.PENDIENTE}</span>
    <span class="chip estatus enviada">ENVIADA: ${contadores.ENVIADA}</span>
    <span class="chip estatus revalidar">REVALIDAR: ${contadores.REVALIDAR}</span>
    <span class="chip estatus en-validacion">VALIDACIÓN: ${contadores["EN VALIDACION"]}</span>
  `;
    contenedor.querySelectorAll(".chip").forEach(chip => {
        chip.style.display = "inline-block";
        chip.style.fontSize = "12px";
        chip.style.padding = "2px 6px";
        chip.style.marginRight = "4px";
        chip.style.borderRadius = "12px";
    });
}

/* =========================================================
   MODALES BÁSICOS (cerrar)
   ========================================================= */

document.getElementById('closeModal').onclick = () => { document.getElementById('modalOverlay').style.display = 'none'; };
document.getElementById('modalOverlay').onclick = (e) => { if (e.target.id === 'modalOverlay') e.currentTarget.style.display = 'none'; };

/* =========================================================
   COMPARTIR: UI y Cálculo en tiempo real
   ========================================================= */

const vendedoresList = document.getElementById('vendedoresList');

document.getElementById('agregarVendedor').addEventListener('click', () => {
    const div = document.createElement('div');
    div.className = 'vendedor-row';
    div.innerHTML = `
    ${crearSelectVendedores(obtenerVendedoresSeleccionados())}
    <div class="input-group">
      <input type="number" step="0.01" placeholder="%" class="porcentaje">
      ${crearSelectConceptos('Porcentaje')}
    </div>
    <div class="input-group">
      <input type="number" step="0.01" placeholder="Importe" class="importe">
      ${crearSelectConceptos('Importe')}
    </div>
    <button type="button" class="btn-eliminar">x</button>
  `;
    vendedoresList.appendChild(div);

    const porcentajeInput = div.querySelector('.porcentaje');
    const importeInput = div.querySelector('.importe');
    const selectConceptoPorcentaje = div.querySelector('.conceptoPorcentaje');
    const selectConceptoImporte = div.querySelector('.conceptoImporte');

    porcentajeInput.addEventListener('input', function () {
        const valor = parseFloat(this.value.trim());
        if (!this.value.trim() || isNaN(valor) || valor === 0) {
            selectConceptoPorcentaje.value = '';
            selectConceptoPorcentaje.disabled = true;
            selectConceptoPorcentaje.style.borderColor = '#ddd';
            selectConceptoPorcentaje.style.backgroundColor = '#f5f5f5';
        } else {
            selectConceptoPorcentaje.disabled = false;
            selectConceptoPorcentaje.style.backgroundColor = '#fff';
            if (!selectConceptoPorcentaje.value) {
                selectConceptoPorcentaje.style.borderColor = '#ffc107';
                selectConceptoPorcentaje.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
            }
        }
        calcularComisionCompartir(div);
    });

    selectConceptoPorcentaje.addEventListener('mousedown', function (e) {
        const valor = parseFloat(porcentajeInput.value.trim());
        if (!porcentajeInput.value.trim() || isNaN(valor) || valor === 0) {
            e.preventDefault();
            showToastError('⚠️ Debe ingresar un valor en Porcentaje antes de seleccionar un concepto.');
        }
    });

    selectConceptoPorcentaje.addEventListener('change', function () {
        if (this.value) {
            this.style.borderColor = '#28a745';
            this.style.boxShadow = '0 0 0 0.2rem rgba(40,167,69,.25)';
        } else if (porcentajeInput.value.trim()) {
            this.style.borderColor = '#ffc107';
            this.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
        }
    });

    importeInput.addEventListener('input', function () {
        const valor = parseFloat(this.value.trim());
        if (!this.value.trim() || isNaN(valor) || valor === 0) {
            selectConceptoImporte.value = '';
            selectConceptoImporte.disabled = true;
            selectConceptoImporte.style.borderColor = '#ddd';
            selectConceptoImporte.style.backgroundColor = '#f5f5f5';
        } else {
            selectConceptoImporte.disabled = false;
            selectConceptoImporte.style.backgroundColor = '#fff';
            if (!selectConceptoImporte.value) {
                selectConceptoImporte.style.borderColor = '#ffc107';
                selectConceptoImporte.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
            }
        }
        calcularComisionCompartir(div);
    });

    selectConceptoImporte.addEventListener('mousedown', function (e) {
        const valor = parseFloat(importeInput.value.trim());
        if (!importeInput.value.trim() || isNaN(valor) || valor === 0) {
            e.preventDefault();
            showToastError('⚠️ Debe ingresar un valor en Importe antes de seleccionar un concepto.');
        }
    });

    selectConceptoImporte.addEventListener('change', function () {
        if (this.value) {
            this.style.borderColor = '#28a745';
            this.style.boxShadow = '0 0 0 0.2rem rgba(40,167,69,.25)';
        } else if (importeInput.value.trim()) {
            this.style.borderColor = '#ffc107';
            this.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
        }
    });

    [porcentajeInput, importeInput].forEach(i => {
        i.addEventListener('keyup', () => calcularComisionCompartir(div));
        i.addEventListener('change', () => calcularComisionCompartir(div));
    });

    div.querySelector('.btn-eliminar').addEventListener('click', () => div.remove());
});

function calcularComisionCompartir(row) {
    const porcentajeInput = row.querySelector('.porcentaje');
    const importeInput = row.querySelector('.importe');
    if (!porcentajeInput || !importeInput) return;

    const datosCompletos = JSON.parse(document.getElementById('modalOverlay').dataset.datosCompletos || '{}');
    const utilidad = Number(datosCompletos.utilidad) || 0;

    const porcentaje = parseFloat(porcentajeInput.value) || 0;
    const importe = parseFloat(importeInput.value) || 0;

    const utilidadParaCalculo = Math.abs(utilidad);
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comision = utilidad < 0 ? -comisionBase : comisionBase;

    let span = row.querySelector('.comision-calculada');
    if (!span) {
        span = document.createElement('span');
        span.className = 'comision-calculada';
        span.style.cssText = `
      display:inline-block; margin-left:10px; padding:2px 8px;
      background:#e3f2fd; color:#1976d2; border-radius:4px; font-size:12px; font-weight:700;
    `;
        importeInput.parentNode.appendChild(span);
    }
    if (porcentaje > 0 || importe > 0) {
        span.textContent = `Comisión: $${comision.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
        span.style.display = 'inline-block';
    } else {
        span.style.display = 'none';
    }
}

/* =========================================================
   DATOS / CONCEPTOS
   ========================================================= */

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
        folio: datosAdicionales.folio,
        vendedor: datosAdicionales.vendedor || ""
    };

    fetchJSON('/Comisiones/ObtenerVistaDetalle', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
        body: JSON.stringify(requestData)
    }).then(data => {
        if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');

        const utilidad = data.utilidadExistente;
        if (utilidad === null) {
            mostrarMensajeNoUtilidad();
            if (detalleComision) detalleComision.innerHTML = "";
            return;
        }

        if (data.conceptosNomina?.length) {
            conceptosDisponibles = data.conceptosNomina;
        }

        mostrarDetallesEnModal(vin, utilidad, datosAdicionales);
        document.getElementById('modalOverlay').style.display = 'flex';
    }).catch(error => {
        console.error('Error al obtener utilidad:', error);
        if (detalleComision) {
            detalleComision.innerHTML = `
        <strong>VIN:</strong> ${vin}<br>
        <strong>Utilidad:</strong> Error al cargar
      `;
        }
        showPopup({ title: 'Error', html: error.message || 'No se pudo obtener la utilidad', type: 'error' });
    });
}

function mostrarDetallesEnModal(vin, utilidad, datosAdicionales = {}) {
    const detalleComision = document.getElementById('detalleComision');
    if (!detalleComision) return;

    vendedoresList.innerHTML = '';

    detalleComision.innerHTML = `
    <strong>VIN:</strong> ${vin}<br>
    <strong>Sucursal:</strong> ${datosAdicionales.sucursalRegistro || ''}<br>
    <strong>Utilidad:</strong> ${Number(utilidad).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
  `;

    document.getElementById('modalOverlay').dataset.datosCompletos = JSON.stringify({ ...datosAdicionales, vin, utilidad });
    document.getElementById('modalOverlay').style.display = 'flex';
}

function mostrarMensajeNoUtilidad() {
    const anterior = document.getElementById('mensajeNoUtilidad');
    if (anterior) anterior.remove();

    const mensaje = document.createElement('div');
    mensaje.id = 'mensajeNoUtilidad';
    mensaje.innerHTML = `
    <div class="mensaje-container">
      <p>No existe una utilidad calculada</p>
    </div>
  `;
    Object.assign(mensaje.style, {
        position: 'fixed', top: '20px', right: '20px', background: '#fff', border: '1px solid #ddd',
        borderRadius: '8px', boxShadow: '0 4px 12px rgba(0,0,0,.1)', padding: '15px 20px', zIndex: '2000'
    });
    document.body.appendChild(mensaje);
    setTimeout(() => mensaje.remove(), 3000);
}

let conceptosDisponibles = [];
let vendedoresDisponibles = [];
let vendedorPrincipal = window.user || "";

function cargarConceptosYVendedores(vin) {
    // vendedores
    fetchJSON(`/Comisiones/ObtenerVendedores?marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`)
        .then(data => {
            if (data.success) vendedoresDisponibles = data.vendedores || [];
        })
        .catch(err => console.error('Error vendedores:', err));

    // conceptos
    const requestData = { vin, marca: window.marca, sucursal: window.sucursal, vendedor: window.user || '' };
    fetchJSON('/Comisiones/ObtenerVistaDetalle', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
        body: JSON.stringify(requestData)
    }).then(data => {
        if (data.success && data.conceptosNomina?.length) {
            conceptosDisponibles = data.conceptosNomina;
            actualizarSelectsConceptos();
        } else {
            conceptosDisponibles = [];
        }
    }).catch(error => {
        console.error('Error conceptos:', error);
        conceptosDisponibles = [];
    });
}

function actualizarSelectsConceptos() {
    const selectsPorcentaje = document.querySelectorAll('.conceptoPorcentaje');
    const selectsImporte = document.querySelectorAll('.conceptoImporte');

    selectsPorcentaje.forEach(select => {
        const val = select.value;
        select.innerHTML = '<option value="">Seleccione un concepto</option>';
        (conceptosDisponibles || []).forEach(c => { select.innerHTML += `<option value="${c.Concepto}">${c.Concepto}</option>`; });
        select.value = val;
    });

    selectsImporte.forEach(select => {
        const val = select.value;
        select.innerHTML = '<option value="">Seleccione un concepto</option>';
        (conceptosDisponibles || []).forEach(c => { select.innerHTML += `<option value="${c.Concepto}">${c.Concepto}</option>`; });
        select.value = val;
    });
}

function crearSelectConceptos(tipo) {
    let options = '<option value="">Seleccione un concepto</option>';

    if (Array.isArray(conceptosDisponibles) && conceptosDisponibles.length) {
        conceptosDisponibles.forEach(c => {
            const nombre = c.Concepto ?? c.nombre ?? c.descripcion ?? '';
            const id = c.Id ?? c.ID ?? c.Clave ?? c.Codigo ?? '';
            // value = nombre (compatibilidad), data-id = id (si existe)
            options += `<option value="${nombre}" ${id ? `data-id="${id}"` : ''}>${nombre}</option>`;
        });
    }

    // Arranca deshabilitado; se habilita cuando hay % o Importe
    return `<select class="concepto${tipo}" disabled style="background-color:#f5f5f5; border-color:#ddd;">${options}</select>`;
}

function crearSelectVendedores(vendedoresExcluidos = []) {
    let options = '<option value="">Seleccionar vendedor</option>';
    (vendedoresDisponibles || []).forEach(v => {
        if (!vendedoresExcluidos.includes(v.nombre)) {
            options += `<option value="${v.id}">${v.nombre}</option>`;
        }
    });
    return `<select class="nombre">${options}</select>`;
}

function obtenerVendedoresSeleccionados() {
    const selects = vendedoresList.querySelectorAll('.nombre');
    const seleccionados = [];
    selects.forEach(sel => {
        if (sel.tagName === 'SELECT' && sel.value) {
            const texto = sel.options[sel.selectedIndex]?.text;
            if (texto && texto !== 'Seleccionar vendedor') seleccionados.push(texto);
        }
    });
    return seleccionados;
}

/* =========================================================
   AUXILIARES UI LISTA/TABLA
   ========================================================= */

function mostrarCargando() {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) contenedor.innerHTML = '<div class="cargando">Cargando vista...</div>';
}
function ocultarCargando() {
    const cargando = document.querySelector('.cargando');
    if (cargando) cargando.remove();
}
function mostrarError(mensaje) {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) contenedor.innerHTML = `<div class="error">${mensaje}</div>`;
}

/* =========================================================
   GUARDAR COMISIÓN (Distribución) — ROBUSTO
   ========================================================= */

let guardandoDistribucion = false;

document.getElementById('guardarComision').addEventListener('click', async () => {
    if (guardandoDistribucion) return; // evita doble click
    guardandoDistribucion = true;

    const estadoProceso = document.getElementById('estadoProceso');
    const spinnerContainer = document.getElementById('spinnerContainer');
    const guardarBtn = document.getElementById('guardarComision');

    try {
        const datosCompletos = JSON.parse(document.getElementById('modalOverlay').dataset.datosCompletos || '{}');
        const { vin, utilidad, empresa, sucursalRegistro, ejercicio, periodo, proceso, movimiento, folio, concepto } = datosCompletos;

        if (!vin) {
            showPopup({ title: 'Validación', html: '⚠️ No se pudo obtener el VIN.', type: 'error' });
            return;
        }

        const vendedoresRows = document.querySelectorAll('#vendedoresList .vendedor-row');
        if (vendedoresRows.length === 0) {
            showPopup({ title: 'Validación', html: '⚠️ Debe agregar al menos un vendedor para distribuir la comisión.', type: 'error' });
            return;
        }

        // Validaciones por fila
        let erroresValidacion = [];
        vendedoresRows.forEach((row, idx) => {
            const n = idx + 1;
            const nombreSel = row.querySelector('.nombre');
            const porcentajeInput = row.querySelector('.porcentaje');
            const importeInput = row.querySelector('.importe');
            const selPor = row.querySelector('.conceptoPorcentaje');
            const selImp = row.querySelector('.conceptoImporte');

            let nombre = '';
            if (nombreSel && nombreSel.tagName === 'SELECT' && nombreSel.selectedIndex > 0) {
                nombre = (nombreSel.options[nombreSel.selectedIndex].text || '').trim();
            }

            const porcentaje = porcentajeInput ? parseFloat(porcentajeInput.value) || 0 : 0;
            const importe = importeInput ? parseFloat(importeInput.value) || 0 : 0;
            const conceptoPor = selPor ? (selPor.value || '').trim() : '';
            const conceptoImp = selImp ? (selImp.value || '').trim() : '';

            if (!nombre || nombre === 'Seleccionar vendedor') {
                erroresValidacion.push(`• Fila ${n}: No se ha seleccionado un agente`);
                return;
            }
            if (porcentaje === 0 && importe === 0) {
                erroresValidacion.push(`• Fila ${n} (${nombre}): Debe ingresar al menos un Porcentaje o Importe`);
                return;
            }
            if (porcentaje > 0 && !conceptoPor) {
                erroresValidacion.push(`• Fila ${n} (${nombre}): Debe seleccionar un concepto para el Porcentaje`);
            }
            if (importe > 0 && !conceptoImp) {
                erroresValidacion.push(`• Fila ${n} (${nombre}): Debe seleccionar un concepto para el Importe`);
            }
        });

        if (erroresValidacion.length) {
            showPopup({
                title: 'Errores de validación',
                html: '⚠️ Se encontraron los siguientes errores:\n\n' + erroresValidacion.join('\n'),
                type: 'error'
            });
            return;
        }

        // Estado visual
        setSpinnerVisible(true);
        if (guardarBtn) guardarBtn.disabled = true;

        const fechaComision = new Date().toISOString();
        const errores = [];
        const exitos = [];

        // Enviar por fila
        await Promise.all(Array.from(vendedoresRows).map(async (row) => {
            const nombreSel = row.querySelector('.nombre');
            const porcentajeInput = row.querySelector('.porcentaje');
            const importeInput = row.querySelector('.importe');
            const selPor = row.querySelector('.conceptoPorcentaje');
            const selImp = row.querySelector('.conceptoImporte');

            // Vendedor (texto + id del option)
            let nombre = '';
            let vendedorId = '';
            if (nombreSel && nombreSel.tagName === 'SELECT' && nombreSel.selectedIndex > 0) {
                nombre = (nombreSel.options[nombreSel.selectedIndex].text || '').trim();
                vendedorId = (nombreSel.value || '').trim(); // value = id
            }

            const porcentaje = porcentajeInput ? parseFloat(porcentajeInput.value) || 0 : 0;
            const importe = importeInput ? parseFloat(importeInput.value) || 0 : 0;
            const conceptoPorcentaje = selPor ? (selPor.value || '') : '';
            const conceptoImporte = selImp ? (selImp.value || '') : '';

            // === Resolver objetos de concepto (Id, Nombre, Meta) ===
            const optPor = selPor?.selectedOptions?.[0];
            const optImp = selImp?.selectedOptions?.[0];

            const conceptoPorcentajeIdAttr = optPor?.getAttribute?.('data-id') || '';
            const conceptoImporteIdAttr = optImp?.getAttribute?.('data-id') || '';

            const resolverConcepto = (nombreConcepto, idAttr) => {
                if (!Array.isArray(conceptosDisponibles)) return null;
                let obj = null;

                // 1) Buscar por ID/Clave si viene en data-id
                if (idAttr) {
                    obj = conceptosDisponibles.find(c =>
                        String(c.Id ?? c.ID ?? c.Clave ?? c.Codigo ?? '') === String(idAttr)
                    ) || null;
                }

                // 2) Buscar por nombre si no encontramos por ID
                if (!obj && nombreConcepto) {
                    obj = conceptosDisponibles.find(c =>
                        String(c.Concepto ?? c.nombre ?? c.descripcion ?? '').trim() === String(nombreConcepto).trim()
                    ) || null;
                }
                return obj;
            };

            const objConceptoPorcentaje = resolverConcepto(conceptoPorcentaje, conceptoPorcentajeIdAttr);
            const objConceptoImporte = resolverConcepto(conceptoImporte, conceptoImporteIdAttr);

            const ConceptoPorcentajeId = objConceptoPorcentaje?.Id ?? objConceptoPorcentaje?.ID ?? objConceptoPorcentaje?.Clave ?? objConceptoPorcentaje?.Codigo ?? '';
            const ConceptoPorcentajeNom = conceptoPorcentaje || (objConceptoPorcentaje?.Concepto ?? objConceptoPorcentaje?.nombre ?? objConceptoPorcentaje?.descripcion ?? '');
            const ConceptoImporteId = objConceptoImporte?.Id ?? objConceptoImporte?.ID ?? objConceptoImporte?.Clave ?? objConceptoImporte?.Codigo ?? '';
            const ConceptoImporteNom = conceptoImporte || (objConceptoImporte?.Concepto ?? objConceptoImporte?.nombre ?? objConceptoImporte?.descripcion ?? '');
            const ConceptoPorcentajeMeta = objConceptoPorcentaje ? JSON.stringify(objConceptoPorcentaje) : '';
            const ConceptoImporteMeta = objConceptoImporte ? JSON.stringify(objConceptoImporte) : '';

            // Cálculo de comisión con utilidad negativa
            const utilNum = Number(utilidad) || 0;
            const utilidadAbs = Math.abs(utilNum);
            const comisionBase = (utilidadAbs * (porcentaje / 100)) + importe;
            const comision = utilNum < 0 ? -comisionBase : comisionBase;

            const datosEnvio = {
                Comisionista: window.user,
                Vendedor: nombre,
                VendedorId: vendedorId,                 // 👈 nuevo (si lo necesitas en back)
                VIN: vin,
                utilidad: utilNum,
                Comision: comision,
                Fecha: fechaComision,
                Marca: window.marca || '',
                Sucursal: window.sucursal || '',
                Importe: importe,
                Porcentaje: porcentaje,

                // Compatibilidad (nombres originales)
                ConceptoPorcentaje: conceptoPorcentaje || "",
                ConceptoImporte: conceptoImporte || "",

                // 👇 Nuevos campos para que el back conozca el concepto exacto
                ConceptoPorcentajeId: ConceptoPorcentajeId,
                ConceptoPorcentajeNombre: ConceptoPorcentajeNom,
                ConceptoPorcentajeMeta: ConceptoPorcentajeMeta,

                ConceptoImporteId: ConceptoImporteId,
                ConceptoImporteNombre: ConceptoImporteNom,
                ConceptoImporteMeta: ConceptoImporteMeta,

                // Contexto adicional
                Empresa: empresa || '',
                SucursalRegistro: sucursalRegistro || '',
                Ejercicio: ejercicio || '',
                Periodo: periodo || '',
                Proceso: proceso || '',
                Movimiento: movimiento || '',
                Folio: folio || '',
                Concepto: concepto || '',
                VendedorPrincipal: ''
            };

            try {
                const data = await fetchJSON('/Comisiones/GuardarDistribucion', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                    body: new URLSearchParams(datosEnvio)
                }, 45000);

                if (!data.success) {
                    errores.push(`❌ Vendedor ${nombre}: ${data.message || 'Error no especificado'}`);
                } else {
                    exitos.push(`✅ Vendedor ${nombre}: Guardado correctamente`);
                }
            } catch (err) {
                errores.push(`❌ Vendedor ${nombre}: ${err.message || 'Error en la petición'}`);
            }
        }));

        // Final
        setSpinnerVisible(false);
        if (guardarBtn) guardarBtn.disabled = false;

        if (errores.length === 0) {
            showPopup({
                title: 'Éxito',
                html: (exitos.join('\n')),
                type: 'success',
                onAccept: () => {
                    document.getElementById('modalOverlay').style.display = 'none';
                    cargarVistaDinamica();
                }
            });
        } else if (exitos.length === 0) {
            showPopup({ title: 'Ningún registro fue insertado', html: errores.join('\n'), type: 'error' });
        } else {
            showPopup({
                title: 'Guardado parcial',
                html: `⚠️ Algunos registros tuvieron problemas:\n\nEXITOSOS:\n${exitos.join('\n')}\n\nERRORES:\n${errores.join('\n')}`,
                type: 'error'
            });
        }
    } catch (err) {
        setSpinnerVisible(false);
        if (guardarBtn) guardarBtn.disabled = false;
        showPopup({ title: 'Error inesperado', html: (err?.message || 'Error desconocido'), type: 'error' });
    } finally {
        // Asegurar limpieza
        setSpinnerVisible(false);
        if (guardarBtn) guardarBtn.disabled = false;
        guardandoDistribucion = false;
    }
});


/* =========================================================
   AJUSTE DE COMISIÓN
   ========================================================= */

/**
 * Valida en servidor si se puede ajustar esta comisión.
 * Si sí se puede, abre el modal de ajuste.
 */
function validarAjusteComision(vin, folio, vendedor, datosAdicionales = {}, marca, sucursal) {
    fetchJSON('/Comisiones/ValidarAjusteComision', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
        body: JSON.stringify({ vin, folio, vendedor, marca, sucursal })
    }).then(data => {
        if (!data.success) {
            showToastError(data.message || "Comisión en proceso");
            return;
        }
        mostrarModalAjuste(data, datosAdicionales);
    }).catch(err => {
        console.error("Error en validación ajuste:", err);
        showToastError("Error al validar ajuste");
    });
}

/**
 * Carga conceptos específicos de AJUSTE desde el backend.
 * Esto reutiliza el mismo endpoint de VistaDetalle, pero mandando ajuste: true.
 * El resultado se mete en conceptosDisponibles y se rellenan los <select> .conceptoPorcentaje y .conceptoImporte.
 */
function cargarConceptosAjuste(vin, datosAjuste = {}) {
    const requestData = {
        vin,
        marca: window.marca,
        sucursal: window.sucursal,
        vendedor: datosAjuste.vendedor || datosAjuste.Vendedor || window.user || '',
        ajuste: true // 👈 importante: esto hace que el back use LIKE 'Ajuste%' en lugar de 'Comision%'
    };

    return fetchJSON('/Comisiones/ObtenerVistaDetalle', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
        body: JSON.stringify(requestData)
    }).then(data => {
        if (data.success && data.conceptosNomina?.length) {
            // reutilizamos variable global existente
            conceptosDisponibles = data.conceptosNomina;
        } else {
            conceptosDisponibles = [];
        }

        // Reutilizamos la misma función que ya tenías para repintar opciones
        // en TODOS los selects .conceptoPorcentaje y .conceptoImporte actualmente en DOM
        actualizarSelectsConceptos();
    }).catch(err => {
        console.error('Error cargando conceptos de ajuste:', err);
        conceptosDisponibles = [];
        actualizarSelectsConceptos(); // limpia selects con solo "Seleccione un concepto"
    });
}

/**
 * Llena el modal de ajuste con VIN, sucursal, utilidad, vendedor,
 * persiste datos en dataset, abre el modal, carga conceptos de ajuste,
 * y arma listeners de cálculo dinámico.
 */
function mostrarModalAjuste(data, datosAdicionales = {}) {
    const detalleAjuste = document.getElementById('detalleAjuste');
    if (!detalleAjuste) return;

    // Utilidad real del registro
    let utilidad = 0;
    if (data.utilidad !== undefined && data.utilidad !== null && !isNaN(data.utilidad)) {
        utilidad = Number(data.utilidad);
    }

    // Render detalle del encabezado dentro del modal
    detalleAjuste.innerHTML = `
        <strong>VIN:</strong> ${data.vin}<br>
        <strong>Sucursal:</strong> ${window.sucursal}<br>
        <strong>Utilidad:</strong> ${utilidad.toLocaleString('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    })}
    `;

    // Nombre del vendedor al que se está ajustando
    document.getElementById('nombreVendedor').textContent =
        data.vendedor || datosAdicionales.vendedor || '';

    // Limpiamos inputs
    document.getElementById('porcentajeAjuste').value = '';
    document.getElementById('importeAjuste').value = '';

    // Eliminamos resumen de comisión previa si había
    const prev = document.getElementById('comisionCalculadaAjuste');
    if (prev) prev.remove();

    // Guardamos contexto de este ajuste en el DOM para usarlo después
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

    // Mostramos modal inmediatamente
    modalAjuste.style.display = 'flex';

    // 1. Traer conceptos tipo "Ajuste%" del back
    // 2. Popular selects .conceptoPorcentaje y .conceptoImporte
    // 3. Conectar listeners de cálculo y estilos dinámicos
    cargarConceptosAjuste(data.vin, {
        vendedor: data.vendedor || datosAdicionales.vendedor || ''
    }).then(() => {
        inicializarCalculoTiempoRealAjuste();
    });
}

/**
 * Calcula comisión en vivo con porcentaje+importe en el modal Ajuste.
 * Nota: reutiliza misma fórmula que en Compartir, incluyendo utilidad negativa.
 */
function calcularComisionTiempoRealAjuste() {
    const porcentajeInput = document.getElementById('porcentajeAjuste');
    const importeInput = document.getElementById('importeAjuste');
    const modalAjuste = document.getElementById('modalAjusteOverlay');

    const datosAjuste = JSON.parse(modalAjuste.dataset.datosAjuste || '{}');
    const utilidad = Number(datosAjuste.utilidad) || 0;

    const porcentaje = parseFloat(porcentajeInput.value) || 0;
    const importe = parseFloat(importeInput.value) || 0;

    const utilidadParaCalculo = Math.abs(utilidad);
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comisionCalculada = utilidad < 0 ? -comisionBase : comisionBase;

    actualizarVisualizacionComisionAjuste(
        comisionCalculada,
        utilidad,
        porcentaje,
        importe
    );
}

/**
 * Renderiza el bloque visual de "Comisión Calculada" dentro del modal Ajuste.
 * Si la comisión es 0, lo oculta.
 */
function actualizarVisualizacionComisionAjuste(comision, utilidad, porcentaje, importe) {
    // Datos que necesitamos del DOM
    const vendedorNombre = (document.getElementById('nombreVendedor')?.textContent || '').trim();

    const selectConceptoImporte = document.querySelector('#vendedorAjuste .conceptoImporte');
    const textoConceptoImporte = selectConceptoImporte && selectConceptoImporte.value
        ? selectConceptoImporte.options[selectConceptoImporte.selectedIndex]?.text || selectConceptoImporte.value
        : '';

    const selectConceptoPorcentaje = document.querySelector('#vendedorAjuste .conceptoPorcentaje');
    const textoConceptoPorcentaje = selectConceptoPorcentaje && selectConceptoPorcentaje.value
        ? selectConceptoPorcentaje.options[selectConceptoPorcentaje.selectedIndex]?.text || selectConceptoPorcentaje.value
        : '';

    // Creamos / obtenemos contenedor global (va DEBAJO de #vendedorAjuste)
    let cont = document.getElementById('comisionCalculadaAjuste');
    if (!cont) {
        cont = document.createElement('div');
        cont.id = 'comisionCalculadaAjuste';

        // estilos base del contenedor
        cont.style.cssText = `
            background:#f8f9fa;
            border:1px solid #cfd9e3;
            border-radius:8px;
            padding:16px;
            margin-top:16px;
            font-family: system-ui, -apple-system, Segoe UI, Roboto, Arial;
        `;

        // insertarlo justo debajo del bloque #vendedorAjuste
        const bloqueVendedor = document.getElementById('vendedorAjuste');
        bloqueVendedor.insertAdjacentElement('afterend', cont);
    }

    // Formateos bonitos
    const fmtMoneda = (n) =>
        Number(n || 0).toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });

    const fmtPorcentaje = (p) =>
        (Number(p || 0).toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        })) + ' %';

    // HTML interno:
    // - fila de datos alineados (vendedor / importe / porcentaje)
    // - abajo la comisión calculada centrada
    cont.innerHTML = `
        <div style="
            display:flex;
            flex-wrap:wrap;
            row-gap:16px;
            column-gap:24px;
            justify-content:flex-start;
        ">
            <!-- Columna: Vendedor -->
            <div style="min-width:200px; flex:1;">
                <div style="font-size:12px; font-weight:600; color:#6c757d; margin-bottom:4px;">
                    Vendedor
                </div>
                <div style="font-size:14px; font-weight:500; color:#2d3748;">
                    ${vendedorNombre || '-'}
                </div>
            </div>

            <!-- Columna: Importe -->
            <div style="min-width:200px; flex:1;">
                <div style="font-size:12px; font-weight:600; color:#6c757d; margin-bottom:4px;">
                    Importe
                </div>
                <div style="font-size:14px; font-weight:500; color:#2d3748;">
                    $ ${fmtMoneda(importe)}
                </div>
                <div style="font-size:12px; font-weight:600; color:#6c757d; margin:12px 0 4px;">
                    Concepto importe
                </div>
                <div style="font-size:13px; color:#2d3748;">
                    ${textoConceptoImporte || '-'}
                </div>
            </div>

            <!-- Columna: Porcentaje -->
            <div style="min-width:200px; flex:1;">
                <div style="font-size:12px; font-weight:600; color:#6c757d; margin-bottom:4px;">
                    Porcentaje
                </div>
                <div style="font-size:14px; font-weight:500; color:#2d3748;">
                    ${fmtPorcentaje(porcentaje)}
                </div>
                <div style="font-size:12px; font-weight:600; color:#6c757d; margin:12px 0 4px;">
                    Concepto porcentaje
                </div>
                <div style="font-size:13px; color:#2d3748;">
                    ${textoConceptoPorcentaje || '-'}
                </div>
            </div>
        </div>

        <!-- Comisión calculada abajo -->
        <div style="
            margin-top:24px;
            border:2px solid #007bff;
            border-radius:8px;
            padding:16px;
            text-align:center;
            background:#ffffff;
        ">
            <div style="font-size:16px; font-weight:600; color:#0056b3; line-height:1.3;">
                Comisión Calculada
            </div>
            <div style="
                font-size:24px;
                font-weight:700;
                color:#28a745;
                margin-top:8px;
                line-height:1.2;
            ">
                $ ${fmtMoneda(comision)}
            </div>
        </div>
    `;

    // Si la comisión sigue en 0 y no hay importe ni porcentaje => puedes ocultar toda la tarjeta
    if ((Number(comision) || 0) === 0 && (!porcentaje && !importe)) {
        cont.style.display = 'none';
    } else {
        cont.style.display = 'block';
    }
}

/**
 * Engancha todos los listeners del modal Ajuste:
 * - habilita/deshabilita los selects de concepto según valor capturado
 * - muestra feedback visual (amarillo / verde)
 * - recalcula la comisión en vivo
 *
 * Reutiliza convenciones del modal "Compartir".
 */
function inicializarCalculoTiempoRealAjuste() {
    const porcentajeInput = document.getElementById('porcentajeAjuste');
    const importeInput = document.getElementById('importeAjuste');

    // El row único del modal Ajuste tiene estas clases igual que en "Compartir"
    const row = document.getElementById('vendedorAjuste');

    const selectConceptoPorcentaje = row.querySelector('.conceptoPorcentaje');
    const selectConceptoImporte = row.querySelector('.conceptoImporte');

    // === Lógica Porcentaje / conceptoPorcentaje ===
    porcentajeInput.addEventListener('input', function () {
        const valor = parseFloat(this.value.trim());

        if (!this.value.trim() || isNaN(valor) || valor === 0) {
            selectConceptoPorcentaje.value = '';
            selectConceptoPorcentaje.disabled = true;
            selectConceptoPorcentaje.style.borderColor = '#ddd';
            selectConceptoPorcentaje.style.backgroundColor = '#f5f5f5';
        } else {
            selectConceptoPorcentaje.disabled = false;
            selectConceptoPorcentaje.style.backgroundColor = '#fff';
            if (!selectConceptoPorcentaje.value) {
                selectConceptoPorcentaje.style.borderColor = '#ffc107';
                selectConceptoPorcentaje.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
            }
        }

        calcularComisionTiempoRealAjuste();
    });

    selectConceptoPorcentaje.addEventListener('mousedown', function (e) {
        const valor = parseFloat(porcentajeInput.value.trim());
        if (!porcentajeInput.value.trim() || isNaN(valor) || valor === 0) {
            e.preventDefault();
            showToastError('⚠️ Debe ingresar un valor en Porcentaje antes de seleccionar un concepto.');
        }
    });

    selectConceptoPorcentaje.addEventListener('change', function () {
        if (this.value) {
            this.style.borderColor = '#28a745';
            this.style.boxShadow = '0 0 0 0.2rem rgba(40,167,69,.25)';
        } else if (porcentajeInput.value.trim()) {
            this.style.borderColor = '#ffc107';
            this.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
        }
    });

    // === Lógica Importe / conceptoImporte ===
    importeInput.addEventListener('input', function () {
        const valor = parseFloat(this.value.trim());

        if (!this.value.trim() || isNaN(valor) || valor === 0) {
            selectConceptoImporte.value = '';
            selectConceptoImporte.disabled = true;
            selectConceptoImporte.style.borderColor = '#ddd';
            selectConceptoImporte.style.backgroundColor = '#f5f5f5';
        } else {
            selectConceptoImporte.disabled = false;
            selectConceptoImporte.style.backgroundColor = '#fff';
            if (!selectConceptoImporte.value) {
                selectConceptoImporte.style.borderColor = '#ffc107';
                selectConceptoImporte.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
            }
        }

        calcularComisionTiempoRealAjuste();
    });

    selectConceptoImporte.addEventListener('mousedown', function (e) {
        const valor = parseFloat(importeInput.value.trim());
        if (!importeInput.value.trim() || isNaN(valor) || valor === 0) {
            e.preventDefault();
            showToastError('⚠️ Debe ingresar un valor en Importe antes de seleccionar un concepto.');
        }
    });

    selectConceptoImporte.addEventListener('change', function () {
        if (this.value) {
            this.style.borderColor = '#28a745';
            this.style.boxShadow = '0 0 0 0.2rem rgba(40,167,69,.25)';
        } else if (importeInput.value.trim()) {
            this.style.borderColor = '#ffc107';
            this.style.boxShadow = '0 0 0 0.2rem rgba(255,193,7,.25)';
        }
    });

    // Recalcular comisión en vivo en todos estos eventos
    ['input', 'keyup', 'change'].forEach(evt => {
        porcentajeInput.addEventListener(evt, calcularComisionTiempoRealAjuste);
        importeInput.addEventListener(evt, calcularComisionTiempoRealAjuste);
    });
}

/* Cerrar modal Ajuste al dar click en la X o fuera */
document.getElementById('closeAjusteModal').onclick = () => {
    document.getElementById('modalAjusteOverlay').style.display = 'none';
};
document.getElementById('modalAjusteOverlay').onclick = (e) => {
    if (e.target.id === 'modalAjusteOverlay')
        e.currentTarget.style.display = 'none';
};

/**
 * Guardar Ajuste:
 * - Valida porcentaje/importe y los conceptos elegidos
 * - Calcula comisión final
 * - Envía los datos a /Comisiones/EnviarComision
 * - Incluye ahora ConceptoPorcentaje y ConceptoImporte
 */
document.getElementById('guardarAjuste').onclick = async () => {
    const row = document.getElementById('vendedorAjuste');

    const porcentaje = parseFloat(document.getElementById('porcentajeAjuste').value) || 0;
    const importe = parseFloat(document.getElementById('importeAjuste').value) || 0;
    const vendedor = document.getElementById('nombreVendedor').textContent;

    const selectConceptoPorcentaje = row.querySelector('.conceptoPorcentaje');
    const selectConceptoImporte = row.querySelector('.conceptoImporte');

    const conceptoPorcentaje = selectConceptoPorcentaje ? (selectConceptoPorcentaje.value || '').trim() : '';
    const conceptoImporte = selectConceptoImporte ? (selectConceptoImporte.value || '').trim() : '';

    const modalAjuste = document.getElementById('modalAjusteOverlay');
    const datosAjuste = JSON.parse(modalAjuste.dataset.datosAjuste || '{}');

    // ===== VALIDACIONES =====
    // VIN / vendedor básico
    if (!datosAjuste.vin) {
        showToastError("Error: No se encontró la información del VIN");
        return;
    }
    if (!vendedor || vendedor.trim() === '') {
        showToastError("Error: No se encontró información del vendedor");
        return;
    }

    // Debe capturar algo
    if (porcentaje === 0 && importe === 0) {
        showToastError("Error: Debe ingresar un porcentaje o importe de ajuste");
        return;
    }

    // Si capturó porcentaje debe elegir concepto
    if (porcentaje > 0 && !conceptoPorcentaje) {
        showToastError("Error: Debe seleccionar un concepto para el porcentaje");
        return;
    }

    // Si capturó importe debe elegir concepto
    if (importe > 0 && !conceptoImporte) {
        showToastError("Error: Debe seleccionar un concepto para el importe");
        return;
    }

    // ===== CÁLCULO DE COMISIÓN FINAL (misma lógica que ya tenías) =====
    const utilidad = Number(datosAjuste.utilidad) || 0;
    const utilidadParaCalculo = Math.abs(utilidad);
    const comisionBase = (utilidadParaCalculo * (porcentaje / 100)) + importe;
    const comisionCalculada = utilidad < 0 ? -comisionBase : comisionBase;

    // ===== ARMAR PAYLOAD PARA EL BACKEND =====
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
        Comision: comisionCalculada,
        Fecha: new Date().toISOString(),

        Comisionista: window.user,

        // 👇 NUEVO: le mandamos los conceptos elegidos
        ConceptoPorcentaje: conceptoPorcentaje || "",
        ConceptoImporte: conceptoImporte || "",

        // campos que ya estabas mandando
        RegistrosSeleccionados: null,
        utilidad: utilidad,
        Empresa: datosAjuste.empresa,
        SucursalRegistro: datosAjuste.sucursalRegistro,
        Ejercicio: datosAjuste.ejercicio,
        Periodo: datosAjuste.periodo,
        Proceso: datosAjuste.proceso,

        Ajuste: true,              // seguías enviando Ajuste:true
        EsAjusteComision: true     // 👈 NUEVO: bandera clara para el back
    };

    try {
        const data = await fetchJSON('/Comisiones/EnviarComision', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(datosEnvio)
        }, 45000);

        if (data.success) {
            mostrarMensajeExito("Ajuste guardado correctamente");
            document.getElementById('modalAjusteOverlay').style.display = 'none';
            cargarVistaDinamica();
        } else {
            mostrarMensajeError(data.message || "Error al guardar ajuste");
        }
    } catch (err) {
        console.error("Error al enviar ajuste:", err);
        mostrarMensajeError(err.message || "Error al guardar ajuste");
    }
};



/* =========================================================
   DEBUG
   ========================================================= */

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




// SE HICIERON CAMBIOS - SE AÑADIERON LOS CONCEPTOS AL MOMENTO DE CALCULAR LA COMISION

// CAMBIOS SOLICITADOS POR ARTHUR