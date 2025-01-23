document.addEventListener('DOMContentLoaded', function () {
    var inputFechaInicio = document.getElementById('fechaInicio');
    var inputFechaTermino = document.getElementById('fechaTermino');

    // Obtén el valor de Id_Empresa desde Razor
    var Id_Empresa = '@gusuario.Id_Empresa';
    Id_Empresa = parseInt(Id_Empresa);

    var opcionesDatePicker = {
        dayNames: ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"],
        dayNamesMin: ["", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb"],
        monthNames: ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"],
        monthNamesShort: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
        dateFormat: 'dd/mm/yy',
        minDate: 1, // Fecha mínima (hoy)
        beforeShowDay: function (date) {
            var day = date.getDay();
            // Si Id_Empresa es 20, permite seleccionar cualquier día
            if (Id_Empresa === 20) {
                return [true, ''];
            }
            // Si Id_Empresa no es 20, excluye sábados y domingos
            return [(day >= 1 && day <= 5), ''];
        }
    };

    $(inputFechaInicio).datepicker(opcionesDatePicker);
    $(inputFechaTermino).datepicker(opcionesDatePicker);

    // Desactivar la edición directa de los inputs de fecha
    inputFechaInicio.addEventListener('keydown', function (event) {
        event.preventDefault();
    });
    inputFechaTermino.addEventListener('keydown', function (event) {
        event.preventDefault();
    });
});



function parseDate(dateString) {
    console.log("Parsing date string:", dateString);
    var parts = dateString.split("/");
    if (parts.length !== 3) {
        throw new Error("Fecha en formato incorrecto");
    }
    var day = parseInt(parts[0], 10);
    var month = parseInt(parts[1], 10) - 1; // Mes en JavaScript es 0-based
    var year = parseInt(parts[2], 10);

    if (isNaN(year) || isNaN(month) || isNaN(day)) {
        throw new Error("Fecha inválida");
    }

    return new Date(year, month, day);
}

function contarDiasExcluyendoDomingos(fechaInicio, fechaTermino) {
    var count = 0;
    var currentDate = new Date(fechaInicio);

    while (currentDate <= fechaTermino) {
        if (currentDate.getDay() !== 0) { // 0 representa domingo
            count++;
        }
        currentDate.setDate(currentDate.getDate() + 1);
    }
    return count;
}

function contarDiasExcluyendoDomingoySabados(fechaInicio, fechaTermino) {
    var count = 0;
    var currentDate = new Date(fechaInicio);

    while (currentDate <= fechaTermino) {
        var dayOfWeek = currentDate.getDay();
        if (dayOfWeek !== 0 && dayOfWeek !== 6) { // 0 representa domingo, 6 representa sábado
            count++;
        }
        currentDate.setDate(currentDate.getDate() + 1);
    }

    return count;
}


function solicitarVacaciones(numEmpleado, nombreEmpleado, IdJefe, Nombre_Jefe, Id_Empresa, Empresa, Sucursal, StatusV) {
    var fechaInicioStr = document.getElementById("fechaInicio").value;
    var fechaTerminoStr = document.getElementById("fechaTermino").value;

    if (fechaInicioStr === "" || fechaTerminoStr === "") {
        Swal.fire({
            icon: 'error',
            title: 'Fechas incompletas',
            text: 'Por favor seleccione ambas fechas.'
        });
        return;
    }

    var fechaInicio = parseDate(fechaInicioStr);
    var fechaTermino = parseDate(fechaTerminoStr);

    var fechaActual = new Date();
    fechaActual.setHours(0, 0, 0, 0); // La hora no afecta la comparación

    if (fechaInicio > fechaTermino) {
        Swal.fire({
            icon: 'error',
            title: 'Fechas incorrectas',
            text: 'La fecha de inicio no debe ser posterior a la fecha de término.'
        });
        return;
    }

    if (fechaTermino < fechaActual) {
        Swal.fire({
            icon: 'error',
            title: 'Fecha incorrecta',
            text: 'La fecha seleccionada corresponde a un momento anterior.'
        });
        return;
    }

    if (fechaInicio < fechaActual) {
        Swal.fire({
            icon: 'error',
            title: 'Fecha incorrecta',
            text: 'La fecha seleccionada corresponde a un momento anterior.'
        });
        return;
    }

    if (Id_Empresa == 20) {
        var diasVacaciones = contarDiasExcluyendoDomingoySabados(fechaInicio, fechaTermino);
    } else {
        var diasVacaciones = contarDiasExcluyendoDomingos(fechaInicio, fechaTermino);
    }


    var datos = {
        numEmpleado: numEmpleado,
        nombreEmpleado: nombreEmpleado,
        fechaInicio: fechaInicioStr,
        fechaTermino: fechaTerminoStr,
        IdJefe: IdJefe,
        Nombre_Jefe: Nombre_Jefe,
        Id_Empresa: Id_Empresa,
        Empresa: Empresa,
        Sucursal: Sucursal,
        StatusV: StatusV,
        diasVacaciones: diasVacaciones
    };

    // Realizar solicitud AJAX al servidor
    fetch('/Acceso/SolicitudVacaciones', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(datos)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Ocurrió un error al procesar la solicitud.');
            }
            return response.json();
        })
        .then(data => {
            if (data.message === "Ya tienes una solicitud de vacaciones pendiente.") {
                Swal.fire({
                    icon: 'warning',
                    title: 'Solicitud pendiente',
                    text: data.message
                });
            } else if (data.message === "No puedes tomar vacaciones porque tu saldo de vacaciones es 0 o negativo.") {
                Swal.fire({
                    icon: 'error',
                    title: 'Saldo insuficiente',
                    text: data.message
                });
            } else if (data.message === "Saldo de vacaciones insuficiente.") {
                Swal.fire({
                    icon: 'error',
                    title: 'Saldo insuficiente',
                    html: data.message
                });
            } else {
                Swal.fire({
                    icon: 'success',
                    title: '¡Vacaciones aceptadas con éxito!',
                    text: data.message
                }).then((result) => {
                    location.reload(); // Recarga la página después de cerrar la alerta
                });
            }
        })
        .catch(error => {
            console.error('Error:', error);
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Ocurrió un error al procesar la solicitud.'
            });
        });
}
