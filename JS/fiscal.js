document.getElementById('procesar-btn').addEventListener('click', () => {
    const progressBar = document.getElementById('progress');
    const statusMessage = document.getElementById('statusMessage');
    const downloadBtn = document.getElementById('progress-btn');  // Botón de descarga

    const empresa = document.getElementById("empresa").value;
    const ejercicio = document.getElementById("ejercicio").value;
    const periodo = document.getElementById("periodo").value;
    const reporte = document.getElementById("reporte").value;

    // Validación de campos vacíos
    if (empresa == '') {
        alert('Se debe seleccionar una empresa');
        return;
    }
    if (ejercicio == '') {
        alert('Se debe seleccionar un ejercicio');
        return;
    }
    if (periodo == '') {
        alert('Se debe seleccionar un periodo');
        return;
    }
    if (reporte == '') {
        alert('Se debe seleccionar un reporte');
        return;
    }

    // Datos para enviar al servidor
    var datos = {
        empresa: empresa,
        ejercicio: ejercicio,
        periodo: periodo,
        reporte: reporte
    };

    // Mostrar barra de progreso
    progressBar.style.width = '0%';
    statusMessage.textContent = 'Iniciando proceso...';
    downloadBtn.style.display = 'none';  // Ocultar el botón de descarga mientras se procesa

    // Realizar solicitud AJAX al servidor
    fetch('/Acceso/fiscal', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(datos)
    })
        .then(response => response.json())
        .then(data => {
            // Actualizar barra de progreso
            progressBar.style.width = '100%';

            if (data.success) {
                statusMessage.textContent = 'Proceso Completado ' + empresa + ' ' + ejercicio + ' ' + periodo + ' ' + reporte;
                downloadBtn.style.display = 'inline-block';  // Mostrar el botón de descarga
            } else {
                statusMessage.textContent = 'Error: ' + data.message;
            }
        })
        .catch(error => {
            // Manejar errores en la solicitud AJAX
            progressBar.style.width = '100%';
            statusMessage.textContent = 'Error: ' + error.message;
        });
});

// Función para descargar el archivo Excel
document.getElementById('progress-btn').addEventListener('click', () => {
    window.location.href = '/Acceso/ExcelCarteras';  // Redirige para descargar el archivo
});
