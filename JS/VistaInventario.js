// ***************************************************
// *      Cargar informacion de vista en tabla       *
// ***************************************************
document.addEventListener('DOMContentLoaded', () => {
    cargarRegistros();
    
});


function mostrarLoader(visible) {
    const loader = document.getElementById('loader');
    loader.style.display = visible ? 'flex' : 'none';
}


function cargarRegistros() {
    if (!tipoProducto || !ubicacion) {
        console.error('Faltan parámetros tipoProducto o ubicacion');
        return;
    }

    mostrarLoader(true); // Mostrar loader

    fetch(`/Inventario/ObtenerArticulosPorTipo?tipo=${tipoProducto}&ubicacion=${ubicacion}`)
        .then(response => response.json())
        .then(data => {
            renderTabla(data);
            mostrarLoader(false); // Ocultar loader
        })
        .catch(error => {
            console.error('Error cargando datos:', error);
            mostrarLoader(false); // Ocultar loader incluso si falla
        });
}



function renderTabla(articulos) {
    const tablaEncabezados = document.getElementById('tabla-encabezados');
    const tablaCuerpo = document.getElementById('tabla-cuerpo');
    const contenedorDetalles = document.getElementById('detalles-estatus');

    if (!articulos.length) {
        tablaEncabezados.innerHTML = '<th>No hay datos</th>';
        tablaCuerpo.innerHTML = '';
        contenedorDetalles.innerHTML = '<p>No hay registros para mostrar.</p>';
        return;
    }

    // Guardar los artículos originales para poder filtrar después
    window.articulosOriginales = articulos;

    // === Calcular totales por estatus ===
    let total = articulos.length;
    let activosbestado = 0, activosobsoleto = 0, inactivosbestado = 0, inactivoobsoleto = 0, extravio = 0;

    articulos.forEach(a => {
        switch ((a.ESTADO || "")) {
            case 'ACTIVO/B.ESTADO':
                activosbestado++;
                break;
            case 'ACTIVO/OBSOLETO':
                activosobsoleto++;
                break;
            case 'INACTIVO/B.ESTADO':
                inactivosbestado++;
                break;
            case 'INACTIVO/OBSOLETO':
                inactivoobsoleto++;
                break;
            case 'EXTRAVIO/ROBO':
                extravio++;
                break;
        }
    });

    // === Mostrar detalles ===
    contenedorDetalles.innerHTML = `
      <div class="resumen-detalles-horizontal">
        <div class="detalle resumen-total" data-estatus="TODOS">
          <span class="titulo">Total</span>
          <span class="valor">${total}</span>
        </div>
        <div class="detalle resumen-activo" data-estatus="ACTIVO/B.ESTADO">
          <span class="titulo">Activos B.Estado</span>
          <span class="valor">${activosbestado}</span>
        </div>
        <div class="detalle resumen-inactivo" data-estatus="ACTIVO/OBSOLETO">
          <span class="titulo">Activos Obsoleto</span>
          <span class="valor">${activosobsoleto}</span>
        </div>
        <div class="detalle resumen-extraviado" data-estatus="INACTIVO/B.ESTADO">
          <span class="titulo">Inactivos B.Estado</span>
          <span class="valor">${inactivosbestado}</span>
        </div>
        <div class="detalle resumen-obsoleto" data-estatus="INACTIVO/OBSOLETO">
          <span class="titulo">Inactivos Obsoleto</span>
          <span class="valor">${inactivoobsoleto}</span>
        </div>
        <div class="detalle resumen-obsoleto" data-estatus="EXTRAVIO/ROBO">
          <span class="titulo">Extravio</span>
          <span class="valor">${extravio}</span>
        </div>
      </div>
    `;

    // Agregar eventos click a los elementos de estatus
    document.querySelectorAll('.detalle').forEach(detalle => {
        detalle.addEventListener('click', function () {
            const estatus = this.getAttribute('data-estatus');
            filtrarPorEstatus(estatus);
        });
    });

    // Generar encabezados de tabla
    const claves = Object.keys(articulos[0]).filter(key => !['TienePDFactura', 'TienePDF', 'TieneImagen'].includes(key));
    tablaEncabezados.innerHTML = claves.map(clave => `<th>${clave}</th>`).join('') +
        '<th>FACTURA</th>' +
        '<th>RESPONSIVA</th>' +
        '<th>FOTO</th>';

    // Renderizar el cuerpo de la tabla
    renderizarCuerpoTabla(articulos);
}

// Función para filtrar por estatus
function filtrarPorEstatus(estatus) {
    if (estatus === 'TODOS') {
        renderizarCuerpoTabla(window.articulosOriginales);
        return;
    }

    const articulosFiltrados = window.articulosOriginales.filter(articulo =>
        (articulo.ESTADO || "") === estatus
    );

    renderizarCuerpoTabla(articulosFiltrados);
}

