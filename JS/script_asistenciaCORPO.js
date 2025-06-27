console.log("Sucursal:", $('#sucursal').val());
console.log("Fecha Inicio:", $('#fechaInicio').val());
console.log("Fecha Término:", $('#fechaTermino').val());
console.log("Empleado:", $('#emp').val());
console.log("Estatus:", $('#lista').val());



var urlDescargarExcel = '@Url.Action("DescargarExcel", "Acceso")';


function descargarExcel() {
    var sucursal = $('#sucursal').val();
    var fechaInicio = $('#fechaInicio').val();
    var fechaTermino = $('#fechaTermino').val();
    var empNombre = $('#emp').val(); // Nombre del empleado
    var estatus = $('#lista').val();

    console.log("Sucursal:", sucursal);
    console.log("Fecha Inicio:", fechaInicio);
    console.log("Fecha Término:", fechaTermino);
    console.log("Empleado:", empNombre);
    console.log("Estatus:", estatus);

    $.ajax({
        url: urlDescargarExcel, // Usamos la URL definida en Razor
        type: 'POST',
        xhrFields: {
            responseType: 'blob' // Manejo de archivos
        },
        data: {
            sucursal: sucursal,
            fechaInicio: fechaInicio,
            fechaTermino: fechaTermino,
            emp: empNombre,
            estatus: estatus
        },
        success: function (blob, status, xhr) {
            var disposition = xhr.getResponseHeader('Content-Disposition');
            var fileName = disposition ? disposition.split('filename=')[1] : 'Reporte.xlsx';

            // Crear un enlace para descargar el archivo
            var link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);
            link.download = fileName;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        },
        error: function (xhr, status, error) {
            console.error("Error al descargar el archivo:", error);
            alert("Hubo un error al intentar descargar el archivo.");
        }
    });
}


