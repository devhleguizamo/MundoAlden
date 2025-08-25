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

// ===== CONFIGURACIÓN DE TABLAS =====
const cardsConfig = {
    unidades: {
        endpoint: "/Reportes/tablaresumen",
        headId: "reporte-header",
        bodyId: "reporte-body"
    }
};

// ===== EVENTOS INICIALES =====
document.addEventListener('DOMContentLoaded', function () {
    cargarMarcas();
    cargarMeses();
});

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
        body.innerHTML = `<tr><td colspan="100%"><div class="spinner">Cargando...</div></td></tr>`;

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

// ===== FUNCIÓN PARA RENDERIZAR LA TABLA =====
function renderizarTabla(headId, bodyId, data) {
    const head = document.getElementById(headId);
    const body = document.getElementById(bodyId);

    if (!data || !data.length) {
        head.innerHTML = "";
        body.innerHTML = "<tr><td colspan='100%'>Sin datos</td></tr>";
        return;
    }

    // Construir el HTML en memoria (join) en vez de múltiples manipulaciones DOM
    const headers = Object.keys(data[0]);
    const headHtml = headers.map(h => `<th>${h}</th>`).join("");
    const bodyHtml = data.map((row, index) => {
        // Agregar estilo inline para el delay de animación basado en el índice
        return `<tr style="--row-index: ${index + 1};">${headers.map(h => `<td>${row[h] ?? ""}</td>`).join("")}</tr>`;
    }).join("");

    // Solo actualizar el DOM una vez
    head.innerHTML = headHtml;
    body.innerHTML = bodyHtml;

    // Forzar reflow para reiniciar animaciones
    reiniciarAnimaciones(body);
}

// ===== FUNCIÓN PARA REINICIAR ANIMACIONES =====
function reiniciarAnimaciones(element) {
    // Remover y reaplicar las animaciones
    element.style.animation = 'none';
    // Trigger reflow
    void element.offsetWidth;
    // Reaplicar animación
    element.style.animation = null;

    // También reiniciar animaciones de las filas
    const rows = element.querySelectorAll('tr');
    rows.forEach(row => {
        row.style.animation = 'none';
        void row.offsetWidth;
        row.style.animation = null;
    });
}

// ===== MODIFICAR EL CSS PARA USAR LA VARIABLE --row-index =====
// Agrega esto a tu CSS o modifica el existente:
/*
#reporte-body tr {
    animation-delay: calc(0.1s * var(--row-index, 1));
}
*/