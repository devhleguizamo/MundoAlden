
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

let todosLosArticulos = []; // Variable para almacenar todos los artículos

function cargarRegistros() {
    if (!tipoProducto || !ubicacion) {
        console.error('Faltan parámetros tipoProducto o ubicacion');
        return;
    }

    mostrarLoader(true);

    fetch(`/Inventario/ObtenerArticulosPorTipo?tipo=${tipoProducto}&ubicacion=${ubicacion}`)
        .then(response => response.json())
        .then(data => {
            todosLosArticulos = data; // Guardar todos los artículos
            renderTabla(data);
            mostrarLoader(false);
        })
        .catch(error => {
            console.error('Error cargando datos:', error);
            mostrarLoader(false);
        });
}

function filtrarPorEstado(estado) {
    if (estado === 'TODOS') {
        renderTabla(todosLosArticulos);
    } else {
        const articulosFiltrados = todosLosArticulos.filter(a => (a.ESTADO || "") === estado);
        renderTabla(articulosFiltrados, estado);
    }
}

function renderTabla(articulos, estadoFiltrado = null) {
    const tablaEncabezados = document.getElementById('tabla-encabezados');
    const tablaCuerpo = document.getElementById('tabla-cuerpo');
    const contenedorDetalles = document.getElementById('detalles-estatus');

    if (!articulos.length) {
        tablaEncabezados.innerHTML = '<th>No hay datos</th>';
        tablaCuerpo.innerHTML = '';
        contenedorDetalles.innerHTML = `<p>No hay registros ${estadoFiltrado ? 'con el estado ' + estadoFiltrado : ''} para mostrar.</p>`;
        return;
    }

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

    // === Mostrar detalles con eventos de clic ===
    contenedorDetalles.innerHTML = `
      <div class="resumen-detalles-horizontal">
        <div class="detalle resumen-total" onclick="filtrarPorEstado('TODOS')">
          <span class="titulo">Total</span>
          <span class="valor">${total}</span>
        </div>
        <div class="detalle resumen-activo" onclick="filtrarPorEstado('ACTIVO/B.ESTADO')">
          <span class="titulo">Activos B.Estado</span>
          <span class="valor">${activosbestado}</span>
        </div>
        <div class="detalle resumen-inactivo" onclick="filtrarPorEstado('ACTIVO/OBSOLETO')">
          <span class="titulo">Activos Obsoleto</span>
          <span class="valor">${activosobsoleto}</span>
        </div>
        <div class="detalle resumen-extraviado" onclick="filtrarPorEstado('INACTIVO/B.ESTADO')">
          <span class="titulo">Inactivos B.Estado</span>
          <span class="valor">${inactivosbestado}</span>
        </div>
        <div class="detalle resumen-obsoleto" onclick="filtrarPorEstado('INACTIVO/OBSOLETO')">
          <span class="titulo">Inactivos Obsoleto</span>
          <span class="valor">${inactivoobsoleto}</span>
        </div>
        <div class="detalle resumen-obsoleto" onclick="filtrarPorEstado('EXTRAVIO/ROBO')">
          <span class="titulo">Extravio</span>
          <span class="valor">${extravio}</span>
        </div>
      </div>
    `;

    // Resaltar el estado actualmente seleccionado
    if (estadoFiltrado) {
        const estadoMap = {
            'ACTIVO/B.ESTADO': 'resumen-activo',
            'ACTIVO/OBSOLETO': 'resumen-inactivo',
            'INACTIVO/B.ESTADO': 'resumen-extraviado',
            'INACTIVO/OBSOLETO': 'resumen-obsoleto',
            'EXTRAVIO/ROBO': 'resumen-obsoleto',
            'TODOS': 'resumen-total'
        };

        const claseEstado = estadoMap[estadoFiltrado] || '';
        document.querySelector(`.${claseEstado}`).classList.add('resumen-seleccionado');
    }

    // === Generar tabla ===
    const claves = Object.keys(articulos[0]).filter(key => !['TienePDFactura', 'TienePDF', 'TieneImagen'].includes(key));

    tablaEncabezados.innerHTML = claves.map(clave => `<th>${clave}</th>`).join('') +
        '<th>FACTURA</th>' +
        '<th>RESPONSIVA</th>' +
        '<th>FOTO</th>';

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
            cargarRegistros();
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
            todosLosArticulos = data;
            renderTabla(data);
            renderResumenDetalles(); // Se muestra solo una vez al cargar todos
            mostrarLoader(false);
        })
        .catch(error => {
            console.error('Error cargando datos:', error);
            mostrarLoader(false);
            alert('Error al cargar los datos');
        });
}

