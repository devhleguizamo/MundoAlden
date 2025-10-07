// Variables globales para registros aplicados
let registrosAplicados = [];
let folioGlobal = ''; // 🔹 Variable global para el folio

// Iniciar al cargar la página
document.addEventListener('DOMContentLoaded', cargarVistaDinamica);

// ==== FUNCIÓN PRINCIPAL PARA CARGAR Y MOSTRAR LA VISTA ====
function cargarVistaDinamica() {
    const folio = new URLSearchParams(window.location.search).get("folio"); // 🔹 leer de la URL
    folioGlobal = folio || ''; // 🔹 Asignar a variable global

    const requestData = {
        vin: vin,
        folio: folio,  // 🔹 incluir folio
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

            // ✅ Almacenar registros ya aplicados para verificación
            registrosAplicados = data.registrosAplicados || [];

            // Llenar la tabla principal (sin cambios)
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

// ==== FUNCIÓN PARA LLENAR LA TABLA INFORMATIVA CON CHECKBOXES ====
function llenarTablaInformativa(encabezados, registros) {
    const tabla = document.getElementById('tablaComisionesInformativo');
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

    // === colgroup dinámico ===
    const colgroup = document.createElement('colgroup');
    // Columna para checkbox
    colgroup.appendChild(document.createElement('col'));
    // Columnas para el resto (excepto VIN)
    encabezados.forEach((_, index) => {
        if (index === indiceVIN) return;
        colgroup.appendChild(document.createElement('col'));
    });
    tabla.appendChild(colgroup);

    // === encabezados ===
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');

    // Encabezado para checkbox
    const thCheck = document.createElement('th');
    thCheck.textContent = "Aplicar";
    trHead.appendChild(thCheck);

    // Resto de encabezados (excepto VIN)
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
        td.colSpan = encabezados.length; // Incluye la columna del checkbox
        td.textContent = 'No se encontraron registros informativos';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach((registro, filaIndex) => {
            const tr = document.createElement('tr');

            // ✅ Checkbox con verificación de registros aplicados
            const tdCheck = document.createElement('td');
            const check = document.createElement('input');
            check.type = "checkbox";
            check.dataset.gasto = parseFloat(registro[indiceGASTO]) || 0;

            // Verificar si el registro ya está aplicado
            const vinActual = registro[indiceVIN] || '';
            const folioActual = registro[indiceFOLIO] || '';
            const yaAplicado = estaRegistroAplicado(vinActual, folioActual);

            if (yaAplicado) {
                check.checked = true;

                // Estilos para la fila aplicada
                tr.style.backgroundColor = '#d6f7d6'; // Verde claro
                tr.style.border = '2px solid #4caf50'; // Borde verde
                tr.style.fontWeight = 'bold';

                // Estilo del checkbox
                check.style.accentColor = '#4caf50';
            } else {
                // 🚫 Bloquear si no está aplicado
                check.disabled = true;
                check.title = "No disponible para aplicar"; // opcional
            }

            // Event listener para cambios en checkbox
            check.addEventListener("change", function () {
                // Solo permitir cambios si no está ya aplicado
                if (yaAplicado) {
                    this.checked = true; // Mantener marcado si ya está aplicado
                    return;
                }

                // Aquí puedes agregar lógica adicional cuando se marque/desmarque un checkbox
                // Por ejemplo, actualizar totales, enviar datos, etc.
                console.log(`Checkbox ${this.checked ? 'marcado' : 'desmarcado'} para registro:`, {
                    VIN: vinActual,
                    FOLIO: folioActual
                });
            });

            tdCheck.appendChild(check);
            tr.appendChild(tdCheck);

            // Resto de columnas (excepto VIN)
            registro.forEach((valor, index) => {
                if (index === indiceVIN) return;

                const td = document.createElement('td');

                // Formato monetario para columnas de dinero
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

// ==== FUNCIÓN MEJORADA PARA LLENAR LA TABLA PRINCIPAL ====
function llenarTabla(data) {
    const encabezados = data.encabezados || [];
    const registros = data.registros || [];

    const tabla = document.getElementById('tablaComisiones');
    if (!tabla) return;
    tabla.innerHTML = ''; // Limpiar tabla

    // 🔹 Índices dinámicos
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

    // === Colgroup dinámico ===
    const colgroup = document.createElement('colgroup');
    encabezados.forEach((_, index) => {
        if (index === indiceVIN) return; // saltar VIN
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });
    tabla.appendChild(colgroup);

    // === Encabezados ===
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach((enc, index) => {
        if (index === indiceVIN) return; // saltar VIN
        const th = document.createElement('th');
        th.textContent = enc;
        trHead.appendChild(th);
    });
    thead.appendChild(trHead);
    tabla.appendChild(thead);

    // === Cuerpo de tabla ===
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
                // 🔹 VIN
                if (index === indiceVIN) {
                    if (filaIndex === 0) {
                        const elVin = document.querySelector('.vin');
                        if (elVin) elVin.textContent = valor || '';
                    }
                    return; // no mostrar columna VIN en tabla
                }

                // 🔹 FOLIO - 🔹 CORRECCIÓN: Actualizar folioGlobal aquí también
                if (index === indiceFOLIO && filaIndex === 0) {
                    const elFolio = document.querySelector('.folio');
                    if (elFolio) {
                        elFolio.textContent = valor || '';
                        // 🔹 Actualizar folioGlobal con el valor del folio de los datos
                        if (valor && !folioGlobal) {
                            folioGlobal = valor;
                        }
                    }
                }

                const td = document.createElement('td');
                // 🔹 Formato monetario
                if ([indiceGASTO, indicePRECIO, indiceCOSTO].includes(index)) {
                    const numValor = parseFloat(valor) || 0;
                    td.textContent = `$${numValor.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
                    if (index === indiceGASTO) totalGasto += numValor;
                    if (index === indicePRECIO) totalPrecio += numValor;
                    if (index === indiceCOSTO) totalCosto += numValor;
                } else {
                    td.textContent = valor || '';
                }

                tr.appendChild(td);
            });

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(tbody);

    // === Totales ===
    const utilidad = totalPrecio - totalCosto - totalGasto;
    const elGasto = document.querySelector('.gasto');
    const elPrecio = document.querySelector('.precio');
    const elCosto = document.querySelector('.costo');
    const elUtilidad = document.querySelector('.utilidad');

    if (elGasto) elGasto.textContent = `$${totalGasto.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    if (elPrecio) elPrecio.textContent = `$${totalPrecio.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    if (elCosto) elCosto.textContent = `$${totalCosto.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    if (elUtilidad) elUtilidad.textContent = `$${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;

    // === Datos extras ===
    const elCtl = document.querySelector('.ctl');
    const elCln = document.querySelector('.cln');
    if (elCtl) elCtl.textContent = data.catalogo || '';
    if (elCln) elCln.textContent = data.cliente || '';

    // === Consultar comisión por VIN y FOLIO ===
    const vinActual = document.querySelector('.vin')?.textContent.trim();

    // 🔹 CORRECCIÓN: Usar folioGlobal en lugar de folioActual
    if (vinActual) {
        console.log('Consultando comisión con VIN:', vinActual, 'y FOLIO:', folioGlobal); // Debug
        consultarComision(vinActual, folioGlobal);
    }
}

// Funciones auxiliares (sin cambios)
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

// 🔹 FUNCIÓN CORREGIDA PARA CONSULTAR COMISIÓN
function consultarComision(vin, folio) {
    const calcElement = document.querySelector(".calc");
    const btnAceptar = document.querySelector(".estatus_btn .aceptar");
    const btnRechazar = document.querySelector(".estatus_btn .rechazar");

    const iconoRechazo = '<img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAACXBIWXMAAAsTAAALEwEAmpwYAAAEmUlEQVR4nO2ZXW8UVRjHn5KgBaRNSaEzLWgwfgDNziyVmGBIDL4y09R6652htIC8pDOU6GKUGI0RvdyZqgk12lD4BJp0phLSi0ZgZ8rF1tKe2c6MuA2cabptLzSPmbbQnVmT3aXbWYj9JSeb7OZ/5vmfZ3ZnFmCDDTZYO4g1sWFvH6d7Z3jNG+A0OsZr1OF0usBpdJ7TvQynebc43bvIad4JTqM8IG6CahPT51he9y5wmneH1z0spy1r6Eetv+ZaIg88PjJTx+v0G390yw08v9FFXqNf/TA8u5PXaH8khjidduUZ4HTatfbAQ03z7OXMUD6aDGh0JBRAjte8QV6nR/x64IfmmANDWNt6Hbe8dC3X7H8X02n3ch0UZO7uw6k1PHsAoiD2y716TqM6p9O0n5HYqL21VO3+a9nt/BDt5DXP4oeoE6qNN+BJgde9TwqKW7/fXpHO37bxWdHBWJuLBwUbD7W52CE42O4vmZXoP67f38vpdIbTvNl8A3GNdlSi/5CLH4sOYrh13MN6WAdio7j5ld9oQ6UGyM9Ao2CjU2DAxKcgInb0p+tYxTpWkZwof9BEG7/yAxYczD4IXrDxb4iIhuREPauSEVa1kFWsr8sSt2Vwt+jgYl7gy5mwcQ4iglWIvhS8aiGjkvnG5BRbsth/3/8wYODw0m/vuLgXIoJVre58A6xiTZRU4G0O8qHgc4ezuB0ipumSu41RSS7fRJNqxYsKBRs/zDcg2HgZqgSrkKuhaXS6qEi0cTBgwMGjUCUYlXQGDZCfi4pEB2/lGzjs4j6oEs190y8H6kAlqaIi0cHpfANtf2Hpy1eFaUxOsYEMKJZdVCQ4OJ9v4P1JrIUq8dwPk7UhAwtFRYKDC4+LATZpbw3VQK6oKHz+6biLDFSJFiWzO2SAFBWJNpqBGvgTW+ExKWJGJTeKikQHB0IbWSdUCTZJTpS9jAoOng4YsPEKVAlWJVeCy+jU8aIi0cV4yMDcay5ug4jZ0Z+u81ed0D4QK0ksOjgeqAMXuyAidn1Hnvc/mxSrKxi89UfJtzXBxs9Cx4k0RASjkiybJOcZlWSCp1HSW3In/u4b2NBs1CEimNUTqJu/ge3pI81ldSQ6eHHFwOhbBBsgIliV/LMaOMmuGPi87I78tw+ijd2vz2AdRMQL36afDs37pUzsUieaKvQIrAE51QAfjG6GdbvIW2ED/vzvr8wTelLvgWziajNmQTJm4NzNylw1EWuYZKad6SMdrGIdalKmDvpLZ/P303sq0j+cNd8NGvBbKgFPDPLYm8Hgx1yQTAskoxMS6dJrJWE+A5J5DCRjHGRDB2l0Xd72FSIZrz4MXjKyoWzMg2QMLgXWc7sVem+0wMnrWyAxWQu9t1noMfaDbBwFybwKkplbGt2lZtggGQZIxk8gm6dANtb/f7ANNvgf8C+JpS7pJ5W/PAEAAAAASUVORK5CYII=" alt="process--v1">';
    const iconoPendienteAutorizar = '<img src="https://img.icons8.com/external-tal-revivo-shadow-tal-revivo/24/external-product-quality-checkmark-for-approved-and-tested-basic-shadow-tal-revivo.png">';
    const iconoValidado = '<img src="https://img.icons8.com/external-tal-revivo-shadow-tal-revivo/96/external-verified-check-circle-for-approved-valid-content-basic-shadow-tal-revivo.png" alt="validado" style="width: 24px; height: 24px; vertical-align: middle;">';

    // 🔹 DEBUG: Verificar qué valores estamos enviando
    console.log('consultarComision - VIN:', vin, 'FOLIO:', folio, 'MARCA:', window.marca, 'SUCURSAL:', window.sucursal);

    if (vin && folio) { // 🔹 Verificar que ambos existan
        const url = `/Comisiones/ComisionPorVIN?vin=${encodeURIComponent(vin)}&folio=${encodeURIComponent(folio)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`;
        console.log('URL completa:', url); // Debug

        fetch(url)
            .then(response => response.json())
            .then(data => {
                if (data.encontrado) {
                    const estatus = data.estatus?.toUpperCase();

                    if (estatus === "PENDIENTE") {
                        calcElement.innerHTML = `${data.comision}`;
                        btnAceptar.disabled = false;
                        btnRechazar.disabled = false;
                    } else if (estatus === "PEND-AUTORIZAR") {
                        calcElement.innerHTML = `${iconoPendienteAutorizar} ¡Pendiente por autorizar!`;
                        btnAceptar.disabled = true;
                        btnRechazar.disabled = true;
                    } else if (estatus === "RECHAZO") {
                        calcElement.innerHTML = `${iconoRechazo} ¡Comisión enviada a revisión!`;
                        btnAceptar.disabled = true;
                        btnRechazar.disabled = true;
                    } else if (estatus === "ACEPTO") {
                        calcElement.innerHTML = `${iconoValidado} ¡Comisión VALIDADA!`;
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
        console.warn('VIN o FOLIO no disponible - VIN:', vin, 'FOLIO:', folio);
        calcElement.textContent = 'VIN/Folio no disponible';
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

        // 🔹 CORRECCIÓN: Usar folioGlobal en lugar de la variable local folio
        fetch("/Comisiones/ActualizarComision", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                vin: vin,
                folio: folioGlobal, // 🔹 Usar variable global
                fecha: fechaActual,
                estatus: "PEND-AUTORIZAR",
                marca: window.marca,
                sucursal: window.sucursal
            })
        })
            .then(r => r.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionExito();
                    desactivarBotones();
                } else {
                    alert("Error: " + data.message);
                }
            })
            .catch(err => console.error("Error al aceptar comisión:", err));
    });

    btnRechazar.addEventListener("click", function () {
        const vin = document.querySelector(".vin").textContent.trim();
        const fechaActual = new Date().toISOString();

        // 🔹 Recopilar todos los folios seleccionados en la tabla informativa
        const tablaInfo = document.getElementById('tablaComisionesInformativo-cuerpo');
        const checkboxes = tablaInfo.querySelectorAll('input[type="checkbox"]:checked');
        const foliosSeleccionados = Array.from(checkboxes).map(cb => {
            const tr = cb.closest('tr');
            // Columna 5 (índice 4) es la del folio
            const tdFolio = tr.children[4];
            return tdFolio?.textContent.trim() || '';
        }).filter(f => f); // eliminar valores vacíos

        // Crear objeto a enviar
        const bodyData = {
            vin: vin,
            folio: folioGlobal, // folio principal
            foliosInformativos: foliosSeleccionados, // 🔹 folios marcados
            fecha: fechaActual,
            estatus: "RECHAZO",
            marca: window.marca,
            sucursal: window.sucursal
        };

        fetch("/Comisiones/ActualizarComision", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(bodyData)
        })
            .then(r => r.json())
            .then(data => {
                if (data.success) {
                    mostrarNotificacionRevision();
                    desactivarBotones();
                } else {
                    alert("Error: " + data.message);
                }
            })
            .catch(err => console.error("Error al rechazar comisión:", err));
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