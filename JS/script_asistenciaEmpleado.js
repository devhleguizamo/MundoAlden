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
        var estatusHTML;

        if (resultado.ESTATUS === "PUNTUAL") {
            estatusHTML = '<p style="color: #04d804;">PUNTUAL</p>';
        } else if (resultado.ESTATUS === "REGISTRO INCOMPLETO") {
            estatusHTML = '<p style="color: #888;">REGISTRO INCOMPLETO</p>';
        } else if (resultado.ESTATUS === "RETARDO") {
            estatusHTML = '<p style="color: #d82404;">RETARDO</p>';
        } else if (resultado.ESTATUS === "FALTA") {
            estatusHTML = '<p style="color: #888;">FALTA</p>';
        } else {
            estatusHTML = '<p>NO DEFINIDO</p>'; // Valor por defecto en caso de que no coincida con ningún estatus
        }

        var fila = "<tr>" +
            "<td>" + resultado.NUM_EMPLEADO + "</td>" +
            "<td>" + resultado.NOMBRE + "</td>" +
            "<td>" + resultado.FECHA + "</td>" +
            "<td>" + resultado.ENTRADA + "</td>" +
            "<td>" + resultado.SALIDA + "</td>" +
            "<td>" + estatusHTML + "</td>" +
            "</tr>";
        tablaBody.innerHTML += fila;
    });
}


