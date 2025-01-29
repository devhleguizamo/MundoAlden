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
                    // Agregar encabezado de PDF y Acciones
                    if (header !== "PDF" && header !== "Acciones") {
                        jQuery("#tabla-encabezados").append("<th>" + header + "</th>");
                    }
                });

                // Agregar encabezado para la columna PDF
                jQuery("#tabla-encabezados").append("<th>PDF</th>");

                // Agregar encabezado para la columna de acciones
                jQuery("#tabla-encabezados").append("<th>Acciones</th>");

                // Generar las filas dinámicamente
                data.forEach(function (item) {
                    var row = "<tr>";
                    headers.forEach(function (header) {
                        // Generar celdas para las demás columnas
                        if (header !== "PDF" && header !== "Acciones") {
                            row += "<td>" + (item[header] || "") + "</td>";
                        }
                    });

                    // Columna de PDF: mostrar "Ver PDF" o "Sin PDF"
                    var pdfButton = item.TienePDF ?
                        "<button onclick='verPDF(\"" + item.E_Serie + "\")'>Ver PDF</button>" :
                        "<button>Sin PDF</button>";

                    row += "<td>" + pdfButton + "</td>";

                    // Columna de acciones: botones de Modificar y Eliminar
                    row +=
                        "<td>" +
                        "<button onclick='modificar(\"" + item.E_Serie + "\")'>Modificar</button>" +
                        "<button onclick='eliminar(\"" + item.E_Serie + "\")'>Eliminar</button>" +
                        "</td>";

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




function verPDF(serie) {
    // Redirigir a una URL que te permita descargar o ver el PDF
    window.location.href = '/Acceso/DescargarArchivo?id=' + serie;
}


// Función para modificar un registro
function modificar(id) {
    // Obtener los detalles del registro por ID
    obtenerRegistroPorId(id);
}

// Función para obtener el registro por ID y mostrarlo en el formulario
function obtenerRegistroPorId(id) {
    jQuery.ajax({
        url: '/Acceso/ObtenerRegistroPorId', // Ruta del controlador
        type: 'GET',
        data: { id: id }, // Pasamos el ID como parámetro
        success: function (response) {
            if (response.success === false) {
                alert(response.message);
            } else {
                // Si la respuesta es exitosa, muestra los detalles del registro
                mostrarDetallesRegistro(response);
            }
        },
        error: function () {
            alert('Error al obtener el registro.');
        }
    });
}

// Función para mostrar los detalles del registro en la UI
function mostrarDetallesRegistro(registro) {
    // Mostrar los detalles del registro en campos del formulario
    jQuery("#modificar-nomenclatura").val(registro.Nomenclatura);

    // Manejo de los radios de Estado
    if (registro.Estado === "ACTIVO") {
        jQuery("#modificar-estadoActivo").prop("checked", true);
    } else if (registro.Estado === "INACTIVO") {
        jQuery("#modificar-estadoInactivo").prop("checked", true);
    } else if (registro.Estado === "OBSOLETO") {
        jQuery("#modificar-estadoObsleto").prop("checked", true);
    }

    // Campos de texto
    jQuery("#modificar-tipo").val(registro.Tipo);
    jQuery("#modificar-agencia").val(registro.Agencia);  // Si está en un valor dinámico como "@gusuario.Sucursal", debes tenerlo en cuenta
    jQuery("#modificar-marca").val(registro.Marca);
    jQuery("#modificar-serie").val(registro.Serie);
    jQuery("#modificar-modelo").val(registro.Modelo);
    jQuery("#modificar-edd").val(registro.Memoria);
    jQuery("#modificar-memoria").val(registro.RAM);
    jQuery("#modificar-proc").val(registro.Procesador);
    jQuery("#modificar-velocidadProcesador").val(registro.VelocidadProcesador);
    jQuery("#modificar-modeloImpresora").val(registro.ModeloImpresora);
    jQuery("#modificar-extencion").val(registro.Extension);
    jQuery("#modificar-marcaTelefono").val(registro.MarcaTelefono);
    jQuery("#modificar-ip").val(registro.IP);
    jQuery("#modificar-tipoIp").val(registro.TipoIP);
    jQuery("#modificar-so").val(registro.SistemaOperativo);
    jQuery("#modificar-office").val(registro.Office);
    jQuery("#modificar-dms").val(registro.DMS);
    jQuery("#modificar-AntiV").val(registro.Antivirus);
    jQuery("#modificar-correo").val(registro.Correo);
    jQuery("#modificar-nombre").val(registro.Nombre);
    jQuery("#modificar-usuario").val(registro.Usuario);
    jQuery("#modificar-departamento").val(registro.Departamento);
    jQuery("#modificar-puesto").val(registro.Puesto);
    jQuery("#modificar-observaciones").val(registro.Observaciones);

    // Manejo de los radios de Impresora
    if (registro.Impresora === "si") {
        jQuery("#modificar-impresora_si").prop("checked", true);
    } else if (registro.Impresora === "no") {
        jQuery("#modificar-impresora_no").prop("checked", true);
    }

    // Mostrar el modal
    mostrarModalModificar();
}


function mostrarModalModificar() {
    // Cambiar el estilo para mostrar el modal
    document.getElementById("modal-modificar").style.display = "flex"; }

function closeModalModificar() {
    // Cambiar el estilo para ocultar el modal
    document.getElementById("modal-modificar").style.display = "none";
}

// Función para eliminar un registro
function eliminar(id) {
    if (confirm("¿Estás seguro de que deseas eliminar este registro?")) {
        jQuery.ajax({
            url: '/Acceso/EliminarInventario',
            type: 'POST',
            data: { id: id }, // Pasar el ID como parámetro
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    buscarfecha(); // Actualizar la tabla
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert("Hubo un error al intentar eliminar el registro.");
            }
        });
    }
}










function guardarCambios() {
    var data = {
        id: jQuery("#modificar-id").val(),
        nomenclatura: jQuery("#modificar-nomenclatura").val(),
        estado: jQuery("input[name='estado']:checked").val(),
        tipo: jQuery("#modificar-tipo").val(),
        agencia: jQuery("#modificar-agencia").val(),
        marca: jQuery("#modificar-marca").val(),
        serie: jQuery("#modificar-serie").val(),
        modelo: jQuery("#modificar-modelo").val(),
        memoria: jQuery("#modificar-memoria").val(),
        ram: jQuery("#modificar-ram").val(),
        procesador: jQuery("#modificar-procesador").val(),
        velocidadProcesador: jQuery("#modificar-velocidadProcesador").val(),
        modeloImpresora: jQuery("#modificar-modeloImpresora").val(),
        extension: jQuery("#modificar-extencion").val(),
        marcaTelefono: jQuery("#modificar-marcaTelefono").val(),
        ip: jQuery("#modificar-ip").val(),
        tipoIp: jQuery("#modificar-tipoIp").val(),
        sistemaOperativo: jQuery("#modificar-so").val(),
        office: jQuery("#modificar-office").val(),
        dms: jQuery("#modificar-dms").val(),
        antivirus: jQuery("#modificar-AntiV").val(),
        correo: jQuery("#modificar-correo").val(),
        nombre: jQuery("#modificar-nombre").val(),
        usuario: jQuery("#modificar-usuario").val(),
        departamento: jQuery("#modificar-departamento").val(),
        puesto: jQuery("#modificar-puesto").val(),
        observaciones: jQuery("#modificar-observaciones").val(),
        impresora: jQuery("input[name='impresora']:checked").val()
    };

    jQuery.ajax({
        url: '/Acceso/ActualizarRegistroAdm',
        type: 'POST',
        data: data,
        success: function (response) {
            alert(response.message);
            if (response.success) {
                closeModalModificar();
                buscarfecha(); // Actualizar la tabla
            }
        },
        error: function () {
            alert('Error al actualizar el registro.');
        }
    });
}
