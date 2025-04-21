// *******************************************
// *     Sección: CARGAR DATOS AL INICIO     *
// *******************************************

let filaSeleccionada = null;
let registroSeleccionado = null;

function cargarRegistros() {
    fetch(`/Inventario/ObtenerUltimos30Registros?sucursal=${permisosUsuario.sucursal}&tipo=${permisosUsuario.tipo}`)
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la respuesta del servidor');
            }
            return response.json();
        })
        .then(data => {
            const tbody = document.querySelector('#tabla-articulos tbody');
            tbody.innerHTML = '';

            data.forEach(articulo => {
                const tr = document.createElement('tr');
                tr.dataset.id = articulo.ID;

                let columnas = '';
                if (articulo.TIPO === 'CELULAR') {
                    columnas = `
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
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td>
                    <td>${articulo.ARRENDAMIENTO}</td>
                    `;
                } else if (articulo.TIPO === 'LAPTOP') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.TIPO}</td>
                    `;
                } else {
                    columnas = `
                    <td>${articulo.E_Serie}</td>
                    <td>${articulo.NOMENCLATURA}</td>
                    `;
                }

                const btnPDF = articulo.TienePDF
                    ? `<span style="cursor:pointer;" title="PDF cargado"><img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF cargado" width="40"/></span>`
                    : `<button class="btn-subir-pdf" data-id="${articulo.ID}" title="Subir PDF" style="background:none;border:none;cursor:pointer;"><img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/></button>`;

                const btnImagen = articulo.TieneImagen
                    ? `<span style="cursor:pointer;" title="Imagen cargada"><img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Imagen cargada" width="40"/></span>`
                    : `<button class="btn-subir-img" data-id="${articulo.ID}" title="Subir Imagen" style="background:none;border:none;cursor:pointer;"><img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/></button>`;

                tr.innerHTML = `
                    ${columnas}
                    <td>${btnPDF}</td>
                    <td>${btnImagen}</td>
                `;

                tr.addEventListener('click', () => {
                    if (registroSeleccionado) {
                        registroSeleccionado.classList.remove('seleccionado');
                    }
                    tr.classList.add('seleccionado');
                    registroSeleccionado = tr;
                });

                tbody.appendChild(tr);
            });
        })
        .catch(error => {
            console.error('Error al cargar los datos:', error);
            alert('Ocurrió un error al intentar cargar los datos.');
        });
}



document.addEventListener("DOMContentLoaded", function () {
    cargarRegistros(); // Llamada inicial
});




// ***********************************************
// *     Sección: INGRESAR DATOS A LA BASE       *
// ***********************************************
document.addEventListener("DOMContentLoaded", function () {
    const modalIngresar = document.getElementById("modal-ingresar");
    const btnIngresar = document.getElementById("btn-ingresar");
    const cerrarIngresar = document.getElementById("cerrar-ingresar");
    const formIngresar = document.getElementById("form-ingresar");

    // Abrir modal
    btnIngresar.addEventListener("click", () => {
        modalIngresar.style.display = "block";
    });

    // Cerrar modal con X
    cerrarIngresar.addEventListener("click", () => {
        modalIngresar.style.display = "none";
    });

    // Cerrar al hacer clic fuera del contenido
    window.addEventListener("click", (e) => {
        if (e.target === modalIngresar) {
            modalIngresar.style.display = "none";
        }
    });

    // Envío del formulario
    formIngresar.addEventListener("submit", function (e) {
        e.preventDefault();

        const tipo = document.getElementById('tipo').value.toUpperCase();
        let data = {};

        // Campos comunes
        data.TIPO = tipo;
        data.FechaRegistro = document.getElementById('fecha-registro').value;
        data.NOMENCLATURA = document.getElementById('nomenclatura').value;
        data.ESTADO = document.getElementById('estado').value;
        data.UBICACION = document.getElementById('ubicacion').value;

        // Campos opcionales por tipo
        if (tipo === 'CELULAR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('sistema').value;
            data.CORREO = document.getElementById('correo').value;
            data.NOMBRE = document.getElementById('nombre').value;
            data.DEPARTAMENTO = document.getElementById('departamento').value;
            data.PUESTO = document.getElementById('puesto').value;
        }

        if (tipo === 'LAPTOP') {
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('sistema').value;
            data.NOMBRE = document.getElementById('nombre').value;
            data.DEPARTAMENTO = document.getElementById('departamento').value;
            data.PUESTO = document.getElementById('puesto').value;
        }

        // Campos comunes para todos los tipos
        data.OBSERVACIONES = document.getElementById('observaciones').value;
        data.COSTO = document.getElementById('costo').value;
        data.PROVEEDOR = document.getElementById('proveedor').value;
        data.FechaCompra = document.getElementById('fecha-compra').value;
        data.NumFactura = document.getElementById('id-factura').value;
        data.ARRENDAMIENTO = document.getElementById('arrendamiento').value;

        fetch('/Inventario/IngresarArticulo', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(data)
        })
            .then(response => response.json())
            .then(result => {
                if (result.success) {
                    // Cerrar modal y limpiar antes de recargar
                    formIngresar.reset();
                    modalIngresar.style.display = "none";

                    // Pequeño delay para que se vea fluido y sin parpadeos
                    setTimeout(() => {
                        location.reload(); // Recarga toda la página de forma rápida
                    }, 100); // 100 milisegundos
                } else {
                    alert('Error: ' + result.message);
                }
            })
            .catch(error => {
                console.error('Error:', error);
                alert('Error en la petición.');
            });
    });
});







