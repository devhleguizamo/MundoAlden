// Variables globales para totales y ajuste por checkboxes
let totalGastoGlobal = 0, totalPrecioGlobal = 0, totalCostoGlobal = 0;
let ajusteGastos = 0;

// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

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

            // Llenar ambas tablas
            llenarTabla(data.encabezados, data.registros, "tablaComisiones", true);
            llenarTabla(data.encabezadosInfo, data.registrosInfo, "tablaComisionesInformativo", false);

            // Extras de encabezado
            document.querySelector('.ctl').textContent = data.catalogo || '';
            document.querySelector('.cln').textContent = data.cliente || '';
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ==== FUNCIÓN PARA LLENAR UNA TABLA GENÉRICA ====
function llenarTabla(encabezados, registros, tablaId, calcularTotales = false) {
    const tabla = document.getElementById(tablaId);
    tabla.innerHTML = '';

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceGASTO = encabezados.findIndex(enc => enc.toUpperCase() === 'GASTO');
    const indicePRECIO = encabezados.findIndex(enc => enc.toUpperCase() === 'PRECIO');
    const indiceCOSTO = encabezados.findIndex(enc => enc.toUpperCase() === 'COSTO');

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

            // ✅ Checkbox para tabla informativa
            if (tablaId === "tablaComisionesInformativo") {
                const tdCheck = document.createElement('td');
                const check = document.createElement('input');
                check.type = "checkbox";
                check.dataset.gasto = parseFloat(registro[indiceGASTO]) || 0;
                check.addEventListener("change", function () {
                    const gasto = parseFloat(this.dataset.gasto) || 0;
                    if (this.checked) ajusteGastos += gasto;
                    else ajusteGastos -= gasto;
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

                if (calcularTotales) {
                    const numValor = parseFloat(valor) || 0;
                    if (index === indiceGASTO) totalGasto += numValor;
                    if (index === indicePRECIO) totalPrecio += numValor;
                    if (index === indiceCOSTO) totalCosto += numValor;
                }

                const td = document.createElement('td');
                td.textContent = valor || '';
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

    // Función para calcular la comisión
    btnCalcular.addEventListener('click', () => {
        const utilidadTexto = utilidadElem.textContent.replace('$', '').replace(/,/g, '');
        const utilidad = parseFloat(utilidadTexto) || 0;

        const porcentaje = parseFloat(inputPorcentaje.value) || 0;
        const importe = parseFloat(inputImporte.value) || 0;

        const resultado = utilidad * (porcentaje / 100) + importe;

        if (!isNaN(resultado) && resultado > 0) {
            calcElem.textContent = `$${resultado.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
            btnAceptar.disabled = false;
        } else {
            calcElem.textContent = '';
            btnAceptar.disabled = true;
        }
    });

    // Función para enviar la comisión
    document.querySelector('.aceptar').addEventListener('click', async () => {
        const comisionista = window.comisionista || '';
        const vin = document.querySelector('.vin').textContent.trim();
        const comisionTexto = document.querySelector('.calc').textContent.replace('$', '').replace(/,/g, '');
        const comision = parseInt(comisionTexto) || 0;
        const fecha = new Date().toISOString();
        // ✅ CORRECCIÓN: Capturar valores de los inputs en lugar de elementos de texto
        const importe = parseFloat(inputImporte.value) || 0;
        const porcentaje = parseFloat(inputPorcentaje.value) || 0;


        // ✅ Tomamos marca y sucursal del objeto global
        const marca = window.marca || '';
        const sucursal = window.sucursal || '';

        const formData = new URLSearchParams();
        formData.append("Comisionista", comisionista);
        formData.append("VIN", vin);
        formData.append("Comision", comision);
        formData.append("Fecha", fecha);
        formData.append("Importe", importe);
        formData.append("Porcentaje", porcentaje);

        // ✅ Agregamos marca y sucursal
        formData.append("Marca", marca);
        formData.append("Sucursal", sucursal);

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
                mostrarNotificacionExito(); // Éxito: Comisión registrada
            } else {
                if (result.message.includes("Ya existe una comisión en revisión o aprobada")) {
                    mostrarNotificacionRevision(); // Notificación para PENDIENTE/ACEPTO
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
        }, 3000); // Oculta después de 3 segundos
    }

    // Función para mostrar notificación de revisión
    function mostrarNotificacionRevision() {
        const notificacion = document.getElementById('notificacion-revision');
        notificacion.classList.add('visible');

        setTimeout(() => {
            notificacion.classList.remove('visible');
        }, 5000); // Oculta después de 5 segundos
    }

    // Función para mostrar notificación de error
    function mostrarNotificacionError(mensaje) {
        const notificacion = document.createElement('div');
        notificacion.className = 'notificacion-error';
        notificacion.innerHTML = `<span>❌</span> ${mensaje}`;
        document.body.appendChild(notificacion);

        // Mostrar notificación
        setTimeout(() => notificacion.classList.add('visible'), 100);

        // Ocultar después de 5 segundos
        setTimeout(() => {
            notificacion.classList.remove('visible');
            setTimeout(() => notificacion.remove(), 300);
        }, 5000);
    }
});
