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

        switch (resultado.ESTATUS) {
            case "PUNTUAL":
                estatusHTML = '<p style="color: #04d804;">PUNTUAL</p>';
                break;
            case "REGISTRO INCOMPLETO":
                estatusHTML = '<p style="color: #888;">REGISTRO INCOMPLETO</p>';
                break;
            case "RETARDO":
                estatusHTML = '<p style="color: #d82404;">RETARDO</p>';
                break;
            case "REVISADO":
                estatusHTML = '<p style="color: #04d804;">REVISADO</p>';
                break;
            default:
                estatusHTML = '<p>NO DEFINIDO</p>';
                break;
        }

        var botonHTML = '';
        if (resultado.ESTATUS === "PUNTUAL" || resultado.ESTATUS === "REVISADO") {
            botonHTML = '<button type="button" class="boton-aceptar">' +
                '<img width="30" height="30" src="https://img.icons8.com/emoji/48/check-mark-emoji.png" alt="check-mark-emoji" />' +
                '</button>';
        } else {
            botonHTML = '<button type="button" class="boton-aceptar" id="boton-aceptar-' + resultado.ID + '"' +
                'onclick="justificar(\'/Acceso/justificar\', \'' + resultado.ID + '\')">' +
                '<img src="/imagenes/justificar.png" alt="justificar">' +
                '</button>';
        }

        var fila = document.createElement("tr");
        fila.id = 'fila-' + resultado.ID;
        fila.innerHTML = "<td>" + resultado.NUM_EMPLEADO + "</td>" +
            "<td>" + resultado.NOMBRE + "</td>" +
            "<td>" + resultado.FECHA + "</td>" +
            "<td>" + resultado.ENTRADA + "</td>" +
            "<td>" + resultado.SALIDA + "</td>" +
            "<td>" + estatusHTML + "</td>" +
            "<td>" + botonHTML + "</td>";

        tablaBody.appendChild(fila);
    });
}

function justificar(url, idSolicitud) {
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
                        title: '¡Revisión ingresada con éxito!',
                        text: response.message
                    }).then((result) => {
                        location.reload(); // Recargar la página para actualizar la tabla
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