// ***********************************************
// *     Sección: Funcion Botones PDF e IMG      *
// ***********************************************
document.addEventListener('click', function (e) {
    // SUBIR PDF
    if (e.target.closest('.btn-subir-pdf')) {
        const id = e.target.closest('.btn-subir-pdf').dataset.id;
        const inputPDF = document.getElementById('input-pdf');
        inputPDF.dataset.id = id;
        inputPDF.click();
    }

    // SUBIR IMAGEN
    if (e.target.closest('.btn-subir-img')) {
        const id = e.target.closest('.btn-subir-img').dataset.id;
        const inputIMG = document.getElementById('input-img');
        inputIMG.dataset.id = id;
        inputIMG.click();
    }
});

document.getElementById('input-pdf').addEventListener('change', function () {
    const file = this.files[0];
    const id = this.dataset.id;
    if (file) {
        const formData = new FormData();
        formData.append('id', id);
        formData.append('pdfFile', file);

        fetch('/Inventario/SubirPDF', {
            method: 'POST',
            body: formData
        })
            .then(response => {
                if (!response.ok) throw new Error('Error al subir PDF');
                return response.json();
            })
            .then(data => {
                alert('PDF subido correctamente');
                cargarRegistros(); // refresca la tabla
            })
            .catch(err => alert(err.message));
    }
});

document.getElementById('input-img').addEventListener('change', function () {
    const file = this.files[0];
    const id = this.dataset.id;
    if (file) {
        const formData = new FormData();
        formData.append('id', id);
        formData.append('imgFile', file);

        fetch('/Inventario/SubirImagen', {
            method: 'POST',
            body: formData
        })
            .then(response => {
                if (!response.ok) throw new Error('Error al subir imagen');
                return response.json();
            })
            .then(data => {
                alert('Imagen subida correctamente');
                cargarRegistros(); // refresca la tabla
            })
            .catch(err => alert(err.message));
    }
});







// **************************************************
// *     Sección: CARGAR INFORMACION EN MODAL       *
// **************************************************

document.addEventListener('DOMContentLoaded', function () {
    const tabla = document.getElementById('tabla-articulos').getElementsByTagName('tbody')[0];
    const btnModificar = document.getElementById('btn-modificar');
    const modal = document.getElementById('modal-modificar');
    const cerrarBtn = document.getElementById('cerrar-modificar');

    tabla.addEventListener('click', function (e) {
        let fila = e.target.closest('tr');
        if (!fila) return;

        // Quitar selección anterior
        if (filaSeleccionada) {
            filaSeleccionada.classList.remove('fila-seleccionada');
        }

        // Guardar nueva fila seleccionada
        filaSeleccionada = fila;
        filaSeleccionada.classList.add('fila-seleccionada');

        // Habilitar botón Modificar
        btnModificar.disabled = false;
    });

    // Botón modificar abre modal con datos
    btnModificar.addEventListener('click', function () {
        if (filaSeleccionada) {
            cargarDatosEnModal(filaSeleccionada);
            modal.style.display = 'block';
        }
    });

    // Cerrar modal con botón cerrar
    cerrarBtn.addEventListener('click', function () {
        modal.style.display = 'none';
    });

    // Cerrar modal al hacer clic fuera del contenido
    window.addEventListener('click', function (event) {
        if (event.target === modal) {
            modal.style.display = 'none';
        }
    });
});



