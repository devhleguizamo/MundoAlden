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
    ["PDF Factura", "PDF", "Imagen", "Modificar", "Eliminar"].forEach(extra => {
        const th = document.createElement("th");
        th.textContent = extra;
        thead.appendChild(th);
    });

    // Crear filas
    registros.forEach(fila => {
        const tr = document.createElement("tr");

        fila.forEach((celda, index) => {
            const td = document.createElement("td");
            const titulo = encabezados[index];

            if ((titulo === "FechaRegistro" || titulo === "FechaCompra") && celda) {
                td.textContent = celda.split(" ")[0]; // Solo la fecha
            } else {
                td.textContent = celda;
            }

            tr.appendChild(td);
        });

        // Obtener valores para los botones
        const id = fila[0];
        const tienePDFFactura = fila[encabezados.indexOf("PDFactura")] !== "";
        const tienePDF = fila[encabezados.indexOf("PDFContenido")] !== "";
        const tieneImagen = fila[encabezados.indexOf("ImagenContenido")] !== "";

        // Botón PDF Factura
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
}




// BUSCADPOR DE ARTICULOS POR AGENCIA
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
                buscarfecha();
            } else {
                alert(response.message);
            }
        }
    });
}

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
                buscarfecha();
            } else {
                alert(response.message);
            }
        }
    });
}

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
                buscarfecha(); // O recargar la tabla si así lo manejas
            } else {
                alert(response.message);
            }
        }
    });
}




function eliminarRegistro(id) {
    if (confirm("¿Estás seguro de que deseas eliminar este registro?")) {
        $.ajax({
            url: '/Inventario/EliminarRegistro?id=' + id, // Manteniendo la estructura deseada
            type: 'POST',  // Asegurándote que el verbo sea POST
            success: function (response) {
                if (response.success) {
                    alert("Registro eliminado correctamente.");
                    buscarfecha();  // Refrescar los datos después de eliminar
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
