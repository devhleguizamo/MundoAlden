document.addEventListener("DOMContentLoaded", function () {
    let modal = document.getElementById("modalRegistro");
    if (modal) { modal.style.display = "none"; }
});

function agregarRegistro() {
    document.getElementById("modalRegistro").style.display = "flex"; // Mostrar modal centrado
}

function cerrarModal() {
    document.getElementById("modalRegistro").style.display = "none"; // Ocultar modal
}

function guardarRegistro() {
    let fecha = document.getElementById("fecha").value;
    let horaEntrada = document.getElementById("horaEntrada").value + ":00";
    let horaSalida = document.getElementById("horaSalida").value + ":00";
    let nombre = document.getElementById("nombre").value;
    let cargo = document.getElementById("cargo").value;
    let empresa = document.getElementById("empresa").value;
    let motivoEntrada = document.getElementById("motivoEntrada").value;
    let sucursal = document.getElementById("agencia").value;

    if (!fecha || !horaEntrada || !horaSalida || !nombre || !cargo || !empresa || !motivoEntrada || !sucursal) {
        alert("Todos los campos son obligatorios.");
        return;
    }

    let datos = {
        Fecha: fecha,
        HoraEntrada: horaEntrada,
        HoraSalida: horaSalida,
        Nombre: nombre,
        Cargo: cargo,
        Empresa: empresa,
        MotivoEntrada: motivoEntrada,
        sucursal: sucursal
    };

    fetch('/Acceso/Reg_Bitacora', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(datos)
    })
        .then(response => response.json())
        .then(data => {
            alert(data.mensaje);
            cerrarModal();
            location.reload();
        })
        .catch(error => console.error("Error:", error));
}





document.addEventListener("DOMContentLoaded", function () {
    const sucursalSelect = document.getElementById("sucursal");
    const mesInput = document.getElementById("mes");
    const filtrarBtn = document.getElementById("filtrar");
    const contenedorRegistros = document.getElementById("contenedor-registros");

    filtrarBtn.addEventListener("click", function () {
        const sucursal = sucursalSelect.value;
        const mes = mesInput.value;

        if (!sucursal || !mes) {
            alert("Por favor, seleccione una sucursal y un mes.");
            return;
        }

        obtenerRegistros(sucursal, mes);
    });

    function obtenerRegistros(sucursal, mes) {
        fetch(`/Acceso/ObtenerBitacora2?sucursal=${encodeURIComponent(sucursal)}&mes=${encodeURIComponent(mes)}`)
            .then(response => response.json())
            .then(data => mostrarRegistros(data))
            .catch(error => console.error("Error obteniendo datos:", error));
    }

    function mostrarRegistros(registros) {
        contenedorRegistros.innerHTML = ""; // Limpiar registros previos

        if (registros.length === 0) {
            contenedorRegistros.innerHTML = "<p>No se encontraron registros.</p>";
            return;
        }

        registros.forEach(registro => {
            const registroElemento = document.createElement("div");
            registroElemento.classList.add("registro");
            registroElemento.innerHTML = `
                <span>${registro.Fecha}</span>
                <span>${registro.Nombre}</span>
                <span>${registro.Cargo}</span>
                <span>${registro.Empresa}</span>
                <span>${registro.Entrada}</span>
                <span>${registro.Salida}</span>
                <span>${registro.Motivo}</span>
            `;
            contenedorRegistros.appendChild(registroElemento);
        });
    }
});







document.addEventListener("DOMContentLoaded", function () {
    cargarRegistrosDesdeDB();
});

