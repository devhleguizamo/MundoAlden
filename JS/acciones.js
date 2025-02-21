document.getElementById("consultar").addEventListener("click", function () {
    const agencia = document.getElementById("agencia").value;
    const nombre = document.getElementById("nombre").value;

    // URL para la solicitud
    const url = `https://amda.mx/listasnegras/index.php/coincidencias/search/${agencia}/${nombre}`;

    fetch(url)
        .then(response => response.json())
        .then(data => {
            if (data.length > 0) {
                function validarDireccion(valor) {
                    return Array.isArray(valor) && valor.length === 0 ? "Sin información" : valor;
                }

                let nombreBuscado = data[0].nombrebuscado;
                let fechabusqueda = data[0].fechabusqueda;
                let usuario = data[0].usuario;
                let resultado = data[0].resultado;
                let fechaNacimiento = validarDireccion(data[0].fechaNacimiento);
                let direccion = validarDireccion(data[0].direccion); // Aplicando la función aquí
                let lugarNacimiento = validarDireccion(data[0].lugarNacimiento);
                let nacionalidad = validarDireccion(data[0].nacionalidad);
                let base = validarDireccion(data[0].base);
                let fechaActualizacion = validarDireccion(data[0].fechaActualizacion);
                let tipo = validarDireccion(data[0].tipo);
                let alias = validarDireccion(data[0].alias);
                let relacionados = validarDireccion(data[0].relacionados);
                let informacion = validarDireccion(data[0].informacion);
                let nombre = validarDireccion(data[0].nombre);

                console.log(alias);
                console.log(nombre);


                // Muestra información diferente dependiendo del valor de `resultado`
                const resultContainer = document.getElementById("result");
                if (resultado === true) {
                    resultContainer.innerHTML = `
                        <div class="alerta">
                            <p class="titulo_alerta">¡IMPORTANTE!</p>
                            <p>EN BASE A QUE EL NOMBRE O RAZÓN SOCIAL DE BÚSQUEDA QUE INGRESASTE TIENE UNA O MÁS COINCIDENCIAS CON LOS DATOS CONTENIDOS EN EL SISTEMA DE LISTAS AMDA,
                            DEBERÁS REALIZAR EL ANÁLISIS APEGADO A LA METODOLOGÍA PROPORCIONADA POR AMDA, QUE
                            SE ENCUENTRA EN EL MENÚ LATERAL IZQUIERDO EN LA OPCION "METODOLOGÍA"; Y EN CASO DE QUE
                            SE DETERMINE UNA COINCIDENCIA EXACTA, COMO SE MENCIONA EN LA METODOLOGÍA, EL RESPONSABLE
                            EN BASE A LO ESTABLECIDO EN EL ARTÍCULO 27, SEGUNDO PÁRRAFO DE LAS REGLAS DE CARÁCTER
                            GENERAL A QUE SE REFIERE LA LEY FEDERAL PARA LA PREVENCIÓN E IDENTIFICACIÓN DE OPERACIONES
                            CON RECURSOS DE PROCEDENCIA ILICIRA, DEBE DE ENVIAR UN AVISO A LA UNIDAD DE INTELIGENCIA
                            FINANCIERA, DENTRO DE LAS 24 HORAS SIGUIENTES A LA REALIZACION DEL ACTO U OPERACION. EL
                            ENVIO DEL REFERIDO "AVISO 24 HORAS" DEBE DE REALIZARSE CONFORME AL PROCEDIMIENTO 
                            SEÑALADO SEÑALADO EN LA SECCIÓN "10.5. AVISO 24 HORAS." DEL MANUAL DE POLÍTICAS DE PREVENCION
                            DE OPERACIONES CON RECURSOS DE PROCEDENCIA ILÍCITA.</p>
                        </div>
                        <div class="datos">
                            <p><strong>Nombre ingresado:</strong> ${nombreBuscado}</p>
                            <p><strong>Fecha Busqueda:</strong> ${fechabusqueda}</p>
                            <p><strong>Usuario:</strong> ${usuario}</p>
                        </div>

                        <p class="separador"><strong>Información</strong></p>
                        
                        <div class="datos">
                            <p><strong>Nombre:</strong> ${nombre}</p>
                            <p><strong>Fecha de nacimiento:</strong> ${fechaNacimiento}</p>
                            <p><strong>Dirección:</strong> ${direccion}</p>
                            <p><strong>Lugar de nacimiento:</strong> ${lugarNacimiento}</p>
                            <p><strong>Nacionalidad:</strong> ${nacionalidad}</p>
                            <p><strong>Base:</strong> ${base}</p>
                            <p><strong>Ultima actualización:</strong> ${fechaActualizacion}</p>
                            <p><strong>Tipo:</strong> ${tipo}</p>
                        </div>

                        <p class="separador"><strong>Alias conocidos</strong></p>

                        <div class="datos">
                            <p><strong>${alias}</p>
                        </div>

                        <p class="separador"><strong>Personas relacionadas</strong></p>

                        <div class="datos">
                            <p><strong>${relacionados}</p>
                        </div>

                        <p class="separador"><strong>Informacion adicional</strong></p>

                        <div class="datos">
                            <p><strong>${informacion}</p>
                        </div>

                    `;
                } else {
                    resultContainer.innerHTML = `

                        <div class="sn_resultados">
                            <p><strong>Nombre ingresado:</strong> ${nombreBuscado}</p>
                            <p><strong>Fecha Busqueda:</strong> ${fechabusqueda}</p>
                            <p><strong>Usuario:</strong> ${usuario}</p>
                            <!-- Línea horizontal -->
                            <div class="linea"></div>
                            <div class="datos">
                                <p><strong>Resultado:</strong> No se encontraron coincidencias</p>
                            </div>
                        </div>
                    `;
                }

                // Muestra el modal
                document.getElementById("modal").style.display = "block";
            } else {
                alert("No se encontraron resultados.");
            }
        })
        .catch(error => {
            console.error("Error en la solicitud:", error);
            alert("Hubo un error en la consulta.");
        });
});



// Para cerrar el modal
document.getElementById("closeModal").onclick = function () {
    document.getElementById("modal").style.display = "none";
};

// Cierra el modal cuando se hace clic fuera del contenido
window.onclick = function (event) {
    const modal = document.getElementById("modal");
    if (event.target === modal) {
        modal.style.display = "none";
    }
};









document.getElementById("downloadPDF").addEventListener("click", function () {
    const { jsPDF } = window.jspdf;

    // Oculta el botón de cerrar
    document.getElementById("closeModal").style.display = "none";

    // Captura el contenido del modal
    html2canvas(document.querySelector(".modal-content")).then(canvas => {
        const imgData = canvas.toDataURL("image/png");
        const pdf = new jsPDF();

        // Añadir la imagen al PDF
        pdf.addImage(imgData, 'PNG', 0, 0, pdf.internal.pageSize.width, pdf.internal.pageSize.height);
        pdf.save("ListaNegra.pdf"); // Descarga el PDF con el nombre especificado

        // (Opcional) Muestra nuevamente el botón de cerrar después de descargar el PDF
        document.getElementById("closeModal").style.display = "block";
    }).catch(err => {
        console.error("Error capturing modal content:", err);
        // Asegúrate de mostrar el botón de cerrar en caso de error
        document.getElementById("closeModal").style.display = "block";
    });
});