function cargarDatosEnModal(fila) {
    const celdas = fila.getElementsByTagName('td');

    const tipo = celdas[4].textContent.trim(); // Índice 4 es TIPO

    // Carga común a todos
    document.getElementById('id-modificar').value = celdas[0].textContent.trim();
    document.getElementById('fecha-registro-modificar').value = formatearFecha(celdas[1].textContent.trim());
    document.getElementById('nomenclatura-modificar').value = celdas[2].textContent.trim();
    document.getElementById('estado-modificar').value = celdas[3].textContent.trim();
    document.getElementById('tipo-modificar').value = tipo;
    document.getElementById('ubicacion-modificar').value = celdas[5].textContent.trim();
    document.getElementById('marca-modificar').value = celdas[6].textContent.trim();
    document.getElementById('serie-modificar').value = celdas[7].textContent.trim();
    document.getElementById('modelo-modificar').value = celdas[8].textContent.trim();

    // Dependiendo del tipo, carga ciertos campos
    switch (tipo.toUpperCase()) {
        case 'CELULAR':
        case 'LAPTOP':
        case 'PC':
            document.getElementById('ram-modificar').value = celdas[9].textContent.trim();
            document.getElementById('almacenamiento-modificar').value = celdas[10].textContent.trim();
            document.getElementById('sistema-modificar').value = celdas[11].textContent.trim();
            break;

        case 'ANTENA':
        case 'ROUTER':
            // Estos pueden no tener RAM/almacenamiento, entonces los limpiamos
            document.getElementById('ram-modificar').value = '';
            document.getElementById('almacenamiento-modificar').value = '';
            document.getElementById('sistema-modificar').value = '';
            break;

        // Agrega más tipos si es necesario
    }

    // Resto de campos comunes
    document.getElementById('correo-modificar').value = celdas[12].textContent.trim();
    document.getElementById('nombre-modificar').value = celdas[13].textContent.trim();
    document.getElementById('departamento-modificar').value = celdas[14].textContent.trim();
    document.getElementById('puesto-modificar').value = celdas[15].textContent.trim();
    document.getElementById('observaciones-modificar').value = celdas[16].textContent.trim();
    document.getElementById('costo-modificar').value = celdas[17].textContent.trim();
    document.getElementById('proveedor-modificar').value = celdas[18].textContent.trim();
    document.getElementById('fecha-compra-modificar').value = formatearFecha(celdas[19].textContent.trim());
    document.getElementById('id-factura-modificar').value = celdas[20].textContent.trim();
    document.getElementById('arrendamiento-modificar').value = celdas[21].textContent.trim();
}

function formatearFecha(fecha) {
    if (!fecha || fecha.includes('-')) return fecha; // Ya está en formato correcto o vacío

    const partes = fecha.split('/');
    if (partes.length !== 3) return ''; // Fecha malformada, regresa vacío para evitar error

    return `${partes[2]}-${partes[1].padStart(2, '0')}-${partes[0].padStart(2, '0')}`;
}











// ***********************************************
// *     Sección: ACTUALIZAR DATOS A LA BASE     * 
// ***********************************************

const formModificar = document.getElementById("form-modificar");
const modalModificar = document.getElementById("modal-modificar");
const cerrarModificar = document.getElementById("cerrar-modificar");

cerrarModificar.addEventListener("click", () => {
    modalModificar.style.display = "none";
});

window.addEventListener("click", (e) => {
    if (e.target === modalModificar) {
        modalModificar.style.display = "none";
    }
});

