// Variables globales para totales y ajuste por checkboxes
let totalGastoGlobal = 0, totalPrecioGlobal = 0, totalCostoGlobal = 0;
let ajusteGastos = 0;
let registrosSeleccionados = [];
let registrosAplicados = []; // Nueva variable para almacenar registros ya aplicados

let saldoGlobal = "";
let situacionGlobal = "";

// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

// ==== FUNCIÓN PARA VALIDAR SI SE PUEDE CALCULAR COMISIÓN ====
function validarCalculoComision() {
    // Convertir saldoGlobal a número para comparación
    const saldoNumerico = parseFloat(String(saldoGlobal).replace(/\$|,/g, '')) || 0;
    const situacionTexto = String(situacionGlobal).toLowerCase().trim();

    // La comisión se puede calcular si el saldo es 0 Y la situación es "entregada"
    const puedeCalcular = saldoNumerico === 0 && situacionTexto === "entregada";

    return puedeCalcular;
}

// ==== FUNCIÓN PARA HABILITAR/DESHABILITAR CONTROLES ====
// ==== FUNCIÓN PARA HABILITAR/DESHABILITAR CONTROLES (ACTUALIZADA) ====
function actualizarEstadoControles() {
    const puedeCalcular = validarCalculoComision();
    const calcElem = document.querySelector('.calc');
    const tieneComisionCalculada = calcElem && calcElem.textContent.trim() !== '';

    // Elementos a controlar
    const btnCalcular = document.getElementById('btnCalcular');
    const btnAceptar = document.querySelector('.aceptar');
    const inputPorcentaje = document.querySelector('input[name="porcentaje"]');
    const inputImporte = document.querySelector('input[name="importe"]');

    if (puedeCalcular) {
        // Habilitar controles
        if (btnCalcular) btnCalcular.disabled = false;
        if (inputPorcentaje) inputPorcentaje.disabled = false;
        if (inputImporte) inputImporte.disabled = false;

        // Habilitar ACEPTAR solo si hay comisión calculada
        if (btnAceptar && tieneComisionCalculada) {
            btnAceptar.disabled = false;
        }
    } else {
        // Deshabilitar controles
        if (btnCalcular) btnCalcular.disabled = true;
        if (btnAceptar) btnAceptar.disabled = true;
        if (inputPorcentaje) inputPorcentaje.disabled = true;
        if (inputImporte) inputImporte.disabled = true;

        // Limpiar el campo de cálculo solo si no hay comisión existente
        if (!tieneComisionCalculada && calcElem) {
            calcElem.textContent = '';
        }

        // Mostrar mensaje informativo
        mostrarMensajeValidacion();
    }
}


// ==== FUNCIÓN PARA MOSTRAR MENSAJE DE VALIDACIÓN ====
function mostrarMensajeValidacion() {
    const saldoNumerico = parseFloat(String(saldoGlobal).replace(/\$|,/g, '')) || 0;
    const situacionTexto = String(situacionGlobal).toLowerCase().trim();

    let mensaje = '';

    if (saldoNumerico !== 0 && situacionTexto !== "entregada" && movimiento !== "Recepción Usados" && movimiento !== "FEL Cargo Unidad") {
        mensaje = 'No se puede calcular comisión: El saldo debe ser $0.00 y la situación debe ser "Entregada".';
    } else if (saldoNumerico !== 0 && movimiento !== "Recepción Usados" && movimiento !== "FEL Cargo Unidad") {
        mensaje = 'No se puede calcular comisión: El saldo debe ser $0.00.';
    } else if (situacionTexto !== "entregada" && movimiento !== "Recepción Usados" && movimiento !== "FEL Cargo Unidad") {
        mensaje = 'No se puede calcular comisión: La situación debe ser "Entregada".';
    }

    // Buscar si ya existe un mensaje de validación
    let mensajeExistente = document.querySelector('.mensaje-validacion');

    if (mensaje) {
        if (!mensajeExistente) {
            mensajeExistente = document.createElement('div');
            mensajeExistente.className = 'mensaje-validacion';
            mensajeExistente.style.cssText = `
                background-color: #fff3cd !important;
                color: #856404 !important;
                border: 1px solid #ffeaa7 !important;
                padding: 10px !important;
                margin: 10px 0 !important;
                border-radius: 4px !important;
                font-size: 14px !important;
                display: block !important;
                width: auto !important;
                white-space: normal !important;
                word-wrap: break-word !important;
                flex-direction: row !important;
                align-items: center !important;
                text-align: left !important;
                line-height: 1.4 !important;
                box-sizing: border-box !important;
            `;

            // Insertar después del div "datoscln"
            const datosclnDiv = document.getElementById('datoscln');
            if (datosclnDiv && datosclnDiv.parentNode) {
                const siguienteElemento = datosclnDiv.nextElementSibling;
                if (siguienteElemento) {
                    datosclnDiv.parentNode.insertBefore(mensajeExistente, siguienteElemento);
                } else {
                    datosclnDiv.parentNode.appendChild(mensajeExistente);
                }
            } else {
                // Fallback: insertar en el contenedor .info si existe
                const infoContainer = document.querySelector('.info');
                if (infoContainer) {
                    infoContainer.appendChild(mensajeExistente);
                } else {
                    // Último recurso: insertar en el body
                    document.body.appendChild(mensajeExistente);
                }
            }
        }
        mensajeExistente.textContent = mensaje;
    } else {
        // Remover mensaje si las condiciones se cumplen
        if (mensajeExistente) {
            mensajeExistente.remove();
        }
    }
}

