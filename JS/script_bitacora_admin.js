// Función para filtrar registros
function filtrarRegistros() {
    let empresa = document.getElementById("empresa").value;
    let mes = document.getElementById("mes").value;

    if (!empresa || !mes) {
        alert("Seleccione una empresa y un mes.");
        return;
    }

    let formData = new FormData();
    formData.append("empresa", empresa);
    formData.append("mes", mes);

    fetch('/Acceso/FiltrarBitacora', {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            let contenedor = document.getElementById("bitacora");
            contenedor.innerHTML = "";

            if (data.registros.length === 0) {
                contenedor.innerHTML = "<p>No hay registros para la selección.</p>";
            } else {
                let table = `<div class='registros'>
                                <div class='registro-header'>
                                    <span>Fecha</span>
                                    <span>Hora Entrada</span>
                                    <span>Hora Salida</span>
                                    <span>Nombre</span>
                                    <span>Cargo</span>
                                    <span>Motivo Entrada</span>
                                </div>`;

                data.registros.forEach(registro => {
                    table += `<div class='registro'>
                                <span>${registro.Fecha}</span>
                                <span>${registro.HoraEntrada}</span>
                                <span>${registro.HoraSalida}</span>
                                <span>${registro.Nombre}</span>
                                <span>${registro.Cargo}</span>
                                <span>${registro.MotivoEntrada}</span>
                              </div>`;
                });
                table += "</div>";
                contenedor.innerHTML = table;
            }

            if (data.pdf) {
                let pdfSection = `<div class='registros-der show'>
                                    <p>Archivo PDF disponible:</p>
                                    <img src="https://img.icons8.com/external-others-inmotus-design/67/external-accept-adobe-acrobat-pdf-others-inmotus-design.png" 
                                         alt="Descargar PDF" 
                                         onclick="window.open('${data.pdf}', '_blank')">
                                    <button onclick="subirPDF('${mes}', '${empresa}')">Actualizar PDF</button>
                                </div>`;
                contenedor.innerHTML += pdfSection;
            } else {
                contenedor.innerHTML += "<p>No hay archivo PDF disponible.</p>";
            }
        })
        .catch(error => console.error("Error al obtener registros:", error));
}


// Función para subir un PDF
function subirPDF(mesAnio, empresa) {
    let input = document.createElement("input");
    input.type = "file";
    input.accept = "application/pdf";

    input.addEventListener("change", function () {
        let file = input.files[0];
        if (file) {
            let formData = new FormData();
            formData.append("file", file);
            formData.append("MesAnio", mesAnio);
            formData.append("Empresa", empresa);

            fetch('/Acceso/PDF_Bitacora', {
                method: 'POST',
                body: formData
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        alert("PDF subido correctamente.");
                        actualizarBotonPDF(mesAnio, data.rutaArchivo);
                    } else {
                        alert("Error al subir el archivo: " + data.message);
                    }
                })
                .catch(error => console.error("Error al subir el PDF:", error));
        }
    });

    input.click();
}

// Función para actualizar el botón de PDF
function actualizarBotonPDF(mesAnio, rutaArchivo) {
    let contenedor = document.getElementById("bitacora");
    let pdfSection = `<div class='registros-der show'>
                        <p>Archivo PDF disponible: <a href="${rutaArchivo}" target="_blank">Descargar</a></p>
                        <button onclick="subirPDF('${mesAnio}', '${empresa}')">Actualizar PDF</button>
                    </div>`;

    let pdfElement = contenedor.querySelector(".registros-der");
    if (pdfElement) {
        pdfElement.innerHTML = pdfSection;
    } else {
        contenedor.innerHTML += pdfSection;
    }
}
