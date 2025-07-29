
document.addEventListener("DOMContentLoaded", function () {
    const agenciaSelect = document.getElementById("agencia");
    const articuloSelect = document.getElementById("articulo");
    const idInput = document.getElementById("id");

    agenciaSelect.addEventListener("change", buscarInventario);
    articuloSelect.addEventListener("change", buscarInventario);

    let timeout = null;
    idInput.addEventListener("input", function () {
        clearTimeout(timeout);
        timeout = setTimeout(() => {
            buscarInventario();
        }, 500);
    });
});

async function buscarInventario() {
    const agencia = document.getElementById("agencia").value;
    const articulo = document.getElementById("articulo").value;
    const id = document.getElementById("id").value;

    if (!agencia) return;

    const formData = new FormData();
    formData.append("agencia", agencia);
    formData.append("articulo", articulo);
    formData.append("dato", id);

    try {
        const response = await fetch("/Inventario/BuscarInventario", {
            method: "POST",
            body: formData
        });

        const resultado = await response.json();
        if (resultado.success) {
            llenarTabla(resultado.encabezados, resultado.registros);
        } else {
            llenarTabla([], []);
            alert("No se encontraron resultados.");
        }
    } catch (error) {
        console.error("Error en la búsqueda:", error);
    }
}

function llenarTabla(encabezados, registros) {
    const thead = document.querySelector("thead tr");
    const tbody = document.getElementById("tabla-cuerpo");
    thead.innerHTML = "";
    tbody.innerHTML = "";

    // Crear encabezados
    encabezados.forEach(titulo => {
        const th = document.createElement("th");
        th.textContent = titulo;
        thead.appendChild(th);
    });

    // Agregar encabezados para los botones
    const acciones = ["Factura", "PDF", "Imagen", "Modificar", "Eliminar"];
    acciones.forEach(accion => {
        const th = document.createElement("th");
        th.textContent = accion;
        thead.appendChild(th);
    });

    // Calcular totales por estado
    let total = registros.length;
    let abestado = 0;
    let aobsoleto = 0;
    let ibestados = 0;
    let iobsoleto = 0;
    let extravio = 0;

    // Obtener índice de la columna ESTADO una vez
    const indexEstado = encabezados.indexOf("ESTADO");
    // Crear filas
    registros.forEach(fila => {
        // Suponiendo que el estado está en la columna "ESTADO", encuentra su índice
        const estado = fila[indexEstado]?.toUpperCase() || "";

        if (estado === "ACTIVO/B.ESTADO") abestado++;
        else if (estado === "ACTIVO/OBSOLETO") aobsoleto++;
        else if (estado === "INACTIVO/B.ESTADO") ibestados++;
        else if (estado === "INACTIVO/OBSOLETO") iobsoleto++;
        else if (estado === "EXTRAVIO/ROBO") extravio++;

        const tr = document.createElement("tr");

        // Extraer los datos de validación (último elemento del array)
        const datosValidacion = fila[fila.length - 1];
        const tienePDFFactura = datosValidacion.tienePDFFactura;
        const tienePDF = datosValidacion.tienePDFContenido;
        const tieneImagen = datosValidacion.tieneImagen;
        const id = datosValidacion.idRegistro;

        // Agregar celdas con datos normales (excluyendo el último elemento que son los datos de validación)
        for (let i = 0; i < fila.length - 1; i++) {
            const td = document.createElement("td");
            const valor = fila[i];
            const titulo = encabezados[i];

            // Formatear fechas si la columna es FechaRegistro o FechaCompra
            if ((titulo === "FechaRegistro" || titulo === "FechaCompra") && valor) {
                const fechaSolo = valor.split(" ")[0]; // Solo la fecha (dd/MM/yyyy)
                td.textContent = fechaSolo;
            } else {
                td.textContent = valor;
            }

            tr.appendChild(td);
        }

        // Botón Factura
        const tdFactura = document.createElement("td");
        tdFactura.innerHTML = tienePDFFactura
            ? `<a href="/Inventario/VerPDFFactura?id=${id}" target="_blank" title="Ver PDF Factura">
                    <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF Factura cargado" width="40"/>
               </a>`
            : `<label title="Subir PDF Factura" style="cursor:pointer;">
                    <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF Factura" width="40"/>
                    <input type="file" accept="application/pdf" style="display:none" onchange="subirPDFFactura(${id}, this)" />
               </label>`;
        tr.appendChild(tdFactura);

        // Botón PDF
        const tdPDF = document.createElement("td");
        tdPDF.innerHTML = tienePDF
            ? `<a href="/Inventario/VerPDF?id=${id}" target="_blank" title="Ver PDF">
                    <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF cargado" width="40"/>
               </a>`
            : `<label title="Subir PDF" style="cursor:pointer;">
                    <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
                    <input type="file" accept="application/pdf" style="display:none" onchange="subirPDF(${id}, this)" />
               </label>`;
        tr.appendChild(tdPDF);

        // Botón Imagen
        const tdImagen = document.createElement("td");
        tdImagen.innerHTML = tieneImagen
            ? `<a href="/Inventario/VerImagen?id=${id}" target="_blank" title="Ver Imagen">
                    <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Imagen cargada" width="40"/>
               </a>`
            : `<label title="Subir Imagen" style="cursor:pointer;">
                    <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
                    <input type="file" accept="image/*" style="display:none" onchange="subirImagen(${id}, this)" />
               </label>`;
        tr.appendChild(tdImagen);

        // Botón Modificar
        const tdModificar = document.createElement("td");
        tdModificar.innerHTML = `
            <button onclick="modificarRegistro(${id})" title="Modificar" style="background:none; border:none; cursor:pointer;">
                <img src="https://img.icons8.com/color/48/edit--v1.png" alt="Modificar" width="35"/>
            </button>`;
        tr.appendChild(tdModificar);

        // Botón Eliminar
        const tdEliminar = document.createElement("td");
        tdEliminar.innerHTML = `
            <button onclick="eliminarRegistro(${id})" title="Eliminar" style="background:none; border:none; cursor:pointer;">
                <img src="https://img.icons8.com/color/48/delete-forever.png" alt="Eliminar" width="35"/>
            </button>`;
        tr.appendChild(tdEliminar);

        tbody.appendChild(tr);
    });

    // Mostrar los resultados en el HTML
    document.getElementById("total-articulos").textContent = total;
    document.getElementById("total-abestado").textContent = abestado;
    document.getElementById("total-aobsoleto").textContent = aobsoleto;
    document.getElementById("total-ibestados").textContent = ibestados;
    document.getElementById("total-iobsoleto").textContent = iobsoleto;
    document.getElementById("total-extravio").textContent = extravio;
    


}



