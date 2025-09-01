// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);



// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    mostrarCargando();

    // Datos que enviarás al servidor (incluyendo el VIN)
    const requestData = {
        vin: vin,  // Usas la variable global `vin` que ya obtuviste de la URL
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
    const btnAceptar = document.querySelector(".estatus_btn .aceptar");
    const btnRechazar = document.querySelector(".estatus_btn .rechazar");

    const iconoRechazo = '<img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAACXBIWXMAAAsTAAALEwEAmpwYAAAEmUlEQVR4nO2ZXW8UVRjHn5KgBaRNSaEzLWgwfgDNziyVmGBIDL4y09R6652htIC8pDOU6GKUGI0RvdyZqgk12lD4BJp0phLSi0ZgZ8rF1tKe2c6MuA2cabptLzSPmbbQnVmT3aXbWYj9JSeb7OZ/5vmf5zznZRZggw02WDuINbFhbx+ne2d4zRvgNDrGa9ThdLrAaXSe070Mp3m3ON27zGneCU6jPCBugmoT0+dYXvcucJp3h9c9LKcta+hHrb/mWiIPPD4yU8fr9Bt/dMsNvLDRRV6jX744PLuT12h/JIY4nXatPfBQ0zx7OTOUjyYDGh0JBZDjNW+Q1+kRvx74oTnmwBDWtl7HLS9dyzX738V02r1cBwWZu/twag3PHoAoiP1yr57TqM7pNO1nJDZqby1Vu/9adjs/RDt5zbP4IeqEauMNeFLgde+TguLW77dXpPO3bXxWdDDW5uJBwcZDbS52CA62+0tmJfqP6/f3cjqd4TRvNt9AXKMdlegfBAd/FB3EcOu4h/WwDsRGcfMrv9GGSg2Qn4FGwUanwICJT0FE7OhP17GKdawhOVH+oIk2fuUHLDiYfRC8YOPfEBENyYl6ViUjrGohq1hflyVuy+Bu0cHFvMCXM2HjHEQEqxB9KXjVQkYl843JKbZksejgx6GpYwk2nhcdzEJEMAoZf2Bg2YR1oSRhAnGTaOOdkIEj/m/vuLgXIoJVre58A6xiTZRU4G0O8qHgc4ezuB0ipumSu41RSS7fRJNqxYsKBRs/zDcg2HgZqgSrkKuhaXS6qEi0cTBgwMGjUCUYlXQGDZCfi4pEB2/lGzjs4j6oEs190y8H6kAlqaIi0cHpfANtf2Hpy1eFaUxOsYEMKJZdVCQ4OJ9v4P1JrIUq8dwPk7UhAwtFRYKDC4+LATZpbw3VQK6oKHz+6biLDFSJFiWzO2SAFBWJNpqBGvgTW+ExKWJGJTeKikQHB0IbWSdUCTZJTpS9jAoOng4YsPEKVAlWJVeCy+jU8aIi0cV4yMDcay5ug4jZ0Z+u81ed0D4QK0ksOjgeqAMXuyAidn1Hnvc/mxSrKxi89UfJtzXBxs9Cx4k0RASjkiybJOcZlWSCp1HSW3In/u4b2NBs1CEimNUTqJu/ge3pI81ldSQ6eHHFwOhbBBsgIliV/LMaOMmuGPi87I78tw+ijd2vz2AdRMQL36afDs37pUzsUieaKvQIrAE51QAfjG6GdbvIW2ED/vzvr8wTelLvgWziajNmQTJm4NzNylw1EWuYZKad6SMdrGIdalKmDvpLZ/P303sq0j+cNd8NGvBbKgFPDPLYm8Hgx1yQTAskoxMS6dJrJWE+A5J5DCRjHGRDB2l0Xd72FSIZrz4MXjKyoWzMg2QMLgXWc7sVem+0wMnrWyAxWQu9t1noMfaDbBwFybwKkpkLaCVjpKwBeGR6zPjK3HcLp9Iam2RGsNv7oyqZl+Ds7ztBMr8A2VisQPDzIJkXo8nAfxmSjXMgmxOPELiv+RTOmFW7MIX3hxjIqeMgmQMgmzdBNjNLo7vUDBskwwDJ+Alk8xTIxvr/D7bBBv8T/gURzyX9pPKXJwAAAABJRU5ErkJggg==" alt="process--v1">';
    const iconoAcepto = '<img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAACXBIWXMAAAsTAAALEwEAmpwYAAADK0lEQVR4nO2Z20tUURTGd2rQ9SW0xx6S0gokiDLGvcenblA9VfTSexe72n/UlV69UCmoEJI0ouSMZy9DIVGcs/aUhaOGETvWnJmYQWeas885M0eYBQvmes7vW/tb+zLDWC2cWB1k2k2ysMVqTUCVY9uPQH5sS+htLyAC9kku8YkA9ebA+ym9663U9X1O0mN6jd7jEh9zmWxjYYiIpfYLUE85oCVA6VyyHmvLzP+MkJggwZ1xe1/FwTuHdINTbfxeAOVGQDY5YCpq4UO6Zu76awPsUHqQDa8PsMP+w0vVKqSa2ArGRIDICZFqnE/j0Sz8LPVMepB99VVE1FJXOaiVUiDeElf6P1yx8xufRsIXeC7VLQ74Ozh4lckoJP/0jl7Tvo6AU/ng4UWeiHejl9Ef+AQeERJ/BgF6Om6XslOa+s0TPM0M/2tY0zw2vqh39EjdPDZf6nOx61rXGwugRSdIeJadnUqJ4IAPjODPTS7t5aCU3/CtsYUCeNZjZZ4XsxOtE0aLXRRUd9CVZwTfa+mW2ELp70p85FoAB5wKBTxkBMTdwctkW2jgIWulmdTxijXvmXhSNw7PZnaidb2F4Cbwwm0zc1CvjeETtm7og6L7IRN4kbGRelm2ACHVpKmAxqHZovDMFB6czZ6bETCePhv6Nlsml2QpY2tKZZcvQKpfxgL6i9uHrOVBwJobAeumN2oanisqoGlkrjIChFRoeqP2hK139m+2Eb1G71XEQsLjBo5AqdpkGcqDI3O6fdoDPGQy5kbAK4838z25xBdlC6BDdrWBxWYL3StbQMeXbyeqDgyF6fpww0F9DlH1J1zBh81GHOz7RgcaL9Opj9W3Ty0u7mEmISDVVW0BXKo7zDToQC0AP1Wv+viRaV3HvERkxm7mEn9UvvK4zCHpz8+KHRIvCcCNygnADWHZF5ifwQFvVkYEbkQl3vAV/p8IaV8M0k5c4rKYSZ1nQUa2J8aCaFjul+fLmZ24VHdpjvZedZUUlrrtebYxCVpgaJU0OkNntuyprrPz87tZGCJiqRbaMXLA57R356CWOKh0Npec9QSf0cjRPzHV5q1FLZgTfwH6FFJQp3HE8AAAAABJRU5ErkJggg==" alt="time--v1">';

    if (vin) {
        fetch(`/Comisiones/ComisionPorVIN?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(marca)}&sucursal=${encodeURIComponent(sucursal)}`)

            .then(response => response.json())
            .then(data => {
                if (data.encontrado) {
                    const estatus = data.estatus?.toUpperCase();

                    if (estatus === "PENDIENTE") {
                        calcElement.innerHTML = `${data.comision}`;
                        btnAceptar.disabled = false;
                        btnRechazar.disabled = false;
                    } else if (estatus === "PEND-AUTORIZAR") {
                        calcElement.innerHTML = `${iconoAcepto} ¡Pendiente por autorizar!`;
                        btnAceptar.disabled = true;
                        btnRechazar.disabled = true;
                    } else if (estatus === "RECHAZO") {
                        calcElement.innerHTML = `${iconoRechazo} ¡Comisión enviada a revisión!`;
                        btnAceptar.disabled = true;
                        btnRechazar.disabled = true;
                    } else {
                        calcElement.textContent = `Estatus desconocido: ${estatus}`;
                        btnAceptar.disabled = true;
                        btnRechazar.disabled = true;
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

        fetch("/Comisiones/ActualizarComision", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                vin: vin,
                fecha: fechaActual,
                estatus: "PEND-AUTORIZAR",
                marca: window.marca,
                sucursal: window.sucursal
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionExito();
                    desactivarBotones();
                } else {
                    alert("Error: " + data.message);
                }
            })
            .catch(error => {
                console.error("Error al aceptar comisión:", error);
            });
    });

    btnRechazar.addEventListener("click", function () {
        const vin = document.querySelector(".vin").textContent.trim();
        const fechaActual = new Date().toISOString();

        fetch("/Comisiones/ActualizarComision", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                vin: vin,
                fecha: fechaActual,
                estatus: "RECHAZO",
                marca: window.marca,
                sucursal: window.sucursal
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionRevision();
                    desactivarBotones();
                } else {
                    alert("Error: " + data.message);
                }
            })
            .catch(error => {
                console.error("Error al rechazar comisión:", error);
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