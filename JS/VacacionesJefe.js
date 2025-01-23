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

function aceptarSolicitud(url, idSolicitud) {
    $.ajax({
        url: url,
        type: 'POST',
        data: { id: idSolicitud },
        success: function (response) {
            console.log("Respuesta del servidor:", response);

            Swal.fire({
                icon: 'success',
                title: '¡Vacaciones aceptadas con éxito!',
                text: response.message
            }).then((result) => {

                location.reload();
            });
        },
        error: function (xhr, status, error) {
            console.error("Error en la solicitud AJAX:", status, error);

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Error al procesar la solicitud. Inténtalo de nuevo más tarde.'
            });
        }
    });
}

function rechazarSolicitud(url, idSolicitud) {
    Swal.fire({
        title: 'Ingrese un comentario',
        input: 'text',
        showCancelButton: true,
        confirmButtonText: 'Guardar',
        cancelButtonText: 'Cancelar',
        inputValidator: (value) => {
            if (!value) {
                return 'Debes ingresar un comentario';
            }
        }
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'POST',
                data: { id: idSolicitud, comentario: result.value },
                success: function (response) {
                    console.log("Respuesta del servidor:", response);

                    Swal.fire({
                        icon: 'success',
                        title: '¡Vacaciones rechazadas con éxito!',
                        text: response.message
                    }).then((result) => {
                        location.reload();
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error en la solicitud AJAX:", status, error);

                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: 'Error al procesar la solicitud. Inténtalo de nuevo más tarde.'
                    });
                }
            });
        }
    });
}









function actualizarTabla(resultados) {
    var tablaBody = document.querySelector(".tabla tbody");
    tablaBody.innerHTML = ""; // Limpiar la tabla antes de agregar los nuevos resultados

    resultados.forEach(function (resultado) {
        var fila = "<tr>" +
            "<td>" + resultado.NombreSolicitante + "</td>" +
            "<td>" + resultado.FechaInicio + "</td>" +
            "<td>" + resultado.FechaTermino + "</td>" +
            "<td>" + resultado.Dias + "</td>" +
            "<td>";

        if (resultado.StatusV == "") {
            fila += '<button type="button" class="boton-aceptar" id="boton-aceptar-' + resultado.ID + '">' +
                '<img src="/imagenes/aceptar.png" alt="Aceptar">' +
                '</button>' +
                '<button type="button" class="boton-rechazar" id="boton-rechazar-' + resultado.ID + '">' +
                '<img src="/imagenes/rechazar.png" alt="Rechazar">' +
                '</button>';
        } else if (resultado.StatusV == "ACEPTADO") {
            fila += '<button type="button" class="boton-aceptar" disabled>' +
                '<i class="fa-regular fa-circle-check fa-2xl" style="color: #3c9f48;"></i>' +
                '</button>';
        } else if (resultado.StatusV == "RECHAZADO") {
            fila += '<button type="button" class="boton-rechazar" disabled>' +
                '<i class="fa-regular fa-circle-xmark fa-2xl" style="color: #ff0000;"></i>' +
                '</button>';
        }

        fila += "</td>" + "</tr>";
        tablaBody.innerHTML += fila;
    });

    // Vuelve a vincular los eventos de clic a los botones de "Aceptar" y "Rechazar"
    $('.boton-aceptar').off().on('click', function () {

        var id = $(this).attr('id').split('-')[2];

        aceptarSolicitud2('/Acceso/AceptarSolicitud', id);
    });

    $('.boton-rechazar').off().on('click', function () {
        
        var id = $(this).attr('id').split('-')[2];

        rechazarSolicitud2('/Acceso/RechazarSolicitud', id);
    });

}

function aceptarSolicitud2(url, idSolicitud) {
    $.ajax({
        url: url,
        type: 'POST',
        data: { id: idSolicitud },
        success: function (response) {
            console.log("Respuesta del servidor:", response);

            Swal.fire({
                icon: 'success',
                title: '¡Vacaciones aceptadas con éxito!',
                text: response.message
            }).then((result) => {
                // Recargar la página después de aceptar la solicitud
                location.reload();
            });
        },
        error: function (xhr, status, error) {
            console.error("Error en la solicitud AJAX:", status, error);

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Error al procesar la solicitud. Inténtalo de nuevo más tarde.'
            });
        }
    });
}


function rechazarSolicitud2(url, idSolicitud) {
    Swal.fire({
        title: 'Ingrese un comentario',
        input: 'text',
        showCancelButton: true,
        confirmButtonText: 'Guardar',
        cancelButtonText: 'Cancelar',
        inputValidator: (value) => {
            if (!value) {
                return 'Debes ingresar un comentario';
            }
        }
    }).then((result) => {
        if (result.isConfirmed) {

            var comentario = result.value;

            $.ajax({
                url: url,
                type: 'POST',
                data: { id: idSolicitud, comentario: comentario }, 
                success: function (response) {
                    console.log("Respuesta del servidor:", response);

                    Swal.fire({
                        icon: 'success',
                        title: '¡Vacaciones rechazadas con éxito!',
                        text: response.message
                    }).then((result) => {
                        // Recargar la página después de rechazar la solicitud
                        location.reload();
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error en la solicitud AJAX:", status, error);

                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: 'Error al procesar la solicitud. Inténtalo de nuevo más tarde.'
                    });
                }
            });
        }
    });
}

