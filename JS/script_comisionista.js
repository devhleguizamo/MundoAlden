

// Iniciar al cargar la página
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
        body: JSON.stringify(requestData) // <-- Aquí mando marca y sucursal
    })
        .then(response => {
            if (!response.ok) throw new Error('Error en la respuesta del servidor');
            return response.json();
        })
        .then(data => {
            if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');

            // Llenar la tabla con los datos dinámicos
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

// Función para llenar la tabla con los datos
function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = ''; // Limpiar tabla completamente

    // Buscar los índices de las columnas importantes
    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        return;
    }

    // Crear colgroup dinámico
    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => {
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });

    // Col extra para ícono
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

            // Procesar cada celda del registro
            registro.forEach((valor, index) => {
                const td = document.createElement('td');

                // Si es la columna de estatus, aplicar clases especiales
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

            // Crear celda con ícono
            const tdIcono = document.createElement('td');
            const boton = document.createElement('button');
            boton.className = 'btn btn-link p-0';

            const img = document.createElement('img');
            img.src = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAYAAABXAvmHAAAACXBIWXMAAAsTAAALEwEAmpwYAAAD40lEQVR4nO3Zy0/UQBwH8Po4+peYdECjiTEEkUi8GS/GgzGYeJQDFyC+sh7UlAMawIi2QHyAIhAjKuryNoKGl09Ag4q8BN2syIq4CMx8TbvozgK7W9tpjQmTzK38+vvs/GamzEjSSltpKy1u2+bBWllDNtFoF1HpT6Ix8F3W6J09lVjz+/mEYmwnKvUvfi7ib1Q6JnmwWnIleZU2x0pG7zmNyCtsR05eG3JSr9KueM8vIEocR8gqcuIlsruKQetmKOpkKGxnyG5g2FwaH0DcQBhls/Cyw03AvbdAbT9Q8wao7gMqehjKXjBcesZQzCHOPGbIbWU4+ZDB08xwpIEhqy4qotQxBF/zDR+AxgHA+y6EuGUBEWMkSh1B8C95NAS0DEYi/nYk+Hg7y11A8C94MgLbCD5e5n0XEHzwjlFERZgtJz5eVp0LCD5w9xhiIsyMRGJxOF52vQsIPujzcdhGpF41t7yS0AbZKRTQ8xmmELHKKavePIBoDEIBr30wjaiJg0gtiywn4gag3w9hCLObnSQS8O4L/hphd7OTRAIGJmAJYWezk0QChibhCoI4BRgJwBUEcQrw8RtcQRCnAONTcAVBnAL4puEKInFhf5A1OisU4P8BVxDpNQwJKp0nKs0VCpgIQjgi4z7DxhKGrZcZdlUyZHoZijr0kaAnbCe/GDA5A+GITSVLPx+2XGI4eBdVwgGBGQhHZHqjfBOplMkajgoFTP2EI4gHb4HyV8CxFiCZ/9xWKSMa9goDfJ+FYwjvwpyo7IVxTMMhPq0/h3VCANOzsIS43gPjnEifpHriZhDJ3EjIKg4JAQTnYAmx71Y4xo1ecyNxrBn8KNQJAczMwxIi6XI4RtuQuXIqfxkGyBodFQKYnYclxAZuqdTng5k5UdvPjYBGZ4QA5igsIVLKwjH0RM1M7Oo+B0ZgnsISIv1OOEZRt7nV6VQrB1CpVwyAwRLiQnc4mbRrDL2+2IjmQSDFiVWI6gALCH0ib+MSSr8dHdE2DOPEgluBxoXtAzrAKqKyD0jgYu24xnC+K1Qyfb5Q2eS3A9v55EPl02TrhI4/XtcTtYM42xGJIJoLlyD8BcfFp6FE7Y4EX05kmZ58hSHpSuQ1leWzUjNXTNG6/mtneBm+BpfOCf3HOHCbGUus/v+AXjr7axgKOoDOj6iQgFWyRotsI/RLPqLRFqsIY/cdxYVAEMpkEMpEEIp/GopvGsrYFJTRAJThAJShSSgDEzj+3o+0Py8XiTCuWVXaudw1a9RufNPTm7YmIQQh/mnzYLU+kSMQGi2Q/qvmiUTIKv0u/XfNYyDyiUqDskpP/+t0hLRfrgRtRolH8E8AAAAASUVORK5CYII=";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";

            boton.onclick = function () {
                const url = `/Comisiones/Comisionista_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}`;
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
