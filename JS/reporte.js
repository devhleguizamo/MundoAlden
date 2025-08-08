
// ============= BOTONES ============ // 
document.addEventListener('DOMContentLoaded', function () {
    cargarMarcas();
    cargarMeses();

    // Event delegation para los botones de marca
    document.getElementById('marcas-container').addEventListener('click', function (e) {
        if (e.target.classList.contains('boton-filtro')) {
            const boton = e.target;
            const yaEstaActivo = boton.classList.contains('active');

            // Si el botón ya estaba activo, lo deseleccionamos
            if (yaEstaActivo) {
                boton.classList.remove('active');
                // Opcional: puedes llamar a una función para limpiar los resultados
                // limpiarResultados();
            } else {
                // Deseleccionar todos primero
                document.querySelectorAll('#marcas-container .boton-filtro').forEach(btn => {
                    btn.classList.remove('active');
                });

                // Seleccionar el nuevo
                boton.classList.add('active');
                const marcaSeleccionada = boton.textContent.trim();
                cargarSucursales(marcaSeleccionada);
            }
        }
    });
});
function cargarMarcas() {
    fetch('/Reportes/ObtenerMarcas')
        .then(response => {
            if (!response.ok) throw new Error('Error al obtener marcas');
            return response.json();
        })
        .then(data => {
            const contenedorMarcas = document.getElementById('marcas-container');
            contenedorMarcas.innerHTML = '';

            // Crear botones con las marcas
            data.forEach(marca => {
                const boton = document.createElement('button');
                boton.className = 'boton-filtro';
                boton.textContent = marca;
                contenedorMarcas.appendChild(boton);
            });

            /* Seleccionar y cargar primera marca si existe
            if (data.length > 0) {
                const primeraMarca = data[0].trim();
                const primerBoton = contenedorMarcas.firstChild;
                primerBoton.classList.add('active');
                cargarSucursales(primeraMarca);
            }
            */
        })
        .catch(error => {
            console.error('Error al cargar marcas:', error);
        });
}

function cargarSucursales(marca) {
    console.log(`Buscando sucursales para marca: "${marca}"`);

    fetch(`/Reportes/ObtenerSucursal?marca=${encodeURIComponent(marca)}`)
        .then(response => {
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return response.json();
        })
        .then(data => {
            if (data.error) throw new Error(data.error);

            const contenedorSucursales = document.getElementById('sucursales-container');
            contenedorSucursales.innerHTML = '';

            /* Botón "Todas las sucursales"
            const botonTodas = document.createElement('button');
            botonTodas.className = 'boton-filtro active'; // Activo por defecto
            botonTodas.textContent = 'Todas';
            contenedorSucursales.appendChild(botonTodas);
            */

            // Agregar cada sucursal como botón
            data.forEach(sucursal => {
                const boton = document.createElement('button');
                boton.className = 'boton-filtro';
                boton.textContent = sucursal.nombre;
                contenedorSucursales.appendChild(boton);
            });

            // Eventos para los botones de sucursal
            contenedorSucursales.addEventListener('click', function (e) {
                if (e.target.classList.contains('boton-filtro')) {
                    document.querySelectorAll('#sucursales-container .boton-filtro').forEach(btn => {
                        btn.classList.remove('active');
                    });
                    e.target.classList.add('active');

                    // Aquí puedes agregar la lógica para filtrar por sucursal
                    const sucursalSeleccionada = e.target.textContent;
                    console.log(`Sucursal seleccionada: "${sucursalSeleccionada}"`);
                }
            });
        })
        .catch(error => {
            console.error('Error al cargar sucursales:', error);
            // Mostrar mensaje de error en la interfaz si es necesario
        });
}



function cargarMeses() {
    fetch('/Reportes/ObtenerMeses')
        .then(response => {
            if (!response.ok) throw new Error('Error al obtener meses');
            return response.json();
        })
        .then(data => {
            const contenedorMeses = document.getElementById('meses-container');
            contenedorMeses.innerHTML = '';

            // Crear botones para cada mes
            data.forEach(nombreMes => {
                const boton = document.createElement('button');
                boton.className = 'boton-filtro';
                boton.textContent = nombreMes;
                contenedorMeses.appendChild(boton);
            });

            // Evento para selección manual (sin selección inicial)
            contenedorMeses.addEventListener('click', function (e) {
                if (e.target.classList.contains('boton-filtro')) {
                    // Remover selección previa
                    document.querySelectorAll('#meses-container .boton-filtro').forEach(btn => {
                        btn.classList.remove('active');
                    });

                    // Seleccionar el mes clickeado
                    e.target.classList.add('active');

                    // Aquí puedes usar el mes seleccionado
                    const mesSeleccionado = e.target.textContent;
                    console.log('Mes seleccionado:', mesSeleccionado);
                }
            });
        })
        .catch(error => {
            console.error('Error al cargar meses:', error);
            // Opcional: Mostrar mensaje al usuario
        });
}





