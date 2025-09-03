// ===== VARIABLES GLOBALES =====
let marcaSeleccionada = "";
let sucursalSeleccionada = "";
let mesSeleccionado = "";

// Mapa de meses a números
const mapaMeses = {
    "Enero": 1,
    "Febrero": 2,
    "Marzo": 3,
    "Abril": 4,
    "Mayo": 5,
    "Junio": 6,
    "Julio": 7,
    "Agosto": 8,
    "Septiembre": 9,
    "Octubre": 10,
    "Noviembre": 11,
    "Diciembre": 12
};

// ===== EVENTOS INICIALES =====
document.addEventListener('DOMContentLoaded', function () {
    cargarMarcas();
    cargarMeses();
});;

// ===== CARGAR MARCAS =====
function cargarMarcas() {
    fetch('/Reportes/ObtenerMarcas')
        .then(res => res.json())
        .then(data => {
            const contenedor = document.getElementById('marcas-container');
            contenedor.innerHTML = "";

            data.forEach(marca => {
                const btn = document.createElement('button');
                btn.className = 'boton-filtro';
                btn.textContent = marca;
                btn.addEventListener('click', function () {
                    // Quitar "active" de marcas
                    document.querySelectorAll('#marcas-container .boton-filtro')
                        .forEach(b => b.classList.remove('active'));
                    this.classList.add('active');

                    // Guardar nueva marca
                    marcaSeleccionada = marca;

                    // Reiniciar sucursal seleccionada
                    sucursalSeleccionada = "";

                    // Quitar "active" de sucursales y limpiar contenedor
                    const contSuc = document.getElementById('sucursales-container');
                    contSuc.innerHTML = "";

                    // Cargar sucursales nuevas
                    cargarSucursales(marca);

                    // Aplicar filtros sin sucursal seleccionada
                    aplicarFiltros();
                });
                contenedor.appendChild(btn);
            });
        })
        .catch(err => console.error("Error al cargar marcas:", err));
}



// ===== CARGAR SUCURSALES =====
function cargarSucursales(marca) {
    fetch(`/Reportes/ObtenerSucursal?marca=${encodeURIComponent(marca)}`)
        .then(res => res.json())
        .then(data => {
            const contenedor = document.getElementById('sucursales-container');
            contenedor.innerHTML = "";

            data.forEach(suc => {
                const btn = document.createElement('button');
                btn.className = 'boton-filtro';
                btn.textContent = suc.nombre;
                btn.addEventListener('click', function () {
                    document.querySelectorAll('#sucursales-container .boton-filtro').forEach(b => b.classList.remove('active'));
                    this.classList.add('active');
                    sucursalSeleccionada = suc.nombre;
                    aplicarFiltros();
                });
                contenedor.appendChild(btn);
            });
        })
        .catch(err => console.error("Error al cargar sucursales:", err));
}




// ===== CARGAR MESES =====
function cargarMeses() {
    fetch('/Reportes/ObtenerMeses')
        .then(res => res.json())
        .then(data => {
            const contenedor = document.getElementById('meses-container');
            contenedor.innerHTML = "";

            data.forEach(mes => {
                const btn = document.createElement('button');
                btn.className = 'boton-filtro';
                btn.textContent = mes;
                btn.addEventListener('click', function () {
                    document.querySelectorAll('#meses-container .boton-filtro').forEach(b => b.classList.remove('active'));
                    this.classList.add('active');
                    // Guardar como número usando el mapa
                    mesSeleccionado = mapaMeses[mes] || mes;
                    aplicarFiltros();
                });
                contenedor.appendChild(btn);
            });
        })
        .catch(err => console.error("Error al cargar meses:", err));
}


