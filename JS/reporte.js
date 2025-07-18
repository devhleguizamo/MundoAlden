document.addEventListener('DOMContentLoaded', function () {
    // Ocultar todos los submenús al inicio
    document.querySelectorAll('.submenu').forEach(submenu => {
        submenu.classList.remove('show');
    });

    // Mostrar una sección por defecto al cargar (sin abrir menú)
    showContent('historial-gastos', false);

    // Configurar event listeners para los ítems del menú
    document.querySelectorAll('.menu-item').forEach(item => {
        const menuContent = item.querySelector('.menu-content');
        menuContent.addEventListener('click', function (e) {
            e.stopPropagation();
            const submenuId = item.getAttribute('data-submenu');
            toggleSubmenu(submenuId, item);
        });
    });

    // Configurar event listeners para los ítems del submenú
    document.querySelectorAll('.submenu-item').forEach(item => {
        item.addEventListener('click', function () {
            const contentId = this.getAttribute('data-content');
            showContent(contentId, true);
        });
    });
});

// Función para mostrar/ocultar submenús con animación
function toggleSubmenu(submenuId, menuItem) {
    const submenu = document.getElementById(submenuId);
    const isShowing = submenu.classList.contains('show');

    // Alternar el submenú clickeado
    submenu.classList.toggle('show');

    // Marcar el ítem del menú como activo
    menuItem.classList.toggle('active', !isShowing);
}

// Función para mostrar el contenido correspondiente
function showContent(contentId, updateMenu) {
    // Ocultar todas las secciones de contenido
    document.querySelectorAll('.content-section').forEach(section => {
        section.classList.remove('active');
    });

    // Mostrar la sección seleccionada
    const activeSection = document.getElementById(contentId);
    if (activeSection) {
        activeSection.classList.add('active');
    }

    if (updateMenu) {
        // Actualizar ítems activos en el menú
        document.querySelectorAll('.submenu-item').forEach(item => {
            item.classList.remove('active');
            if (item.getAttribute('data-content') === contentId) {
                item.classList.add('active');
            }
        });
    }
}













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
        {
            categoria: "Seminuevas",
            columnas: [
                { valor: "59" },
                { valor: "41", variacion: 44 },
                { valor: "62", variacion: -4 },
                { valor: "82" },
                { valor: "38" }
            ]
        },
        {
            categoria: "UVA Seminuevas",
            columnas: [
                { valor: "($538)" },
                { valor: "$519", variacion: -204 },
                { valor: "$619", variacion: -187 },
                { valor: "$1.306" },
                { valor: "($151)" }
            ]
        },
        {
            categoria: "Int. Plan piso Seminuevas",
            columnas: [
                { valor: "$116" },
                { valor: "$105", variacion: 11 },
                { valor: "$90", variacion: 29 },
                { valor: "$128" },
                { valor: "$110" }
            ]
        },
        {
            categoria: "UVA Refacciones",
            columnas: [
                { valor: "$2.690" },
                { valor: "$1.536", variacion: 76 },
                { valor: "$2.353", variacion: 15 },
                { valor: "$2.408" },
                { valor: "$1.374" }
            ]
        },
        {
            categoria: "UVA Servicios",
            columnas: [
                { valor: "$2.592" },
                { valor: "$1.741", variacion: 49 },
                { valor: "$2.368", variacion: 10 },
                { valor: "$2.610" },
                { valor: "$1.558" }
            ]
        },
        {
            categoria: "UVA H&P",
            columnas: [
                { valor: "($109)" },
                { valor: "$323", variacion: -134 },
                { valor: "$512", variacion: -121 },
                { valor: "$367" },
                { valor: "$147" }
            ]
        },
        {
            categoria: "Total gastos",
            columnas: [
                { valor: "$18.750" },
                { valor: "$9.683", variacion: 94 },
                { valor: "$15.627", variacion: 20 },
                { valor: "$17.693" },
                { valor: "$9.165" }
            ]
        },
        {
            categoria: "Gastos Administrativos",
            columnas: [
                { valor: "$1.345" },
                { valor: "$1.039", variacion: 30 },
                { valor: "$747", variacion: 81 },
                { valor: "$926" },
                { valor: "$1" }
            ]
        },
        {
            categoria: "Gastos Corporativos",
            columnas: [
                { valor: "$1.226" },
                { valor: "$1.509", variacion: -18 },
                { valor: "$1.237", variacion: 0 },
                { valor: "$1.323" },
                { valor: "$1" }
            ]
        },
        {
            categoria: "Gastos generales",
            columnas: [
                { valor: "$1.587" },
                { valor: "$1.995", variacion: -20 },
                { valor: "$1.516", variacion: 5 },
                { valor: "$2.030" },
                { valor: "$2" }
            ]
        },
        {
            categoria: "Otros gastos y productos",
            columnas: [
                { valor: "$267" },
                { valor: "$88", variacion: 206 },
                { valor: "$208", variacion: 29 },
                { valor: "$449" },
                { valor: "$23" }
            ]
        },
        {
            categoria: "Total otros gastos",
            columnas: [
                { valor: "$2.175" },
                { valor: "$4.444", variacion: -51 },
                { valor: "$3.895", variacion: 44 },
                { valor: "$8.190" },
                { valor: "$3.681" }
            ]
        },
        {
            categoria: "Costo integral de financiamiento",
            columnas: [
                { valor: "($262)" },
                { valor: "($475)", variacion: 44 },
                { valor: "($633)", variacion: 58 },
                { valor: "($717)" },
                { valor: "($671)" }
            ]
        },
        {
            categoria: "Util. antes de imp.",
            columnas: [
                { valor: "$3.642" },
                { valor: "$2.239", variacion: 63 },
                { valor: "$7.509", variacion: -51 },
                { valor: "$4.315" },
                { valor: "$3.069" }
            ]
        }
    ]
};


const logos = document.querySelectorAll(".logo-marca");
const tablaBody = document.getElementById("tabla-gastos-body");
const marcaSpan = document.getElementById("marca-seleccionada");

logos.forEach(logo => {
    logo.addEventListener("click", () => {
        logos.forEach(l => l.classList.remove("active"));
        logo.classList.add("active");

        const marca = logo.dataset.marca;
        marcaSpan.textContent = marca;

        const datos = datosPorMarca[marca] || [];
        tablaBody.innerHTML = "";

        datos.forEach(row => {
            const tr = document.createElement("tr");

            // 1. Categoría
            const tdCategoria = document.createElement("td");
            tdCategoria.textContent = row.categoria;
            tr.appendChild(tdCategoria);

            // 2. Columnas dinámicas
            row.columnas.forEach(col => {
                const td = document.createElement("td");
                td.classList.add("celda-dinamica");

                const divValor = document.createElement("div");
                divValor.classList.add("dato-principal");
                divValor.textContent = col.valor;
                td.appendChild(divValor);

                if ("variacion" in col) {
                    const variacion = document.createElement("div");
                    const valorAbs = Math.abs(col.variacion) + "%";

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
    });
});


document.addEventListener('DOMContentLoaded', function () {
    const rows = document.querySelectorAll('.tabla-gastos tbody tr');
    rows.forEach((row, index) => {
        row.style.setProperty('--row-index', index);
    });
});