// Función para renderizar el cuerpo de la tabla
function renderizarCuerpoTabla(articulos) {
    const tablaCuerpo = document.getElementById('tabla-cuerpo');
    const claves = Object.keys(articulos[0] || {}).filter(key => !['TienePDFactura', 'TienePDF', 'TieneImagen'].includes(key));

    if (!articulos.length) {
        const columnCount = document.getElementById('tabla-encabezados').querySelectorAll('th').length;
        tablaCuerpo.innerHTML = `<tr><td colspan="${columnCount}">No hay registros para este estatus</td></tr>`;
        return;
    }

    tablaCuerpo.innerHTML = articulos.map(articulo => {
        const columnas = claves.map(clave => {
            if (clave === 'ACTIVOF') {
                const valor = articulo[clave];
                return `<td>${valor === 'true' || valor === true ? 'Sí' : 'No'}</td>`;
            }
            return `<td>${articulo[clave] ?? ''}</td>`;
        }).join('');

        const btnPDFactura = articulo.TienePDFactura
            ? `<a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank">
                <img src="https://img.icons8.com/color/48/export-pdf.png" width="40"/>
           </a>
           <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/color/48/edit-file.png" width="40"/>
           </button>`
            : `<button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/color/48/new-by-copy.png" width="40"/>
           </button>`;

        const btnPDF = articulo.TienePDF
            ? `<a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank">
                <img src="https://img.icons8.com/color/48/export-pdf.png" width="40"/>
           </a>
           <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/color/48/edit-file.png" width="40"/>
           </button>`
            : `<button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/color/48/new-by-copy.png" width="40"/>
           </button>`;

        const btnImagen = articulo.TieneImagen
            ? `<a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank">
                <img src="https://img.icons8.com/fluency/48/image--v1.png" width="40"/>
           </a>
           <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/fluency/48/edit-image.png" width="40"/>
           </button>`
            : `<button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}">
                <img src="https://img.icons8.com/fluency/48/upload--v16.png" width="40"/>
           </button>`;

        return `<tr>${columnas}<td>${btnPDFactura}</td><td>${btnPDF}</td><td>${btnImagen}</td></tr>`;
    }).join('');
}



// *******************************
// *      Lógica de subida       *
// *******************************

document.addEventListener('click', function (e) {
    if (e.target.closest('.btn-subir-pdf') || e.target.closest('.btn-actualizar-pdf')) {
        const btn = e.target.closest('.btn-subir-pdf') || e.target.closest('.btn-actualizar-pdf');
        const id = btn.dataset.id;
        const inputPDF = document.getElementById('input-pdf');
        inputPDF.dataset.id = id;
        inputPDF.click();
    }

    if (e.target.closest('.btn-subir-img') || e.target.closest('.btn-actualizar-img')) {
        const btn = e.target.closest('.btn-subir-img') || e.target.closest('.btn-actualizar-img');
        const id = btn.dataset.id;
        const inputIMG = document.getElementById('input-img');
        inputIMG.dataset.id = id;
        inputIMG.click();
    }

    if (e.target.closest('.btn-subir-pdf-factura') || e.target.closest('.btn-actualizar-pdf-factura')) {
        const btn = e.target.closest('.btn-subir-pdf-factura') || e.target.closest('.btn-actualizar-pdf-factura');
        const id = btn.dataset.id;
        const inputPDFFactura = document.getElementById('input-pdf-factura');
        inputPDFFactura.dataset.id = id;
        inputPDFFactura.click();
    }
});

document.getElementById('input-pdf').addEventListener('change', function () {
    subirArchivo(this, '/Inventario/SubirPDF', 'pdfFile', 'PDF');
});

document.getElementById('input-img').addEventListener('change', function () {
    subirArchivo(this, '/Inventario/SubirImagen', 'imgFile', 'Imagen');
});

document.getElementById('input-pdf-factura').addEventListener('change', function () {
    subirArchivo(this, '/Inventario/SubirPDFFactura', 'pdfFacturaFile', 'PDF Factura');
});

function subirArchivo(input, url, formFieldName, tipoArchivo) {
    const file = input.files[0];
    const id = input.dataset.id;
    if (!file || !id) return;

    const formData = new FormData();
    formData.append('id', id);
    formData.append(formFieldName, file);

    fetch(url, {
        method: 'POST',
        body: formData
    })
        .then(response => {
            if (!response.ok) throw new Error(`Error al subir ${tipoArchivo}`);
            return response.json();
        })
        .then(data => {
            alert(`${tipoArchivo} subido correctamente`);
            cargarRegistros(); // 🔄 Actualiza la tabla
        })
        .catch(err => alert(err.message));
}

