function filtrarPorEstado(estado) {
    if (estado === 'TODOS') {
        renderTabla(todosLosArticulos, estado);
    } else {
        const articulosFiltrados = todosLosArticulos.filter(a =>
            (a.ESTADO || "").toString().toUpperCase() === estado.toString().toUpperCase()
        );
        renderTabla(articulosFiltrados, estado);
    }
}

function renderResumenDetalles() {
    const contenedorDetalles = document.getElementById('detalles-estatus');

    const total = todosLosArticulos.length;
    let activosbestado = 0, activosobsoleto = 0, inactivosbestado = 0, inactivoobsoleto = 0, extravio = 0;

    todosLosArticulos.forEach(a => {
        const estado = (a.ESTADO || "").toString().toUpperCase();
        switch (estado) {
            case 'ACTIVO/B.ESTADO': activosbestado++; break;
            case 'ACTIVO/OBSOLETO': activosobsoleto++; break;
            case 'INACTIVO/B.ESTADO': inactivosbestado++; break;
            case 'INACTIVO/OBSOLETO': inactivoobsoleto++; break;
            case 'EXTRAVIO/ROBO': extravio++; break;
        }
    });

    contenedorDetalles.innerHTML =
        `<div class="resumen-detalles-horizontal">
            <div class="detalle resumen-total" onclick="filtrarPorEstado('TODOS')">
                <span class="titulo">Total</span>
                <span class="valor">${total}</span>
            </div>
            <div class="detalle resumen-activo" onclick="filtrarPorEstado('ACTIVO/B.ESTADO')">
                <span class="titulo">Activos B.Estado</span>
                <span class="valor">${activosbestado}</span>
            </div>
            <div class="detalle resumen-inactivo" onclick="filtrarPorEstado('ACTIVO/OBSOLETO')">
                <span class="titulo">Activos Obsoleto</span>
                <span class="valor">${activosobsoleto}</span>
            </div>
            <div class="detalle resumen-extraviado" onclick="filtrarPorEstado('INACTIVO/B.ESTADO')">
                <span class="titulo">Inactivos B.Estado</span>
                <span class="valor">${inactivosbestado}</span>
            </div>
            <div class="detalle resumen-obsoleto" onclick="filtrarPorEstado('INACTIVO/OBSOLETO')">
                <span class="titulo">Inactivos Obsoleto</span>
                <span class="valor">${inactivoobsoleto}</span>
            </div>
            <div class="detalle resumen-extravio" onclick="filtrarPorEstado('EXTRAVIO/ROBO')">
                <span class="titulo">Extravio</span>
                <span class="valor">${extravio}</span>
            </div>
        </div>`;
}

