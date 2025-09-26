let contadores = {
    'PENDIENTE': 0,
    'EN REVISION': 0,
    'AUTORIZADA': 0,
    'RECHAZADA': 0,
    'SIN COMISION': 0
};

document.addEventListener("DOMContentLoaded", async () => {
    try {
        console.log("Marca:", window.marca, "Sucursal:", window.sucursal);
        await cargarFiltros();
        cargarVistaDinamica();
        agregarBotonLimpiar();
    } catch (e) {
        console.error("Error inicial:", e);
        mostrarError("Error al cargar la página");
    }
});

async function cargarFiltros() {
    try {
        const r = await fetch(`/Comisiones/ObtenerFiltros?marca=${window.marca}&sucursal=${window.sucursal}`);
        if (!r.ok) throw new Error("Error al cargar filtros");

        const d = await r.json();
        if (d.error) throw new Error(d.error);

        // Llenar selects (excepto estatus que ya está definido en HTML)
        llenarSelect('.vendedor', d.vendedores);
        llenarSelect('.ejercicio', d.ejercicios);
        llenarSelect('.periodo', d.periodos);
        // NO llenar estatus: ya está definido en HTML

        console.log("Filtros cargados correctamente");
    } catch (error) {
        console.error("Error cargando filtros:", error);
        mostrarError("Error al cargar los filtros");
    }
}

function llenarSelect(selector, datos) {
    const select = document.querySelector(selector);
    if (select && Array.isArray(datos)) {
        select.innerHTML = '<option value="">Todos</option>';
        datos.forEach(item => {
            select.innerHTML += `<option value="${item}">${item}</option>`;
        });
    }
}

function cargarVistaDinamica() {
    console.log("Iniciando carga de vista dinámica...");

    const contenedorTabla = document.querySelector('.tabla');
    if (!contenedorTabla) {
        console.error("No se encontró el contenedor de la tabla");
        return;
    }

    mostrarCargando();
    const filtros = obtenerFiltros();
    console.log("Filtros aplicados:", filtros);

    fetch('/Comisiones/ObtenerVistaDinamicaAutorizador', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(filtros)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP Error ${response.status}: ${response.statusText}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data.success) {
                throw new Error(data.message || 'Error en el servidor');
            }

            if (!data.encabezados || !data.registros) {
                throw new Error('Datos inválidos recibidos del servidor');
            }

            console.log(`Vista cargada: ${data.registros.length} registros`);
            llenarTabla(data.encabezados, data.registros);

            if (data.registros.length === 0) {
                mostrarMensaje("No se encontraron registros con los filtros aplicados");
            }
        })
        .catch(error => {
            console.error('Error cargando vista:', error);
            mostrarError(`Error al cargar datos: ${error.message}`);
        })
        .finally(() => {
            ocultarCargando();
        });
}

function obtenerFiltros() {
    return {
        marca: window.marca || "",
        sucursal: window.sucursal || "",
        vendedor: document.querySelector(".vendedor")?.value || "",
        ejercicio: document.querySelector(".ejercicio")?.value || "",
        periodo: document.querySelector(".periodo")?.value || "",
        vin: document.querySelector(".vin")?.value?.trim() || "",
        estatus: document.querySelector(".estatus")?.value || ""
    };
}

// Event listener para el formulario de filtros
document.getElementById("filtroForm")?.addEventListener("submit", async (e) => {
    e.preventDefault();
    console.log("Aplicando filtros...");

    mostrarCargando();
    const filtros = obtenerFiltros();
    console.log("Filtros a enviar:", filtros);

    try {
        const response = await fetch('/Comisiones/ObtenerVistaDinamicaAutorizador', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: JSON.stringify(filtros)
        });

        if (!response.ok) {
            throw new Error(`HTTP Error ${response.status}: ${response.statusText}`);
        }

        const data = await response.json();
        if (!data.success) {
            throw new Error(data.message || "Error en el servidor");
        }

        llenarTabla(data.encabezados, data.registros);

        if (data.registros.length === 0) {
            mostrarMensaje("No se encontraron registros con los filtros aplicados");
        } else {
            mostrarMensaje(`Se encontraron ${data.registros.length} registro(s)`);
        }

    } catch (error) {
        console.error("Error aplicando filtros:", error);
        mostrarError(`Error al filtrar datos: ${error.message}`);
    } finally {
        ocultarCargando();
    }
});

