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




// ===== FUNCIÓN PARA APLICAR FILTROS =====
const cardsConfig = {

    // ================ VEHICULOS NUEVOS ================
    // === FILA 1 ===
    unidades: {
        endpoint: "/Reportes/ObtenerUnidadesPorLinea",
        headId: "head-unidades",
        bodyId: "body-unidades"
    },
    mezcla: {
        endpoint: "/Reportes/ObtenerMezclaUtilidadBruta",
        headId: "head-mezcla",
        bodyId: "body-mezcla"
    },
    anterior: {
        endpoint: "/Reportes/ObtenerMezclaMesAñoAnterior",
        headId: "head-anterior",
        bodyId: "body-anterior"
    },


    // === FILA 2 ===
    canalbruta: {
        endpoint: "/Reportes/canalbruta",
        headId: "head-canalbruta",
        bodyId: "body-canalbruta"
    },
    canalacumulado: {
        endpoint: "/Reportes/canalacumulado",
        headId: "head-canalacumulado",
        bodyId: "body-canalacumulado"
    },
    canalanterior: {
        endpoint: "/Reportes/canalanterior",
        headId: "head-canalanterior",
        bodyId: "body-canalanterior"
    },


    // === FILA 3 ===
    incentivos: {
        endpoint: "/Reportes/incentivos",
        headId: "head-incentivos",
        bodyId: "body-incentivos"
    },
    incentivosacumulado: {
        endpoint: "/Reportes/incentivosacumulado",
        headId: "head-incentivosacumulado",
        bodyId: "body-incentivosacumulado"
    },
    incentivosanterior: {
        endpoint: "/Reportes/incentivosanterior",
        headId: "head-incentivosanterior",
        bodyId: "body-incentivosanterior"
    },


    // === FILA 4 ===
    seguros: {
        endpoint: "/Reportes/seguros",
        headId: "head-seguros",
        bodyId: "body-seguros"
    },
    segurosacumulados: {
        endpoint: "/Reportes/segurosacumulados",
        headId: "head-segurosacumulados",
        bodyId: "body-segurosacumulados"
    },
    segurosanterior: {
        endpoint: "/Reportes/segurosanterior",
        headId: "head-segurosanterior",
        bodyId: "body-segurosanterior"
    },


    // === FILA 5 ===
    gastos: {
        endpoint: "/Reportes/gastos",
        headId: "head-gastos",
        bodyId: "body-gastos"
    },
    gastosacumulados: {
        endpoint: "/Reportes/gastosacumulados",
        headId: "head-gastosacumulados",
        bodyId: "body-gastosacumulados"
    },
    gastosanterior: {
        endpoint: "/Reportes/gastosanterior",
        headId: "head-gastosanterior",
        bodyId: "body-gastosanterior"
    },



    // ================ VEHICULOS SEMINUEVOS ================
    // === FILA 1 ===
    mezclasemi: {
        endpoint: "/Reportes/mezclasemi",
        headId: "head-mezclasemi",
        bodyId: "body-mezclasemi"
    },
    mezclasemiacu: {
        endpoint: "/Reportes/mezclasemiacu",
        headId: "head-mezclasemiacu",
        bodyId: "body-mezclasemiacu"
    },
    mezclasemiante: {
        endpoint: "/Reportes/mezclasemiante",
        headId: "head-mezclasemiante",
        bodyId: "body-mezclasemiante"
    },


    // === FILA 2 ===
    segurosemi: {
        endpoint: "/Reportes/segurosemi",
        headId: "head-segurosemi",
        bodyId: "body-segurosemi"
    },
    segurosemiacu: {
        endpoint: "/Reportes/segurosemiacu",
        headId: "head-segurosemiacu",
        bodyId: "body-segurosemiacu"
    },
    segurosemiante: {
        endpoint: "/Reportes/segurosemiante",
        headId: "head-segurosemiante",
        bodyId: "body-segurosemiante"
    },


    // === FILA 3 ===
    gastossemi: {
        endpoint: "/Reportes/gastossemi",
        headId: "head-gastossemi",
        bodyId: "body-gastossemi"
    },
    gastossemiacu: {
        endpoint: "/Reportes/gastossemiacu",
        headId: "head-gastossemiacu",
        bodyId: "body-gastossemiacu"
    },
    gastossemiante: {
        endpoint: "/Reportes/gastossemiante",
        headId: "head-gastossemiante",
        bodyId: "body-gastossemiante"
    },



    // ================ REFACCIONES ================
    // === FILA 1 ===
    mezclarefa: {
        endpoint: "/Reportes/mezclarefa",
        headId: "head-mezclarefa",
        bodyId: "body-mezclarefa"
    },
    mezclarefaacu: {
        endpoint: "/Reportes/mezclarefaacu",
        headId: "head-mezclarefaacu",
        bodyId: "body-mezclarefaacu"
    },
    mezclarefaante: {
        endpoint: "/Reportes/mezclarefaante",
        headId: "head-mezclarefaante",
        bodyId: "body-mezclarefaante"
    },


    // === FILA 2 ===
    gastosrefa: {
        endpoint: "/Reportes/gastosrefa",
        headId: "head-gastosrefa",
        bodyId: "body-gastosrefa"
    },
    gastosrefaacu: {
        endpoint: "/Reportes/gastosrefaacu",
        headId: "head-gastosrefaacu",
        bodyId: "body-gastosrefaacu"
    },
    gastosrefaante: {
        endpoint: "/Reportes/gastosrefaante",
        headId: "head-gastosrefaante",
        bodyId: "body-gastosrefaante"
    },



    // ================ SERVICIO ================
    // === FILA 1 ===
    mezclaserv: {
        endpoint: "/Reportes/mezclaserv",
        headId: "head-mezclaserv",
        bodyId: "body-mezclaserv"
    },
    mezclaservacu: {
        endpoint: "/Reportes/mezclaservacu",
        headId: "head-mezclaservacu",
        bodyId: "body-mezclaservacu"
    },
    mezclaserviante: {
        endpoint: "/Reportes/mezclaserviante",
        headId: "head-mezclaserviante",
        bodyId: "body-mezclaserviante"
    },


    // === FILA 2 ===
    gastoservi: {
        endpoint: "/Reportes/gastoservi",
        headId: "head-gastoservi",
        bodyId: "body-gastoservi"
    },
    gastoserviacu: {
        endpoint: "/Reportes/gastoserviacu",
        headId: "head-gastoserviacu",
        bodyId: "body-gastoserviacu"
    },
    gastoserviante: {
        endpoint: "/Reportes/gastoserviante",
        headId: "head-gastoserviante",
        bodyId: "body-gastoserviante"
    },



    // ================ HOJALATERIA Y PINTURA ================
    // === FILA 1 ===
    mezclahp: {
        endpoint: "/Reportes/mezclahp",
        headId: "head-mezclahp",
        bodyId: "body-mezclahp"
    },
    mezclahpacu: {
        endpoint: "/Reportes/mezclahpacu",
        headId: "head-mezclahpacu",
        bodyId: "body-mezclahpacu"
    },
    mezclahpante: {
        endpoint: "/Reportes/mezclahpante",
        headId: "head-mezclahpante",
        bodyId: "body-mezclahpante"
    },


    // === FILA 2 ===
    gastoshp: {
        endpoint: "/Reportes/gastoshp",
        headId: "head-gastoshp",
        bodyId: "body-gastoshp"
    },
    gastoshpacu: {
        endpoint: "/Reportes/gastoshpacu",
        headId: "head-gastoshpacu",
        bodyId: "body-gastoshpacu"
    },
    gastoshpante: {
        endpoint: "/Reportes/gastoshpante",
        headId: "head-gastoshpante",
        bodyId: "body-gastoshpante"
    },



    // ================ UTILIDAD DE LA OPERACION  ================
    // === FILA 1 ===
    uti1: {
        endpoint: "/Reportes/uti1",
        headId: "head-uti1",
        bodyId: "body-uti1"
    },
    uti2: {
        endpoint: "/Reportes/uti2",
        headId: "head-uti2",
        bodyId: "body-uti2"
    },
    uti3: {
        endpoint: "/Reportes/uti3",
        headId: "head-uti3",
        bodyId: "body-uti3"
    },


    // === FILA 2 ===
    otrosgastos: {
        endpoint: "/Reportes/otrosgastos",
        headId: "head-otrosgastos",
        bodyId: "body-otrosgastos"
    },
    otrosgastosacu: {
        endpoint: "/Reportes/otrosgastosacu",
        headId: "head-otrosgastosacu",
        bodyId: "body-otrosgastosacu"
    },
    otrosgastosante: {
        endpoint: "/Reportes/otrosgastosante",
        headId: "head-otrosgastosante",
        bodyId: "body-otrosgastosante"
    },



    // ================ UTILIDAD ANTES DE IMPUESTO  ================
    // === FILA 1 ===
    costouti: {
        endpoint: "/Reportes/costouti",
        headId: "head-costouti",
        bodyId: "body-costouti"
    },
    costoutiacu: {
        endpoint: "/Reportes/costoutiacu",
        headId: "head-costoutiacu",
        bodyId: "body-costoutiacu"
    },
    costoutiante: {
        endpoint: "/Reportes/costoutiante",
        headId: "head-costoutiante",
        bodyId: "body-costoutiante"
    },



    // ================ UTILIDAD NETA  ================
    // === FILA 1 ===
    impuestos1: {
        endpoint: "/Reportes/impuestos1",
        headId: "head-impuestos1",
        bodyId: "body-impuestos1"
    },
    impuestos2: {
        endpoint: "/Reportes/impuestos2",
        headId: "head-impuestos2",
        bodyId: "body-impuestos2"
    },
    impuestos3: {
        endpoint: "/Reportes/impuestos3",
        headId: "head-impuestos3",
        bodyId: "body-impuestos3"
    },



    // ================ CUADROS DE RESUMEN  ================

    // === VEHICULOS NUEVOS ===
    acunuevos: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acunuevos",
        bodyId: "body-acunuevos"
    },
    actnuevos: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actnuevos",
        bodyId: "body-actnuevos"
    },
    amanuevos: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amanuevos",
        bodyId: "body-amanuevos"
    },


    // === SEMI NUEVOS ===
    acusemi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acusemi",
        bodyId: "body-acusemi"
    },
    actsemi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actsemi",
        bodyId: "body-actsemi"
    },
    amasemi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amasemi",
        bodyId: "body-amasemi"
    },


    // === REFACCIONES ===
    acurefa: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acurefa",
        bodyId: "body-acurefa"
    },
    actrefa: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actrefa",
        bodyId: "body-actrefa"
    },
    amarefa: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amarefa",
        bodyId: "body-amarefa"
    },


    // === SERVICIO ===
    acuservi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acuservi",
        bodyId: "body-acuservi"
    },
    actservi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actservi",
        bodyId: "body-actservi"
    },
    amaservi: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amaservi",
        bodyId: "body-amaservi"
    },


    // === HOJALATERIA Y PINTURA ===
    acuhyp: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acuhyp",
        bodyId: "body-acuhyp"
    },
    acthyp: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acthyp",
        bodyId: "body-acthyp"
    },
    amahyp: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amahyp",
        bodyId: "body-amahyp"
    },


    // === UTILIDAD DE LA OPERACION ===
    acuuti: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acuuti",
        bodyId: "body-acuuti"
    },
    actuti: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actuti",
        bodyId: "body-actuti"
    },
    amauti: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amauti",
        bodyId: "body-amauti"
    },


    // === UTILIDAD DE LA OPERACION ===
    acuimpu: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acuimpu",
        bodyId: "body-acuimpu"
    },
    actimpu: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actimpu",
        bodyId: "body-actimpu"
    },
    amaimpu: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amaimpu",
        bodyId: "body-amaimpu"
    },


    // === UTILIDAD DE LA OPERACION ===
    acuneta: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-acuneta",
        bodyId: "body-acuneta"
    },
    actneta: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-actneta",
        bodyId: "body-actneta"
    },
    amaneta: {
        endpoint: "/Reportes/acunuevos",
        headId: "head-amaneta",
        bodyId: "body-amaneta"
    }

};







