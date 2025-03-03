document.addEventListener("DOMContentLoaded", function () {
    cargarRegistros();
});

function cargarRegistros() {
    let bitacora = document.getElementById("bitacora");
    bitacora.innerHTML = ""; // Limpiar contenido anterior

    for (let i = 1; i <= 12; i++) {
        let numRegistros = Math.floor(Math.random() * 10) + 5; // Entre 5 y 15 registros por mes

        let mes = document.createElement("div");
        mes.className = "mes";
        mes.innerHTML = `<h2>Mes ${i}</h2>
            <div class="registros">
                <div class="registros-izq" id="registros-mes-${i}">
                    <div class="registro-header">
                        <span>FECHA Y HORA</span>
                        <span>NOMBRE COMPLETO</span>
                        <span>CARGO</span>
                        <span>EMPRESA</span>
                        <span>SALIDA</span>
                        <span>MOTIVO ENTRADA</span>
                    </div>
                </div>
                <div class="registros-der">
                    <button onclick="subirPDF(${i})">Subir PDF</button>
                </div>
            </div>`;

        bitacora.appendChild(mes);

        let contenedorRegistros = document.getElementById(`registros-mes-${i}`);
        for (let j = 1; j <= numRegistros; j++) {
            let registro = document.createElement("div");
            registro.classList.add("registro");
            registro.innerHTML = `
                <span>${new Date().toLocaleString()}</span>
                <span>Usuario ${j}</span>
                <span>Cargo ${j}</span>
                <span>Empresa ${j}</span>
                <span>${Math.random() < 0.5 ? "Sí" : "No"}</span>
                <span>Motivo de entrada ${j}</span>
            `;
            contenedorRegistros.appendChild(registro);
        }
    }
}

function subirPDF(mes) {
    alert("Subiendo PDF para el mes " + mes);
}

function agregarRegistro() {
    alert("Agregar nuevo registro");
}

function filtrarRegistros() {
    let filtro = document.getElementById("search").value.toLowerCase();
    let registros = document.querySelectorAll(".registro");
    registros.forEach(registro => {
        registro.style.display = registro.textContent.toLowerCase().includes(filtro) ? "" : "none";
    });
}