formModificar.addEventListener("submit", function (e) {
    e.preventDefault();

    const tipo = document.getElementById('tipo-modificar').value.toUpperCase();
    let data = {};

    // Campos comunes
    data.ID = document.getElementById('id-modificar').value;
    data.TIPO = tipo;
    data.FechaRegistro = document.getElementById('fecha-registro-modificar').value || "";
    data.NOMENCLATURA = document.getElementById('nomenclatura-modificar').value || "";
    data.ESTADO = document.getElementById('estado-modificar').value || "";
    data.UBICACION = document.getElementById('ubicacion-modificar').value || "";

    // Campos opcionales por tipo
    if (tipo === "CELULAR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('sistema-modificar').value || "";
        data.CORREO = document.getElementById('correo-modificar').value || "";
        data.NOMBRE = document.getElementById('nombre-modificar').value || "";
        data.DEPARTAMENTO = document.getElementById('departamento-modificar').value || "";
        data.PUESTO = document.getElementById('puesto-modificar').value || "";
    }

    //if (tipo === "GENERAL") {
    //    data.MARCA = document.getElementById('marca-modificar').value || "";
    //    data.SERIE = document.getElementById('serie-modificar').value || "";
    //    data.MODELO = document.getElementById('modelo-modificar').value || "";
    //}
    //
    //if (tipo === "MUEBLE") {
    //    data.NOMBRE = document.getElementById('nombre-modificar').value || "";
    //    data.DEPARTAMENTO = document.getElementById('departamento-modificar').value || "";
    //    data.PUESTO = document.getElementById('puesto-modificar').value || "";
    //}

    // Campos opcionales por tipo
    data.OBSERVACIONES = document.getElementById('observaciones-modificar').value || "";
    data.COSTO = document.getElementById('costo-modificar').value || "";
    data.PROVEEDOR = document.getElementById('proveedor-modificar').value || "";
    data.FechaCompra = document.getElementById('fecha-compra-modificar').value || "";
    data.NumFactura = document.getElementById('id-factura-modificar').value || "";
    data.ARRENDAMIENTO = document.getElementById('arrendamiento-modificar').value || "";

    // Enviar datos al servidor
    fetch('/Inventario/ActualizarArticulo', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(data)
    })
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                formModificar.reset();
                modalModificar.style.display = "none";
                cargarRegistros(); // Recargar la tabla
            } else {
                alert('Error al actualizar: ' + result.message);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('Error en la petición.');
        });
});







// ***********************************************
// *     Sección:     FILTRAR POR SERIE          *
// ***********************************************

document.addEventListener("DOMContentLoaded", function () {
    const btnFiltrar = document.getElementById("btn-filtrar");

    btnFiltrar.addEventListener("click", function () {
        const serie = document.getElementById("serial").value;
        const sucursal = permisosUsuario.sucursal;

        if (!serie) {
            alert("Selecciona un serial.");
            return;
        }

        fetch(`/Inventario/FiltrarPorSerieSucursal?sucursal=${encodeURIComponent(sucursal)}&serie=${encodeURIComponent(serie)}`)
            .then(response => {
                if (!response.ok) throw new Error("Error al obtener los datos.");
                return response.json();
            })
            .then(data => {
                llenarTablaArticulos(data);
            })
            .catch(error => {
                console.error("Error:", error);
                alert("Ocurrió un error al filtrar los datos.");
            });
    });

    function llenarTablaArticulos(articulos) {
        const tbody = document.querySelector("#tabla-articulos tbody");
        tbody.innerHTML = ""; // Limpiar contenido anterior

        articulos.forEach(articulo => {
            const fila = document.createElement("tr");

            // Variables por defecto
            let columnas = `
            <td>${articulo.ID}</td>
            <td>${articulo.FechaRegistro}</td>
            <td>${articulo.NOMENCLATURA}</td>
            <td>${articulo.ESTADO}</td>
            <td>${articulo.TIPO}</td>
            <td>${articulo.UBICACION}</td>
        `;

            if (articulo.TIPO === "CELULAR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.ALMACENAMIENTO}</td>
                <td>${articulo.SISTEMA}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FECHA_COMPRA}</td>
                <td>${articulo.ID_FACTURA}</td>
                <td>${articulo.ARRENDAMIENTO}</td>
            `;
            } else if (articulo.TIPO === "LAPTOP") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td>
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
            `;
            }

            // Agregar botones PDF e Imagen
            const btnPDF = articulo.TienePDF
                ? `<span style="cursor:pointer;" title="PDF cargado">
                    <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF cargado" width="40"/>
               </span>`
                : `<button class="btn-subir-pdf" data-id="${articulo.ID}" title="Subir PDF" style="background:none;border:none;cursor:pointer;">
                    <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
               </button>`;

            const btnImagen = articulo.TieneImagen
                ? `<span style="cursor:pointer;" title="Imagen cargada">
                    <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Imagen cargada" width="40"/>
               </span>`
                : `<button class="btn-subir-img" data-id="${articulo.ID}" title="Subir Imagen" style="background:none;border:none;cursor:pointer;">
                    <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
               </button>`;

            fila.innerHTML = `
            ${columnas}
            <td>${btnPDF}</td>
            <td>${btnImagen}</td>
        `;
            tbody.appendChild(fila);
        });
    }



});