function renderTabla(articulos, estadoFiltrado = null) {
    const tablaEncabezados = document.getElementById('tabla-encabezados');
    const tablaCuerpo = document.getElementById('tabla-cuerpo');

    if (!articulos || !articulos.length) {
        tablaEncabezados.innerHTML = '<th>No hay datos</th>';
        tablaCuerpo.innerHTML = '';
        return;
    }

    const claves = Object.keys(articulos[0]).filter(key =>
        !['TienePDFactura', 'TienePDF', 'TieneImagen', 'TIENEPDFACTURA', 'TIENEPDF', 'TIENEIMAGEN'].includes(key.toUpperCase())
    );

    tablaEncabezados.innerHTML = claves.map(clave => `<th>${clave}</th>`).join('') +
        '<th>FACTURA</th><th>RESPONSIVA</th><th>FOTO</th>';

    tablaCuerpo.innerHTML = articulos.map(articulo => {
        const columnas = claves.map(clave => {
            const valor = articulo[clave] ?? '';
            if (clave.toUpperCase() === 'ACTIVOF') {
                return `<td>${valor === 'true' || valor === true ? 'Sí' : 'No'}</td>`;
            }
            if (typeof valor === 'string' && valor.startsWith('/Date(')) {
                const timestamp = parseInt(valor.match(/\d+/)[0]);
                return `<td>${new Date(timestamp).toLocaleDateString('es-ES')}</td>`;
            }
            return `<td>${valor}</td>`;
        }).join('');

        const tienePDFactura = articulo.TienePDFactura || articulo.TIENEPDFACTURA;
        const tienePDF = articulo.TienePDF || articulo.TIENEPDF;
        const tieneImagen = articulo.TieneImagen || articulo.TIENEIMAGEN;

        const btnPDFactura = tienePDFactura
            ? `<a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank" title="Ver PDF Factura">
                    <img src="https://img.icons8.com/color/48/export-pdf.png" width="20"/>
               </a>
               <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF Factura">
                    <img src="https://img.icons8.com/color/48/edit-file.png" width="20"/>
               </button>`
            : `<button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Subir PDF Factura">
                    <img src="https://img.icons8.com/color/48/new-by-copy.png" width="20"/>
               </button>`;

        const btnPDF = tienePDF
            ? `<a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank" title="Ver PDF">
                    <img src="https://img.icons8.com/color/48/export-pdf.png" width="20"/>
               </a>
               <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF">
                    <img src="https://img.icons8.com/color/48/edit-file.png" width="20"/>
               </button>`
            : `<button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Subir PDF">
                    <img src="https://img.icons8.com/color/48/new-by-copy.png" width="20"/>
               </button>`;

        const btnImagen = tieneImagen
            ? `<a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank" title="Ver Imagen">
                    <img src="https://img.icons8.com/fluency/48/image--v1.png" width="20"/>
               </a>
               <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Actualizar Imagen">
                    <img src="https://img.icons8.com/fluency/48/edit-image.png" width="20"/>
               </button>`
            : `<button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Subir Imagen">
                    <img src="https://img.icons8.com/fluency/48/upload--v1.png" width="20"/>
               </button>`;

        return `<tr>${columnas}<td class="acciones">${btnPDFactura}</td><td class="acciones">${btnPDF}</td><td class="acciones">${btnImagen}</td></tr>`;
    }).join('');

    // Marcar resumen seleccionado
    if (estadoFiltrado) {
        const estadoMap = {
            'ACTIVO/B.ESTADO': 'resumen-activo',
            'ACTIVO/OBSOLETO': 'resumen-inactivo',
            'INACTIVO/B.ESTADO': 'resumen-extraviado',
            'INACTIVO/OBSOLETO': 'resumen-obsoleto',
            'EXTRAVIO/ROBO': 'resumen-extravio',
            'TODOS': 'resumen-total'
        };

        const clase = estadoMap[estadoFiltrado.toUpperCase()];
        if (clase) {
            document.querySelectorAll('.resumen-seleccionado').forEach(e =>
                e.classList.remove('resumen-seleccionado')
            );
            const seleccionado = document.querySelector(`.${clase}`);
            if (seleccionado) seleccionado.classList.add('resumen-seleccionado');
        }
    }
}

function filtrarInventario() {
    const dato = $('#serial').val().trim();
    const sucursalSeleccionada = $('#sucursales').val();

    const params = {
        TIPO: tipoProducto,
        DATO: dato || '',
        UBICACION: sucursalSeleccionada && sucursalSeleccionada !== "" ? sucursalSeleccionada : ubicacion
    };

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

            const articulos = response.data.map(item => ({
                ...item,
                ESTADO: item.ESTADO || item.Estado || '',
                TienePDFactura: Boolean(item.TienePDFactura || item.TIENEPDFACTURA),
                TienePDF: Boolean(item.TienePDF || item.TIENEPDF),
                TieneImagen: Boolean(item.TieneImagen || item.TIENEIMAGEN)
            }));

            todosLosArticulos = articulos;
            renderTabla(articulos);
            renderResumenDetalles(); // Mostrar resumen actualizado con los filtrados
            mostrarLoader(false);
        },
        error: function (xhr, status, error) {
            console.error("Error al filtrar:", error);
            alert("Ocurrió un error al filtrar los datos.");
            mostrarLoader(false);
        }
    });
}

// Event listeners
$(document).ready(function () {
    $('#btn-filtrar').click(filtrarInventario);
});