// ************************************
// *      Lógica Modal Dinamico       *
// ************************************

document.getElementById("btn-ingresar").addEventListener("click", function (e) {
    e.preventDefault();
    document.getElementById("modal-ingresar").style.display = "block";
});

document.getElementById("cerrar-ingresar").addEventListener("click", function () {
    document.getElementById("modal-ingresar").style.display = "none";
});

// Cerrar el modal si el usuario hace clic fuera del contenido
window.addEventListener("click", function (event) {
    const modal = document.getElementById("modal-ingresar");
    if (event.target === modal) {
        modal.style.display = "none";
    }
});


$(document).ready(function () {

    if (tipoProducto) {
        $.ajax({
            url: '/Inventario/ObtenerCamposPorTipo',
            type: 'GET',
            data: { tipoProducto: tipoProducto },
            success: function (response) {
                if (response.success) {
                    generarCamposDinamicos(response.campos);
                } else {
                    alert("No se encontraron campos para este tipo de producto.");
                }
            },
            error: function () {
                alert("Error al cargar los campos dinámicos.");
            }
        });
    }
});

function generarCamposDinamicos(campos, modo = "ingresar") {
    const antesUbicacion = document.getElementById(
        modo === "editar" ? "editar-campos-antes-ubicacion" : "campos-antes-ubicacion"
    );
    const despuesUbicacion = document.getElementById(
        modo === "editar" ? "editar-campos-despues-ubicacion" : "campos-despues-ubicacion"
    );
    antesUbicacion.innerHTML = "";
    despuesUbicacion.innerHTML = "";

    campos.forEach((campo, index) => {
        const grupo = document.createElement("div");
        grupo.classList.add("campo-dinamico");

        const label = document.createElement("label");
        label.setAttribute("for", campo.NombreCampo);
        label.textContent = campo.Etiqueta + (campo.Obligatorio ? " *" : "");
        grupo.appendChild(label);

        let control;
        switch (campo.TipoControl) {
            case "input":
                control = document.createElement("input");
                control.type = campo.TipoDato || "text";
                break;
            case "textarea":
                control = document.createElement("textarea");
                break;
            case "select":
                control = document.createElement("select");
                if (campo.Opciones) {
                    campo.Opciones.forEach(op => {
                        const option = document.createElement("option");
                        option.value = op.Valor;
                        option.textContent = op.Texto;
                        control.appendChild(option);
                    });
                }
                break;
            case "checkbox":
                control = document.createElement("input");
                control.type = "checkbox";
                break;
            case "date":
                control = document.createElement("input");
                control.type = "date";
                break;
            default:
                control = document.createElement("input");
                control.type = "text";

        }

        control.id = campo.NombreCampo;
        control.name = campo.NombreCampo;

        // Valor por defecto
        if (campo.NombreCampo === "FechaRegistro") {
            const hoy = new Date();
            // Obtiene fecha local sin problemas de zona horaria
            const dia = hoy.getDate().toString().padStart(2, '0');
            const mes = (hoy.getMonth() + 1).toString().padStart(2, '0');
            const año = hoy.getFullYear();

            control.value = `${año}-${mes}-${dia}`;
            control.readOnly = true;
        }

        if (campo.Obligatorio) control.required = true;
        if (campo.ReadOnly) control.readOnly = true;
        if (campo.ValorDefault && campo.TipoControl !== "select") control.value = campo.ValorDefault;

        grupo.appendChild(control);

        // Decide si va antes o después de ubicación
        if (index < 2) {
            antesUbicacion.appendChild(grupo);
        } else {
            despuesUbicacion.appendChild(grupo);
        }
    });
}







// *****************************************
// *      Lógica para Ingresar datos       *
// *****************************************

document.getElementById("form-ingresar").addEventListener("submit", function (e) {
    e.preventDefault();

    const form = this;
    const formData = new FormData(form);

    fetch("/Inventario/InsertarInventario", {
        method: "POST",
        body: formData
    })
        .then(response => {
            if (!response.ok) {
                return response.text().then(text => {
                    throw new Error(text);
                });
            }
            return response.json();
        })
        .then(result => {
            // ✅ Actualizar tabla
            cargarRegistros();

            // ✅ Limpiar formulario
            form.reset();

            // ✅ Cerrar modal
            document.getElementById("modal-ingresar").style.display = "none";

            // ✅ Mostrar notificación de éxito
            mostrarNotificacionExito();
        })
        .catch(error => {
            console.error("Error al guardar:", error);

            // ✅ Mostrar notificaciones específicas
            if (error.message.includes("NOMENCLATURA")) {
                showNotification("⚠️ La NOMENCLATURA ya está registrada.", "error");
            } else if (error.message.includes("SERIE")) {
                showNotification("⚠️ La SERIE ya está registrada.", "error");
            } else {
                showNotification("❌ Error al guardar los datos.", "error");
            }
        });
});