function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    if (!tabla) {
        mostrarError("No se encontró la tabla en el DOM");
        return;
    }

    // Limpiar tabla
    tabla.innerHTML = '';

    // Encontrar índices de columnas importantes
    const indices = {
        vin: encabezados.findIndex(col => col.toUpperCase() === 'VIN'),
        estatus: encabezados.findIndex(col => col.toUpperCase() === 'ESTATUS'),
        vendedor: encabezados.findIndex(col => col.toUpperCase() === 'VENDEDOR'),
        movimiento: encabezados.findIndex(col => col.toUpperCase() === 'MOVIMIENTO'),
        folio: encabezados.findIndex(col => col.toUpperCase() === 'FOLIO'),
        concepto: encabezados.findIndex(col => col.toUpperCase() === 'CONCEPTO')
    };

    if (indices.vin === -1) {
        mostrarError("No se encontró la columna VIN en los datos");
        return;
    }

    // Resetear contadores
    Object.keys(contadores).forEach(key => contadores[key] = 0);

    // Crear colgroup para mejor control de columnas
    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => {
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });
    // Columna adicional para el botón de detalle
    const colDetalle = document.createElement('col');
    colgroup.appendChild(colDetalle);
    tabla.appendChild(colgroup);

    // Crear header
    const thead = document.createElement('thead');
    const headerRow = document.createElement('tr');

    encabezados.forEach(encabezado => {
        const th = document.createElement('th');
        th.textContent = encabezado;
        if (encabezado.toUpperCase() === 'ESTATUS') {
            th.classList.add('estatus-td');
        }
        headerRow.appendChild(th);
    });

    // Header para columna de detalle
    const thDetalle = document.createElement('th');
    thDetalle.textContent = 'Detalle';
    headerRow.appendChild(thDetalle);

    thead.appendChild(headerRow);

    // Crear body
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const row = document.createElement('tr');
        const cell = document.createElement('td');
        cell.colSpan = encabezados.length + 1;
        cell.textContent = 'No hay registros para mostrar';
        cell.style.cssText = 'text-align:center;padding:20px;color:#666;font-style:italic';
        row.appendChild(cell);
        tbody.appendChild(row);
    } else {
        registros.forEach(registro => {
            const row = document.createElement('tr');

            // Crear celdas para cada columna de datos
            registro.forEach((valor, index) => {
                const cell = document.createElement('td');

                if (index === indices.estatus && valor) {
                    // Celda especial para estatus
                    crearEstatus(cell, valor);
                } else {
                    // Celda normal
                    cell.textContent = valor || '';
                }

                row.appendChild(cell);
            });

            // Agregar celda de detalle
            const cellDetalle = crearBotonDetalle(registro, indices);
            row.appendChild(cellDetalle);

            tbody.appendChild(row);
        });
    }

    // Ensamblar tabla
    tabla.appendChild(thead);
    tabla.appendChild(tbody);

    // Actualizar contadores
    actualizarContadores();

    console.log("Tabla renderizada correctamente");
}

function crearEstatus(celda, valor) {
    celda.className = 'estatus-td';

    const contenedor = document.createElement('div');
    contenedor.className = 'contenedor-estatus';

    const span = document.createElement('span');
    span.className = 'estatus';

    const icono = document.createElement('i');
    icono.className = 'fas estatus-icono';

    // 🔥 Mapeo SIMPLIFICADO y EXACTO con los valores del backend
    const configuracionEstatus = {
        'PENDIENTE': {
            clase: 'pend-autorizar',
            icono: 'fa-clock',
            texto: 'PENDIENTE',
            contador: 'PENDIENTE'
        },
        'EN REVISION': {
            clase: 'en-revision',
            icono: 'fa-search',
            texto: 'EN REVISION',
            contador: 'EN REVISION'
        },
        'AUTORIZADA': {
            clase: 'autorizada',
            icono: 'fa-check-circle',
            texto: 'AUTORIZADA',
            contador: 'AUTORIZADA'
        },
        'SIN COMISION': {
            clase: 'sin-comision',
            icono: 'fa-ban',
            texto: 'SIN COMISION',
            contador: 'SIN COMISION'
        },
        'RECHAZADA': {
            clase: 'rechazada',
            icono: 'fa-times-circle',
            texto: 'RECHAZADA',
            contador: 'RECHAZADA'
        }
    };

    // Normalizar el valor y obtener configuración
    const valorNormalizado = valor ? valor.toUpperCase().trim() : 'SIN COMISION';
    const config = configuracionEstatus[valorNormalizado] || configuracionEstatus['SIN COMISION'];

    // Aplicar configuración
    span.classList.add(config.clase);
    icono.classList.add(config.icono);
    span.textContent = config.texto;

    // Incrementar contador correspondiente
    if (contadores.hasOwnProperty(config.contador)) {
        contadores[config.contador]++;
    }

    // Ensamblar elementos
    span.insertBefore(icono, span.firstChild);
    span.insertBefore(document.createTextNode(' '), span.childNodes[1]);
    contenedor.appendChild(span);
    celda.appendChild(contenedor);
}

function crearBotonDetalle(registro, indices) {
    const celda = document.createElement('td');
    const boton = document.createElement('button');
    boton.className = 'btn btn-link p-0';
    boton.title = 'Ver detalle';

    const imagen = document.createElement('img');
    imagen.src = "https://img.icons8.com/pulsar-gradient/48/view-file.png";
    imagen.alt = "Ver detalle";
    imagen.style.cssText = "width:24px;height:24px;cursor:pointer";

    boton.onclick = () => {
        const parametros = new URLSearchParams({
            vin: registro[indices.vin] || '',
            marca: window.marca || '',
            sucursal: window.sucursal || '',
            nombre: window.user || '',
            vendedor: registro[indices.vendedor] || '',
            movimiento: registro[indices.movimiento] || '',
            folio: registro[indices.folio] || '',
            concepto: registro[indices.concepto] || ''
        });

        const url = `/Comisiones/Autorizador_dtll?${parametros.toString()}`;
        console.log("Navegando a:", url);
        window.location.href = url;
    };

    boton.appendChild(imagen);
    celda.appendChild(boton);
    return celda;
}

