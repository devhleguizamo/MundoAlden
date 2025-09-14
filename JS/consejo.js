document.getElementById('procesar-btn').addEventListener('click', async () => {
    const progressBar = document.getElementById('progress');
    const statusMessage = document.getElementById('statusMessage');

    const empresa = document.getElementById("empresa").value;
    const ejercicio = document.getElementById("ejercicio").value;
    const periodo = document.getElementById("periodo").value;

    // Validación de campos vacíos
    if (!empresa || !ejercicio || !periodo) {
        alert('Debe seleccionar Empresa, Ejercicio y Periodo.');
        return;
    }

    // Mostrar barra de progreso
    progressBar.style.width = '0%';
    statusMessage.textContent = 'Procesando...';

    try {
        let progress = 0;
        const interval = setInterval(() => {
            if (progress < 90) {
                progress += 10;
                progressBar.style.width = progress + '%';
            }
        }, 500);

        // Enviar los datos al backend
        const response = await fetch(`/Acceso/ExcelCarterasConsejo?empresa=${encodeURIComponent(empresa)}&ejercicio=${encodeURIComponent(ejercicio)}&periodo=${encodeURIComponent(periodo)}`);

        console.log("Respuesta del servidor:", response);

        clearInterval(interval);
        progressBar.style.width = '100%';

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.statusText}`);
        }

        const blob = await response.blob();

        console.log("Blob recibido:", blob);

        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = "ReporteConsejo.xlsx";
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);

        statusMessage.textContent = 'Descarga completada.';

    } catch (error) {
        statusMessage.textContent = 'Error al generar el reporte.';
        console.error("Error:", error);
    }
});
