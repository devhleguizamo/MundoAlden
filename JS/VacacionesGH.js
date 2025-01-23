$(document).ready(function () {
    var inputFechaInicio = document.getElementById('fechaInicio');
    var inputFechaTermino = document.getElementById('fechaTermino');

    var opcionesDatePicker = {
        dayNames: ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"],
        dayNamesMin: ["", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb"],
        monthNames: ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"],
        monthNamesShort: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
        dateFormat: 'dd/mm/yy',
        beforeShowDay: function (date) {
            var day = date.getDay();
            // Solo permite visualizar los días de lunes a sábado
            return [(day >= 1 && day <= 6), ''];
        }
    };

    $(inputFechaInicio).datepicker(opcionesDatePicker);
    $(inputFechaTermino).datepicker(opcionesDatePicker);

    inputFechaInicio.addEventListener('keydown', function (event) {
        event.preventDefault();
    });
    inputFechaTermino.addEventListener('keydown', function (event) {
        event.preventDefault();
    });
});


function actualizarTabla(resultados) {
    var tablaBody = document.querySelector(".tabla tbody");
    tablaBody.innerHTML = ""; // Limpiar la tabla antes de agregar los nuevos resultados

    resultados.forEach(function (resultado) {
        var fila = "<tr>" +
            "<td>" + resultado.NumEmpleado + "</td>" +
            "<td>" + resultado.Nombre + "</td>" +
            "<td>" + resultado.FechaInicio + "</td>" +
            "<td>" + resultado.FechaTermino + "</td>" +
            "<td>" + resultado.Dias + "</td>" +
            "<td>" + resultado.StatusV + "</td>" +
            "<td>" + resultado.Comentarios + "</td>" +
            "<td>" + (resultado.FoNomina ? resultado.FoNomina : 'PENDIENTE') + "</td>" +
            "</tr>";
        tablaBody.innerHTML += fila;
    });
}