// ===== CONFIGURACIÓN DE CARDS =====
const cardsConfig = {
    // ================ VEHICULOS NUEVOS ================
    unidades: { bodyId: "body-unidades" },
    mezcla: { bodyId: "body-mezcla" },
    anterior: { bodyId: "body-anterior" },
    canalbruta: { bodyId: "body-canalbruta" },
    canalacumulado: { bodyId: "body-canalacumulado" },
    canalanterior: { bodyId: "body-canalanterior" },
    incentivos: { bodyId: "body-incentivos" },
    incentivosacumulados: { bodyId: "body-incentivosacumulado" },
    incentivosanterior: { bodyId: "body-incentivosanterior" },
    seguros: { bodyId: "body-seguros" },
    segurosacumulados: { bodyId: "body-segurosacumulados" },
    segurosanterior: { bodyId: "body-segurosanterior" },
    gastos: { bodyId: "body-gastos" },
    gastos_1: { bodyId: "body-gastos_1" },
    gastos_2: { bodyId: "body-gastos_2" },
    gastosacumulados: { bodyId: "body-gastosacumulados" },
    gastosacumulados_1: { bodyId: "body-gastosacumulados_1" },
    gastosacumulados_2: { bodyId: "body-gastosacumulados_2" },
    gastosanterior: { bodyId: "body-gastosanterior" },
    gastosanterior_1: { bodyId: "body-gastosanterior_1" },
    gastosanterior_2: { bodyId: "body-gastosanterior_2" },

    // ================ SEMINUEVOS ================
    mezclasemi: { bodyId: "body-mezclasemi" },
    mezclasemiacu: { bodyId: "body-mezclasemiacu" },
    mezclasemiante: { bodyId: "body-mezclasemiante" },
    segurosemi: { bodyId: "body-segurosemi" },
    segurosemiacu: { bodyId: "body-segurosemiacu" },
    segurosemiante: { bodyId: "body-segurosemiante" },

    // ================ REFACCIONES ================
    mezclarefa: { bodyId: "body-mezclarefa" },
    mezclarefaacu: { bodyId: "body-mezclarefaacu" },
    mezclarefaante: { bodyId: "body-mezclarefaante" },

    // ================ SERVICIO ================
    mezclaserv: { bodyId: "body-mezclaserv" },
    mezclaservacu: { bodyId: "body-mezclaservacu" },
    mezclaserviante: { bodyId: "body-mezclaserviante" },

    // ================ HYP ================
    mezclahp: { bodyId: "body-mezclahp" },
    mezclahpacu: { bodyId: "body-mezclahpacu" },
    mezclahpante: { bodyId: "body-mezclahpante" },

    // ================ GENERAL ================
    general: { bodyId: "body-general" },
    general_1: { bodyId: "body-general_1" },
    general_2: { bodyId: "body-general_2" },
    generalacumulado: { bodyId: "body-generalacumulado" },
    generalacumulado_1: { bodyId: "body-generalacumulado_1" },
    generalacumulado_2: { bodyId: "body-generalacumulado_2" },
    generalanterior: { bodyId: "body-generalanterior" },
    generalanterior_1: { bodyId: "body-generalanterior_1" },
    generalanterior_2: { bodyId: "body-generalanterior_2" },
};

// ===== MAPEO DE SECCIONES A MÓDULOS =====
const seccionesModulos = {
    "nuevos": [
        "unidades", "mezcla", "anterior",
        "canalbruta", "canalacumulado", "canalanterior",
        "incentivos", "incentivosacumulados", "incentivosanterior",
        "seguros", "segurosacumulados", "segurosanterior",
        "gastos", "gastos_1", "gastos_2",
        "gastosacumulados", "gastosacumulados_1", "gastosacumulados_2",
        "gastosanterior", "gastosanterior_1", "gastosanterior_2"
    ],
    "seminuevos": [
        "mezclasemi", "mezclasemiacu", "mezclasemiante",
        "segurosemi", "segurosemiacu", "segurosemiante"
    ],
    "refacciones": [
        "mezclarefa", "mezclarefaacu", "mezclarefaante"
    ],
    "servicio": [
        "mezclaserv", "mezclaservacu", "mezclaserviante"
    ],
    "hyp": [
        "mezclahp", "mezclahpacu", "mezclahpante"
    ],
    "general": [
        "general", "general_1", "general_2",
        "generalacumulado", "generalacumulado_1", "generalacumulado_2",
        "generalanterior", "generalanterior_1", "generalanterior_2"
    ]
};

// ===== VARIABLE GLOBAL PARA CONTROLAR PETICIONES =====
let abortController = null;
// Control de secciones ya cargadas
let seccionesCargadas = new Set();

// ===== FUNCIÓN PARA CARGAR UNA SECCIÓN ESPECÍFICA =====
async function cargarSeccion(seccion) {
    console.log(`Cargando sección: ${seccion}`);

    // Si ya se cargó esta sección, no hacer nada
    if (seccionesCargadas.has(seccion)) {
        console.log(`Sección ${seccion} ya estaba cargada`);
        return;
    }

    // Obtener los módulos de esta sección
    const modulos = seccionesModulos[seccion];
    if (!modulos) {
        console.warn(`No se encontraron módulos para la sección: ${seccion}`);
        return;
    }

    // 🚫 Si había una petición previa, la cancelamos
    if (abortController) {
        abortController.abort();
    }
    abortController = new AbortController();

    const paramsBase = new URLSearchParams();
    if (marcaSeleccionada) paramsBase.append("marca", marcaSeleccionada);
    if (sucursalSeleccionada) paramsBase.append("sucursal", sucursalSeleccionada);

    let mesEnviar = mesSeleccionado || (new Date().getMonth() + 1);
    paramsBase.append("mes", mesEnviar);

    // === Mostrar spinner solo en los cuerpos de esta sección ===
    modulos.forEach(modulo => {
        const cfg = cardsConfig[modulo];
        if (cfg) {
            const body = document.getElementById(cfg.bodyId);
            if (body) body.innerHTML = `<tr><td colspan="100%"><div class="spinner"></div></td></tr>`;
        }
    });

    // === Carga progresiva módulo por módulo para esta sección ===
    for (const modulo of modulos) {
        const cfg = cardsConfig[modulo];
        const body = document.getElementById(cfg.bodyId);
        if (!body) continue;

        try {
            const params = new URLSearchParams(paramsBase.toString());
            params.append("modulos", modulo);

            const res = await fetch(`/Reportes/ObtenerMultiplesReportes?${params.toString()}`, {
                signal: abortController.signal
            });
            const data = await res.json();

            const cardData = data[modulo] || [];
            renderizarTabla(body, cardData);

        } catch (err) {
            if (err.name === "AbortError") {
                console.log(`⏹️ Petición cancelada en módulo: ${modulo}`);
                break;
            } else {
                console.error(`❌ Error cargando módulo ${modulo}:`, err);
                body.innerHTML = "<tr><td colspan='100%'>Error al cargar</td></tr>";
            }
        }
    }

    // Marcar la sección como cargada
    seccionesCargadas.add(seccion);
}