// Modificar aplicarFiltros para que recorra todas las cards
function aplicarFiltros() {
    console.log("Ejecutando aplicarFiltros...");
    console.log("Marca seleccionada:", marcaSeleccionada);
    console.log("Sucursal seleccionada:", sucursalSeleccionada);
    console.log("Mes seleccionado:", mesSeleccionado);

    const params = new URLSearchParams();
    if (marcaSeleccionada) params.append("marca", marcaSeleccionada);
    if (sucursalSeleccionada) params.append("sucursal", sucursalSeleccionada);

    let mesEnviar = mesSeleccionado || (new Date().getMonth() + 1);
    params.append("mes", mesEnviar);

    const promesas = Object.keys(cardsConfig).map(cardKey => {
        const cfg = cardsConfig[cardKey];

        // === Mostrar spinner antes de la carga ===
        const body = document.getElementById(cfg.bodyId);
        body.innerHTML = `<tr><td colspan="100%"><div class="spinner"></div></td></tr>`;

        return fetch(`${cfg.endpoint}?${params.toString()}`)
            .then(res => res.json())
            .then(data => ({ cfg, data }))
            .catch(err => {
                console.error(`Error al cargar ${cardKey}:`, err);
                return { cfg, data: [] };
            });
    });

    Promise.all(promesas).then(resultados => {
        resultados.forEach(({ cfg, data }) => {
            renderizarTabla(cfg.headId, cfg.bodyId, data);
        });
    });
}