function mostrarNotificacionExito() {
    const notificacion = document.getElementById("notificacion-exito");
    notificacion.style.display = "block";

    setTimeout(() => {
        notificacion.style.display = "none";
    }, 2500);
}

// Función para mostrar notificaciones (puedes mejorar con Toastr si lo deseas)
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









// ************************************************************************
// *      Lógica para Seleccionar la fila y activar boton modificar       *
// ************************************************************************

// Seleccionar el botón de modificar
const btnModificar = document.getElementById("btn-modificar");
let filaSeleccionada = null; // Guardará la fila seleccionada

// Agregar evento de clic a las filas dinámicas
document.getElementById("tabla-cuerpo").addEventListener("click", function (e) {
    let fila = e.target.closest("tr");
    if (!fila) return;

    // Quitar clase de selección previa
    if (filaSeleccionada) {
        filaSeleccionada.classList.remove("fila-seleccionada");
    }

    // Marcar la nueva fila como seleccionada
    filaSeleccionada = fila;
    fila.classList.add("fila-seleccionada");

    // Activar el botón de modificar
    btnModificar.disabled = false;
});













// **************************************************************
// *      Lógica para cargar la fila la fila seleccionada       *
// **************************************************************
btnModificar.addEventListener("click", function () {
    if (!filaSeleccionada) return;

    const celdas = filaSeleccionada.querySelectorAll("td");

    // Obtener encabezados visibles del <th>
    const ths = filaSeleccionada.closest("table").querySelectorAll("thead th");

    // Crear diccionario: Etiqueta => Valor de la celda
    const valoresFila = {};
    celdas.forEach((celda, i) => {
        const nombreColumna = ths[i]?.textContent.trim().toLowerCase();
        if (nombreColumna) {
            valoresFila[nombreColumna] = celda.textContent.trim();
        }
    });

    // Buscar el tipo de producto por nombre visible en <th>
    const tipoProducto = valoresFila["tipo"] || "";

    fetch(`/Inventario/ObtenerCamposPorTipo?tipoProducto=${encodeURIComponent(tipoProducto)}`)
        .then(res => res.json())
        .then(data => {
            if (!data.success) {
                alert("Error al obtener campos dinámicos.");
                return;
            }

            const campos = data.campos;

            document.getElementById("editar-campos-antes-ubicacion").innerHTML = "";
            document.getElementById("editar-campos-despues-ubicacion").innerHTML = "";

            for (const campo of campos) {
                const {
                    NombreCampo,
                    Etiqueta,
                    TipoControl,
                    Obligatorio,
                    ReadOnly,
                    Opciones
                } = campo;

                const clave = Etiqueta.trim().toLowerCase();
                let valor = valoresFila[clave] || "";

                // Crear etiqueta
                const label = document.createElement("label");
                label.htmlFor = `${NombreCampo}-editar`;
                label.textContent = Etiqueta + ":";

                let input;
                if (TipoControl === "select") {
                    input = document.createElement("select");
                    input.name = NombreCampo;
                    input.id = `${NombreCampo}-editar`;

                    if (Opciones) {
                        Opciones.forEach(opt => {
                            const option = document.createElement("option");
                            option.value = opt.Valor;
                            option.text = opt.Texto;
                            if (opt.Texto === valor || opt.Valor === valor) {
                                option.selected = true;
                            }
                            input.appendChild(option);
                        });
                    }
                } else {
                    input = document.createElement("input");
                    input.type = TipoControl.toLowerCase();
                    input.name = NombreCampo;
                    input.id = `${NombreCampo}-editar`;

                    if (input.type === "checkbox") {
                        // Manejar específicamente el campo ACTIVOF
                        if (clave === "activof") {
                            // Convertir "Sí"/"No" a true/false
                            valor = (valor === "Sí" || valor === "Si") ? "true" : "false";
                        }

                        // Convertir diferentes representaciones de true/false
                        const isChecked = ["true", "1", "on", "yes", "si", "sí"].includes(valor.toLowerCase());
                        input.checked = isChecked;
                        input.value = "true";
                    } else {
                        input.value = valor;
                    }
                }

                if (Obligatorio) input.required = true;
                if (ReadOnly) input.readOnly = true;

                const contenedor = document.createElement("div");
                contenedor.appendChild(label);
                contenedor.appendChild(input);

                // Inserta antes o después de ubicación según nombre
                if (NombreCampo.toLowerCase() === "modelo" || NombreCampo.toLowerCase() === "marca") {
                    document.getElementById("editar-campos-antes-ubicacion").appendChild(contenedor);
                } else {
                    document.getElementById("editar-campos-despues-ubicacion").appendChild(contenedor);
                }
            }

            // Llenar campo oculto ID
            const id = valoresFila["id"];
            if (id) document.getElementById("id-editar").value = id;

            // Llenar ubicación
            const ubicacion = valoresFila["ubicación"] || valoresFila["ubicacion"] || "";
            const ubicacionInput = document.getElementById("ubicacion-editar");
            if (ubicacionInput.tagName === "SELECT") {
                ubicacionInput.value = ubicacion;
            } else {
                ubicacionInput.value = ubicacion;
            }

            // Mostrar modal
            document.getElementById("modal-editar").style.display = "block";
        })
        .catch(err => {
            console.error("Error:", err);
            alert("Error al cargar los campos dinámicos.");
        });
});


