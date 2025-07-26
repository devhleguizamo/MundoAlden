









document.addEventListener('DOMContentLoaded', function () {
    // Datos por marca (simplificado para el ejemplo)
    const datosPorMarca = {
        "Changan": [
            {
                categoria: "Nuevos",
                columnas: [
                    { valor: "240" },
                    { valor: "174", variacion: 38 },
                    { valor: "234", variacion: 3 },
                    { valor: "270" },
                    { valor: "169" }
                ]
            },
            {
                categoria: "UVA",
                columnas: [
                    { valor: "$3.161" },
                    { valor: "$3.051", variacion: 4 },
                    { valor: "$5.582", variacion: 43 },
                    { valor: "$6.507" },
                    { valor: "$4.494" }
                ]
            },
            {
                categoria: "Int. Plan piso",
                columnas: [
                    { valor: "$1.207" },
                    { valor: "$1.396", variacion: -13 },
                    { valor: "$889", variacion: 36 },
                    { valor: "$1.059" },
                    { valor: "$1" }
                ]
            },
            // ... (resto de tus datos)
        ],
        "Chevrolet": [
            // Datos para Chevrolet
            {
                categoria: "Nuevos",
                columnas: [
                    { valor: "180" },
                    { valor: "150", variacion: 20 },
                    { valor: "200", variacion: -10 },
                    { valor: "220" },
                    { valor: "160" }
                ]
            },
            // ... más datos para Chevrolet
        ],
        // ... otras marcas
    };

    // Elementos del DOM
    const logos = document.querySelectorAll(".logo-marca");
    const tablaBody = document.getElementById("tabla-gastos-body");
    const marcaSpan = document.getElementById("marca-seleccionada");

    // Función para cargar los datos de una marca
    function cargarDatosMarca(marca) {
        // Actualizar el texto de la marca seleccionada
        marcaSpan.textContent = marca;

        // Limpiar la tabla
        tablaBody.innerHTML = "";

        // Obtener los datos de la marca seleccionada o array vacío si no existe
        const datos = datosPorMarca[marca] || [];

        // Generar las filas de la tabla
        datos.forEach((row, rowIndex) => {
            const tr = document.createElement("tr");
            tr.style.setProperty('--row-index', rowIndex);

            // Celda de categoría
            const tdCategoria = document.createElement("td");
            tdCategoria.textContent = row.categoria;
            tr.appendChild(tdCategoria);

            // Celdas de datos
            row.columnas.forEach(col => {
                const td = document.createElement("td");
                td.classList.add("celda-dinamica");

                // Valor principal
                const divValor = document.createElement("div");
                divValor.classList.add("dato-principal");
                divValor.textContent = col.valor;
                td.appendChild(divValor);

                // Variación (si existe)
                if ("variacion" in col) {
                    const variacion = document.createElement("div");
                    const valorAbs = Math.abs(col.variacion) + "%";

                    // Determinar clase CSS según el valor
                    if (col.variacion > 0) {
                        variacion.classList.add("variacion", "up");
                        variacion.textContent = valorAbs;
                    } else if (col.variacion < 0) {
                        variacion.classList.add("variacion", "down");
                        variacion.textContent = valorAbs;
                    } else {
                        variacion.classList.add("variacion", "neutral");
                        variacion.textContent = "0%";
                    }

                    td.appendChild(variacion);
                }

                tr.appendChild(td);
            });

            tablaBody.appendChild(tr);
        });
    }

    // Event listeners para los logos de marcas
    logos.forEach(logo => {
        logo.addEventListener("click", () => {
            // Remover clase 'active' de todos los logos
            logos.forEach(l => {
                l.style.opacity = '0.7';
                l.style.transform = 'scale(1)';
                l.style.filter = 'grayscale(1)';
            });

            // Aplicar estilos al logo seleccionado
            logo.style.opacity = '1';
            logo.style.transform = 'scale(1.1)';
            logo.style.filter = 'none';

            // Cargar datos de la marca seleccionada
            const marca = logo.dataset.marca;
            cargarDatosMarca(marca);
        });
    });

    // Simular click en el primer logo al cargar la página
    if (logos.length > 0) {
        logos[0].click();
    }

    // Event listeners para los filtros (puedes agregar funcionalidad aquí)
    document.getElementById('agencia').addEventListener('change', actualizarDatos);
    document.getElementById('anio').addEventListener('change', actualizarDatos);
    document.getElementById('mes').addEventListener('change', actualizarDatos);

    function actualizarDatos() {
        const marcaActual = marcaSpan.textContent;
        if (marcaActual && marcaActual !== "Selecciona una marca") {
            cargarDatosMarca(marcaActual);
        }
    }
});