// ============= CARD'S ============ //
document.addEventListener("DOMContentLoaded", function () {
    const tablasHead = document.querySelectorAll(".tabla-mub-head");
    const tablasBody = document.querySelectorAll(".tabla-mub-body");

    fetch("/Reportes/ObtenerUnidadesPorLinea?mes=7")
        .then(res => res.json())
        .then(data => {
            if (data.length > 0) {
                const headers = Object.keys(data[0]);

                tablasHead.forEach(head => {
                    head.innerHTML = "";
                    headers.forEach(h => {
                        const th = document.createElement("th");
                        th.textContent = h;
                        head.appendChild(th);
                    });
                });

                tablasBody.forEach(body => {
                    body.innerHTML = "";
                    data.forEach(row => {
                        const tr = document.createElement("tr");
                        headers.forEach(h => {
                            const td = document.createElement("td");
                            td.textContent = row[h];
                            tr.appendChild(td);
                        });
                        body.appendChild(tr);
                    });
                });
            }
        });
});
















/*

document.addEventListener('DOMContentLoaded', function () {
    // Datos por marca (simplificado para el ejemplo)
    const datosPorMarca = {
        "Changan": [
            {
                categoria: "Nuevos",
                columnas: [
                    { valor: "240" },
                    { valor: "174", variacion: 38 },
                    { valor: "234", variacion: 3 },
                    { valor: "270" },
                    { valor: "169" }
                ]
            },
            {
                categoria: "UVA",
                columnas: [
                    { valor: "$3.161" },
                    { valor: "$3.051", variacion: 4 },
                    { valor: "$5.582", variacion: 43 },
                    { valor: "$6.507" },
                    { valor: "$4.494" }
                ]
            },
            {
                categoria: "Int. Plan piso",
                columnas: [
                    { valor: "$1.207" },
                    { valor: "$1.396", variacion: -13 },
                    { valor: "$889", variacion: 36 },
                    { valor: "$1.059" },
                    { valor: "$1" }
                ]
            },
            // ... (resto de tus datos)
        ],
        "Chevrolet": [
            // Datos para Chevrolet
            {
                categoria: "Nuevos",
                columnas: [
                    { valor: "180" },
                    { valor: "150", variacion: 20 },
                    { valor: "200", variacion: -10 },
                    { valor: "220" },
                    { valor: "160" }
                ]
            },
            // ... más datos para Chevrolet
        ],
        // ... otras marcas
    };

    // Elementos del DOM
    const logos = document.querySelectorAll(".logo-marca");
    const tablaBody = document.getElementById("tabla-gastos-body");
    const marcaSpan = document.getElementById("marca-seleccionada");

    // Función para cargar los datos de una marca
    function cargarDatosMarca(marca) {
        // Actualizar el texto de la marca seleccionada
        marcaSpan.textContent = marca;

        // Limpiar la tabla
        tablaBody.innerHTML = "";

        // Obtener los datos de la marca seleccionada o array vacío si no existe
        const datos = datosPorMarca[marca] || [];

        // Generar las filas de la tabla
        datos.forEach((row, rowIndex) => {
            const tr = document.createElement("tr");
            tr.style.setProperty('--row-index', rowIndex);

            // Celda de categoría
            const tdCategoria = document.createElement("td");
            tdCategoria.textContent = row.categoria;
            tr.appendChild(tdCategoria);

            // Celdas de datos
            row.columnas.forEach(col => {
                const td = document.createElement("td");
                td.classList.add("celda-dinamica");

                // Valor principal
                const divValor = document.createElement("div");
                divValor.classList.add("dato-principal");
                divValor.textContent = col.valor;
                td.appendChild(divValor);

                // Variación (si existe)
                if ("variacion" in col) {
                    const variacion = document.createElement("div");
                    const valorAbs = Math.abs(col.variacion) + "%";

                    // Determinar clase CSS según el valor
                    if (col.variacion > 0) {
                        variacion.classList.add("variacion", "up");
                        variacion.textContent = valorAbs;
                    } else if (col.variacion < 0) {
                        variacion.classList.add("variacion", "down");
                        variacion.textContent = valorAbs;
                    } else {
                        variacion.classList.add("variacion", "neutral");
                        variacion.textContent = "0%";
                    }

                    td.appendChild(variacion);
                }

                tr.appendChild(td);
            });

            tablaBody.appendChild(tr);
        });
    }

    // Event listeners para los logos de marcas
    logos.forEach(logo => {
        logo.addEventListener("click", () => {
            // Remover clase 'active' de todos los logos
            logos.forEach(l => {
                l.style.opacity = '0.7';
                l.style.transform = 'scale(1)';
                l.style.filter = 'grayscale(1)';
            });

            // Aplicar estilos al logo seleccionado
            logo.style.opacity = '1';
            logo.style.transform = 'scale(1.1)';
            logo.style.filter = 'none';

            // Cargar datos de la marca seleccionada
            const marca = logo.dataset.marca;
            cargarDatosMarca(marca);
        });
    });

    // Simular click en el primer logo al cargar la página
    if (logos.length > 0) {
        logos[0].click();
    }

    // Event listeners para los filtros (puedes agregar funcionalidad aquí)
    document.getElementById('agencia').addEventListener('change', actualizarDatos);
    document.getElementById('anio').addEventListener('change', actualizarDatos);
    document.getElementById('mes').addEventListener('change', actualizarDatos);

    function actualizarDatos() {
        const marcaActual = marcaSpan.textContent;
        if (marcaActual && marcaActual !== "Selecciona una marca") {
            cargarDatosMarca(marcaActual);
        }
    }
});

*/