// *************************************
// *      Actualizar el registro       *
// *************************************

document.addEventListener('DOMContentLoaded', function () {
    // Variable para almacenar la fila seleccionada
    let filaSeleccionada = null;

    // Seleccionar la tabla y configurar evento de selección de fila
    const tablaInventario = document.getElementById('tabla-inventario');
    if (tablaInventario) {
        tablaInventario.addEventListener('click', function (e) {
            const fila = e.target.closest('tr[data-id]');
            if (fila) {
                // Remover selección anterior
                document.querySelectorAll('tr.seleccionada').forEach(f => {
                    f.classList.remove('seleccionada');
                });

                // Marcar nueva fila seleccionada
                fila.classList.add('seleccionada');
                filaSeleccionada = fila;

                // Debug: Verificar el ID de la fila seleccionada
                console.log('Fila seleccionada ID:', fila.dataset.id);
            }
        });
    }

    // Función optimizada para actualizar la fila
    function actualizarFilaEnTabla(id, nuevosDatos) {
        // Asegurarnos que el ID es string y está limpio
        const idStr = id.toString().trim();

        // Debug: Ver todos los IDs disponibles
        const todasLasFilas = Array.from(document.querySelectorAll('tr[data-id]'));
        console.log('IDs disponibles en el DOM:', todasLasFilas.map(f => f.dataset.id));

        // Buscar la fila
        const fila = todasLasFilas.find(f => f.dataset.id === idStr);

        if (!fila) {
            console.debug(`Fila con ID ${idStr} no encontrada en el DOM`);
            return false;
        }

        // Actualizar celdas
        const celdas = fila.querySelectorAll('td');
        const encabezados = fila.closest('table')?.querySelectorAll('th') || [];
        let actualizaciones = 0;

        encabezados.forEach((th, index) => {
            if (!celdas[index]) return;

            // Normalización consistente de nombres de campo
            const nombreCampo = (th.getAttribute('data-field') || th.textContent || '')
                .toString()
                .trim()
                .toLowerCase()
                .replace(/\s+/g, '')
                .replace(/[^a-z0-9]/g, '');

            if (nombreCampo && nuevosDatos[nombreCampo] !== undefined) {
                const nuevoValor = nuevosDatos[nombreCampo].toString().trim();
                if (celdas[index].textContent.trim() !== nuevoValor) {
                    celdas[index].textContent = nuevoValor;
                    actualizaciones++;
                }
            }
        });

        console.debug(`Fila ID ${idStr} actualizada. Campos modificados: ${actualizaciones}`);
        return actualizaciones > 0;
    }

    // Función reutilizable para notificaciones visuales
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

    // Evento para el formulario de edición
    document.getElementById('form-editar')?.addEventListener('submit', async function (e) {
        e.preventDefault();

        const form = e.target;
        const submitBtn = document.getElementById('btn-guardar-edicion');
        if (!submitBtn) return;

        // Mostrar estado de carga
        submitBtn.disabled = true;
        const originalText = submitBtn.innerHTML;
        submitBtn.innerHTML = '<i class="fa fa-spinner fa-spin"></i> Actualizando...';

        try {
            const formData = new FormData(form);
            const id = formData.get('ID');
            if (!id) throw new Error('ID no proporcionado');

            // Incluir checkboxes como "true"/"false"
            form.querySelectorAll('input[type="checkbox"]').forEach(checkbox => {
                formData.set(checkbox.name, checkbox.checked ? 'true' : 'false');
            });

            const response = await fetch(`/Inventario/ActualizarInventario/${id}`, {
                method: 'POST',
                body: formData
            });

            const resultado = await response.json();

            if (!response.ok || !resultado.success) {
                let mensajeError = resultado?.mensaje || 'Error en la actualización';

                // Mostrar más contexto si es un error común
                if (mensajeError.includes('NOMENCLATURA') || mensajeError.includes('SERIE')) {
                    mensajeError += '';
                }

                throw new Error(mensajeError);
            }

            // Cerrar el modal
            document.getElementById('modal-editar').style.display = 'none';

            // Preparar datos actualizados
            const nuevosValores = {};
            form.querySelectorAll('[name]').forEach(campo => {
                const nombreCampo = campo.name.toLowerCase().replace(/\s+/g, '');
                nuevosValores[nombreCampo] = campo.value;
            });

            // Intentar actualizar la fila directamente
            if (!actualizarFilaEnTabla(id, nuevosValores)) {
                console.debug('Actualización directa fallida, usando cargarRegistros()');
                if (typeof cargarRegistros === 'function') {
                    cargarRegistros();
                }
            }

            // Notificación de éxito
            showNotification(resultado.mensaje || 'Actualización exitosa', 'success');

        } catch (error) {
            console.error('Error en el proceso:', error);
            showNotification(error.message || 'Error durante la actualización', 'error');
        } finally {
            submitBtn.disabled = false;
            submitBtn.innerHTML = originalText;
        }
    });



    // Evento para cerrar el modal al hacer clic en la "x"
    document.getElementById('cerrar-editar')?.addEventListener('click', function () {
        document.getElementById('modal-editar').style.display = 'none';
    });

    // Evento para cerrar el modal al hacer clic fuera del contenido
    document.getElementById('modal-editar')?.addEventListener('click', function (e) {
        if (e.target === this) { // Verifica si se hizo clic directamente en el modal (fondo)
            this.style.display = 'none';
        }
    });

    // Evitar que el clic dentro del contenido del modal lo cierre
    document.querySelector('.modal-content')?.addEventListener('click', function (e) {
        e.stopPropagation(); // Detiene la propagación del evento
    });
});