// BUSCADOR DE ARTICULOS POR AGENCIA
document.addEventListener("DOMContentLoaded", function () {
    const agenciaSelect = document.getElementById("agencia");
    const articuloSelect = document.getElementById("articulo");

    agenciaSelect.addEventListener("change", function () {
        const agencia = this.value;

        if (agencia !== "") {
            fetch(`/Acceso/ObtenerArticulosPorAgencia?agencia=${encodeURIComponent(agencia)}`)
                .then(response => response.json())
                .then(data => {
                    console.log("Respuesta del servidor:", data); // <-- Agrega esto

                    articuloSelect.innerHTML = '<option value="">Selecciona un tipo</option>';

                    data.forEach(articulo => { // aquí ocurre el error
                        const option = document.createElement("option");
                        option.value = articulo;
                        option.textContent = articulo;
                        articuloSelect.appendChild(option);
                    });
                })
                .catch(error => console.error("Error al obtener artículos:", error));

        } else {
            articuloSelect.innerHTML = '<option value="">Selecciona un tipo</option>';
        }
    });
});




// Subir Responsiva
function subirPDF(id, input) {
    const file = input.files[0];
    const formData = new FormData();
    formData.append("pdfFile", file);

    $.ajax({
        url: '/Inventario/SubirPDF?id=' + id,
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            if (response.success) {
                alert("PDF subido correctamente.");
                buscarInventario(); // Esto recargará la tabla con los datos actualizados
            } else {
                alert(response.message);
            }
        }
    });
}

