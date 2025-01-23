// Función para buscar registros y cargar la tabla
function buscarfecha() {
    // Obtener los valores de los campos del formulario
    var agencia = jQuery("#agencia").val();
    var articulo = jQuery("#articulo").val();
    var id = jQuery("#id").val();

    // Validar que al menos uno de los criterios de búsqueda esté completo
    if (!agencia && !articulo && !id) {
        alert("Por favor, ingresa al menos un criterio de búsqueda.");
        return; // Detener la ejecución si no hay criterios de búsqueda
    }

    // Realizar la solicitud AJAX al servidor
    jQuery.ajax({
        url: '/Acceso/InventarioAdmin',
        type: 'GET',
        data: {
            agencia: agencia,
            articulo: articulo,
            id: id
        },
        success: function (data) {
            // Limpiar encabezados y cuerpo de la tabla
            jQuery("#tabla-encabezados").empty();
            jQuery("#tabla-cuerpo").empty();

            if (data.length > 0) {
                // Generar encabezados dinámicamente
                var headers = Object.keys(data[0]);
                headers.forEach(function (header) {
                    jQuery("#tabla-encabezados").append("<th>" + header + "</th>");
                });

                // Agregar columna para botones de acción
                jQuery("#tabla-encabezados").append("<th>Acciones</th>");

                // Generar las filas dinámicamente
                data.forEach(function (item) {
                    var row = "<tr>";
                    headers.forEach(function (header) {
                        row += "<td>" + (item[header] || "") + "</td>";
                    });

                    // Agregar los botones de acción al final de cada fila
                    row += `
                        <td>
                            <button onclick="modificar('${item.E_Serie}')">Modificar</button>
                            <button onclick="eliminar('${item.E_Serie}')">Eliminar</button>
                        </td>
                    `;

                    row += "</tr>";
                    jQuery("#tabla-cuerpo").append(row);
                });
            } else {
                // Mostrar mensaje de "sin datos" en la tabla
                jQuery("#tabla-cuerpo").append("<tr><td colspan='100%'>No se encontraron resultados.</td></tr>");
            }
        },
        error: function () {
            alert("Hubo un error al cargar los datos.");
        }
    });
}

// Función para modificar un registro
function modificar(id) {
    const campo = prompt("¿Qué campo deseas modificar?");
    const nuevoValor = prompt(`Introduce el nuevo valor para ${campo}:`);

    if (campo && nuevoValor) {
        jQuery.ajax({
            url: '/Acceso/ModificarInventario',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: id, campo: campo, nuevoValor: nuevoValor }),
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    buscarfecha(); // Recargar los datos
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert("Hubo un error al modificar el registro.");
            }
        });
    }
}

// Función para eliminar un registro
function eliminar(id) {
    if (confirm("¿Estás seguro de que deseas eliminar este registro?")) {
        jQuery.ajax({
            url: '/Acceso/EliminarInventario',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: id }),
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    buscarfecha(); // Recargar los datos
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert("Hubo un error al eliminar el registro.");
            }
        });
    }
}