// ===== FUNCIÓN PARA RECARGAR TODAS LAS SECCIONES ABIERTAS =====
async function aplicarFiltros() {
    console.log("Ejecutando aplicarFiltros...");
    console.log("Marca seleccionada:", marcaSeleccionada);
    console.log("Sucursal seleccionada:", sucursalSeleccionada);
    console.log("Mes seleccionado:", mesSeleccionado);

    // Limpiar el set de secciones cargadas para forzar recarga
    seccionesCargadas.clear();

    // Obtener todas las secciones que están abiertas (no collapsed)
    const seccionesAbiertas = document.querySelectorAll('.seccion-cards:not(.collapsed)');

    // Cargar cada sección abierta
    for (const seccionElement of seccionesAbiertas) {
        const headerElement = seccionElement.querySelector('.seccion-header[data-seccion]');
        if (headerElement) {
            const seccion = headerElement.getAttribute('data-seccion');
            await cargarSeccion(seccion);
        }
    }
}

// ===== FUNCIÓN MODIFICADA PARA ALTERNAR SECCIONES =====
function toggleSection(header) {
    const seccion = header.parentElement;
    const estabaColapsada = seccion.classList.contains('collapsed');

    seccion.classList.toggle('collapsed');

    const icon = header.querySelector('i');
    icon.classList.toggle('fa-chevron-down');
    icon.classList.toggle('fa-chevron-up');

    // Si la sección se está expandiendo (estaba colapsada), cargar sus datos
    if (estabaColapsada) {
        const seccionData = header.getAttribute('data-seccion');
        if (seccionData) {
            cargarSeccion(seccionData);
        }
    }
}

// ===== FUNCION PARA RENDERIZAR TABLA =====
function renderizarTabla(body, data) {
    if (!data.length) {
        body.innerHTML = "<tr><td colspan='100%'>Sin datos</td></tr>";
        return;
    }

    const headers = Object.keys(data[0]);
    const headHtml = headers.map(h => `<th>${h}</th>`).join("");
    const bodyHtml = data.map(row =>
        `<tr>${headers.map(h => `<td>${row[h] ?? ""}</td>`).join("")}</tr>`
    ).join("");

    // Asumimos que el <thead> ya está definido en el HTML con id correspondiente
    const thead = body.parentElement.querySelector("thead");
    if (thead) thead.innerHTML = headHtml;

    body.innerHTML = bodyHtml;
}

// ===== EJECUTAR AL CARGAR LA PÁGINA =====
document.addEventListener('DOMContentLoaded', function () {
    // Inicializar todas las secciones como colapsadas
    const secciones = document.querySelectorAll('.seccion-cards');
    secciones.forEach(seccion => {
        seccion.classList.add('collapsed');
        const icon = seccion.querySelector('.seccion-header i');
        if (icon) {
            icon.classList.remove('fa-chevron-down');
            icon.classList.add('fa-chevron-up');
        }
    });

    // NO cargar nada automáticamente - solo cuando el usuario abra una sección
    console.log("Página cargada. Las secciones se cargarán cuando el usuario las abra.");
});



document.querySelectorAll('.excel-icon').forEach(icon => {
    icon.addEventListener('click', function (e) {
        e.preventDefault();

        const palabraFija = this.getAttribute('data-word');

        // Obtener año actual
        const anioSeleccionado = new Date().getFullYear();

        // Si mesSeleccionado no tiene valor, usar el mes actual (0=Enero, +1 para 1-12)
        const mes = mesSeleccionado && mesSeleccionado !== "" ? mesSeleccionado : (new Date().getMonth() + 1);

        const url = `/Reportes/ExportarExcel?baseName=${encodeURIComponent(palabraFija)}&marca=${encodeURIComponent(marcaSeleccionada)}&sucursal=${encodeURIComponent(sucursalSeleccionada)}&mes=${encodeURIComponent(mes)}&anio=${encodeURIComponent(anioSeleccionado)}`;

        fetch(url)
            .then(res => res.json())
            .then(data => {
                if (data.error) {
                    alert("Error: " + data.error);
                    return;
                }

                // Crear workbook
                const wb = XLSX.utils.book_new();
                const ws = XLSX.utils.json_to_sheet(data);
                XLSX.utils.book_append_sheet(wb, ws, "Reporte");

                // Descargar Excel
                XLSX.writeFile(wb, `Reporte_${palabraFija}_${anioSeleccionado}.xlsx`);
            })
            .catch(err => {
                console.error(err);
                alert("Ocurrió un error al generar el Excel");
            });
    });
});










/*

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

*/