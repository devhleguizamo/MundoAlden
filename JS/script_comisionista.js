document.addEventListener('DOMContentLoaded', function () {
    cargarDatosIniciales();

    async function cargarDatosIniciales() {
        try {
            const response = await fetch('/Comisiones/ObtenerDatos', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest' // Importante para ASP.NET
                },
                credentials: 'same-origin' // Para manejar cookies de autenticación
            });

            if (!response.ok) {
                throw new Error('Error al obtener los datos');
            }

            const data = await response.json();

            if (data.success) {
                generarTabla(data.encabezados, data.registros);
            } else {
                mostrarError(data.message || 'Error al procesar los datos');
            }

        } catch (error) {
            console.error('Error:', error);
            mostrarError('Ocurrió un error al cargar los datos');
        }
    }

    function generarTabla(encabezados, registros) {
        const tabla = document.getElementById('tablaComisiones');
        const thead = tabla.querySelector('thead tr');
        const tbody = document.getElementById('tabla-cuerpo');

        // Limpiar contenido previo
        thead.innerHTML = '';
        tbody.innerHTML = '';

        // Generar encabezados
        encabezados.forEach(encabezado => {
            const th = document.createElement('th');
            th.textContent = encabezado;
            thead.appendChild(th);
        });

        // Generar filas de datos
        registros.forEach(registro => {
            const tr = document.createElement('tr');

            registro.forEach(valor => {
                const td = document.createElement('td');
                td.textContent = valor !== null ? valor : '';
                tr.appendChild(td);
            });

            tbody.appendChild(tr);
        });
    }

    function mostrarError(mensaje) {
        const tablaContainer = document.querySelector('.tabla');
        tablaContainer.innerHTML = `<div class="error-mensaje">${mensaje}</div>`;
    }
});