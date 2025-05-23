let debounceTimeout;

function buscarfecha() {
    // Obtener los valores de los filtros
    const agencia = document.getElementById('agencia').value;
    const articulo = document.getElementById('articulo').value;
    const id = document.getElementById('id').value;

    // Si todos están vacíos, no buscar
    if (!agencia && !articulo && !id) return;

    // Construir la URL con los parámetros
    const url = `/Inventario/FiltrarInventario?agencia=${agencia}&articulo=${articulo}&id=${id}`;

    // Realizar la solicitud GET con fetch
    fetch(url)
        .then(response => response.json())  // Parsear la respuesta como JSON
        .then(data => {
            // Limpiar la tabla de resultados
            const tablaCuerpo = document.getElementById('tabla-cuerpo');
            tablaCuerpo.innerHTML = '';  // Limpiar los datos previos en la tabla

            // Insertar los resultados en la tabla
            data.forEach(articulo => {
                const fila = document.createElement('tr');

                fila.innerHTML = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td>
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td>
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td>
                    <td>${articulo.MARCA_IMPRE}</td>
                    <td>${articulo.NS_IMPRE}</td>
                    <td>${articulo.MDL_IMPRE}</td>
                    <td>${articulo.MOUSE}</td>
                    <td>${articulo.TECLADO}</td>
                    <td>${articulo.MONITOR1}</td>
                    <td>${articulo.NS_MONITOR1}</td>
                    <td>${articulo.MONITOR2}</td>
                    <td>${articulo.NS_MONITOR2}</td>
                    <td>${articulo.MAC_WIFI}</td>
                    <td>${articulo.MAC_ETHERNET}</td>
                    <td>${articulo.T_MARCA}</td>
                    <td>${articulo.T_SERIE}</td>
                    <td>${articulo.IP_TEL}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.OFFICE}</td>
                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.USUARIO}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td>
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    
                    <!-- Icono PDF Factura -->
                    <td>
                        ${articulo.TienePDFFactura
                                            ? `<a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank" title="Ver PDF Factura">
                                <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF Factura cargado" width="40"/>
                           </a>`
                                            : `<label title="Subir PDF Factura" style="cursor:pointer;">
                                <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF Factura" width="40"/>
                                <input type="file" accept="application/pdf" style="display:none" onchange="subirPDFFactura(${articulo.ID}, this)" />
                           </label>`}
                    </td>

                    <!-- Icono PDF -->
                    <td>
                        ${articulo.TienePDF
                        ? `<a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank" title="Ver PDF">
                                    <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF cargado" width="40"/>
                               </a>`
                        : `<label title="Subir PDF" style="cursor:pointer;">
                                    <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
                                    <input type="file" accept="application/pdf" style="display:none" onchange="subirPDF(${articulo.ID}, this)" />
                               </label>`
                    }
                    </td>
                    
                    <!-- Icono Imagen -->
                    <td>
                        ${articulo.TieneImagen
                        ? `<a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank" title="Ver Imagen">
                                    <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Imagen cargada" width="40"/>
                               </a>`
                        : `<label title="Subir Imagen" style="cursor:pointer;">
                                    <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
                                    <input type="file" accept="image/*" style="display:none" onchange="subirImagen(${articulo.ID}, this)" />
                               </label>`
                    }
                    </td>
                    
                    <!-- Botón Modificar -->
                    <td>
                        <button onclick="modificarRegistro(${articulo.ID})" title="Modificar" style="background:none; border:none; cursor:pointer;">
                            <img src="https://img.icons8.com/color/48/edit--v1.png" alt="Modificar" width="35"/>
                        </button>
                    </td>
                    
                    <!-- Botón Eliminar -->
                    <td>
                        <button onclick="eliminarRegistro(${articulo.ID})" title="Eliminar" style="background:none; border:none; cursor:pointer;">
                            <img src="https://img.icons8.com/color/48/delete-forever.png" alt="Eliminar" width="35"/>
                        </button>
                    </td>
                `;

                tablaCuerpo.appendChild(fila); // Agregar la fila a la tabla
            });
        })
        .catch(error => {
            console.error('Error al obtener los datos:', error);
            alert('Hubo un error al realizar la búsqueda.');
        });
}

// Ejecutar búsqueda automáticamente al seleccionar agencia o tipo, o escribir ID
document.addEventListener('DOMContentLoaded', function () {
    const agenciaSelect = document.getElementById('agencia');
    const articuloSelect = document.getElementById('articulo');
    const idInput = document.getElementById('id');

    agenciaSelect.addEventListener('change', buscarfecha);
    articuloSelect.addEventListener('change', buscarfecha);

    // Buscar cuando el usuario termine de escribir (esperamos 500ms para evitar spam)
    let timeout = null;
    idInput.addEventListener('input', function () {
        clearTimeout(timeout);
        timeout = setTimeout(() => {
            buscarfecha();
        }, 500);
    });
});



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

function modificarRegistro(id) {
    // Función para formatear fecha al formato yyyy-MM-dd
    function formatFechaInput(fechaTexto) {
        if (!fechaTexto || fechaTexto.trim() === "") return "";

        const partes = fechaTexto.split('/');
        if (partes.length !== 3) {
            console.log("Fecha no válida:", fechaTexto);
            return "";
        }

        const dia = partes[0].padStart(2, '0');
        const mes = partes[1].padStart(2, '0');
        const anio = partes[2];

        return `${anio}-${mes}-${dia}`; // yyyy-MM-dd
    }


    // Obtener los datos del registro por AJAX
    $.ajax({
        url: '/Inventario/ObtenerRegistro',
        type: 'GET',
        data: { id: id },
        success: function (data) {
            console.log("Datos recuperados para el ID:", id);
            console.log(data); // Mostrar todos los datos recuperados para ver si hay algún problema

            // Llenar el formulario del modal con los datos obtenidos
            $('#id-modificar').val(data.ID);
            $('#fecha-registro-modificar').val(formatFechaInput(data.FechaRegistro));
            $('#nomenclatura-modificar').val(data.NOMENCLATURA);
            $('#estado-modificar').val(data.ESTADO);
            $('#tipo-modificar').val(data.TIPO);
            $('#ubicacion-modificar').val(data.UBICACION);
            $('#marca-modificar').val(data.MARCA);
            $('#serie-modificar').val(data.SERIE);
            $('#modelo-modificar').val(data.MODELO);
            $('#ram-modificar').val(data.RAM);
            $('#almacenamiento-modificar').val(data.DISCO_DURO);
            $('#procesador-modificar').val(data.PROCESADOR);
            $('#vel_procesador-modificar').val(data.VELPROC);
            $('#ip-modificar').val(data.IP);
            $('#tipo_ip-modificar').val(data.TipoIP);
            $('#marca_impre-modificar').val(data.MARCA_IMPRE);
            $('#ns_impre-modificar').val(data.NS_IMPRE);
            $('#mdl_impre-modificar').val(data.MDL_IMPRE);
            $('#mouse-modificar').val(data.MOUSE);
            $('#teclado-modificar').val(data.TECLADO);
            $('#monitor1-modificar').val(data.MONITOR1);
            $('#ns_monitor1-modificar').val(data.NS_MONITOR1);
            $('#monitor2-modificar').val(data.MONITOR2);
            $('#ns_monitor2-modificar').val(data.NS_MONITOR2);
            $('#mac_wifi-modificar').val(data.MAC_WIFI);
            $('#mac_ethernet-modificar').val(data.MAC_ETHERNET);
            $('#tel_marca-modificar').val(data.T_MARCA);
            $('#tel_serie-modificar').val(data.T_SERIE);
            $('#ip_tel-modificar').val(data.IP_TEL);
            $('#extension-modificar').val(data.EXTENSION);
            $('#software-modificar').val(data.SOFTWARE);
            $('#office-modificar').val(data.OFFICE);
            $('#antivirus-modificar').val(data.ANTIVIRUS);
            $('#crowdstrike-modificar').val(data.CrowdStrike);
            $('#correo-modificar').val(data.CORREO);
            $('#nombre-modificar').val(data.NOMBRE);
            $('#usuario-modificar').val(data.USUARIO);
            $('#departamento-modificar').val(data.DEPARTAMENTO);
            $('#puesto-modificar').val(data.PUESTO);
            $('#observaciones-modificar').val(data.OBSERVACIONES);
            $('#costo-modificar').val(data.COSTO);
            $('#proveedor-modificar').val(data.PROVEEDOR);
            $('#fecha-compra-modificar').val(formatFechaInput(data.FechaCompra));
            $('#id-factura-modificar').val(data.NumFactura);
            $('#arrendamiento-modificar').val(data.ARRENDAMIENTO);
            $('#activofijo-modificar').val(data.ACTIVOF);

            // Mostrar el modal
            $('#modal-modificar').css('display', 'flex');

            // Función para cerrar el modal al hacer clic fuera de él
            $(window).on('click', function (event) {
                if ($(event.target).is('#modal-modificar')) {
                    $('#modal-modificar').css('display', 'none');
                }
            });
        },
        error: function () {
            alert('Error al obtener los datos del registro');
        }
    });

}




$(document).ready(function () {
    $('#form-modificar').on('submit', function (event) {
        event.preventDefault(); // Evitar el envío normal del formulario

        const datos = {
            ID: $('#id-modificar').val(),
            FechaRegistro: $('#fecha-registro-modificar').val(),
            NOMENCLATURA: $('#nomenclatura-modificar').val(),
            ESTADO: $('#estado-modificar').val(),
            TIPO: $('#tipo-modificar').val(),
            UBICACION: $('#ubicacion-modificar').val(),
            MARCA: $('#marca-modificar').val(),
            SERIE: $('#serie-modificar').val(),
            MODELO: $('#modelo-modificar').val(),
            RAM: $('#ram-modificar').val(),
            DISCO_DURO: $('#almacenamiento-modificar').val(),
            PROCESADOR: $('#procesador-modificar').val(),
            VELPROC: $('#vel_procesador-modificar').val(),
            IP: $('#ip-modificar').val(),
            TipoIP: $('#tipo_ip-modificar').val(),
            MARCA_IMPRE: $('#marca_impre-modificar').val(),
            NS_IMPRE: $('#ns_impre-modificar').val(),
            MDL_IMPRE: $('#mdl_impre-modificar').val(),
            MOUSE: $('#mouse-modificar').val(),
            TECLADO: $('#teclado-modificar').val(),
            MONITOR1: $('#monitor1-modificar').val(),
            NS_MONITOR1: $('#ns_monitor1-modificar').val(),
            MONITOR2: $('#monitor2-modificar').val(),
            NS_MONITOR2: $('#ns_monitor2-modificar').val(),
            MAC_WIFI: $('#mac_wifi-modificar').val(),
            MAC_ETHERNET: $('#mac_ethernet-modificar').val(),
            T_MARCA: $('#tel_marca-modificar').val(),
            T_SERIE: $('#tel_serie-modificar').val(),
            IP_TEL: $('#ip_tel-modificar').val(),
            EXTENSION: $('#extension-modificar').val(),
            SOFTWARE: $('#software-modificar').val(),
            OFFICE: $('#office-modificar').val(),
            ANTIVIRUS: $('#antivirus-modificar').val(),
            CrowdStrike: $('#crowdstrike-modificar').val(),
            CORREO: $('#correo-modificar').val(),
            NOMBRE: $('#nombre-modificar').val(),
            USUARIO: $('#usuario-modificar').val(),
            DEPARTAMENTO: $('#departamento-modificar').val(),
            PUESTO: $('#puesto-modificar').val(),
            OBSERVACIONES: $('#observaciones-modificar').val(),
            COSTO: $('#costo-modificar').val(),
            PROVEEDOR: $('#proveedor-modificar').val(),
            FechaCompra: $('#fecha-compra-modificar').val(),
            NumFactura: $('#id-factura-modificar').val(),
            ARRENDAMIENTO: $('#arrendamiento-modificar').val(),
            ACTIVOF: $('#activofijo-modificar').is(':checked') ? "Si" : "No"

        };

        $.ajax({
            url: '/Inventario/ActualizarArticulo', // Asegúrate de que coincida con tu ruta real
            type: 'POST',
            data: datos,
            success: function (response) {
                if (response.success) {
                    alert(response.message || 'Registro actualizado con éxito');
                    $('#modal-modificar').hide(); // Cerrar el modal
                    buscarfecha(); // Recargar la tabla
                } else {
                    alert(response.message || 'Error al actualizar el registro');
                }
            },
            error: function () {
                alert('Error al realizar la petición al servidor.');
            }
        });
    });
});



document.getElementById("descargarExcelBtn").addEventListener("click", function () {
    const agencia = document.getElementById("agencia").value;
    const articulo = document.getElementById("articulo").value;
    const id = document.getElementById("id").value;

    const url = `/Inventario/ExportarExcel?agencia=${encodeURIComponent(agencia)}&articulo=${encodeURIComponent(articulo)}&id=${encodeURIComponent(id)}`;

    // Forzar descarga con redirección
    window.location.href = url;
});

