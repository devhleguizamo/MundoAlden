function buscarfecha() {
    var agencia = jQuery("#agencia").val();
    var articulo = jQuery("#articulo").val();
    var id = jQuery("#id").val();

    if (!agencia && !articulo && !id) {
        alert("Por favor, ingresa al menos un criterio de búsqueda.");
        return;
    }

    jQuery.ajax({
        url: '/Acceso/InventarioAdmin',
        type: 'GET',
        data: { agencia: agencia, articulo: articulo, id: id },
        success: function (data) {
            jQuery("#tabla-encabezados").empty();
            jQuery("#tabla-cuerpo").empty();

            if (data.length > 0) {
                var headers = Object.keys(data[0]);

                // Agregar encabezados sin "TienePDF"
                headers.forEach(function (header) {
                    if (header !== "TienePDF") {
                        jQuery("#tabla-encabezados").append("<th>" + header + "</th>");
                    }
                });

                // Agregar encabezado para PDF y Acciones
                jQuery("#tabla-encabezados").append("<th>PDF</th><th>Acciones</th>");

                data.forEach(function (item) {
                    var row = "<tr>";

                    headers.forEach(function (header) {
                        if (header !== "TienePDF") {
                            row += "<td>" + (item[header] || "") + "</td>";
                        }
                    });

                    // Verificar si el valor de E_Serie es válido antes de pasar a subirPDF
                    var pdfButton = item.TienePDF
                        ? `<a href='/Acceso/DescargarArchivo?id=${item.E_Serie}' target='_blank'>
                            <img src='https://img.icons8.com/papercut/60/export-pdf.png' alt='Ver PDF'>
                           </a>`
                        : (item.E_Serie ?
                            `<span onclick='subirPDF("${item.E_Serie}")'>
                                <img src='https://img.icons8.com/fluency/48/upload--v16.png' alt='Subir PDF'>
                            </span>` :
                                                `<span>
                                <img src='https://img.icons8.com/fluency/48/upload--v16.png' alt='Subir PDF'>
                            </span>`
                        );




                    row += `<td>${pdfButton}</td>`;
                    row += `<td>
                                <button onclick='modificar("${item.E_Serie}")'>Modificar</button>
                                <button onclick='eliminar("${item.E_Serie}")'>Eliminar</button>
                            </td>`;

                    row += "</tr>";
                    jQuery("#tabla-cuerpo").append(row);
                });
            } else {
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
    jQuery("#modificar-proveedor").val(registro.Proveedor);
    jQuery("#modificar-fechaCompra").val(registro.FechaCompra);
    jQuery("#modificar-numFactura").val(registro.NumFactura);
    jQuery("#modificar-cantidad").val(registro.Costo);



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
    // Obtener la cantidad ingresada con validación para evitar errores
    var cantidad = jQuery("#modificar-cantidad").val() || ""; // Si es undefined, usa ""
    cantidad = cantidad.trim(); // Elimina espacios en blanco

    // Si la cantidad contiene comas, se eliminan para procesarla como número
    var cantidadNumerica = cantidad.replace(/,/g, ''); // Quitar comas

    // Verificar si la cantidad es un número válido
    if (!isNaN(cantidadNumerica) && cantidadNumerica !== "") {
        // Convertir a número, formatear con separador de miles y agregar " mxn."
        cantidad = new Intl.NumberFormat("es-MX").format(parseFloat(cantidadNumerica)) + " mxn.";
    } else {
        cantidad = ""; // Si no es un número válido, se deja vacío
    }

    // Mostrar en consola lo que se enviará al servidor
    console.log("Cantidad enviada al servidor:", cantidad);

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
        impresora: jQuery("input[name='impresora']:checked").val(),
        proveedor: jQuery("#modificar-proveedor").val(),
        fechaCompra: jQuery("#modificar-fechaCompra").val(),
        numFactura: jQuery("#modificar-numFactura").val(),
        costo: cantidad // Se envía la cantidad con el formato "9,000 mxn."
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






function subirPDF(id) {
    // Crea un elemento de input tipo "file"
    var input = document.createElement("input");
    input.type = "file";
    input.accept = "application/pdf";  // Solo permite archivos PDF

    // Cuando el usuario selecciona un archivo
    input.onchange = function (event) {
        var file = event.target.files[0];
        if (file) {
            var formData = new FormData();
            formData.append("id", id);  // El número de serie del registro
            formData.append("file", file);  // El archivo seleccionado

            console.log("ID enviado:", id);  // Verifica que el ID no sea NULL o indefinido

            jQuery.ajax({
                url: "/Acceso/UploadPDF2",
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                success: function (response) {
                    if (response.success) {
                        alert("PDF subido correctamente.");
                        buscarfecha();
                    } else {
                        alert("Error al subir el PDF: " + response.message);
                    }
                },
                error: function (xhr, status, error) {
                    console.log("Error:", error);
                    console.log("Status:", status);
                    console.log("Response:", xhr.responseText);
                    alert("Hubo un error al intentar subir el archivo.");
                }
            });

        }
    };

    // Abre el explorador de archivos
    input.click();
}

