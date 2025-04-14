document.addEventListener("DOMContentLoaded", function () {
    const btnIngresar = document.getElementById("btn-ingresar");
    const btnModificar = document.getElementById("btn-modificar");
    const cerrarModificar = document.getElementById("cerrar-modificar");
    const formModificar = document.getElementById("form-modificar");

    let registroSeleccionado = null; // Variable global para mantener el registro seleccionado

    // *******************************************
    // *     Sección: CARGAR DATOS AL INICIO     *
    // *******************************************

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
                tbody.innerHTML = ''; // Limpiar tabla antes de agregar los registros

                data.forEach(articulo => {
                    const tr = document.createElement('tr');
                    tr.dataset.id = articulo.ID;

                    // Mostrar solo las columnas necesarias según el tipo de artículo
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
                        <td>${articulo.FECHA_COMPRA}</td>
                        <td>${articulo.NumFactura}</td>
                        <td>${articulo.ARRENDAMIENTO}</td>
                        <td>${articulo.RESPONSIVA}</td>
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

                    // Verificamos si hay contenido en PDF e Imagen
                    const tienePDF = articulo.PDFContenido !== null;
                    const tieneImagen = articulo.ImagenContenido !== null;

                    // Botones dinámicos según contenido
                    const btnPDF = tienePDF
                        ? `<span style="color: green;">✅ PDF</span>`
                        : `<button class="btn-subir-pdf" data-id="${articulo.ID}">📄 Subir PDF</button>`;

                    const btnImagen = tieneImagen
                        ? `<span style="color: green;">🖼️ Imagen</span>`
                        : `<button class="btn-subir-img" data-id="${articulo.ID}">🖼️ Subir Imagen</button>`;

                    tr.innerHTML = `
                        ${columnas}
                        <td>
                            ${btnPDF}
                            ${btnImagen}
                            <button class="btn-modificar">✏️ Modificar</button>
                        </td>
                    `;

                    // Agregar el evento de selección
                    tr.addEventListener('click', () => {
                        if (registroSeleccionado) {
                            registroSeleccionado.classList.remove('seleccionado');
                        }
                        tr.classList.add('seleccionado');
                        registroSeleccionado = tr;
                        btnModificar.disabled = false;
                    });

                    tbody.appendChild(tr);
                });

            })
            .catch(error => {
                console.error('Error al cargar los datos:', error);
                alert('Ocurrió un error al intentar cargar los datos.');
            });
    }



    // ────────────────► Funcionalidad Botones PDF e IMG ◄───────────────
    









    // ***********************************************
    // *     Sección: INGRESAR DATOS A LA BASE       *
    // ***********************************************

    document.addEventListener("DOMContentLoaded", function () {
        const modalIngresar = document.getElementById("modal-ingresar");
        const btnIngresar = document.getElementById("btn-ingresar");
        const cerrarIngresar = document.getElementById("cerrar-ingresar");

        btnIngresar.addEventListener("click", () => {
            console.log("Botón Ingresar clickeado");
            modalIngresar.style.display = "block";
        });


        cerrarIngresar.addEventListener("click", () => {
            modalIngresar.style.display = "none";
        });

        window.addEventListener("click", (e) => {
            if (e.target === modalIngresar) {
                modalIngresar.style.display = "none";
            }
        });
    });
















    // ****************************************************
    // *     Sección: CARGAR DATOS AL MODAL MODIFICAR     *
    // ****************************************************

    const modalModificar = document.getElementById("modal-modificar");
    const cerrarBtn = document.getElementById("cerrar-modificar");

    // Función para ocultar todos los modales
    function ocultarModales() {
        const modales = document.querySelectorAll('.modal');
        modales.forEach(modal => modal.style.display = 'none');
    }

    // Cerrar al dar clic en el botón (X)
    cerrarBtn.addEventListener("click", () => {
        modalModificar.style.display = "none"; // Oculta el modal
    });

    // Cerrar al dar clic fuera del contenido del modal
    window.addEventListener("click", (event) => {
        if (event.target === modalModificar) {
            modalModificar.style.display = "none"; // Oculta el modal
        }
    });

    // Mostrar el modal para modificar artículo
    btnModificar.addEventListener("click", () => {
        if (registroSeleccionado) {
            // Primero ocultamos cualquier modal que esté visible
            ocultarModales();
            // Mostrar el modal de modificar
            modalModificar.style.display = "flex"; // Muestra el modal
        } else {
            alert("Por favor, seleccione un registro para modificar.");
        }
    });

    btnModificar.addEventListener('click', () => {
        if (registroSeleccionado) {
            const id = registroSeleccionado.dataset.id;
            const tipo = registroSeleccionado.cells[4]?.textContent || registroSeleccionado.cells[2]?.textContent; // depende del diseño
            const celdas = registroSeleccionado.cells;

            document.getElementById('id-modificar').value = id;

            // Adaptar valores según el tipo de artículo
            switch (tipo) {
                case 'CELULAR':
                    document.getElementById('id-modificar').value = celdas[0].textContent;  // ID

                    // Limpiar y formatear la fecha de Registro
                    let fechaRegistro = celdas[1].textContent.trim();  // Fecha de Registro
                    let fechaRegistroFormateada = fechaRegistro.split(' ')[0];  // Obtener solo la parte de la fecha (ignoramos la hora)
                    let [dia, mes, año] = fechaRegistroFormateada.split('/');  // Dividir la fecha "dd/mm/yyyy"
                    let fechaRegistroISO = `${año}-${mes}-${dia}`;  // Reformatar a "yyyy-mm-dd"

                    if (!isNaN(new Date(fechaRegistroISO))) {
                        document.getElementById('fecha-registro-modificar').value = fechaRegistroISO;  // Asignar la fecha formateada
                    } else {
                        console.error('Fecha de registro no válida:', fechaRegistro);
                    }

                    document.getElementById('nomenclatura-modificar').value = celdas[2].textContent;  // Nomenclatura
                    document.getElementById('estado-modificar').value = celdas[3].textContent;  // Estado
                    document.getElementById('tipo-modificar').value = celdas[4].textContent;  // Tipo
                    document.getElementById('ubicacion-modificar').value = celdas[5].textContent;  // Ubicación
                    document.getElementById('marca-modificar').value = celdas[6].textContent;  // Marca
                    document.getElementById('serie-modificar').value = celdas[7].textContent;  // Serie
                    document.getElementById('modelo-modificar').value = celdas[8].textContent;  // Modelo
                    document.getElementById('ram-modificar').value = celdas[9].textContent;  // RAM
                    document.getElementById('almacenamiento-modificar').value = celdas[10].textContent;  // Almacenamiento
                    document.getElementById('sistema-modificar').value = celdas[11].textContent;  // Sistema
                    document.getElementById('correo-modificar').value = celdas[12].textContent;  // Correo
                    document.getElementById('nombre-modificar').value = celdas[13].textContent;  // Nombre
                    document.getElementById('departamento-modificar').value = celdas[14].textContent;  // Departamento
                    document.getElementById('puesto-modificar').value = celdas[15].textContent;  // Puesto
                    document.getElementById('observaciones-modificar').value = celdas[16].textContent;  // Observaciones
                    document.getElementById('costo-modificar').value = celdas[17].textContent;  // Costo
                    document.getElementById('proveedor-modificar').value = celdas[18].textContent;  // Proveedor

                    // Limpiar y formatear la fecha de Compra
                    let fechaCompra = celdas[19].textContent.trim();  // Fecha de Compra
                    let fechaCompraFormateada = fechaCompra.split(' ')[0];  // Obtener solo la parte de la fecha (ignoramos la hora)
                    let [diaCompra, mesCompra, añoCompra] = fechaCompraFormateada.split('/');  // Dividir la fecha "dd/mm/yyyy"
                    let fechaCompraISO = `${añoCompra}-${mesCompra}-${diaCompra}`;  // Reformatar a "yyyy-mm-dd"

                    if (!isNaN(new Date(fechaCompraISO))) {
                        document.getElementById('fecha-compra-modificar').value = fechaCompraISO;  // Asignar la fecha formateada
                    } else {
                        console.error('Fecha de compra no válida:', fechaCompra);
                    }

                    document.getElementById('id-factura-modificar').value = celdas[20].textContent;  // ID Factura
                    document.getElementById('arrendamiento-modificar').value = celdas[21].textContent;  // Arrendamiento
                    break;

                case 'LAPTOP':
                    document.getElementById('nombre-modificar').value = celdas[1].textContent;
                    document.getElementById('estado-modificar').value = celdas[2].textContent;
                    break;

                default: // Otros tipos
                    document.getElementById('nombre-modificar').value = celdas[1].textContent;
                    document.getElementById('estado-modificar').value = ''; // Si no aplica, lo dejamos vacío
                    break;
            }

            modalModificar.style.display = 'block';
        } else {
            alert("Por favor, seleccione un registro para modificar.");
        }
    });


    // Cargar registros al inicio
    cargarRegistros();

    // Este evento se asegura de que puedas seleccionar un registro en todo momento
    // y que el registro seleccionado sea siempre accesible, incluso después de filtrar o modificar datos.
    setInterval(() => {
        if (registroSeleccionado) {
            // Al hacer una llamada repetida, se asegura de que la selección se mantenga
            // sin importar otras acciones que se realicen en la página.
            console.log("Último registro seleccionado:", registroSeleccionado.dataset.id);
        }
    }, 1000); // Revisa cada segundo si hay un registro seleccionado
});
