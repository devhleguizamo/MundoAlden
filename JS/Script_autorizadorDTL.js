// Variables globales para registros aplicados
let registrosAplicados = [];

// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    // Obtener parámetros de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const vin = urlParams.get('vin') || '';
    const vendedor = urlParams.get('vendedor') || '';
    const movimiento = urlParams.get('movimiento') || '';
    const folio = urlParams.get('folio') || '';
    const concepto = urlParams.get('concepto') || '';

    // ✅ Asignar folio a window.folio
    window.folio = folio;

    // Datos que enviarás al servidor (incluyendo todos los parámetros)
    const requestData = {
        vin: vin,
        marca: window.marca,
        sucursal: window.sucursal,
        vendedor: vendedor,
        movimiento: movimiento,
        folio: folio,
        concepto: concepto,
        nombre: window.user // También incluir el nombre del usuario si es necesario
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

            // ✅ Almacenar registros ya aplicados para verificación
            registrosAplicados = data.registrosAplicados || [];

            // ✅ Llenar la tabla principal
            llenarTabla(data);

            // ✅ Llenar la tabla informativa con checkboxes
            llenarTablaInformativa(data.encabezadosInfo, data.registrosInfo);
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
function estaRegistroAplicado(vin, folio) {
    return registrosAplicados.some(registro =>
        registro.VIN === vin && registro.FOLIO === folio
    );
}

// ==== FUNCIÓN PARA LLENAR LA TABLA PRINCIPAL ====
function llenarTabla(data) {
    const encabezados = data.encabezados;
    const registros = data.registros;

    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = ''; // Limpiar tabla completamente

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceFOLIO = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceGASTO = encabezados.findIndex(enc => enc.toUpperCase() === 'GASTO');
    const indicePRECIO = encabezados.findIndex(enc => enc.toUpperCase() === 'PRECIO');
    const indiceCOSTO = encabezados.findIndex(enc => enc.toUpperCase() === 'COSTO');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        return;
    }

    let totalGasto = 0, totalPrecio = 0, totalCosto = 0;

    // === colgroup dinámico ===
    const colgroup = document.createElement('colgroup');
    encabezados.forEach((_, index) => {
        if (index === indiceVIN) return;
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });
    tabla.appendChild(colgroup);

    // === encabezados de tabla ===
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach((encabezado, index) => {
        if (index === indiceVIN) return;
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });
    thead.appendChild(trHead);

    // === cuerpo de tabla ===
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length - 1;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach((registro, filaIndex) => {
            const tr = document.createElement('tr');

            registro.forEach((valor, index) => {
                if (index === indiceVIN) {
                    if (filaIndex === 0) {
                        document.querySelector('.vin').textContent = valor || '';
                    }
                    return;
                }

                const numValor = parseFloat(valor) || 0;
                if (index === indiceGASTO) totalGasto += numValor;
                if (index === indicePRECIO) totalPrecio += numValor;
                if (index === indiceCOSTO) totalCosto += numValor;

                const td = document.createElement('td');
                // Formato monetario solo para las columnas de dinero
                if ([indiceGASTO, indicePRECIO, indiceCOSTO].includes(index)) {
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

    // === totales ===
    const utilidad = totalPrecio - totalCosto - totalGasto;

    document.querySelector('.gasto').textContent = `$${totalGasto.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.precio').textContent = `$${totalPrecio.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.costo').textContent = `$${totalCosto.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    document.querySelector('.utilidad').textContent = `$${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;

    // === extras desde DatosEncabezado ===
    document.querySelector('.ctl').textContent = data.catalogo || '';
    document.querySelector('.cln').textContent = data.cliente || '';

    // === ahora sí consultamos la comisión por VIN ===
    const vinActual = document.querySelector(".vin").textContent.trim();
    if (vinActual) {
        consultarComision(vinActual); // Muestra la comisión existente o mensaje si no hay
    }
}

// ==== FUNCIÓN PARA LLENAR LA TABLA INFORMATIVA CON CHECKBOXES ====
function llenarTablaInformativa(encabezados, registros) {
    const tabla = document.getElementById('tablaComisionesInformativo');
    tabla.innerHTML = '';

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceGASTO = encabezados.findIndex(enc => enc.toUpperCase() === 'GASTO');
    const indicePRECIO = encabezados.findIndex(enc => enc.toUpperCase() === 'PRECIO');
    const indiceCOSTO = encabezados.findIndex(enc => enc.toUpperCase() === 'COSTO');
    const indiceFOLIO = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');

    // === colgroup dinámico ===
    const colgroup = document.createElement('colgroup');
    colgroup.appendChild(document.createElement('col')); // checkbox
    encabezados.forEach((_, index) => {
        if (index === indiceVIN) return;
        colgroup.appendChild(document.createElement('col'));
    });
    tabla.appendChild(colgroup);

    // === encabezados ===
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    const thCheck = document.createElement('th');
    thCheck.textContent = "Aplicar";
    trHead.appendChild(thCheck);
    encabezados.forEach((encabezado, index) => {
        if (index === indiceVIN) return;
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });
    thead.appendChild(trHead);

    // === cuerpo ===
    const tbody = document.createElement('tbody');
    tbody.id = 'tablaComisionesInformativo-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length;
        td.textContent = 'No se encontraron registros informativos';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach((registro) => {
            const tr = document.createElement('tr');

            // Checkbox
            const tdCheck = document.createElement('td');
            const check = document.createElement('input');
            check.type = "checkbox";
            check.dataset.gasto = parseFloat(registro[indiceGASTO]) || 0;

            const vinActual = registro[indiceVIN] || '';
            const folioActual = registro[indiceFOLIO] || '';
            const yaAplicado = estaRegistroAplicado(vinActual, folioActual);

            if (yaAplicado) {
                check.checked = true;
                tr.style.backgroundColor = '#d6f7d6';
                tr.style.border = '2px solid #4caf50';
                tr.style.fontWeight = 'bold';
                check.style.accentColor = '#4caf50';
            } else {
                check.disabled = true;
                check.title = "No disponible para aplicar";
            }

            tdCheck.appendChild(check);
            tr.appendChild(tdCheck);

            // resto de columnas
            registro.forEach((valor, index) => {
                if (index === indiceVIN) return;
                const td = document.createElement('td');
                if ([indiceGASTO, indicePRECIO, indiceCOSTO].includes(index)) {
                    const numValor = parseFloat(valor) || 0;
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
}


// ==== FUNCIONES AUXILIARES ====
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

// ==== FUNCIÓN PARA CONSULTAR COMISIÓN ====
function consultarComision(vin) {
    const calcElement = document.querySelector(".calc");
    const estatusMsgContainer = document.querySelector(".estatus_msg"); // contenedor solo para mensajes
    const btnAceptar = document.querySelector(".aceptar");
    const btnRechazar = document.querySelector(".rechazar");

    // Función para ocultar y deshabilitar botones
    const deshabilitarBotones = () => {
        if (btnAceptar) {
            btnAceptar.style.display = 'none';
            btnAceptar.disabled = true;
        }
        if (btnRechazar) {
            btnRechazar.style.display = 'none';
            btnRechazar.disabled = true;
        }
    };

    // Limpiar contenido previo
    if (calcElement) calcElement.textContent = '';
    if (estatusMsgContainer) estatusMsgContainer.innerHTML = '';
    deshabilitarBotones();

    if (!vin) {
        if (calcElement) calcElement.textContent = 'VIN no disponible';
        return;
    }

    if (calcElement) calcElement.textContent = 'Consultando comisión...';

    fetch(`/Comisiones/ComisionPorVIN?vin=${encodeURIComponent(vin)}&folio=${encodeURIComponent(window.folio)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`)
        .then(response => {
            if (!response.ok) throw new Error(`HTTP error ${response.status}`);
            return response.json();
        })
        .then(data => {
            // Mostrar comisión
            if (calcElement) {
                calcElement.textContent = data.encontrado && data.comision ? data.comision : 'No hay comisión emitida';
            }

            const estatusAut = (data.estatusAut || '').toUpperCase().trim();
            const estatus = (data.estatus || '').toUpperCase().trim();

            // Depuración
            console.log("estatus:", estatus, "estatusAut:", estatusAut);

            // 1️⃣ Comisión autorizada
            if (estatusAut === "AUTORIZADA") {
                if (estatusMsgContainer) {
                    estatusMsgContainer.innerHTML = `
                        <div class="estado-autorizado">
                            <img src="https://img.icons8.com/color/48/checked--v1.png" alt="Autorizado">
                            <span>Comisión Autorizada.</span>
                        </div>
                    `;
                }
                deshabilitarBotones();
            }
            // 2️⃣ Comisión en revisión
            else if (estatus === "RECHAZO" && estatusAut === "RECHAZADO") {
                if (estatusMsgContainer) {
                    estatusMsgContainer.innerHTML = `
                        <div class="estado-rechazado">
                            <img src="https://img.icons8.com/fluency/48/info.png" alt="Rechazado">
                            <span>Comisión en Revisión</span>
                        </div>
                    `;
                }
                deshabilitarBotones();
            }
            // 3️⃣ Botones para autorizar/rechazar
            else if (estatus === "PEND-AUTORIZAR") {
                if (btnAceptar) { btnAceptar.style.display = 'inline-block'; btnAceptar.disabled = false; }
                if (btnRechazar) { btnRechazar.style.display = 'inline-block'; btnRechazar.disabled = false; }
            }
            // 4️⃣ Cualquier otro caso: ocultar botones
            else {
                deshabilitarBotones();
            }
        })
        .catch(error => {
            console.error('Error al consultar comisión:', error);
            if (calcElement) calcElement.textContent = 'Error al consultar comisión';
            deshabilitarBotones();
        });
}










// ==== EVENT LISTENERS PARA BOTONES DE ACEPTAR/RECHAZAR ====
document.addEventListener("DOMContentLoaded", function () {
    const btnAceptar = document.querySelector(".estatus_btn .aceptar");
    const btnRechazar = document.querySelector(".estatus_btn .rechazar");
    const botones = document.querySelectorAll(".estatus_btn button");

    function desactivarBotones() {
        botones.forEach(b => b.disabled = true);
    }

    btnAceptar.addEventListener("click", function () {
        const vin = document.querySelector(".vin").textContent.trim();
        const fechaActual = new Date().toISOString();
        const autorizador = 'HUGO LEGUIZAMO RIVERA';

        // Desactivar botones inmediatamente al hacer clic
        desactivarBotones();

        fetch("/Comisiones/ActualizarComision2", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                vin: vin,
                fecha: fechaActual,
                estatus: "ACEPTO",
                autorizador: autorizador,
                estatusAut: "AUTORIZADA",
                fechaAut: fechaActual,
                marca: window.marca,
                sucursal: window.sucursal,
                folio: window.folio
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionExito();
                } else {
                    alert("Error: " + data.message);
                    botones.forEach(b => b.disabled = false); // reactivar en error
                }
            })
            .catch(error => {
                console.error("Error al aceptar comisión:", error);
                alert("Error al procesar la solicitud");
                botones.forEach(b => b.disabled = false); // reactivar en error
            });
    });

    btnRechazar.addEventListener("click", function () {
        const vin = document.querySelector(".vin").textContent.trim();
        const fechaActual = new Date().toISOString();
        const autorizador = 'HUGO LEGUIZAMO RIVERA';

        // Desactivar botones inmediatamente al hacer clic
        desactivarBotones();

        // 🔹 Obtener los folios de los checks marcados
        const foliosSeleccionados = [];
        const tablaInformativa = document.querySelectorAll("#tablaComisionesInformativo tbody tr");
        tablaInformativa.forEach(tr => {
            const check = tr.querySelector("td input[type='checkbox']");
            if (check && check.checked) {
                // El folio está en la quinta columna (índice 4)
                const tdFolio = tr.children[4];
                if (tdFolio) {
                    foliosSeleccionados.push(tdFolio.textContent.trim());
                }
            }
        });

        fetch("/Comisiones/ActualizarComision2", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                vin: vin,
                fecha: fechaActual,
                estatus: "RECHAZO",
                autorizador: autorizador,
                estatusAut: "RECHAZADO",
                fechaAut: fechaActual,
                marca: window.marca,
                sucursal: window.sucursal,
                folio: window.folio,
                foliosInformativos: foliosSeleccionados // 🔹 enviar los folios marcados
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionRevision();
                } else {
                    alert("Error: " + data.message);
                    botones.forEach(b => b.disabled = false); // reactivar en error
                }
            })
            .catch(error => {
                console.error("Error al rechazar comisión:", error);
                alert("Error al procesar la solicitud");
                botones.forEach(b => b.disabled = false); // reactivar en error
            });
    });

});

// ==== FUNCIONES PARA MOSTRAR NOTIFICACIONES ====
function mostrarNotificacionExito() {
    const noti = document.getElementById('notificacion-exito');
    if (noti) {
        noti.classList.add('visible');

        setTimeout(() => {
            noti.classList.remove('visible');
        }, 3000); // Oculta después de 3 segundos
    }
}

function mostrarNotificacionRevision() {
    const notificacion = document.createElement('div');
    notificacion.id = 'notificacion-revision';
    notificacion.innerHTML = '<span>ℹ️</span> ¡Comisión rechazada con éxito!';
    document.body.appendChild(notificacion);

    // Mostrar notificación
    setTimeout(() => notificacion.classList.add('visible'), 100);

    // Ocultar después de 5 segundos
    setTimeout(() => {
        notificacion.classList.remove('visible');
        setTimeout(() => notificacion.remove(), 300);
    }, 5000);
}