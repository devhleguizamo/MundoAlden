document.addEventListener('DOMContentLoaded', function () {
    const calendarEl = document.getElementById('calendar');
    let selectedDate = null; // Variable para almacenar la fecha seleccionada
    var sucursalUsuario = document.getElementById("datosUsuario").getAttribute("data-sucursal") || "";

    const coloresSalas = {
        "Auditorio": "#1E90FF",    // Azul
        "Jardin": "#FFD700", // Amarillo
        "Terraza": "#32CD32"       // Verde
    };

    const calendar = new FullCalendar.Calendar(calendarEl, {
        locale: 'es',
        initialView: 'dayGridMonth',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },
        height: 'auto',
        contentHeight: 500,
        slotEventOverlap: false,
        eventOverlap: true,

        dateClick: function (info) {
            selectedDate = info.date; // Guardar la fecha seleccionada
            calendar.changeView('timeGridDay', selectedDate); // Cambiar a la vista diaria
        },

        eventClick: function (info) {
            const modalEditar = document.getElementById('modalEditarCita');
            const cita = info.event.extendedProps;

            if (!info.event.start || !info.event.end) {
                showAlert("La cita seleccionada tiene datos incompletos. Por favor, verifique.");
                return;
            }

            const horaInicio = info.event.start.getHours().toString().padStart(2, '0') + ':' + info.event.start.getMinutes().toString().padStart(2, '0');
            const horaFin = info.event.end.getHours().toString().padStart(2, '0') + ':' + info.event.end.getMinutes().toString().padStart(2, '0');

            document.getElementById('FechaCitaEditar').value = info.event.start.toISOString().slice(0, 10);
            document.getElementById('horaInicioEditar').value = horaInicio;
            document.getElementById('horaFinEditar').value = horaFin;

            document.getElementById('areaEditar').value = cita.Area || '';
            document.getElementById('solicitanteEditar').value = cita.Solicitante || '';
            document.getElementById('codigo').value = '';

            // Asignar la sala al input sin permitir la edición
            document.getElementById('salaEditar').value = cita.Sala || ''; // Solo se muestra el valor recuperado
            document.getElementById('salaEditar').setAttribute('readonly', 'true'); // Establecer como solo lectura

            modalEditar.style.display = 'block';
        },

        events: function (fetchInfo, successCallback, failureCallback) {
            fetch(`/Acceso/ObtenerCitas?sucursal=${encodeURIComponent(sucursalUsuario)}`)
                .then(response => response.json())
                .then(data => {
                    if (data.error) {
                        console.error('Error al cargar citas:', data.error);
                        failureCallback(data.error);
                    } else {
                        const eventos = data.map(cita => {
                            let color = coloresSalas[cita.Sala] || '#FFD700'; // Color por defecto

                            return {
                                title: `${cita.Area} - ${cita.Sala} - ${cita.Solicitante}`,
                                start: `${cita.FechaCita}T${cita.HoraInicio}`,
                                end: `${cita.FechaCita}T${cita.HoraTermino}`,
                                description: `Sala: ${cita.Sala}, Solicitante: ${cita.Solicitante}`,
                                backgroundColor: color,
                                borderColor: color,
                                extendedProps: cita
                            };
                        });
                        successCallback(eventos);
                    }
                })
                .catch(error => {
                    console.error('Error al cargar citas:', error);
                    failureCallback(error);
                });
        }
    });

    calendar.render();

    // Asegurar que el cambio de vista respete la fecha seleccionada
    document.querySelectorAll('.fc-button').forEach(button => {
        button.addEventListener('click', function () {
            if (selectedDate) {
                calendar.gotoDate(selectedDate); // Ir a la fecha seleccionada
            }
        });
    });

    // Cerrar modal de edición
    document.querySelector('#modalEditarCita .close').addEventListener('click', function () {
        document.getElementById('modalEditarCita').style.display = 'none';
        // Limpiar valores del formulario si deseas
        document.getElementById('form-editar-cita').reset();
    });
});