// Subir Foto
function subirImagen(id, input) {
    const file = input.files[0];
    const formData = new FormData();
    formData.append("imgFile", file);

    $.ajax({
        url: '/Inventario/SubirImagen?id=' + id,
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            if (response.success) {
                alert("Imagen subida correctamente.");
                buscarInventario(); // Esto recargará la tabla con los datos actualizados
            } else {
                alert(response.message);
            }
        }
    });
}

// Subir Factura
function subirPDFFactura(id, input) {
    const file = input.files[0];
    const formData = new FormData();
    formData.append("pdfFacturaFile", file);

    $.ajax({
        url: '/Inventario/SubirPDFFactura?id=' + id,
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            if (response.success) {
                alert("PDF de factura subido correctamente.");
                buscarInventario(); // Esto recargará la tabla con los datos actualizados
            } else {
                alert(response.message);
            }
        }
    });
}



// Eliminar registro 
function eliminarRegistro(id) {
    if (confirm("¿Estás seguro de que deseas eliminar este registro?")) {
        $.ajax({
            url: '/Inventario/EliminarRegistro?id=' + id, // Manteniendo la estructura deseada
            type: 'POST',  // Asegurándote que el verbo sea POST
            success: function (response) {
                if (response.success) {
                    alert("Registro eliminado correctamente.");
                    buscarInventario(); // Esto recargará la tabla con los datos actualizados
                } else {
                    alert(response.message || "Error al eliminar.");
                }
            },
            error: function () {
                alert("Error en la petición para eliminar.");
            }
        });
    }
}















