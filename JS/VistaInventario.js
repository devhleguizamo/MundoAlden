document.addEventListener('DOMContentLoaded', () => {
    if (!tipoProducto || !ubicacion) {
        console.error('Faltan parámetros tipoProducto o ubicacion');
        return;
    }

    fetch(`/Inventario/ObtenerArticulosPorTipo?tipo=${tipoProducto}&ubicacion=${ubicacion}`)
        .then(response => response.json())
        .then(data => renderTabla(data))
        .catch(error => console.error('Error cargando datos:', error));
});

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
            ? `
            <a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank" title="Ver PDF Factura">
                <img src="https://img.icons8.com/color/48/export-pdf.png" alt="Ver PDF Factura" width="40"/>
            </a>
            <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF Factura">
                <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF Factura" width="40"/>
            </button>`
            : `
            <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Subir PDF Factura">
                <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF Factura" width="40"/>
            </button>`;

        const btnPDF = articulo.TienePDF
            ? `
            <a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank" title="Ver PDF">
                <img src="https://img.icons8.com/color/48/export-pdf.png" alt="Ver PDF" width="40"/>
            </a>
            <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF">
                <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF" width="40"/>
            </button>`
            : `
            <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Subir PDF">
                <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
            </button>`;

        const btnImagen = articulo.TieneImagen
            ? `
            <a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank" title="Ver Imagen">
                <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Ver Imagen" width="40"/>
            </a>
            <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Actualizar Imagen">
                <img src="https://img.icons8.com/fluency/48/edit-image.png" alt="Actualizar Imagen" width="40"/>
            </button>`
            : `
            <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Subir Imagen">
                <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
            </button>`;

        return `<tr>${columnas}<td>${btnPDFactura}</td><td>${btnPDF}</td><td>${btnImagen}</td></tr>`;
    }).join('');
}
