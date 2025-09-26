document.addEventListener("DOMContentLoaded", async () => {
    // Cargar datos iniciales
    var nombreUsuario = window.user;
    cargarVistaDinamica(nombreUsuario);
});

// = = = FUNCIÓN PARA APLICAR FILTRO  = = =
document.getElementById("filtroForm").addEventListener("submit", async (e) => {
    e.preventDefault();

    mostrarCargando();

    const requestData = {
        nombre: window.user,
        marca: window.marca,
        sucursal: window.sucursal,
        ejercicio: document.querySelector(".ejercicio").value,
        periodo: document.querySelector(".periodo").value,
        vin: document.querySelector(".vin").value.trim(),
        estatus: document.querySelector(".estatus").value
    };

    try {
        const response = await fetch('/Comisiones/ObtenerVistaVendedor', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: JSON.stringify(requestData)
        });

        if (!response.ok) throw new Error("Error al obtener la tabla filtrada");

        const data = await response.json();
        if (!data.success) throw new Error(data.message || "Error en los datos");

        llenarTabla(data.encabezados, data.registros);

        const indiceEstatus = data.encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
        if (indiceEstatus !== -1) actualizarContadoresEstatus(data.registros, indiceEstatus);
    } catch (error) {
        console.error("Error aplicando filtro:", error);
        mostrarError(error.message);
    } finally {
        ocultarCargando();
    }
});

// ===================== FUNCIÓN AUXILIAR PARA NORMALIZAR =====================
function normalizarTexto(texto) {
    return texto.normalize("NFD").replace(/[\u0300-\u036f]/g, ""); // quita tildes
}

// ===================== CONTADORES DE ESTATUS =====================
function actualizarContadoresEstatus(registros, indiceEstatus) {
    const contadores = {
        "ENVIADA": 0,
        "PENDIENTE": 0,
        "REVISIÓN": 0,
        "EN ESPERA": 0,
        "EN VALIDACION": 0
    };

    registros.forEach(registro => {
        let estatus = registro[indiceEstatus] ? registro[indiceEstatus].trim().toUpperCase() : 'EN ESPERA';
        estatus = normalizarTexto(estatus);

        if (estatus.includes("RECHAZO") || estatus.includes("REVISION")) estatus = "REVISIÓN";
        else if (estatus.includes("ACEPTO")) estatus = "ENVIADA";
        else if (estatus.includes("PEND-AUTORIZAR")) estatus = "EN VALIDACION";
        else if (estatus.includes("PENDIENTE")) estatus = "PENDIENTE";
        else estatus = "EN ESPERA";

        if (contadores[estatus] !== undefined) contadores[estatus]++;
    });

    let contenedor = document.getElementById("estatusCounters");
    if (!contenedor) {
        contenedor = document.createElement("div");
        contenedor.id = "estatusCounters";
        contenedor.className = "estatus-counters";
        document.querySelector(".filtro").appendChild(contenedor);
    }

    contenedor.innerHTML = `
        <span class="chip estatus acepto">VALIDADA: ${contadores["ENVIADA"]}</span>
        <span class="chip estatus pendiente">PENDIENTE: ${contadores["PENDIENTE"]}</span>
        <span class="chip estatus revision">REVISIÓN: ${contadores["REVISIÓN"]}</span>
        <span class="chip estatus vacio">EN ESPERA: ${contadores["EN ESPERA"]}</span>
        <span class="chip estatus pend-autorizar">EN VALIDACION: ${contadores["EN VALIDACION"]}</span>
    `;

    contenedor.querySelectorAll(".chip").forEach(chip => {
        chip.style.display = "inline-block";
        chip.style.fontSize = "12px";
        chip.style.padding = "2px 6px";
        chip.style.marginRight = "4px";
        chip.style.borderRadius = "12px";
    });
}