function actualizarContadores() {
    let contenedorContadores = document.getElementById("estatusCounters");

    if (!contenedorContadores) {
        contenedorContadores = document.createElement("div");
        contenedorContadores.id = "estatusCounters";
        contenedorContadores.className = "estatus-counters";

        // Buscar dónde insertar los contadores
        const referencia = document.querySelector(".filtro") ||
            document.querySelector(".container") ||
            document.body;

        if (referencia === document.body) {
            document.body.insertBefore(contenedorContadores, document.querySelector('.tabla'));
        } else {
            referencia.appendChild(contenedorContadores);
        }
    }

    // Generar HTML de contadores con iconos
    contenedorContadores.innerHTML = `
        <span class="chip estatus pend-autorizar">
            <i class="fas fa-clock estatus-icono"></i> 
            PENDIENTE: ${contadores.PENDIENTE}
        </span>
        <span class="chip estatus en-revision">
            <i class="fas fa-search estatus-icono"></i> 
            EN REVISION: ${contadores['EN REVISION']}
        </span>
        <span class="chip estatus autorizada">
            <i class="fas fa-check-circle estatus-icono"></i> 
            AUTORIZADA: ${contadores.AUTORIZADA}
        </span>
        
        <span class="chip estatus sin-comision">
            <i class="fas fa-ban estatus-icono"></i> 
            SIN COMISION: ${contadores['SIN COMISION']}
        </span>
    `;
}

function agregarBotonLimpiar() {
    // Evitar duplicar el botón
    if (document.getElementById('limpiarFiltros')) return;

    const formulario = document.getElementById('filtroForm');
    if (!formulario) {
        console.warn("No se encontró el formulario de filtros");
        return;
    }

    const botonLimpiar = document.createElement('button');
    botonLimpiar.type = 'button';
    botonLimpiar.id = 'limpiarFiltros';
    botonLimpiar.className = 'btn btn-secondary';
    botonLimpiar.textContent = 'Limpiar Filtros';
    botonLimpiar.style.marginLeft = '10px';
    botonLimpiar.title = 'Limpiar todos los filtros aplicados';

    botonLimpiar.onclick = () => {
        console.log("Limpiando filtros...");

        // Limpiar todos los campos de filtro
        const selectores = ['.vendedor', '.ejercicio', '.periodo', '.vin', '.estatus'];
        selectores.forEach(selector => {
            const elemento = document.querySelector(selector);
            if (elemento) {
                elemento.value = "";
            }
        });

        // Recargar vista sin filtros
        cargarVistaDinamica();
        mostrarMensaje("Filtros limpiados correctamente");
    };

    // Buscar dónde insertar el botón
    const botonEnviar = formulario.querySelector('button[type="submit"]');
    if (botonEnviar?.parentNode) {
        botonEnviar.parentNode.insertBefore(botonLimpiar, botonEnviar.nextSibling);
    } else {
        formulario.appendChild(botonLimpiar);
    }
}

// Funciones de utilidad para UI
function mostrarCargando() {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) {
        contenedor.innerHTML = '<div class="cargando">🔄 Cargando datos...</div>';
    }
}

function ocultarCargando() {
    const cargando = document.querySelector('.cargando');
    if (cargando) {
        cargando.remove();
    }
}

function mostrarError(mensaje) {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) {
        contenedor.innerHTML = `
            <div class="error">
                <i class="fas fa-exclamation-triangle"></i>
                ${mensaje}
            </div>
        `;
    }
    console.error("Error mostrado:", mensaje);
}

function mostrarMensaje(mensaje) {
    // Remover mensaje anterior si existe
    const mensajeAnterior = document.getElementById('mensajeFiltro');
    if (mensajeAnterior) {
        mensajeAnterior.remove();
    }

    // Crear nuevo mensaje
    const contenedorMensaje = document.createElement('div');
    contenedorMensaje.id = 'mensajeFiltro';
    contenedorMensaje.innerHTML = `
        <div>
            <i class="fas fa-info-circle"></i>
            <p>${mensaje}</p>
        </div>
    `;

    contenedorMensaje.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: #fff;
        border: 1px solid #ddd;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        padding: 15px 20px;
        font-size: 14px;
        color: #333;
        z-index: 2000;
        animation: slideInRight 0.3s ease;
        max-width: 300px;
    `;

    document.body.appendChild(contenedorMensaje);

    // Auto-remover después de 4 segundos
    setTimeout(() => {
        if (document.body.contains(contenedorMensaje)) {
            contenedorMensaje.style.animation = 'slideOutRight 0.3s ease';
            setTimeout(() => contenedorMensaje.remove(), 300);
        }
    }, 4000);
}