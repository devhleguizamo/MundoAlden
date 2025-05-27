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

    if (!articulos.length) {
        tablaEncabezados.innerHTML = '<th>No hay datos</th>';
        tablaCuerpo.innerHTML = '';
        return;
    }

    const claves = Object.keys(articulos[0]).filter(key => !['TienePDFactura', 'TienePDF', 'TieneImagen', 'ID'].includes(key));

    tablaEncabezados.innerHTML = claves.map(clave => `<th>${clave}</th>`).join('') +
        '<th>FACTURA</th>' +
        '<th>RESPONSIVA</th>' +
        '<th>FOTO</th>';

    tablaCuerpo.innerHTML = articulos.map(articulo => {
        const columnas = claves.map(clave => `<td>${articulo[clave] ?? ''}</td>`).join('');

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

function generarCamposDinamicos(campos) {
    const antesUbicacion = document.getElementById("campos-antes-ubicacion");
    const despuesUbicacion = document.getElementById("campos-despues-ubicacion");
    antesUbicacion.innerHTML = "";
    despuesUbicacion.innerHTML = "";

    campos.forEach((campo, index) => {
        const grupo = document.createElement("div");
        grupo.classList.add("campo-dinamico");

        // Etiqueta
        const label = document.createElement("label");
        label.setAttribute("for", campo.NombreCampo);
        label.textContent = campo.Etiqueta + (campo.Obligatorio ? " *" : "");
        grupo.appendChild(label);

        // Control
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

        // Si el campo es "fecha-registro", asignar la fecha actual como valor fijo
        if (campo.NombreCampo === "fecha-registro") {
            const hoy = new Date();
            const formattedDate = hoy.toISOString().split("T")[0];
            control.value = formattedDate;
            control.readOnly = true; // Opcional: si quieres que no se pueda modificar
        }


        if (campo.Obligatorio) control.required = true;
        if (campo.ReadOnly) control.readOnly = true;
        if (campo.ValorDefault && campo.TipoControl !== "select") control.value = campo.ValorDefault;

        grupo.appendChild(control);

        // Puedes modificar esta lógica para colocar campos según su Grupo, Orden, etc.
        // Por ahora, separamos por índice: los primeros 2 van antes de ubicación, el resto después
        if (index < 2) {
            antesUbicacion.appendChild(grupo);
        } else {
            despuesUbicacion.appendChild(grupo);
        }
    });
}









document.getElementById("form-ingresar").addEventListener("submit", function (e) {
    e.preventDefault();

    const formData = new FormData(this);

    fetch("/Inventario/InsertarInventario", {
        method: "POST",
        body: formData
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Error en la solicitud");
            }
            return response.json();
        })
        .then(result => {
            // Aquí no hay campo "success", pero si llega hasta aquí, asumimos que todo salió bien
            alert(result.mensaje || "Registro guardado correctamente");
        })
        .catch(error => {
            console.error("Error al guardar:", error);
            alert("Error al guardar");
        });
});