function cargarRegistrosDesdeDB() {
    var gsucursal = document.getElementById("agencia").value; // Obtener el valor del input oculto

    fetch(`/Acceso/ObtenerBitacora?agencia=${encodeURIComponent(gsucursal)}`)
        .then(response => response.json())
        .then(data => {
            let bitacora = document.getElementById("bitacora");
            bitacora.innerHTML = ""; // Limpiar contenido previo

            let registrosPorMes = {};

            // Agrupar registros por mes y año
            data.forEach(registro => {
                let fecha = new Date(registro.Fecha);
                let mesAnio = `${fecha.toLocaleString('es-ES', { month: 'long' })} ${fecha.getFullYear()}`;

                if (!registrosPorMes[mesAnio]) {
                    registrosPorMes[mesAnio] = [];
                }
                registrosPorMes[mesAnio].push(registro);
            });

            // Crear los contenedores por mes
            for (let mesAnio in registrosPorMes) {
                let mesDiv = document.createElement("div");
                mesDiv.className = "mes";
                mesDiv.innerHTML = `
                    <h2>${mesAnio.charAt(0).toUpperCase() + mesAnio.slice(1)}</h2>
                    <div class="registros">
                        <div class="registros-izq" id="registros-mes-${mesAnio}">
                            <div class="registro-header">
                                <span>FECHA</span>
                                <span>NOMBRE COMPLETO</span>
                                <span>CARGO</span>
                                <span>EMPRESA</span>
                                <span>ENTRADA</span>
                                <span>SALIDA</span>
                                <span>MOTIVO ENTRADA</span>
                            </div>
                        </div>
                        <div class="registros-der">
                            <button onclick="subirPDF('${mesAnio}')" id="btn-pdf-${mesAnio}">Subir PDF</button>
                        </div>
                    </div>`;

                bitacora.appendChild(mesDiv);

                let contenedorRegistros = document.getElementById(`registros-mes-${mesAnio}`);

                registrosPorMes[mesAnio].forEach(registro => {
                    let registroDiv = document.createElement("div");
                    registroDiv.classList.add("registro");
                    registroDiv.innerHTML = `
                        <span>${registro.Fecha}</span>
                        <span>${registro.Nombre}</span>
                        <span>${registro.Cargo}</span>
                        <span>${registro.Empresa}</span>
                        <span>${registro.Entrada}</span>
                        <span>${registro.Salida}</span>
                        <span>${registro.Motivo}</span>
                    `;
                    contenedorRegistros.appendChild(registroDiv);
                });
            }

            // Cargar PDFs después de crear la tabla
            cargarPDFsExistentes();
        })
        .catch(error => console.error("Error al cargar registros:", error));
}







function subirPDF(mesAnio) {
    let input = document.createElement("input");
    input.type = "file";
    input.accept = "application/pdf";

    input.addEventListener("change", function () {
        let file = input.files[0];
        if (file) {
            let formData = new FormData();
            formData.append("file", file);
            formData.append("MesAnio", mesAnio);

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

function actualizarBotonPDF(mesAnio, rutaArchivo) {
    let boton = document.querySelector(`button[onclick="subirPDF('${mesAnio}')"]`);
    if (boton) {
        boton.innerHTML = `<a href="${rutaArchivo}" target="_blank">
                              <img src="https://img.icons8.com/papercut/60/pdf.png" alt="PDF">
                           </a>`;
        boton.onclick = null; // Quitar evento de subida para evitar conflicto
    }
}

// Cargar los PDFs al iniciar la página
document.addEventListener("DOMContentLoaded", function () {
    fetch('/Acceso/PDF_Bitacora')
        .then(response => response.json())
        .then(data => {
            data.forEach(pdf => {
                actualizarBotonPDF(pdf.MesAnio, pdf.RutaArchivo);
            });
        })
        .catch(error => console.error("Error al obtener PDFs:", error));
});





document.addEventListener("DOMContentLoaded", function () {
    cargarRegistrosDesdeDB();
    cargarPDFsExistentes();
});

function cargarPDFsExistentes() {
    fetch('/Acceso/ObtenerPDFs')
        .then(response => response.json())
        .then(data => {
            data.forEach(pdf => {
                actualizarBotonPDF(pdf.MesAnio, pdf.RutaArchivo);
            });
        })
        .catch(error => console.error("Error al obtener PDFs:", error));
}

function actualizarBotonPDF(mesAnio, rutaArchivo) {
    let boton = document.querySelector(`button[onclick="subirPDF('${mesAnio}')"]`);
    if (boton) {
        boton.innerHTML = `<a href="${rutaArchivo}" target="_blank">
                              <img src="https://img.icons8.com/papercut/60/pdf.png" alt="PDF">
                           </a>`;
        boton.onclick = null; // Quitar evento de subida para evitar conflicto
    }
}






