// ***************************************************
// *      Cargar y filtrar información de vista      *
// ***************************************************

document.addEventListener('DOMContentLoaded', () => {
    cargarRegistros();
});

function mostrarLoader(visible) {
    const loader = document.getElementById('loader');
    loader.style.display = visible ? 'flex' : 'none';
}

function cargarRegistros() {
    if (!tipoProducto || !ubicacion) {
        console.error('Faltan parámetros tipoProducto o ubicacion');
        return;
    }

    mostrarLoader(true);

    fetch(`/Inventario/ObtenerArticulosPorTipo?tipo=${tipoProducto}&ubicacion=${ubicacion}`)
        .then(response => response.json())
        .then(data => {
            window.articulosActuales = data; // Guardar datos actuales
            renderTablaCompleta(data);
            mostrarLoader(false);
        })
        .catch(error => {
            console.error('Error cargando datos:', error);
            mostrarLoader(false);
            alert('Error al cargar los datos');
        });
}

function filtrarInventario() {
    const dato = $('#serial').val().trim();
    const sucursalSeleccionada = $('#sucursales').val();

    const params = {
        TIPO: tipoProducto,
        DATO: dato || ''
    };

    params.UBICACION = sucursalSeleccionada && sucursalSeleccionada !== ""
        ? sucursalSeleccionada
        : ubicacion;

    if (!dato && !sucursalSeleccionada) {
        alert("Ingresa un dato o selecciona una sucursal.");
        return;
    }

    mostrarLoader(true);

    $.ajax({
        url: '/Inventario/FiltrarInventarioVista',
        type: 'GET',
        data: params,
        success: function (response) {
            if (response.error) {
                alert(response.error);
                mostrarLoader(false);
                return;
            }

            // Normalizar datos para el frontend
            const articulos = response.data.map(item => {
                return {
                    ...item,
                    ESTADO: item.ESTADO || item.Estado || '',
                    TienePDFactura: Boolean(item.TienePDFactura || item.TIENEPDFACTURA || 0),
                    TienePDF: Boolean(item.TienePDF || item.TIENEPDF || 0),
                    TieneImagen: Boolean(item.TieneImagen || item.TIENEIMAGEN || 0)
                };
            });

            window.articulosActuales = articulos; // Guardar datos actuales
            renderTablaCompleta(articulos, response.headers);
            mostrarLoader(false);
        },
        error: function (xhr, status, error) {
            console.error("Error al filtrar:", error);
            alert("Ocurrió un error al filtrar los datos.");
            mostrarLoader(false);
        }
    });
}