async function modificarRegistro(id) {
    try {
        const modal = document.getElementById('modalEditar');
        const idInput = document.getElementById('idRegistroEditar');
        const camposDinamicos = document.getElementById('camposDinamicos');

        if (!modal || !idInput || !camposDinamicos) {
            throw new Error('Elementos del modal no encontrados');
        }

        camposDinamicos.innerHTML = '<div class="loader">Cargando datos...</div>';
        modal.style.display = 'block';

        const registroResponse = await fetch(`/Inventario/ObtenerArticulo?id=${id}`);
        if (!registroResponse.ok) throw new Error('Error al obtener el registro');
        const registro = await registroResponse.json();
        console.log('Datos del registro:', registro);

        const tipoProducto = registro.TIPO;
        const camposResponse = await fetch(`/Inventario/ObtenerCamposPorTipo?tipoProducto=${encodeURIComponent(tipoProducto)}`);
        if (!camposResponse.ok) throw new Error('Error al obtener los campos');
        const { success, campos, message } = await camposResponse.json();
        if (!success) throw new Error(message || 'Error en la respuesta del servidor');

        idInput.value = id;
        camposDinamicos.innerHTML = '';

        campos.forEach(campo => {
            const fieldContainer = document.createElement('div');
            fieldContainer.className = 'form-group';

            const label = document.createElement('label');
            label.textContent = campo.Etiqueta;
            if (campo.Obligatorio) {
                label.innerHTML += ' <span class="required">*</span>';
            }
            fieldContainer.appendChild(label);

            let control;

            if (campo.TipoControl === 'select') {
                control = document.createElement('select');
                campo.Opciones.forEach(opcion => {
                    const option = document.createElement('option');
                    option.value = opcion.Valor;
                    option.textContent = opcion.Texto;
                    control.appendChild(option);
                });
            } else if (campo.TipoControl === 'textarea') {
                control = document.createElement('textarea');
                control.rows = 4;
            } else if (campo.TipoControl === 'checkbox') {
                control = document.createElement('input');
                control.type = 'checkbox';
            } else {
                control = document.createElement('input');

                // Si es date o datetime, usar solo input type=date
                if (campo.TipoDato === 'date' || campo.TipoDato === 'datetime') {
                    control.type = 'date';
                } else if (campo.TipoDato === 'number' || campo.TipoDato === 'decimal') {
                    control.type = 'number';
                    control.step = campo.TipoDato === 'decimal' ? '0.01' : '1';
                } else {
                    control.type = campo.TipoControl || 'text';
                }
            }

            control.id = `edit_${campo.NombreCampo}`;
            control.name = campo.NombreCampo;
            control.className = 'form-control';

            if (campo.Obligatorio) control.required = true;
            if (campo.ReadOnly) {
                control.readOnly = true;
                control.style.backgroundColor = '#f5f5f5';
            }

            const nombreCampoBD = campo.TablaMatriz || campo.NombreCampo;
            const valorCampo = registro[nombreCampoBD];

            if (valorCampo !== undefined && valorCampo !== null) {
                if (campo.TipoControl === 'checkbox') {
                    control.checked = valorCampo.toString().toLowerCase() === 'sí';
                } else if (campo.TipoDato === 'date' || campo.TipoDato === 'datetime') {
                    control.value = convertirFechaDotNetAFecha(valorCampo); // Solo yyyy-mm-dd
                } else {
                    control.value = valorCampo;
                }
            }

            fieldContainer.appendChild(control);
            camposDinamicos.appendChild(fieldContainer);
        });


        document.querySelector('.modal-editar-body').scrollTop = 0;

    } catch (error) {
        console.error('Error en modificarRegistro:', error);
        document.getElementById('camposDinamicos').innerHTML = `
            <div class="error-message">
                <p>Error al cargar el formulario: ${error.message}</p>
                <button onclick="modificarRegistro(${id})" class="btn-reintentar">Reintentar</button>
            </div>
        `;
    }
}

// Convierte cualquier tipo de fecha .NET o string a yyyy-mm-dd para input[type="date"]
function convertirFechaDotNetAFecha(fechaDotNet) {
    if (!fechaDotNet) return ''; // null, undefined o ''

    // Si viene como /Date(1234567890)/ de .NET
    const match = /\/Date\((\d+)(?:-\d+)?\)\//.exec(fechaDotNet);
    if (match) {
        const fecha = new Date(parseInt(match[1], 10));
        return fecha.toISOString().split('T')[0]; // yyyy-mm-dd
    }

    // Si viene como fecha ISO o formato válido reconocible por Date
    const parsed = new Date(fechaDotNet);
    if (!isNaN(parsed.getTime())) {
        return parsed.toISOString().split('T')[0];
    }

    // Si viene como DD/MM/YYYY
    const partes = fechaDotNet.split('/');
    if (partes.length === 3) {
        const [dia, mes, anio] = partes;
        return `${anio}-${mes.padStart(2, '0')}-${dia.padStart(2, '0')}`;
    }

    // Último recurso
    return '';
}


function convertirFechaDotNetADatetimeLocal(fechaDotNet) {
    if (!fechaDotNet) return '';

    const match = /\/Date\((\d+)(?:-\d+)?\)\//.exec(fechaDotNet);
    if (match) {
        const fecha = new Date(parseInt(match[1], 10));
        return fecha.toISOString().slice(0, 16); // yyyy-mm-ddThh:mm
    }

    const parsed = new Date(fechaDotNet);
    if (!isNaN(parsed.getTime())) {
        return parsed.toISOString().slice(0, 16);
    }

    // Si viene como DD/MM/YYYY, lo convertimos a datetime 00:00
    const partes = fechaDotNet.split('/');
    if (partes.length === 3) {
        const [dia, mes, anio] = partes;
        return `${anio}-${mes.padStart(2, '0')}-${dia.padStart(2, '0')}T00:00`;
    }

    return '';
}



