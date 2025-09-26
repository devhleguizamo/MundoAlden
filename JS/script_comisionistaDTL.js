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
function actualizarEstadoControles() {
    const puedeCalcular = validarCalculoComision();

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
    } else {
        // Deshabilitar controles
        if (btnCalcular) btnCalcular.disabled = true;
        if (btnAceptar) btnAceptar.disabled = true;
        if (inputPorcentaje) inputPorcentaje.disabled = true;
        if (inputImporte) inputImporte.disabled = true;

        // Limpiar el campo de cálculo
        const calcElem = document.querySelector('.calc');
        if (calcElem) calcElem.textContent = '';

        // Mostrar mensaje informativo
        mostrarMensajeValidacion();
    }
}

// ==== FUNCIÓN PARA MOSTRAR MENSAJE DE VALIDACIÓN ====
function mostrarMensajeValidacion() {
    const saldoNumerico = parseFloat(String(saldoGlobal).replace(/\$|,/g, '')) || 0;
    const situacionTexto = String(situacionGlobal).toLowerCase().trim();

    let mensaje = '';

    if (saldoNumerico !== 0 && situacionTexto !== "entregada") {
        mensaje = 'No se puede calcular comisión: El saldo debe ser $0.00 y la situación debe ser "Entregada".';
    } else if (saldoNumerico !== 0) {
        mensaje = 'No se puede calcular comisión: El saldo debe ser $0.00.';
    } else if (situacionTexto !== "entregada") {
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

// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    const requestData = {
        vin: vin,
        marca: window.marca,
        sucursal: window.sucursal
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

            // Almacenar registros ya aplicados para verificación
            registrosAplicados = data.registrosAplicados || [];

            // Llenar ambas tablas
            llenarTabla(data.encabezados, data.registros, "tablaComisiones", true);
            llenarTabla(data.encabezadosInfo, data.registrosInfo, "tablaComisionesInformativo", false);

            // Extras de encabezado
            document.querySelector('.ctl').textContent = data.catalogo || '';
            document.querySelector('.cln').textContent = data.cliente || '';

            // 🔹 Nuevos datos globales
            saldoGlobal = data.saldo || '';
            situacionGlobal = data.situacion || '';

            // Pintar en el HTML
            document.querySelector('.sld').textContent = saldoGlobal;
            document.querySelector('.stn').textContent = situacionGlobal;

            // ✅ VALIDAR ESTADO DE CONTROLES DESPUÉS DE CARGAR DATOS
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
function llenarTabla(encabezados, registros, tablaId, calcularTotales = false) {
    const tabla = document.getElementById(tablaId);
    tabla.innerHTML = '';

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
        colgroup.appendChild(document.createElement('col')); // columna para checkbox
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

            // ✅ Checkbox para tabla informativa con verificación de registros aplicados
            if (tablaId === "tablaComisionesInformativo") {
                const tdCheck = document.createElement('td');
                const check = document.createElement('input');
                check.type = "checkbox";
                check.dataset.gasto = parseFloat(registro[indiceGASTO]) || 0;

                // ✅ NUEVA FUNCIONALIDAD: Verificar si el registro ya está aplicado
                const vinActual = registro[indiceVIN] || '';
                const folioActual = registro[indiceFOLIO] || '';
                const renglonActual = registro[indiceRENGLON] || '';
                const yaAplicado = estaRegistroAplicado(vinActual, folioActual, renglonActual);

                if (yaAplicado) {
                    check.checked = true;
                    //check.disabled = true; // Opcional: deshabilitar si ya está aplicado

                    // Estilos para la fila
                    tr.style.backgroundColor = '#d6f7d6'; // Verde claro
                    tr.style.border = '2px solid #4caf50'; // Borde verde
                    tr.style.fontWeight = 'bold'; // Texto ligeramente más grueso

                    // Estilo del checkbox
                    check.style.accentColor = '#4caf50'; // Cambia el color del check a verde

                    // Agregar al ajuste de gastos si ya está aplicado
                    const gastoNum = parseFloat(String(registro[indiceGASTO]).replace(/\$|,/g, '')) || 0;
                    ajusteGastos += gastoNum;

                    // Agregar a registros seleccionados si ya está aplicado
                    const filaObj = {
                        Movimiento: registro[indiceMOVIMIENTO] || "",
                        Folio: registro[indiceFOLIO] || "",
                        Concepto: registro[indiceCONCEPTO] || "",
                        Origen: registro[indiceORIGEN] || "",
                        Fecha: registro[indiceFECHA] || "",
                        Gasto: registro[indiceGASTO] || 0,
                        Precio: registro[indicePRECIO] || 0,
                        Costo: registro[indiceCOSTO] || 0,
                        Renglon: registro[indiceRENGLON] || "" // ← AGREGAR RENGLON
                    };
                    registrosSeleccionados.push(filaObj);
                }


                check.addEventListener("change", function () {
                    // Solo permitir cambios si no está ya aplicado
                    if (yaAplicado) {
                        this.checked = true; // Mantener marcado si ya está aplicado
                        return;
                    }

                    const filaObj = {
                        Movimiento: registro[indiceMOVIMIENTO] || "",
                        Folio: registro[indiceFOLIO] || "",
                        Concepto: registro[indiceCONCEPTO] || "",
                        Origen: registro[indiceORIGEN] || "",
                        Fecha: registro[indiceFECHA] || "",
                        Gasto: registro[indiceGASTO] || 0,
                        Precio: registro[indicePRECIO] || 0,
                        Costo: registro[indiceCOSTO] || 0,
                        Renglon: registro[indiceRENGLON] || "" // ← AGREGAR RENGLON
                    };

                    const gastoNum = parseFloat(String(filaObj.Gasto).replace(/\$|,/g, '')) || 0;

                    if (this.checked) {
                        ajusteGastos += gastoNum;
                        registrosSeleccionados.push(filaObj);
                    } else {
                        ajusteGastos -= gastoNum;
                        // Eliminar por coincidencia de propiedades
                        registrosSeleccionados = registrosSeleccionados.filter(r =>
                            !(r.Folio === filaObj.Folio &&
                                r.Concepto === filaObj.Concepto &&
                                r.Fecha === filaObj.Fecha &&
                                r.Movimiento === filaObj.Movimiento)
                        );
                    }

                    recalcularUtilidad();
                });

                tdCheck.appendChild(check);
                tr.appendChild(tdCheck);
            }

            registro.forEach((valor, index) => {
                if (index === indiceVIN) {
                    if (filaIndex === 0 && tablaId === "tablaComisiones") {
                        document.querySelector('.vin').textContent = valor || '';
                    }
                    return;
                }

                const td = document.createElement('td');

                // Convertir a número solo si es GASTO, PRECIO o COSTO
                if ([indiceGASTO, indicePRECIO, indiceCOSTO].includes(index)) {
                    const numValor = parseFloat(valor) || 0;

                    // Sumar a totales si corresponde
                    if (calcularTotales) {
                        if (index === indiceGASTO) totalGasto += numValor;
                        if (index === indicePRECIO) totalPrecio += numValor;
                        if (index === indiceCOSTO) totalCosto += numValor;
                    }

                    // Mostrar con formato monetario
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

// ==== recalcular utilidad dinámica ====
function recalcularUtilidad() {
    const utilidad = totalPrecioGlobal - totalCostoGlobal - totalGastoGlobal - ajusteGastos;

    document.querySelector('.gasto').textContent = `$${totalGastoGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.precio').textContent = `$${totalPrecioGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.costo').textContent = `$${totalCostoGlobal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.utilidad').textContent = `$${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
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
        // ✅ VALIDAR ANTES DE CALCULAR
        if (!validarCalculoComision()) {
            mostrarNotificacionError('No se puede calcular la comisión. Verifique el saldo y la situación.');
            return;
        }

        const utilidadTexto = utilidadElem.textContent.replace('$', '').replace(/,/g, '');
        const utilidad = parseFloat(utilidadTexto) || 0;

        const porcentaje = parseFloat(inputPorcentaje.value) || 0;
        const importe = parseFloat(inputImporte.value) || 0;

        // Manejar utilidades negativas para el cálculo de comisión
        const utilidadParaCalculo = Math.abs(utilidad); // Convertir a positiva
        const comisionBase = utilidadParaCalculo * (porcentaje / 100) + importe;
        const resultado = utilidad < 0 ? -comisionBase : comisionBase; // Aplicar signo original

        if (!isNaN(resultado) && resultado !== 0) { // Permitir tanto positivos como negativos
            calcElem.textContent = `$${resultado.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
            btnAceptar.disabled = false;
        } else {
            calcElem.textContent = '';
            btnAceptar.disabled = true;
        }
    });

    // Función para enviar la comisión (MODIFICADA CON VALIDACIÓN)
    document.querySelector('.aceptar').addEventListener('click', async () => {
        // ✅ VALIDAR ANTES DE ENVIAR
        if (!validarCalculoComision()) {
            mostrarNotificacionError('No se puede enviar la comisión. Verifique el saldo y la situación.');
            return;
        }

        const comisionista = window.comisionista || '';
        const vin = document.querySelector('.vin').textContent.trim();
        const comisionTexto = document.querySelector('.calc').textContent.replace('$', '').replace(/,/g, '');
        const comision = parseInt(comisionTexto) || 0;
        const fecha = new Date().toISOString();
        const importe = parseFloat(inputImporte.value) || 0;
        const porcentaje = parseFloat(inputPorcentaje.value) || 0;
        const marca = window.marca || '';
        const sucursal = window.sucursal || '';
        const vendedor = window.vendedor || new URLSearchParams(window.location.search).get('vendedor') || '';
        const movimiento = window.movimiento || new URLSearchParams(window.location.search).get('movimiento') || '';
        const folio = window.folio || new URLSearchParams(window.location.search).get('folio') || '';
        const concepto = window.concepto || new URLSearchParams(window.location.search).get('concepto') || '';

        // ✅ CALCULAR LA UTILIDAD ACTUAL
        const utilidadTexto = document.querySelector('.utilidad').textContent.replace('$', '').replace(/,/g, '');
        const utilidad = parseFloat(utilidadTexto) || 0;

        const formData = new URLSearchParams();
        formData.append("Comisionista", comisionista);
        formData.append("VIN", vin);
        formData.append("Comision", comision);
        formData.append("Fecha", fecha);
        formData.append("Importe", importe);
        formData.append("Porcentaje", porcentaje);
        formData.append("Marca", marca);
        formData.append("Sucursal", sucursal);
        formData.append("Vendedor", vendedor);
        formData.append("movimiento", movimiento);
        formData.append("folio", folio);
        formData.append("concepto", concepto);
        formData.append("RegistrosSeleccionados", JSON.stringify(registrosSeleccionados));
        formData.append("Utilidad", utilidad);

        try {
            const response = await fetch('/Comisiones/EnviarComision', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded'
                },
                body: formData.toString()
            });
            const result = await response.json();
            if (result.success) {
                mostrarNotificacionExito();
            } else {
                if (result.message.includes("Ya existe una comisión en revisión o aprobada")) {
                    mostrarNotificacionRevision();
                } else if (result.message.includes("No se puede asignar comisión")) {
                    mostrarNotificacionError("No se puede asignar comisión: El VIN no está en estatus PENDIENTE.");
                } else {
                    mostrarNotificacionError(result.message || 'Error al enviar la comisión.');
                }
            }
        } catch (error) {
            console.error('Error al enviar:', error);
            mostrarNotificacionError('Error de conexión: ' + error.message);
        }
    });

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