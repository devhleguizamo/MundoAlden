document.addEventListener("DOMContentLoaded", function () {
    const btnIngresar = document.getElementById("btn-ingresar");
    const btnModificar = document.getElementById("btn-modificar");
    const modalIngresar = document.getElementById("modal-ingresar");
    const modalModificar = document.getElementById("modal-modificar");
    const cerrarIngresar = document.getElementById("cerrar-ingresar");
    const cerrarModificar = document.getElementById("cerrar-modificar");
    const formIngresar = document.getElementById("form-ingresar");
    const formModificar = document.getElementById("form-modificar");
    const serialInput = document.getElementById("serial");

    // Cargar últimos 30 registros según sucursal y tipo
    function cargarRegistros() {
        fetch(`/Inventario/ObtenerUltimos30Registros?sucursal=${permisosUsuario.sucursal}&tipo=${permisosUsuario.tipo}`)
        

            .then(response => {
                if (!response.ok) {
                    throw new Error('Error en la respuesta del servidor');
                }
                return response.json();
            })
            .then(data => {
                const tbody = document.querySelector('#tabla-articulos tbody');
                tbody.innerHTML = ''; // Limpiar tabla antes de agregar los registros

                data.forEach(articulo => {
                    const tr = document.createElement('tr');
                    tr.dataset.id = articulo.ID;

                    // Mostrar solo las columnas necesarias según el tipo de artículo
                    let columnas = '';
                    if (articulo.E_Tipo === 'CELULAR') {
                        columnas = `
                        <td>${articulo.E_Serie}</td>
                        <td>${articulo.E_Modelo}</td>
                        <td>${articulo.E_Memoria}</td>
                        <td>${articulo.E_IP}</td>
                    `;
                    } else if (articulo.E_Tipo === 'LAPTOP') {
                        columnas = `
                        <td>${articulo.E_Serie}</td>
                        <td>${articulo.E_Marca}</td>
                        <td>${articulo.E_Modelo}</td>
                        <td>${articulo.FechaCompra}</td>
                    `;
                    } else {
                        columnas = `
                        <td>${articulo.E_Serie}</td>
                        <td>${articulo.NOMENCLATURA}</td>
                    `;
                    }

                    tr.innerHTML = `
                    ${columnas}
                    <td><button class="btn-modificar">Modificar</button></td>
                `;
                    tbody.appendChild(tr);
                });
            })
            .catch(error => {
                console.error('Error al cargar los datos:', error);
                alert('Ocurrió un error al intentar cargar los datos.');
            });

    }

    // Cargar registros al inicio
    cargarRegistros();
});
