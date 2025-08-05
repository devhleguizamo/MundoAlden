document.addEventListener('DOMContentLoaded', function () {
    function cargarDatosVista() {
        fetch('/Reportes/ResumenPcLap')
            .then(response => {
                if (!response.ok) throw new Error('Error en la respuesta del servidor');
                return response.json();
            })
            .then(data => {
                if (data.error) {
                    console.error('Error:', data.error);
                    return;
                }

                // Llenar encabezados de tabla
                const thead = document.querySelector('#assetsTable thead tr');
                thead.innerHTML = '';
                data.headers.forEach(header => {
                    const th = document.createElement('th');
                    th.textContent = header;
                    thead.appendChild(th);
                });

                // Llenar cuerpo de tabla con UBICACION mostrada solo en la primera fila del grupo
                const tbody = document.querySelector('#tableBody');
                tbody.innerHTML = '';

                let ultimaUbicacion = null;

                data.data.forEach(row => {
                    const tr = document.createElement('tr');

                    data.headers.forEach((header, index) => {
                        const td = document.createElement('td');
                        let value = row[header] || '';

                        // Detectar columna de UBICACION
                        if (header.toUpperCase() === 'UBICACION') {
                            if (value !== ultimaUbicacion) {
                                ultimaUbicacion = value; // Nueva ubicación -> mostrarla
                            } else {
                                value = ''; // Misma ubicación que fila anterior -> dejar en blanco
                            }
                        }

                        // Ocultar valores numéricos que son 0 en columnas >= 3
                        if (index >= 2 && !isNaN(value) && parseInt(value) === 0) {
                            value = ''; // Reemplaza el 0 por vacío
                        }

                        td.textContent = value;

                        // Resaltar números diferentes de 0
                        if (index >= 2 && !isNaN(value) && value !== '') {
                            td.classList.add('highlight-number');
                        }

                        tr.appendChild(td);
                    });

                    tbody.appendChild(tr);
                });


                // Actualizar tarjetas resumen
                actualizarTarjetas(data.resumen);
            })
            .catch(error => console.error('Error al cargar los datos:', error));
    }



    



    function actualizarTarjetas(resumen) {
        document.getElementById('totalAssets').textContent = resumen.totalInventario || 0;
        document.getElementById('totalLaptops').textContent = resumen.totalLAPTOP || 0;
        document.getElementById('totalPCs').textContent = resumen.totalPC || 0;

        document.getElementById('totalActivoBuenEstado').textContent = resumen.ActivoBuenEstado || 0;
        document.getElementById('totalActivoObsoleto').textContent = resumen.ActivoObsoleto || 0;
        document.getElementById('totalExtraviado').textContent = resumen.Extraviado || 0;
        document.getElementById('totalInactivoBuenEstado').textContent = resumen.InactivoBuenEstado || 0;
        document.getElementById('totalInactivoObsoleto').textContent = resumen.InactivoObsoleto || 0;
    }

    cargarDatosVista();



});




function exportarAExcel() {
    const tabla = document.getElementById('assetsTable');
    const nombreArchivo = 'Inventario_PC_Laptop_' + new Date().toISOString().slice(0, 10) + '.xlsx';

    // Crear libro de trabajo
    const wb = XLSX.utils.book_new();

    // 1. Hoja con los datos de la tabla principal
    const datosTabla = XLSX.utils.table_to_sheet(tabla);
    XLSX.utils.book_append_sheet(wb, datosTabla, "Inventario");

    // 2. Hoja con los resúmenes de las tarjetas
    const resumenData = [
        ["RESUMEN INVENTARIO PC-LAP", ""],
        ["Total equipos:", document.getElementById('totalAssets').textContent],
        ["Laptops:", document.getElementById('totalLaptops').textContent],
        ["PCs:", document.getElementById('totalPCs').textContent],
        [],
        ["ESTATUS EQUIPOS", ""],
        ["Activo Buen Estado:", document.getElementById('totalActivoBuenEstado').textContent],
        ["Activo Obsoleto:", document.getElementById('totalActivoObsoleto').textContent],
        ["Extraviado/Robo:", document.getElementById('totalExtraviado').textContent],
        ["Inactivo Buen Estado:", document.getElementById('totalInactivoBuenEstado').textContent],
        ["Inactivo Obsoleto:", document.getElementById('totalInactivoObsoleto').textContent],
        [],
        ["Fecha de generación:", new Date().toLocaleString()]
    ];

    const resumenSheet = XLSX.utils.aoa_to_sheet(resumenData);

    // Aplicar formato a la hoja de resumen
    resumenSheet["!cols"] = [
        { wch: 25 }, // Ancho columna 1
        { wch: 15 }  // Ancho columna 2
    ];

    XLSX.utils.book_append_sheet(wb, resumenSheet, "Resumen");

    // Exportar el archivo
    XLSX.writeFile(wb, nombreArchivo);
}

// Conectar el botón a la función de exportación
document.getElementById('exportCSV').addEventListener('click', exportarAExcel);