// ===================== CARGAR VISTA DINÁMICA =====================
function cargarVistaDinamica(nombre) {
    mostrarCargando();

    fetch('/Comisiones/ObtenerVistaVendedor', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify({
            nombre: nombre,
            marca: window.marca,
            sucursal: window.sucursal
        })
    })
        .then(response => {
            if (!response.ok) throw new Error('Error en la respuesta del servidor');
            return response.json();
        })
        .then(data => {
            if (!data.success) throw new Error(data.message || 'Error en los datos recibidos');
            llenarTabla(data.encabezados, data.registros);

            const indiceEstatus = data.encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
            if (indiceEstatus !== -1) actualizarContadoresEstatus(data.registros, indiceEstatus);
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ===================== LLENAR TABLA =====================
function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');
    tabla.innerHTML = '';

    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceFOLIO = encabezados.findIndex(enc => enc.toUpperCase() === 'FOLIO');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');
    const indiceVendedor = encabezados.findIndex(enc => enc.toUpperCase() === 'VENDEDOR');
    const indiceMovimiento = encabezados.findIndex(enc => enc.toUpperCase() === 'MOVIMIENTO');
    const indiceConcepto = encabezados.findIndex(enc => enc.toUpperCase() === 'CONCEPTO');

    if (indiceVIN === -1 || indiceFOLIO === -1) {
        console.error('No se encontró VIN o FOLIO en los encabezados.');
        return;
    }

    if (indiceEstatus > -1 && indiceEstatus !== encabezados.length - 1) {
        const estatusEnc = encabezados.splice(indiceEstatus, 1)[0];
        encabezados.push(estatusEnc);
    }

    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => colgroup.appendChild(document.createElement('col')));
    colgroup.appendChild(document.createElement('col'));
    tabla.appendChild(colgroup);

    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    encabezados.forEach(encabezado => {
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });
    const thDetalle = document.createElement('th');
    thDetalle.textContent = 'Detalle';
    trHead.appendChild(thDetalle);
    thead.appendChild(trHead);

    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length + 1;
        td.textContent = 'No se encontraron registros';
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach(registro => {
            const tr = document.createElement('tr');
            const vin = registro[indiceVIN];
            const folio = registro[indiceFOLIO];
            const vendedor = indiceVendedor !== -1 ? registro[indiceVendedor] : "";
            const movimiento = indiceMovimiento !== -1 ? registro[indiceMovimiento] : "";
            const concepto = indiceConcepto !== -1 ? registro[indiceConcepto] : "";

            registro.forEach((valor, index) => {
                const td = document.createElement('td');

                if (index === indiceEstatus) {
                    td.className = 'estatus-td';
                    const span = document.createElement('span');
                    span.className = 'estatus';

                    let texto = valor ? valor.trim() : '';
                    const cls = normalizarTexto(texto.toLowerCase());

                    if (cls.includes('rechazo') || cls.includes('revision')) {
                        span.classList.add('revision');
                        texto = 'REVISIÓN';
                    } else if (cls.includes('acepto')) {
                        span.classList.add('acepto');
                        texto = 'VALIDADA';
                    } else if (cls.includes('pend-autorizar')) {
                        span.classList.add('pend-autorizar');
                        texto = 'EN VALIDACION';
                    } else if (cls.includes('pendiente')) {
                        span.classList.add('pendiente');
                        texto = 'PENDIENTE';
                    } else {
                        span.classList.add('vacio');
                        texto = 'EN ESPERA';
                    }

                    span.textContent = texto;
                    td.appendChild(span);
                } else {
                    td.textContent = valor || '';
                }

                tr.appendChild(td);
            });

            const tdBoton = document.createElement('td');
            const btn = document.createElement('button');
            btn.className = 'btn btn-link p-0';
            const img = document.createElement('img');
            img.src = "https://img.icons8.com/pulsar-gradient/48/view-file.png";
            img.alt = "Ver detalle";
            img.style.width = "24px";
            img.style.cursor = "pointer";

            btn.onclick = () => {
                const url = `/Comisiones/Vendedor_dtll?vin=${encodeURIComponent(vin)}&marca=${encodeURIComponent(window.marca)}&sucursal=${encodeURIComponent(window.sucursal)}&nombre=${encodeURIComponent(window.user)}&vendedor=${encodeURIComponent(vendedor)}&movimiento=${encodeURIComponent(movimiento)}&folio=${encodeURIComponent(folio)}&concepto=${encodeURIComponent(concepto)}`;
                window.location.href = url;
            };

            btn.appendChild(img);
            tdBoton.appendChild(btn);
            tr.appendChild(tdBoton);

            tbody.appendChild(tr);
        });
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);
}

// ===================== FUNCIONES AUXILIARES =====================
function mostrarCargando() {
    const contenedor = document.querySelector('.tabla');
    contenedor.innerHTML = '<div class="cargando">Cargando vista...</div>';
}

function ocultarCargando() {
    const cargando = document.querySelector('.cargando');
    if (cargando) cargando.remove();
}

function mostrarError(mensaje) {
    const contenedor = document.querySelector('.tabla');
    contenedor.innerHTML = `<div class="error">${mensaje}</div>`;
}