// ✅ NUEVA FUNCIÓN: Cargar conceptos en los select
function cargarConceptosNomina(conceptos) {
    const selectPorcentaje = document.querySelector('.conceptoPorcentaje');
    const selectImporte = document.querySelector('.conceptoImporte');

    if (!selectPorcentaje || !selectImporte) {
        console.error('❌ No se encontraron los elementos select de conceptos');
        return;
    }

    // Limpiar opciones existentes (excepto la primera)
    selectPorcentaje.innerHTML = '<option value="">Seleccione un concepto</option>';
    selectImporte.innerHTML = '<option value="">Seleccione un concepto</option>';

    // Llenar ambos select con los conceptos
    conceptos.forEach(concepto => {
        // Para select de Porcentaje
        const optionPorcentaje = document.createElement('option');
        optionPorcentaje.value = concepto.Concepto;
        optionPorcentaje.textContent = concepto.Concepto;
        selectPorcentaje.appendChild(optionPorcentaje);

        // Para select de Importe
        const optionImporte = document.createElement('option');
        optionImporte.value = concepto.Concepto;
        optionImporte.textContent = concepto.Concepto;
        selectImporte.appendChild(optionImporte);
    });

    console.log('✅ Conceptos de nómina cargados:', conceptos.length);
}

// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    const requestData = {
        vin: vin,
        marca: window.marca,
        sucursal: window.sucursal,
        vendedor: window.vendedor || new URLSearchParams(window.location.search).get('vendedor') || '',
        folio: window.folio || new URLSearchParams(window.location.search).get('folio') || '',
        movimiento: window.movimiento || new URLSearchParams(window.location.search).get('movimiento') || ''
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

            // Almacenar registros ya aplicados
            registrosAplicados = data.registrosAplicados || [];

            // Llenar ambas tablas
            llenarTabla(data.encabezados, data.registros, "tablaComisiones", true);
            llenarTabla(data.encabezadosInfo, data.registrosInfo, "tablaComisionesInformativo", false);

            // ✅ NUEVO: Cargar conceptos de nómina en los select
            if (data.conceptosNomina && data.conceptosNomina.length > 0) {
                cargarConceptosNomina(data.conceptosNomina);
            } else {
                console.warn('⚠️ No se recibieron conceptos de nómina');
            }

            // Extras de encabezado
            document.querySelector('.ctl').textContent = data.catalogo || '';
            document.querySelector('.cln').textContent = data.cliente || '';

            // Datos globales
            saldoGlobal = data.saldo || '';
            situacionGlobal = data.situacion || '';

            // Pintar en el HTML
            document.querySelector('.sld').textContent = saldoGlobal;
            document.querySelector('.stn').textContent = situacionGlobal;

            // Pre-cargar datos de comisión existente si existen
            if (data.tieneComisionCalculada) {
                const inputPorcentaje = document.querySelector('input[name="porcentaje"]');
                const inputImporte = document.querySelector('input[name="importe"]');
                const selectConceptoPorcentaje = document.querySelector('.conceptoPorcentaje');
                const selectConceptoImporte = document.querySelector('.conceptoImporte');
                const calcElem = document.querySelector('.calc');

                if (data.porcentajeExistente !== null && data.porcentajeExistente !== undefined) {
                    inputPorcentaje.value = data.porcentajeExistente;
                }

                if (data.importeExistente !== null && data.importeExistente !== undefined) {
                    inputImporte.value = data.importeExistente;
                }

                // ✅ NUEVO: Cargar conceptos seleccionados previamente
                if (data.conceptoPorcentajeExistente && selectConceptoPorcentaje) {
                    selectConceptoPorcentaje.value = data.conceptoPorcentajeExistente;
                    selectConceptoPorcentaje.style.borderColor = '#28a745';
                }

                if (data.conceptoImporteExistente && selectConceptoImporte) {
                    selectConceptoImporte.value = data.conceptoImporteExistente;
                    selectConceptoImporte.style.borderColor = '#28a745';
                }

                if (data.comisionExistente !== null && data.comisionExistente !== undefined) {
                    const comisionFormateada = parseFloat(data.comisionExistente).toLocaleString('en-US', {
                        minimumFractionDigits: 2,
                        maximumFractionDigits: 2
                    });
                    calcElem.textContent = `${comisionFormateada}`;

                    const btnAceptar = document.querySelector('.aceptar');
                    if (btnAceptar && validarCalculoComision()) {
                        btnAceptar.disabled = false;
                    }
                }

                console.log('✅ Comisión existente cargada');
                console.log('  - Concepto Porcentaje:', data.conceptoPorcentajeExistente);
                console.log('  - Concepto Importe:', data.conceptoImporteExistente);
            }

            // VALIDAR ESTADO DE CONTROLES
            actualizarEstadoControles();
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}
// ==== FUNCIÓN PARA VERIFICAR SI UN REGISTRO YA ESTÁ APLICADO ====
function estaRegistroAplicado(vin, folio, renglon) {
    return registrosAplicados.some(registro =>
        registro.VIN === vin &&
        registro.FOLIO === folio &&
        registro.RENGLON === renglon
    );
}