// Cerrar modal
document.querySelector('.modal-editar-close').addEventListener('click', cerrarModal);
document.querySelector('.btn-cancelar').addEventListener('click', cerrarModal);

function cerrarModal() {
    document.getElementById('modalEditar').style.display = 'none';
}

// Cerrar al hacer clic fuera del contenido
window.addEventListener('click', function (event) {
    const modal = document.getElementById('modalEditar');
    if (event.target === modal) {
        cerrarModal();
    }
});


// Manejar envío del formulario
document.getElementById('formEditar').addEventListener('submit', async function (e) {
    e.preventDefault();

    const id = document.getElementById('idRegistroEditar').value;
    const form = this;
    const submitBtn = form.querySelector('button[type="submit"]');

    submitBtn.disabled = true;
    submitBtn.innerHTML = '<i class="fa fa-spinner fa-spin"></i> Guardando...';

    try {
        const formData = new FormData(form);
        formData.delete('id');

        const requiredFields = form.querySelectorAll('[required]');
        let isValid = true;

        requiredFields.forEach(field => {
            if (!field.value.trim()) {
                field.style.borderColor = '#e74c3c';
                isValid = false;
            }
        });

        if (!isValid) {
            throw new Error('Por favor complete todos los campos requeridos');
        }

        // Añadir valores explícitos para los checkboxes (true/false)
        form.querySelectorAll('input[type="checkbox"]').forEach(cb => {
            formData.set(cb.name, cb.checked ? "true" : "false");
        });

        // Convertimos FormData a URLSearchParams
        const urlParams = new URLSearchParams();
        for (const [key, value] of formData.entries()) {
            urlParams.append(key, value);
        }

        const response = await fetch(`/Inventario/ActualizarInventario?id=${id}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: urlParams
        });

        const result = await response.json();

        if (!response.ok || !result.success) {
            throw new Error(result.mensaje || 'Error en la respuesta del servidor');
        }

        showNotification('Registro actualizado correctamente', 'success');
        cerrarModal();
        buscarInventario(); // Esto recargará la tabla con los datos actualizados

    } catch (error) {
        console.error('Error al actualizar:', error);
        showNotification('Error: ' + error.message, 'error');
    } finally {
        submitBtn.disabled = false;
        submitBtn.textContent = 'Guardar cambios';
    }
});


// Función para mostrar notificaciones (puedes usar Toastr o similar)
function showNotification(message, type) {
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.textContent = message;
    document.body.appendChild(notification);

    setTimeout(() => {
        notification.classList.add('fade-out');
        setTimeout(() => notification.remove(), 500);
    }, 3000);
}












document.getElementById("descargarExcelBtn").addEventListener("click", function () {
    const tabla = document.getElementById("tablaInventario");

    if (!tabla) {
        alert("Tabla no encontrada.");
        return;
    }

    // Clonar tabla para limpiar columnas con botones
    const tablaClon = tabla.cloneNode(true);

    const columnasAEliminar = 5; // Factura, PDF, Imagen, Modificar, Eliminar

    const eliminarUltimasColumnas = (fila) => {
        for (let i = 0; i < columnasAEliminar; i++) {
            fila.deleteCell(-1); // elimina última celda
        }
    };

    // Limpiar encabezados
    const headRow = tablaClon.querySelector("thead tr");
    if (headRow) eliminarUltimasColumnas(headRow);

    // Limpiar cada fila del cuerpo
    tablaClon.querySelectorAll("tbody tr").forEach(eliminarUltimasColumnas);

    // Exportar con SheetJS
    const wb = XLSX.utils.book_new();
    const ws = XLSX.utils.table_to_sheet(tablaClon);
    XLSX.utils.book_append_sheet(wb, ws, "Inventario");

    XLSX.writeFile(wb, "InventarioFiltrado.xlsx");
});