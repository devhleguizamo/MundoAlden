// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);



// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    // Datos que enviarás al servidor (incluyendo el VIN)
    const requestData = {
        vin: vin  // Usas la variable global `vin` que ya obtuviste de la URL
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

            // Pasamos todo el objeto data para que llenarTabla use encabezados, registros y extras
            llenarTabla(data);
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    // Datos que enviarás al servidor (incluyendo el VIN)
    const requestData = {
        vin: vin  // Usas la variable global `vin` que ya obtuviste de la URL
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

            // Pasamos todo el objeto data para que llenarTabla use encabezados, registros y extras
            llenarTabla(data);
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ==== FUNCIÓN PARA LLENAR LA TABLA ====
function llenarTabla(data) {
    const encabezados = data.encabezados;
    const registros = data.registros;

    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = ''; // Limpiar tabla completamente

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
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
                td.textContent = valor || '';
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
        consultarComision(vinActual);
    }
}






// Funciones auxiliares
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





function consultarComision(vin) {
    const calcElement = document.querySelector(".calc");
    const estatusBtnContainer = document.querySelector(".estatus_btn");
    const btnAceptar = document.querySelector(".estatus_btn .aceptar");
    const btnRechazar = document.querySelector(".estatus_btn .rechazar");

    if (vin) {
        fetch(`/Comisiones/ComisionPorVIN?vin=${encodeURIComponent(vin)}`)
            .then(response => response.json())
            .then(data => {
                if (data.encontrado) {
                    calcElement.textContent = data.comision; // Muestra "$123.45"

                    // Ocultar botones por defecto
                    btnAceptar.style.display = 'none';
                    btnRechazar.style.display = 'none';

                    // Verificar el estado de autorización
                    if (data.estatusAut === "AUTORIZADA") {
                        estatusBtnContainer.innerHTML = `
                            <div class="estado-autorizado">
                                <img src="https://img.icons8.com/color/48/checked--v1.png" alt="Autorizado">
                                <span>Comisión Autorizada.</span>
                            </div>
                        `;
                    }
                    else if (data.estatusAut === "RECHAZADA") {
                        estatusBtnContainer.innerHTML = `
                            <div class="estado-rechazado">
                                <img src="https://img.icons8.com/fluency/48/info.png" alt="Rechazado">
                                <span>Comisión en Revisión</span>
                            </div>
                        `;
                    }
                    else {
                        // Mostrar botones si no hay estado de autorización
                        btnAceptar.style.display = 'inline-block';
                        btnRechazar.style.display = 'inline-block';
                        btnAceptar.disabled = false;
                        btnRechazar.disabled = false;
                    }
                } else {
                    calcElement.textContent = 'No hay comisión emitida';
                    btnAceptar.disabled = true;
                    btnRechazar.disabled = true;
                }
            })
            .catch(error => {
                console.error('Error al consultar comisión:', error);
                calcElement.textContent = 'Error al consultar comisión';
                btnAceptar.disabled = true;
                btnRechazar.disabled = true;
            });
    } else {
        calcElement.textContent = 'VIN no disponible';
        btnAceptar.disabled = true;
        btnRechazar.disabled = true;
    }
}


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
        const autorizador = window.comisionista = 'HUGO LEGUIZAMO RIVERA';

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
                fechaAut: fechaActual
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionExito();
                    // No necesitamos desactivar aquí porque ya lo hicimos al inicio
                } else {
                    alert("Error: " + data.message);
                    // Reactivar botones si hubo error
                    botones.forEach(b => b.disabled = false);
                }
            })
            .catch(error => {
                console.error("Error al aceptar comisión:", error);
                // Reactivar botones si hubo error
                botones.forEach(b => b.disabled = false);
            });
    });

    btnRechazar.addEventListener("click", function () {
        const vin = document.querySelector(".vin").textContent.trim();
        const fechaActual = new Date().toISOString();
        const autorizador = window.comisionista = 'HUGO LEGUIZAMO RIVERA';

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
                estatus: "RECHAZO",
                autorizador: autorizador,
                estatusAut: "RECHAZADO",
                fechaAut: fechaActual
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionRevision();
                    // No necesitamos desactivar aquí porque ya lo hicimos al inicio
                } else {
                    alert("Error: " + data.message);
                    // Reactivar botones si hubo error
                    botones.forEach(b => b.disabled = false);
                }
            })
            .catch(error => {
                console.error("Error al rechazar comisión:", error);
                // Reactivar botones si hubo error
                botones.forEach(b => b.disabled = false);
            });
    });
});









function mostrarNotificacionExito() {
    const noti = document.getElementById('notificacion-exito');
    noti.classList.add('visible');

    setTimeout(() => {
        noti.classList.remove('visible');
    }, 3000); // Oculta después de 3 segundos
}
function mostrarNotificacionRevision() {
    const notificacion = document.createElement('div');
    notificacion.id = 'notificacion-revision';
    notificacion.innerHTML = '<span>ℹ️</span> ¡Comision rechazada con exito!';
    document.body.appendChild(notificacion);

    // Mostrar notificación
    setTimeout(() => notificacion.classList.add('visible'), 100);

    // Ocultar después de 5 segundos
    setTimeout(() => {
        notificacion.classList.remove('visible');
        setTimeout(() => notificacion.remove(), 300);
    }, 5000);
}