function renderizarTabla(headId, bodyId, data) {
    const head = document.getElementById(headId);
    const body = document.getElementById(bodyId);

    if (!data.length) {
        head.innerHTML = "";
        body.innerHTML = "<tr><td colspan='100%'>Sin datos</td></tr>";
        return;
    }

    // Construir el HTML en memoria (join) en vez de múltiples manipulaciones DOM
    const headers = Object.keys(data[0]);
    const headHtml = headers.map(h => `<th>${h}</th>`).join("");
    const bodyHtml = data.map(row => {
        return `<tr>${headers.map(h => `<td>${row[h] ?? ""}</td>`).join("")}</tr>`;
    }).join("");

    // Solo actualizar el DOM una vez
    head.innerHTML = headHtml;
    body.innerHTML = bodyHtml;
}



// ===== EJECUTAR AL CARGAR LA PÁGINA =====
document.addEventListener('DOMContentLoaded', function () {
    aplicarFiltros();
});

























// Función para alternar secciones de cards
function toggleSection(header) {
    const seccion = header.parentElement;
    seccion.classList.toggle('collapsed');

    const icon = header.querySelector('i');
    icon.classList.toggle('fa-chevron-down');
    icon.classList.toggle('fa-chevron-up');
}

// Opcional: Inicializar todas las secciones como colapsadas al cargar
document.addEventListener('DOMContentLoaded', function () {
    const secciones = document.querySelectorAll('.seccion-cards');
    secciones.forEach(seccion => {
        seccion.classList.add('collapsed');
        const icon = seccion.querySelector('.seccion-header i');
        if (icon) {
            icon.classList.remove('fa-chevron-down');
            icon.classList.add('fa-chevron-up');
        }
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