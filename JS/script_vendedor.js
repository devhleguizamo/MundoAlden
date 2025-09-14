document.addEventListener("DOMContentLoaded", async () => {
    try {
        // ⚡ Pasamos marca y sucursal desde variables globales
        const response = await fetch(`/Comisiones/ObtenerFiltros?marca=${window.marca}&sucursal=${window.sucursal}`);
        if (!response.ok) throw new Error("Error al obtener datos de filtros");

        const data = await response.json();

        //// ===== Llenar VENDEDOR =====
        //const vendedorSelect = document.querySelector(".vendedor");
        //vendedorSelect.innerHTML = '<option value="">Todos</option>';
        //data.vendedores.forEach(vend => {
        //    vendedorSelect.innerHTML += `<option value="${vend}">${vend}</option>`;
        //});

        // Seleccionar el vendedor actual por defecto
        if (window.user) {
            vendedorSelect.value = window.user;
        }

    } catch (error) {
        console.error("Error cargando filtros:", error);
    }

    // Cargar datos iniciales
    var nombreUsuario = window.user;
    cargarVistaDinamica(nombreUsuario);
});

//  = = = FUNCIÓN PARA APLICAR FILTRO  = = = 
document.getElementById("filtroForm").addEventListener("submit", async (e) => {
    e.preventDefault();

    mostrarCargando();

    const requestData = {
        nombre: window.user, // Si no selecciona vendedor, usa el usuario actual
        marca: window.marca,
        sucursal: window.sucursal,
        ejercicio: document.querySelector(".ejercicio").value,
        periodo: document.querySelector(".periodo").value,
        vin: document.querySelector(".vin").value.trim(),
        estatus: document.querySelector(".estatus").value
    };

    try {
        // Usar el mismo método que existe: ObtenerVistaVendedor
        const response = await fetch('/Comisiones/ObtenerVistaVendedor', {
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

function cargarVistaDinamica(nombre) {
    mostrarCargando();

    fetch('/Comisiones/ObtenerVistaVendedor', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify({
            nombre: nombre,
            marca: window.marca,
            sucursal: window.sucursal
        })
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

function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = '';

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        return;
    }

    let indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
    if (indiceEstatus > -1 && indiceEstatus !== encabezados.length - 1) {
        const estatusEnc = encabezados.splice(indiceEstatus, 1)[0];
        encabezados.push(estatusEnc);
    }

    // Crear colgroup
    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => {
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });
    const extraCol = document.createElement('col');
    colgroup.appendChild(extraCol);
    tabla.appendChild(colgroup);

    // Crear thead
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach(encabezado => {
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });
    const thDetalle = document.createElement('th');
    thDetalle.textContent = 'Detalle';
    trHead.appendChild(thDetalle);
    thead.appendChild(trHead);

    // Crear tbody
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length + 1;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach(registro => {
            const tr = document.createElement('tr');

            const vin = registro[indiceVIN];
            const estatusValor = registro.pop(); // ESTATUS como última columna
            registro.splice(encabezados.length - 1, 0, estatusValor); // Insertar antes del botón

            registro.forEach((valor, index) => {
                const td = document.createElement('td');

                if (index === encabezados.length - 1) {
                    td.textContent = ''; // vacía porque usaremos span
                    td.classList.add('estatus-td'); // para centrar con flexbox

                    const estatusSpan = document.createElement('span');
                    estatusSpan.classList.add('estatus');

                    let textoEstatus = valor && valor.trim() !== '' ? valor : 'En espera';
                    let estatusLower = textoEstatus.toLowerCase();

                    // Reemplazar texto si incluye "rechazo"
                    if (estatusLower.includes('rechazo')) {
                        textoEstatus = 'Revisión';
                        estatusLower = 'revision'; // actualizar para que coincida con clase CSS
                    }

                    // Asignar texto visible (modificado para cambiar "acepto" por "AUTORIZADO")
                    if (estatusLower.includes('acepto')) {
                        textoEstatus = 'AUTORIZADA'; // Cambiamos el texto aquí
                        estatusSpan.classList.add('acepto'); // La clase CSS sigue siendo 'acepto' (para mantener estilos)
                    } else if (estatusLower.includes('pendiente')) {
                        estatusSpan.classList.add('pendiente');
                    } else if (estatusLower.includes('revision')) {
                        estatusSpan.classList.add('revision');
                    } else if (estatusLower.includes('espera')) {
                        estatusSpan.classList.add('espera');
                    } else if (estatusLower.includes('pend-autorizar')) {
                        estatusSpan.classList.add('pend-autorizar');
                    }

                    estatusSpan.textContent = textoEstatus; // Asignamos el texto final

                    td.appendChild(estatusSpan);
                } else {
                    td.textContent = valor || '';
                }

                tr.appendChild(td);
            });

            // Celda botón "Ver detalle"
            const tdIcono = document.createElement('td');
            const boton = document.createElement('button');
            boton.className = 'btn btn-link p-0';

            const img = document.createElement('img');
            img.src = "https://img.icons8.com/pulsar-gradient/48/view-file.png";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";

            boton.onclick = function () {
                const url = `/Comisiones/Vendedor_dtll?vin=${encodeURIComponent(vin)}&nombre=${encodeURIComponent(window.user)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}`;
                window.location.href = url;
            };

            boton.appendChild(img);
            tdIcono.appendChild(boton);
            tr.appendChild(tdIcono);

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);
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
