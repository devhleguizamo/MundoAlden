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

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
    const indiceVendedor = encabezados.findIndex(enc => enc.toUpperCase() === 'VENDEDOR'); // 👈 buscamos columna vendedor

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
            const vendedor = indiceVendedor !== -1 ? registro[indiceVendedor] : ""; // 👈 obtenemos el vendedor

            // Botón Detalle
            const tdDetalle = document.createElement('td');
            const botonDetalle = document.createElement('button');
            botonDetalle.className = 'btn btn-link p-0';
            const img = document.createElement('img');
            img.src = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmH...";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";
            botonDetalle.onclick = function () {
                const url = `/Comisiones/Comisionista_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}`;
                window.location.href = url;
            };
            botonDetalle.appendChild(img);
            tdDetalle.appendChild(botonDetalle);

            // Botón Compartir
            const tdCompartir = document.createElement('td');
            const btnCompartir = document.createElement('button');
            btnCompartir.className = 'btn-icon';
            btnCompartir.onclick = function () {
                document.getElementById('modalOverlay').style.display = 'flex';
                cargarConceptosYVendedores(vin);
                obtenerUtilidadVIN(vin);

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
//const vendedoresList = document.getElementById('vendedoresList');
//document.getElementById('agregarVendedor').addEventListener('click', () => {
//    const div = document.createElement('div');
//    div.className = 'vendedor-row';
//    div.innerHTML = `
//        ${crearSelectConceptos()}
//        ${crearSelectVendedores(obtenerVendedoresSeleccionados())}
//        <input type="number" step="0.01" placeholder="%" class="porcentaje">
//        <input type="number" step="0.01" placeholder="Importe" class="importe">
//        <button type="button" class="btn-eliminar">x</button>
//    `;
//    vendedoresList.appendChild(div);
//    div.querySelector('.btn-eliminar').addEventListener('click', () => div.remove());
//});
// SI SE LLEVA A UTILIZAR EL CONCEPTO, DESCOMENTAR EL BLOQUE DE ARRIBA Y COMENTAR EL DE ABAJO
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
function obtenerUtilidadVIN(vin) {
    const detalleComision = document.getElementById('detalleComision');
    if (detalleComision) detalleComision.innerHTML = 'Cargando utilidad...';

    const requestData = { vin, marca: window.marca, sucursal: window.sucursal };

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
            mostrarDetallesEnModal(vin, utilidad, window.user || '');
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

function mostrarDetallesEnModal(vin, utilidad, vendedor) {
    const detalleComision = document.getElementById('detalleComision');
    if (detalleComision) {
        detalleComision.innerHTML = `
            <strong>VIN:</strong> ${vin}<br>
            <strong>Vendedor:</strong> ${vendedor}<br>
            <strong>Utilidad:</strong> ${utilidad.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        `;
    }
}

// ======================= CARGAR CONCEPTOS Y VENDEDORES =======================
function cargarConceptosYVendedores(vin) {
    // Cargar conceptos según VIN
    //fetch(`/Comisiones/ObtenerConceptosComisiones?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`)
    //    .then(r => r.json())
    //    .then(data => {
    //        if (data.success) conceptosDisponibles = data.conceptos;
    //    })
    //    .catch(err => console.error('Error conceptos:', err));

    // Cargar vendedores
    fetch(`/Comisiones/ObtenerVendedores?marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`)
        .then(r => r.json())
        .then(data => {
            if (data.success) vendedoresDisponibles = data.vendedores;
        })
        .catch(err => console.error('Error vendedores:', err));
}

// ======================= CREAR SELECTS =======================
//function crearSelectConceptos() {
//    let options = '<option value="">Seleccionar concepto</option>';
//    conceptosDisponibles.forEach(concepto => {
//        options += `<option value="${concepto.id}">${concepto.concepto}</option>`;
//    });
//    return `<select class="concepto">${options}</select>`;
//}

function crearSelectVendedores(vendedoresExcluidos = []) {
    let options = '<option value="">Seleccionar vendedor</option>';
    vendedoresDisponibles.forEach(vendedor => {
        if (!vendedoresExcluidos.includes(vendedor.nombre)) {
            options += `<option value="${vendedor.id}">${vendedor.nombre}</option>`;
        }
    });
    return `<select class="nombre">${options}</select>`;
}

//function agregarFilaVendedorPrincipal(vendedor) {
//    const div = document.createElement('div');
//    div.className = 'vendedor-row vendedor-principal';
//    div.innerHTML = `
//        ${crearSelectConceptos()}
//        <input type="text" value="${vendedor}" class="nombre" readonly style="background-color: #f0f0f0;">
//        <input type="number" step="0.01" placeholder="%" class="porcentaje">
//        <input type="number" step="0.01" placeholder="Importe" class="importe">
//        <span class="vendedor-principal-label">Principal</span>
//    `;
//    vendedoresList.appendChild(div);
//}
// SI SE NECESITA EL CONCEPTO , DESCOMENTAR LA FUNCIÓN DE ARRIBA Y COMENTAR ESTE DE ABAJO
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








// ======================= BOTÓN GUARDAR COMISIÓN =======================
document.getElementById('guardarComision').addEventListener('click', () => {
    const vin = document.getElementById('detalleComision')
        .querySelector('strong').textContent.split(':')[1].trim();

    const detalleComisionTexto = document.getElementById('detalleComision').innerText;
    const utilidadMatch = detalleComisionTexto.match(/Utilidad:\s*([\d,.]+)/);
    const utilidad = utilidadMatch ? parseFloat(utilidadMatch[1].replace(/,/g, '')) : 0;

    const fechaComision = new Date().toISOString(); // Fecha actual
    const vendedoresRows = document.querySelectorAll('#vendedoresList .vendedor-row');

    if (vendedoresRows.length === 0) {
        alert('No hay vendedores con datos válidos.');
        return;
    }

    let pendientes = vendedoresRows.length; // Contador de respuestas
    let errores = [];

    vendedoresRows.forEach(row => {
        const nombreInput = row.querySelector('.nombre');
        const porcentajeInput = row.querySelector('.porcentaje');
        const importeInput = row.querySelector('.importe');

        const nombre = nombreInput ? nombreInput.value.trim() : '';
        const porcentaje = porcentajeInput ? parseFloat(porcentajeInput.value) || 0 : 0;
        const importe = importeInput ? parseFloat(importeInput.value) || 0 : 0;

        if (!nombre) {
            pendientes--;
            return; // Ignorar si no hay nombre
        }

        const comision = (utilidad * (porcentaje / 100)) + importe;

        // POST individual para cada vendedor
        fetch('/Comisiones/GuardarDistribucion', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams({
                Comisionista: nombre,
                VIN: vin,
                Comision: comision,
                Fecha: fechaComision,
                Marca: window.marca || '',
                Sucursal: window.sucursal || '',
                Importe: importe,
                Porcentaje: porcentaje
            })
        })
            .then(response => response.json())
            .then(data => {
                pendientes--;
                if (!data.success) errores.push(`Vendedor ${nombre}: ${data.message}`);

                if (pendientes === 0) {
                    if (errores.length === 0) {
                        alert('Distribución guardada correctamente.');
                        document.getElementById('modalOverlay').style.display = 'none';
                    } else {
                        alert('Algunos errores ocurrieron:\n' + errores.join('\n'));
                    }
                }
            })
            .catch(err => {
                pendientes--;
                errores.push(`Vendedor ${nombre}: Error en la petición`);
                if (pendientes === 0) {
                    alert('Algunos errores ocurrieron:\n' + errores.join('\n'));
                }
            });
    });
});
