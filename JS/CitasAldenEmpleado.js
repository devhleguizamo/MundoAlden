document.addEventListener('DOMContentLoaded', function () {
    const calendarEl = document.getElementById('calendar');
    let selectedDate = null; // Variable para almacenar la fecha seleccionada
    const coloresSalas = {
        "Auditorio": "#1E90FF",    // Azul
        "Conferencias": "#FFD700", // Amarillo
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
            document.getElementById('salaEditar').value = cita.Sala || '';
            document.getElementById('solicitanteEditar').value = cita.Solicitante || '';
            document.getElementById('codigo').value = '';

            modalEditar.style.display = 'block';
        },

        events: function (fetchInfo, successCallback, failureCallback) {
            fetch('/Acceso/ObtenerCitas')
                .then(response => response.json())
                .then(data => {
                    if (data.error) {
                        console.error('Error al cargar citas:', data.error);
                        failureCallback(data.error);
                    } else {
                        const eventos = data.map(cita => {
                            let color = coloresSalas[cita.Sala] || '#6C757D'; // Gris por defecto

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
    });

    // Guardar cita editada
    document.getElementById('guardar-cita-editada').addEventListener('click', function () {
        const FechaCita = document.getElementById("FechaCitaEditar").value;
        const horaInicio = document.getElementById("horaInicioEditar").value;
        const horaFin = document.getElementById("horaFinEditar").value;
        const area = document.getElementById("areaEditar").value;
        const sala = document.getElementById("salaEditar").value;
        const solicitante = document.getElementById("solicitanteEditar").value;
        const codigo = document.getElementById("codigo").value;

        if (!FechaCita || !horaInicio || !horaFin || !area || !sala || !solicitante || !codigo) {
            showAlert('Todos los campos son obligatorios.');
            return;
        }

        const params = new URLSearchParams();
        params.append("FechaCita", FechaCita);
        params.append("HoraInicio", horaInicio);
        params.append("HoraTermino", horaFin);
        params.append("Area", area);
        params.append("Sala", sala);
        params.append("Solicitante", solicitante);
        params.append("Codigo", codigo);

        fetch('/Acceso/EditarCita', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: params.toString(),
        })
            .then(response => response.json())
            .then(data => {
                document.getElementById('modalEditarCita').style.display = 'none';
                if (data.success) {
                    showSuccessMessage(data.message);
                    calendar.refetchEvents();
                } else {
                    showAlert(data.message);
                }
            })
            .catch(error => {
                console.error('Error:', error);
                showAlert('Error al editar la cita');
            });
    });

    // Cancelar cita
    document.getElementById('cancelar-cita').addEventListener('click', function () {
        const codigo = document.getElementById("codigo").value;

        if (!codigo) {
            showAlert('El código es obligatorio para cancelar la cita.');
            return;
        }

        fetch('/Acceso/CancelarCita', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams({ 'codigo': codigo }).toString()
        })
            .then(response => response.json())
            .then(data => {
                document.getElementById('modalEditarCita').style.display = 'none';
                if (data.success) {
                    showSuccessMessage(data.message);
                    calendar.refetchEvents();
                } else {
                    showAlert(data.message);
                }
            })
            .catch(error => {
                console.error('Error:', error);
                showAlert('Error al cancelar la cita');
            });
    });

    function showAlert(message) {
        const alertMessage = document.getElementById('alert-message');
        const alertText = document.getElementById('error-text');
        alertText.textContent = message;
        alertMessage.style.display = 'block';

        setTimeout(() => { alertMessage.style.display = 'none'; }, 3000);
    }

    function showSuccessMessage(message) {
        const successMessage = document.getElementById('success-message');
        const successText = document.getElementById('success-text');
        successText.textContent = message;
        successMessage.style.display = 'flex';

        setTimeout(() => { successMessage.style.display = 'none'; }, 3000);
    }
});