function renderTablaCompleta(articulos, headers) {
    // Actualizar contadores y configurar eventos de filtrado
    actualizarContadores(articulos);

    // Renderizar tabla completa
    if (headers) {
        renderizarTablaFiltrada(headers, articulos);
    } else {
        // Si no hay headers específicos, usar renderizado estándar
        const $thead = $('#tabla-encabezados');
        const $tbody = $('#tabla-cuerpo');
        $thead.empty();
        $tbody.empty();

        if (!articulos.length) {
            $thead.append('<th>No hay datos</th>');
            return;
        }

        // Obtener columnas excluyendo las de adjuntos
        const columnas = Object.keys(articulos[0]).filter(key =>
            !['TienePDFactura', 'TienePDF', 'TieneImagen',
                'TIENEPDFACTURA', 'TIENEPDF', 'TIENEIMAGEN'].includes(key)
        );

        // Generar encabezados
        columnas.forEach(col => $thead.append(`<th>${col}</th>`));
        $thead.append('<th>Factura PDF</th><th>Responsiva PDF</th><th>Imagen</th>');

        // Generar cuerpo
        articulos.forEach(articulo => {
            const $tr = $('<tr>');

            columnas.forEach(col => {
                let valor = articulo[col] ?? '';
                if (col === 'ACTIVOF') {
                    valor = (valor === 'true' || valor === true) ? 'Sí' : 'No';
                }
                $tr.append(`<td>${valor}</td>`);
            });

            // Botones de adjuntos
            const btnPDFactura = crearBotonAdjunto(articulo, 'Factura', articulo.TienePDFactura, articulo.ID);
            const btnPDF = crearBotonAdjunto(articulo, 'PDF', articulo.TienePDF, articulo.ID);
            const btnImagen = crearBotonAdjunto(articulo, 'Imagen', articulo.TieneImagen, articulo.ID);

            $tr.append(`<td class="acciones">${btnPDFactura}</td>`);
            $tr.append(`<td class="acciones">${btnPDF}</td>`);
            $tr.append(`<td class="acciones">${btnImagen}</td>`);

            $tbody.append($tr);
        });
    }
}

function crearBotonAdjunto(articulo, tipo, tieneDocumento, id) {
    const tipos = {
        'Factura': {
            verIcono: 'export-pdf',
            verUrl: '/Inventario/VerPDFFactura',
            editarIcono: 'edit-file'
        },
        'PDF': {
            verIcono: 'export-pdf',
            verUrl: '/Inventario/VerPDF',
            editarIcono: 'edit-file'
        },
        'Imagen': {
            verIcono: 'image--v1',
            verUrl: '/Inventario/VerImagen',
            editarIcono: 'edit-image'
        }
    };

    if (tieneDocumento) {
        return `
            <a href="${tipos[tipo].verUrl}?id=${id}" target="_blank" title="Ver ${tipo}">
                <img src="https://img.icons8.com/color/48/${tipos[tipo].verIcono}.png" width="20"/>
            </a>
            <button class="btn-subir-${tipo.toLowerCase()} btn-actualizar" data-id="${id}" title="Actualizar ${tipo}">
                <img src="https://img.icons8.com/color/48/${tipos[tipo].editarIcono}.png" width="20"/>
            </button>
        `;
    } else {
        return `
            <button class="btn-subir-${tipo.toLowerCase()} btn-actualizar" data-id="${id}" title="Subir ${tipo}">
                <img src="https://img.icons8.com/color/48/new-by-copy.png" width="20"/>
            </button>
        `;
    }
}

