$(document).ready(function () {
    // Inicialización del datepicker y prevención de escritura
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

function actualizarTabla(data) {
    var tbody = $('table tbody');
    tbody.empty();  // Limpiar la tabla antes de agregar nuevos datos

    if (data.length === 0) {
        tbody.append('<tr><td colspan="8">No se encontraron resultados</td></tr>');
    } else {
        data.forEach(function (vacacion) {
            var row = '<tr>' +
                '<td>' + vacacion.NumEmpleado + '</td>' +
                '<td>' + vacacion.Nombre + '</td>' +
                '<td>' + vacacion.FechaInicio + '</td>' +
                '<td>' + vacacion.FechaTermino + '</td>' +
                '<td>' + vacacion.Dias + '</td>' +
                '<td>' + vacacion.StatusV + '</td>' +
                '<td>' + vacacion.COMENTARIOS + '</td>' +
                '<td>' + vacacion.FoNomina + '</td>' +
                '</tr>';
            tbody.append(row);
        });
    }
}
