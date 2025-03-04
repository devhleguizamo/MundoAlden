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
    let horaEntrada = document.getElementById("horaEntrada").value + ":00"; // Formato TimeSpan HH:mm:ss
    let horaSalida = document.getElementById("horaSalida").value + ":00";
    let nombre = document.getElementById("nombre").value;
    let cargo = document.getElementById("cargo").value;
    let empresa = document.getElementById("empresa").value;
    let motivoEntrada = document.getElementById("motivoEntrada").value;

    if (!fecha || !horaEntrada || !horaSalida || !nombre || !cargo || !empresa || !motivoEntrada) {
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
        MotivoEntrada: motivoEntrada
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
        })
        .catch(error => console.error("Error:", error));
}











document.addEventListener("DOMContentLoaded", function () {
    cargarRegistrosDesdeDB();
});

function cargarRegistrosDesdeDB() {
    fetch('/Acceso/ObtenerBitacora')
        .then(response => response.json())
        .then(data => {
            let bitacora = document.getElementById("bitacora");
            bitacora.innerHTML = ""; // Limpiar contenido previo

            let registrosPorMes = {};

            // Agrupar registros por mes
            data.forEach(registro => {
                let fecha = new Date(registro.Fecha);
                let mes = fecha.getMonth() + 1; // Mes (1-12)

                if (!registrosPorMes[mes]) {
                    registrosPorMes[mes] = [];
                }
                registrosPorMes[mes].push(registro);
            });

            // Crear los contenedores por mes
            for (let mes in registrosPorMes) {
                let mesDiv = document.createElement("div");
                mesDiv.className = "mes";
                mesDiv.innerHTML = `
                    <h2>Mes ${mes}</h2>
                    <div class="registros">
                        <div class="registros-izq" id="registros-mes-${mes}">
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
                            <button onclick="subirPDF(${mes})">Subir PDF</button>
                        </div>
                    </div>`;

                bitacora.appendChild(mesDiv);

                let contenedorRegistros = document.getElementById(`registros-mes-${mes}`);

                registrosPorMes[mes].forEach(registro => {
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
        })
        .catch(error => console.error("Error al cargar registros:", error));
}