function actualizarContadores(articulos) {
    const contenedorDetalles = document.getElementById('detalles-estatus');

    if (!articulos || !articulos.length) {
        contenedorDetalles.innerHTML = '<p>No hay registros para mostrar.</p>';
        return;
    }

    let total = articulos.length;
    let activosbestado = 0, activosobsoleto = 0, inactivosbestado = 0, inactivoobsoleto = 0, extravio = 0;

    articulos.forEach(a => {
        const estado = (a.ESTADO || '').toString().toUpperCase();
        switch (estado) {
            case 'ACTIVO/B.ESTADO': activosbestado++; break;
            case 'ACTIVO/OBSOLETO': activosobsoleto++; break;
            case 'INACTIVO/B.ESTADO': inactivosbestado++; break;
            case 'INACTIVO/OBSOLETO': inactivoobsoleto++; break;
            case 'EXTRAVIO/ROBO': extravio++; break;
        }
    });

    contenedorDetalles.innerHTML = `
      <div class="resumen-detalles-horizontal">
        <div class="detalle resumen-total" data-estatus="TODOS">
          <span class="titulo">Total</span>
          <span class="valor">${total}</span>
        </div>
        <div class="detalle resumen-activo" data-estatus="ACTIVO/B.ESTADO">
          <span class="titulo">Activos B.Estado</span>
          <span class="valor">${activosbestado}</span>
        </div>
        <div class="detalle resumen-inactivo" data-estatus="ACTIVO/OBSOLETO">
          <span class="titulo">Activos Obsoleto</span>
          <span class="valor">${activosobsoleto}</span>
        </div>
        <div class="detalle resumen-extraviado" data-estatus="INACTIVO/B.ESTADO">
          <span class="titulo">Inactivos B.Estado</span>
          <span class="valor">${inactivosbestado}</span>
        </div>
        <div class="detalle resumen-obsoleto" data-estatus="INACTIVO/OBSOLETO">
          <span class="titulo">Inactivos Obsoleto</span>
          <span class="valor">${inactivoobsoleto}</span>
        </div>
        <div class="detalle resumen-obsoleto" data-estatus="EXTRAVIO/ROBO">
          <span class="titulo">Extravio</span>
          <span class="valor">${extravio}</span>
        </div>
      </div>
    `;

    // Configurar eventos de click para los filtros por estatus
    document.querySelectorAll('.detalle').forEach(detalle => {
        detalle.addEventListener('click', function () {
            const estatus = this.getAttribute('data-estatus');
            filtrarPorEstatus(estatus);
        });
    });
}

function filtrarPorEstatus(estatus) {
    if (!window.articulosActuales || !window.articulosActuales.length) return;

    let articulosFiltrados = [];

    if (estatus === 'TODOS') {
        articulosFiltrados = window.articulosActuales;
    } else {
        articulosFiltrados = window.articulosActuales.filter(a =>
            (a.ESTADO || '').toString().toUpperCase() === estatus
        );
    }

    // Reutilizar la función de renderizado con los datos filtrados
    const $thead = $('#tabla-encabezados');
    const headers = $thead.find('th').map((i, th) => $(th).text()).get();

    // Eliminar columnas de acciones si existen
    const headersFiltrados = headers.filter(h =>
        !['Factura PDF', 'Responsiva PDF', 'Imagen'].includes(h)
    );

    renderizarTablaFiltrada(headersFiltrados, articulosFiltrados);
}

function renderizarTablaFiltrada(headers, articulos) {
    const $thead = $('#tabla-encabezados');
    const $tbody = $('#tabla-cuerpo');

    // Solo regenerar encabezados si no existen
    if ($thead.find('th').length === 0) {
        $thead.empty();
        headers.forEach(header => {
            $thead.append(`<th>${header}</th>`);
        });
        $thead.append('<th>Factura PDF</th><th>Responsiva PDF</th><th>Imagen</th>');
    }

    $tbody.empty();

    // Generar filas de datos
    articulos.forEach(articulo => {
        const $tr = $('<tr>');

        // Celdas de datos normales
        headers.forEach(header => {
            let cellValue = '';

            if (header.toUpperCase() === 'ESTADO') {
                cellValue = articulo.ESTADO || articulo.Estado || '';
            }
            else if (header.toUpperCase() === 'ACTIVOF') {
                const valor = articulo[header] || articulo.ActivoF;
                cellValue = (valor === 'true' || valor === true) ? 'Sí' : 'No';
            }
            else {
                cellValue = articulo[header] ?? '';

                // Formatear fechas .NET
                if (typeof cellValue === 'string' && cellValue.startsWith('/Date(')) {
                    const timestamp = parseInt(cellValue.match(/\d+/)[0]);
                    cellValue = new Date(timestamp).toLocaleDateString('es-ES');
                }
            }

            $tr.append(`<td>${cellValue}</td>`);
        });

        // Botones de documentos adjuntos
        const btnPDFactura = crearBotonAdjunto(articulo, 'Factura', articulo.TienePDFactura, articulo.ID);
        const btnPDF = crearBotonAdjunto(articulo, 'PDF', articulo.TienePDF, articulo.ID);
        const btnImagen = crearBotonAdjunto(articulo, 'Imagen', articulo.TieneImagen, articulo.ID);

        $tr.append(`<td class="acciones">${btnPDFactura}</td>`);
        $tr.append(`<td class="acciones">${btnPDF}</td>`);
        $tr.append(`<td class="acciones">${btnImagen}</td>`);

        $tbody.append($tr);
    });
}

// Event listeners
$(document).ready(function () {
    $('#btn-filtrar').click(filtrarInventario);

    // Permitir filtrar con Enter en el campo de búsqueda
    $('#serial').keypress(function (e) {
        if (e.which === 13) {
            filtrarInventario();
        }
    });
});