// ==== FUNCIÓN PARA LLENAR UNA TABLA GENÉRICA ====
// ==== FUNCIÓN PARA LLENAR UNA TABLA GENÉRICA (ACTUALIZADA) ====
function llenarTabla(encabezados, registros, tablaId, calcularTotales = false) {
    const tabla = document.getElementById(tablaId);
    tabla.innerHTML = '';

    // 🚨 VALIDACIÓN SOLO PARA TABLA INFORMATIVA
    if (tablaId === "tablaComisionesInformativo") {
        if (movimiento === "FEL Unidad" || movimiento === "FEL Usados") {
            // Continuar con construcción normal
        } else {
            const tbody = document.createElement('tbody');
            const tr = document.createElement('tr');
            const td = document.createElement('td');
            td.colSpan = encabezados.length;
            td.textContent = "⚠️ Estos conceptos no juegan para el cálculo de comisión.";
            td.style.textAlign = "center";
            td.style.fontWeight = "bold";
            td.style.color = "darkred";
            tr.appendChild(td);
            tbody.appendChild(tr);
            tabla.appendChild(tbody);
            return;
        }
    }

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceGASTO = encabezados.findIndex(enc => enc.toUpperCase() === 'GASTO');
    const indicePRECIO = encabezados.findIndex(enc => enc.toUpperCase() === 'PRECIO');
    const indiceCOSTO = encabezados.findIndex(enc => enc.toUpperCase() === 'COSTO');
    const indiceMOVIMIENTO = encabezados.findIndex(enc => enc.toUpperCase() === 'MOVIMIENTO');
    const indiceFOLIO = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceCONCEPTO = encabezados.findIndex(enc => enc.toUpperCase() === 'CONCEPTO');
    const indiceORIGEN = encabezados.findIndex(enc => enc.toUpperCase() === 'ORIGEN');
    const indiceFECHA = encabezados.findIndex(enc => enc.toUpperCase() === 'FECHA');
    const indiceRENGLON = encabezados.findIndex(enc => enc.toUpperCase() === 'RENGLON');

    let totalGasto = 0, totalPrecio = 0, totalCosto = 0;

    // === colgroup dinámico ===
    const colgroup = document.createElement('colgroup');
    if (tablaId === "tablaComisionesInformativo") {
        colgroup.appendChild(document.createElement('col'));
    }
    encabezados.forEach((_, index) => {
        if (index === indiceVIN) return;
        colgroup.appendChild(document.createElement('col'));
    });
    tabla.appendChild(colgroup);

    // === encabezados ===
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    if (tablaId === "tablaComisionesInformativo") {
        const thCheck = document.createElement('th');
        thCheck.textContent = "Aplicar";
        trHead.appendChild(thCheck);
    }
    encabezados.forEach((encabezado, index) => {
        if (index === indiceVIN) return;
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });
    thead.appendChild(trHead);

    // === cuerpo ===
    const tbody = document.createElement('tbody');
    tbody.id = tablaId + '-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = tablaId === "tablaComisionesInformativo" ? encabezados.length : encabezados.length - 1;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach((registro, filaIndex) => {
            const tr = document.createElement('tr');

            // ✅ Checkbox para tabla informativa
            if (tablaId === "tablaComisionesInformativo") {
                const tdCheck = document.createElement('td');
                const check = document.createElement('input');
                check.type = "checkbox";

                // 🔹 Guardar datos del registro en el checkbox
                const gastoValor = parseFloat(registro[indiceGASTO]) || 0;
                check.dataset.gasto = gastoValor;
                check.dataset.movimiento = registro[indiceMOVIMIENTO] || '';
                check.dataset.folio = registro[indiceFOLIO] || '';
                check.dataset.concepto = registro[indiceCONCEPTO] || '';
                check.dataset.origen = registro[indiceORIGEN] || '';
                check.dataset.fecha = registro[indiceFECHA] || '';
                check.dataset.precio = parseFloat(registro[indicePRECIO]) || 0;
                check.dataset.costo = parseFloat(registro[indiceCOSTO]) || 0;
                check.dataset.renglon = registro[indiceRENGLON] || '';
                check.dataset.vin = registro[indiceVIN] || '';

                // ✅ Verificar si ya está aplicado
                const vinReg = registro[indiceVIN] || '';
                const folioReg = registro[indiceFOLIO] || '';
                const renglonReg = registro[indiceRENGLON] || '';
                const yaAplicado = estaRegistroAplicado(vinReg, folioReg, renglonReg);

                if (yaAplicado) {
                    check.disabled = true;
                    check.checked = true;

                    // 🟢 CAMBIO: Fondo verde claro
                    tr.style.backgroundColor = '#d4edda';
                    tr.style.opacity = '0.9';

                    // 🟢 NUEVO: Borde verde
                    tr.style.border = '2px solid #28a745';
                    tr.style.boxShadow = '0 0 5px rgba(40, 167, 69, 0.3)';

                    // 🟢 NUEVO: Checkbox verde
                    check.style.accentColor = '#28a745';
                }

                // 🔹 EVENTO CHANGE PARA MANEJAR SELECCIÓN
                check.addEventListener('change', function () {
                    const gasto = parseFloat(this.dataset.gasto) || 0;

                    if (this.checked) {
                        // ✅ SUMAR AL AJUSTE Y AGREGAR A REGISTROS SELECCIONADOS
                        ajusteGastos += gasto;

                        registrosSeleccionados.push({
                            VIN: this.dataset.vin,
                            Movimiento: this.dataset.movimiento,
                            Folio: this.dataset.folio,
                            Concepto: this.dataset.concepto,
                            Origen: this.dataset.origen,
                            Fecha: this.dataset.fecha,
                            Gasto: this.dataset.gasto,
                            Precio: this.dataset.precio,
                            Costo: this.dataset.costo,
                            Renglon: this.dataset.renglon
                        });

                        tr.style.backgroundColor = '#e8f4f8';
                    } else {
                        // ✅ RESTAR DEL AJUSTE Y QUITAR DE REGISTROS SELECCIONADOS
                        ajusteGastos -= gasto;

                        registrosSeleccionados = registrosSeleccionados.filter(reg =>
                            !(reg.VIN === this.dataset.vin &&
                                reg.Folio === this.dataset.folio &&
                                reg.Renglon === this.dataset.renglon)
                        );

                        tr.style.backgroundColor = '';
                    }

                    // ✅ RECALCULAR UTILIDAD CON EL AJUSTE
                    recalcularUtilidad();

                    console.log('📊 Ajuste gastos actual:', ajusteGastos);
                    console.log('📋 Registros seleccionados:', registrosSeleccionados);
                });

                tdCheck.appendChild(check);
                tr.appendChild(tdCheck);
            }

            // Agregar resto de columnas
            registro.forEach((valor, index) => {
                if (index === indiceVIN) {
                    if (filaIndex === 0 && tablaId === "tablaComisiones") {
                        document.querySelector('.vin').textContent = valor || '';
                    }
                    return;
                }

                const td = document.createElement('td');

                if ([indiceGASTO, indicePRECIO, indiceCOSTO].includes(index)) {
                    const numValor = parseFloat(valor) || 0;

                    if (calcularTotales) {
                        if (index === indiceGASTO) totalGasto += numValor;
                        if (index === indicePRECIO) totalPrecio += numValor;
                        if (index === indiceCOSTO) totalCosto += numValor;
                    }

                    td.textContent = `$${numValor.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
                } else {
                    td.textContent = valor || '';
                }

                tr.appendChild(td);
            });

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);

    // Totales para tabla principal
    if (calcularTotales) {
        totalGastoGlobal = totalGasto;
        totalPrecioGlobal = totalPrecio;
        totalCostoGlobal = totalCosto;
        recalcularUtilidad();
    }
}

// ==== recalcular utilidad dinámica (ACTUALIZADA) ====
function recalcularUtilidad() {
    // ✅ RESTAR ajusteGastos (gastos de conceptos informativos seleccionados)
    const utilidad = totalPrecioGlobal - totalCostoGlobal - totalGastoGlobal - ajusteGastos;

    document.querySelector('.gasto').textContent = `$${totalGastoGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.precio').textContent = `$${totalPrecioGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.costo').textContent = `$${totalCostoGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.utilidad').textContent = `$${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
}


// ✅ NUEVA FUNCIÓN: Cargar conceptos en los select
function cargarConceptosNomina(conceptos) {
    const selectPorcentaje = document.querySelector('.conceptoPorcentaje');
    const selectImporte = document.querySelector('.conceptoImporte');

    if (!selectPorcentaje || !selectImporte) {
        console.error('❌ No se encontraron los elementos select de conceptos');
        return;
    }

    // Limpiar opciones existentes (excepto la primera)
    selectPorcentaje.innerHTML = '<option value="">Seleccione un concepto</option>';
    selectImporte.innerHTML = '<option value="">Seleccione un concepto</option>';

    // Llenar ambos select con los conceptos
    conceptos.forEach(concepto => {
        // Para select de Porcentaje
        const optionPorcentaje = document.createElement('option');
        optionPorcentaje.value = concepto.Concepto;
        optionPorcentaje.textContent = concepto.Concepto;
        selectPorcentaje.appendChild(optionPorcentaje);

        // Para select de Importe
        const optionImporte = document.createElement('option');
        optionImporte.value = concepto.Concepto;
        optionImporte.textContent = concepto.Concepto;
        selectImporte.appendChild(optionImporte);
    });

    console.log('✅ Conceptos de nómina cargados:', conceptos.length);
}



// ==== Funciones auxiliares ====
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

document.addEventListener("DOMContentLoaded", () => {
    window.comisionista = window.user;

    const btnCalcular = document.getElementById('btnCalcular');
    const btnAceptar = document.querySelector('.aceptar');
    const inputPorcentaje = document.querySelector('input[name="porcentaje"]');
    const inputImporte = document.querySelector('input[name="importe"]');
    const utilidadElem = document.querySelector('.utilidad');
    const calcElem = document.querySelector('.calc');

    // Función para calcular la comisión (MODIFICADA CON VALIDACIÓN)
    btnCalcular.addEventListener('click', () => {
        if (!validarCalculoComision()) {
            mostrarNotificacionError('No se puede calcular la comisión. Verifique el saldo y la situación.');
            return;
        }

        const utilidadTexto = utilidadElem.textContent.replace('$', '').replace(/,/g, '');
        const utilidad = parseFloat(utilidadTexto) || 0;
        const porcentaje = parseFloat(inputPorcentaje.value) || 0;
        const importe = parseFloat(inputImporte.value) || 0;

        // ✅ LÓGICA CORREGIDA:
        let resultado;

        if (porcentaje === 0) {
            // Si NO hay porcentaje, solo el importe fijo (siempre positivo)
            resultado = importe;
        } else {
            // Si HAY porcentaje, aplicar fórmula según utilidad
            const comisionPorcentaje = utilidad * (porcentaje / 100);
            resultado = comisionPorcentaje + importe;
        }

        if (!isNaN(resultado)) {
            calcElem.textContent = `$${resultado.toLocaleString('en-US', {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            })}`;
            btnAceptar.disabled = false;
        } else {
            calcElem.textContent = '';
            btnAceptar.disabled = true;
        }
    });

    // Función para enviar la comisión (VERSIÓN CORREGIDA - SIN INSERTAR EN ComisionesAjuste)
    // Función para enviar la comisión (VALIDACIÓN CONDICIONAL DE CONCEPTOS)
    document.querySelector('.aceptar').addEventListener('click', async () => {
        // ✅ VALIDAR ANTES DE ENVIAR
        if (!validarCalculoComision()) {
            mostrarNotificacionError('No se puede enviar la comisión. Verifique el saldo y la situación.');
            return;
        }

        // ✅ OBTENER VALORES DE INPUTS Y SELECTS
        const inputPorcentaje = document.querySelector('input[name="porcentaje"]');
        const inputImporte = document.querySelector('input[name="importe"]');
        const selectConceptoPorcentaje = document.querySelector('.conceptoPorcentaje');
        const selectConceptoImporte = document.querySelector('.conceptoImporte');

        const valorPorcentaje = parseFloat(inputPorcentaje.value) || 0;
        const valorImporte = parseFloat(inputImporte.value) || 0;
        const conceptoPorcentajeSeleccionado = selectConceptoPorcentaje.value.trim();
        const conceptoImporteSeleccionado = selectConceptoImporte.value.trim();

        // ✅ VALIDACIÓN CONDICIONAL: Solo obligatorio si el valor es mayor a 0
        if (valorPorcentaje > 0 && (!conceptoPorcentajeSeleccionado || conceptoPorcentajeSeleccionado === "")) {
            mostrarNotificacionError('⚠️ Debe seleccionar un concepto para el Porcentaje ya que tiene un valor mayor a cero.');
            selectConceptoPorcentaje.focus();
            selectConceptoPorcentaje.style.borderColor = 'red';
            return;
        }

        if (valorImporte > 0 && (!conceptoImporteSeleccionado || conceptoImporteSeleccionado === "")) {
            mostrarNotificacionError('⚠️ Debe seleccionar un concepto para el Importe ya que tiene un valor mayor a cero.');
            selectConceptoImporte.focus();
            selectConceptoImporte.style.borderColor = 'red';
            return;
        }

        const comisionista = window.comisionista || '';
        const vin = document.querySelector('.vin').textContent.trim();
        const comisionTexto = document.querySelector('.calc').textContent.replace('$', '').replace(/,/g, '');
        const comision = parseInt(comisionTexto) || 0;
        const fecha = new Date().toISOString();
        const importe = valorImporte;
        const porcentaje = valorPorcentaje;
        const marca = window.marca || '';
        const sucursal = window.sucursal || '';
        const vendedor = window.vendedor || new URLSearchParams(window.location.search).get('vendedor') || '';
        const movimiento = window.movimiento || new URLSearchParams(window.location.search).get('movimiento') || '';
        const folio = window.folio || new URLSearchParams(window.location.search).get('folio') || '';
        const concepto = window.concepto || new URLSearchParams(window.location.search).get('concepto') || '';

        // ✅ CALCULAR LA UTILIDAD ACTUAL
        const utilidadTexto = document.querySelector('.utilidad').textContent.replace('$', '').replace(/,/g, '');
        const utilidad = parseFloat(utilidadTexto) || 0;

        // Detectar si hay registros seleccionados para "ajuste"
        const hayRegistrosSeleccionados = registrosSeleccionados && registrosSeleccionados.length > 0;
        const ajuste = hayRegistrosSeleccionados ? "True" : "False";

        // ✅ CREAR OBJETO PAYLOAD CON LOS CONCEPTOS (enviar valor o cadena vacía)
        const payload = {
            Comisionista: comisionista,
            VIN: vin,
            Comision: comision,
            Fecha: fecha,
            Importe: importe,
            Porcentaje: porcentaje,
            ConceptoPorcentaje: conceptoPorcentajeSeleccionado || "",
            ConceptoImporte: conceptoImporteSeleccionado || "",
            Marca: marca,
            Sucursal: sucursal,
            Vendedor: vendedor,

            Movimiento: window.movimiento || "",
            Folio: window.folio || "",
            Concepto: window.concepto || "",

            RegistrosSeleccionados: JSON.stringify(registrosSeleccionados || []),
            Utilidad: utilidad.toString(),
            Ajuste: ajuste,            // Mayúscula inicial para consistencia
            EsAjusteComision: false
        };

        console.log('Payload EnviarComision >>>', payload);


        try {
            console.log('📤 Enviando comisión con conceptos:', payload);
            console.log('  - Porcentaje:', porcentaje, '→ Concepto:', conceptoPorcentajeSeleccionado || '(vacío)');
            console.log('  - Importe:', importe, '→ Concepto:', conceptoImporteSeleccionado || '(vacío)');

            const response = await fetch('/Comisiones/EnviarComision', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=UTF-8',
                    'X-Requested-With': 'XMLHttpRequest'
                },
                body: JSON.stringify(payload)
            });

            // ✅ VERIFICAR SI LA RESPUESTA ES JSON
            const contentType = response.headers.get('content-type');
            if (!contentType || !contentType.includes('application/json')) {
                const htmlResponse = await response.text();
                console.error('❌ Respuesta no es JSON:', htmlResponse.substring(0, 500));
                throw new Error('El servidor devolvió HTML en lugar de JSON. Revisa los logs del servidor.');
            }

            const result = await response.json();

            if (result.success) {
                mostrarNotificacionExito();

                // ✅ OPCIONAL: Recargar datos después de 2 segundos
                setTimeout(() => {
                    cargarVistaDinamica();
                }, 2000);
            } else {
                // ✅ MANEJO DE ERRORES ESPECÍFICOS
                if (result.message && result.message.includes("Ya existe una comisión en revisión o aprobada")) {
                    mostrarNotificacionRevision();
                } else if (result.message && result.message.includes("No se puede asignar comisión")) {
                    mostrarNotificacionError("No se puede asignar comisión: El VIN no está en estatus PENDIENTE.");
                } else {
                    mostrarNotificacionError(result.message || 'Error al enviar la comisión.');
                }
            }
        } catch (error) {
            console.error('❌ Error completo:', error);
            mostrarNotificacionError('Error de conexión: ' + error.message);
        }
    });

    // ✅ OPCIONAL: Feedback visual en tiempo real cuando cambian los inputs/selects
    // ✅ SINCRONIZACIÓN INPUTS Y SELECTS - Limpiar select si input está vacío
    const selectConceptoPorcentaje = document.querySelector('.conceptoPorcentaje');
    const selectConceptoImporte = document.querySelector('.conceptoImporte');

    // === MANEJO DEL INPUT PORCENTAJE ===
    if (inputPorcentaje && selectConceptoPorcentaje) {
        // Cuando cambia el input
        inputPorcentaje.addEventListener('input', function () {
            const valorTexto = this.value.trim();
            const valor = parseFloat(valorTexto);

            // Si está vacío o es 0, limpiar y deshabilitar
            if (valorTexto === '' || isNaN(valor) || valor === 0) {
                selectConceptoPorcentaje.value = '';
                selectConceptoPorcentaje.disabled = true;
                selectConceptoPorcentaje.style.borderColor = '';
                selectConceptoPorcentaje.style.backgroundColor = '#f5f5f5';
            } else {
                // Si tiene valor válido, habilitar el select
                selectConceptoPorcentaje.disabled = false;
                selectConceptoPorcentaje.style.backgroundColor = '';

                if (!selectConceptoPorcentaje.value) {
                    selectConceptoPorcentaje.style.borderColor = '#ffc107'; // Amarillo
                }
            }
        });

        // Cuando intenta cambiar el select
        selectConceptoPorcentaje.addEventListener('mousedown', function (e) {
            const valorTexto = inputPorcentaje.value.trim();
            const valor = parseFloat(valorTexto);

            if (valorTexto === '' || isNaN(valor) || valor === 0) {
                e.preventDefault();
                mostrarNotificacionError('⚠️ Debe ingresar un valor en Porcentaje antes de seleccionar un concepto.');
            }
        });

        selectConceptoPorcentaje.addEventListener('change', function () {
            if (this.value) {
                this.style.borderColor = '#28a745'; // Verde
            } else {
                this.style.borderColor = '';
            }
        });

        // Inicializar estado
        const valorInicialTexto = inputPorcentaje.value.trim();
        const valorInicial = parseFloat(valorInicialTexto);
        if (valorInicialTexto === '' || isNaN(valorInicial) || valorInicial === 0) {
            selectConceptoPorcentaje.disabled = true;
            selectConceptoPorcentaje.value = '';
            selectConceptoPorcentaje.style.backgroundColor = '#f5f5f5';
        }
    }

    // === MANEJO DEL INPUT IMPORTE ===
    if (inputImporte && selectConceptoImporte) {
        // Cuando cambia el input
        inputImporte.addEventListener('input', function () {
            const valorTexto = this.value.trim();
            const valor = parseFloat(valorTexto);

            // Si está vacío o es 0, limpiar y deshabilitar
            if (valorTexto === '' || isNaN(valor) || valor === 0) {
                selectConceptoImporte.value = '';
                selectConceptoImporte.disabled = true;
                selectConceptoImporte.style.borderColor = '';
                selectConceptoImporte.style.backgroundColor = '#f5f5f5';
            } else {
                // Si tiene valor válido, habilitar el select
                selectConceptoImporte.disabled = false;
                selectConceptoImporte.style.backgroundColor = '';

                if (!selectConceptoImporte.value) {
                    selectConceptoImporte.style.borderColor = '#ffc107'; // Amarillo
                }
            }
        });

        // Cuando intenta cambiar el select
        selectConceptoImporte.addEventListener('mousedown', function (e) {
            const valorTexto = inputImporte.value.trim();
            const valor = parseFloat(valorTexto);

            if (valorTexto === '' || isNaN(valor) || valor === 0) {
                e.preventDefault();
                mostrarNotificacionError('⚠️ Debe ingresar un valor en Importe antes de seleccionar un concepto.');
            }
        });

        selectConceptoImporte.addEventListener('change', function () {
            if (this.value) {
                this.style.borderColor = '#28a745'; // Verde
            } else {
                this.style.borderColor = '';
            }
        });

        // Inicializar estado
        const valorInicialTexto = inputImporte.value.trim();
        const valorInicial = parseFloat(valorInicialTexto);
        if (valorInicialTexto === '' || isNaN(valorInicial) || valorInicial === 0) {
            selectConceptoImporte.disabled = true;
            selectConceptoImporte.value = '';
            selectConceptoImporte.style.backgroundColor = '#f5f5f5';
        }
    }

    // Función para mostrar notificación de éxito
    function mostrarNotificacionExito() {
        const noti = document.getElementById('notificacion-exito');
        noti.classList.add('visible');

        setTimeout(() => {
            noti.classList.remove('visible');
        }, 3000);
    }

    // Función para mostrar notificación de revisión
    function mostrarNotificacionRevision() {
        const notificacion = document.getElementById('notificacion-revision');
        notificacion.classList.add('visible');

        setTimeout(() => {
            notificacion.classList.remove('visible');
        }, 5000);
    }

    // Función para mostrar notificación de error
    function mostrarNotificacionError(mensaje) {
        const notificacion = document.createElement('div');
        notificacion.className = 'notificacion-error';
        notificacion.innerHTML = `<span>❌</span> ${mensaje}`;
        document.body.appendChild(notificacion);

        setTimeout(() => notificacion.classList.add('visible'), 100);

        setTimeout(() => {
            notificacion.classList.remove('visible');
            setTimeout(() => notificacion.remove(), 300);
        }, 5000);
    }
});