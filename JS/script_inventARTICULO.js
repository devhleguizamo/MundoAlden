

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
                if (articulo.TIPO === 'CELULAR' || articulo.TIPO === 'CELULAR ') {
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
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'LAPTOP') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                    <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                    <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                    <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                    <td>${articulo.MOUSE}</td>
                    <td>${articulo.TECLADO}</td>
                    <td>${articulo.MONITOR1}</td>
                    <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                    <td>${articulo.MONITOR2}</td>
                    <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                    <td>${articulo.MAC_WIFI}</td>
                    <td>${articulo.MAC_ETHERNET}</td>
                    <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                    <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                    <td>${articulo.IP_TEL}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.LICENCIA}</td>
                    <td>${articulo.OFFICE}</td>
                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.DMS}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'IMPRESORA') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'PC') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                    <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                    <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                    <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                    <td>${articulo.MOUSE}</td>
                    <td>${articulo.TECLADO}</td>
                    <td>${articulo.MONITOR1}</td>
                    <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                    <td>${articulo.MONITOR2}</td>
                    <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                    <td>${articulo.MAC_WIFI}</td>
                    <td>${articulo.MAC_ETHERNET}</td>
                    <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                    <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                    <td>${articulo.IP_TEL}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.LICENCIA}</td>
                    <td>${articulo.OFFICE}</td>
                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.DMS}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'MONITOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'TABLET') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'PANTALLA') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'TELEFONO') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'MULTIFUNCIONAL') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'ETIQUETADORA') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'CONSOLA_JUEGOS') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'WALKIE_TALKIE') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'CAMARA') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'DVR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'BOCINA') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'DIADEMAS') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'ROUTER') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'SERVIDOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->

                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.SOFTWARE}</td>

                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.DMS}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'NASS') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'ACCESS_POINT') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'ANTENA_TV') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'CHECADOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'VCI') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'CONMUTADOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'MODEM') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'NO BREAK') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'FORTINET') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'UPS') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'REPLICADOR_PUERTOS') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'HUB') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'DISCO_DURO') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.DISCO_DURO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'NC') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                    <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                    <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                    <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                    <td>${articulo.MOUSE}</td>
                    <td>${articulo.TECLADO}</td>
                    <td>${articulo.MONITOR1}</td>
                    <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                    <td>${articulo.MONITOR2}</td>
                    <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                    <td>${articulo.MAC_WIFI}</td>
                    <td>${articulo.MAC_ETHERNET}</td>
                    <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                    <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                    <td>${articulo.IP_TEL}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.LICENCIA}</td>
                    <td>${articulo.OFFICE}</td>
                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.DMS}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'MULTIPLEXOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'VIDEO_WALL') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'SWITCH') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'NUC') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.RAM}</td>
                    <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                    <td>${articulo.PROCESADOR}</td>
                    <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                    <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                    <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                    <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                    <td>${articulo.MOUSE}</td>
                    <td>${articulo.TECLADO}</td>
                    <td>${articulo.MONITOR1}</td>
                    <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                    <td>${articulo.MONITOR2}</td>
                    <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                    <td>${articulo.MAC_WIFI}</td>
                    <td>${articulo.MAC_ETHERNET}</td>
                    <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                    <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                    <td>${articulo.IP_TEL}</td>
                    <td>${articulo.EXTENSION}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.SOFTWARE}</td>
                    <td>${articulo.LICENCIA}</td>
                    <td>${articulo.OFFICE}</td>
                    <td>${articulo.ANTIVIRUS}</td>
                    <td>${articulo.CrowdStrike}</td>
                    <td>${articulo.DMS}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>
                    `;
                } else if (articulo.TIPO === 'INTERCOMUNICADOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'PATCH_PANEL') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'PROYECTOR') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'TRANSMISOR_RE') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else if (articulo.TIPO === 'ESCANER') {
                    columnas = `
                    <td>${articulo.ID}</td>
                    <td>${articulo.FechaRegistro}</td> <!-- Asumiendo que esta columna corresponde a "INGRESO" -->
                    <td>${articulo.NOMENCLATURA}</td>
                    <td>${articulo.ESTADO}</td>
                    <td>${articulo.TIPO}</td>
                    <td>${articulo.UBICACION}</td>
                    <td>${articulo.MARCA}</td>
                    <td>${articulo.SERIE}</td>
                    <td>${articulo.MODELO}</td>
                    <td>${articulo.IP}</td>
                    <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                    <td>${articulo.CORREO}</td>
                    <td>${articulo.NOMBRE}</td>
                    <td>${articulo.DEPARTAMENTO}</td>
                    <td>${articulo.PUESTO}</td>
                    <td>${articulo.OBSERVACIONES}</td>
                    <td>${articulo.COSTO}</td>
                    <td>${articulo.PROVEEDOR}</td>
                    <td>${articulo.FechaCompra}</td>
                    <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                    <td>${articulo.ARRENDAMIENTO}</td>
                    <td>${articulo.ACTIVOF}</td>

                    `;
                } else {
                    columnas = `
                    <td>${articulo.NOMENCLATURA}</td>
                    `;
                }

                // Botón PDF Factura
                const btnPDFactura = articulo.TienePDFactura
                    ? `
                    <a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank" title="Ver PDF Factura">
                        <img src="https://img.icons8.com/color/48/export-pdf.png" alt="Ver PDF Factura" width="40"/>
                    </a>
                    <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF Factura">
                        <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF Factura" width="40"/>
                    </button>
                `
                    : `
                    <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Subir PDF Factura">
                        <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF Factura" width="40"/>
                    </button>
                `;


                // Botón PDF
                const btnPDF = articulo.TienePDF
                    ? `
                    <a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank" title="Ver PDF">
                        <img src="https://img.icons8.com/color/48/export-pdf.png" alt="Ver PDF" width="40"/>
                    </a>
                    <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF">
                        <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF" width="40"/>
                    </button>
                `
                    : `
                    <button class="btn-subir-pdf btn-actualizar" data-id="${articulo.ID}" title="Subir PDF">
                        <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
                    </button>
                `;

                // Botón Imagen
                const btnImagen = articulo.TieneImagen
                                ? `
                    <a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank" title="Ver Imagen">
                        <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Ver Imagen" width="40"/>
                    </a>
                    <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Actualizar Imagen">
                        <img src="https://img.icons8.com/fluency/48/edit-image.png" alt="Actualizar Imagen" width="40"/>
                    </button>
                `
                    : `
                    <button class="btn-subir-img btn-actualizar" data-id="${articulo.ID}" title="Subir Imagen">
                        <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
                    </button>
                `;

                tr.innerHTML = `
                    ${columnas}
                    <td>${btnPDFactura}</td>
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
            data.MARCA = document.getElementById('marca').value; 
            data.SERIE = document.getElementById('serie').value; 
            data.MODELO = document.getElementById('modelo').value; 
            data.RAM = document.getElementById('ram').value; 
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.VELPROC = document.getElementById('vel_procesador').value;
            data.MARCA_IMPRE = document.getElementById('marca_impre').value;
            data.NS_IMPRE = document.getElementById('ns_impre').value;
            data.MDL_IMPRE = document.getElementById('mdl_impre').value;
            data.MOUSE = document.getElementById('mouse').value;
            data.TECLADO = document.getElementById('teclado').value;
            data.MONITOR1 = document.getElementById('monitor1').value;
            data.NS_MONITOR1 = document.getElementById('ns_monitor1').value;
            data.MONITOR2 = document.getElementById('monitor2').value;
            data.NS_MONITOR2 = document.getElementById('ns_monitor2').value;
            data.MAC_WIFI = document.getElementById('mac_wifi').value;
            data.MAC_ETHERNET = document.getElementById('mac_ethernet').value;
            data.T_MARCA = document.getElementById('tel_marca').value;
            data.T_SERIE = document.getElementById('tel_serie').value;
            data.IP_TEL = document.getElementById('ip_tel').value;
            data.EXTENSION = document.getElementById('extension').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            data.SOFTWARE = document.getElementById('software').value;
            data.LICENCIA = document.getElementById('licencia').value;
            data.OFFICE = document.getElementById('office').value;
            data.ANTIVIRUS = document.getElementById('antivirus').value;
            data.CrowdStrike = document.getElementById('crowdstrike').value;
            data.DMS = document.getElementById('dms').value;
            data.CORREO = document.getElementById('correo').value;
            data.NOMBRE = document.getElementById('nombre').value;
            data.DEPARTAMENTO = document.getElementById('departamento').value;
            data.PUESTO = document.getElementById('puesto').value;
        }

        if (tipo === 'IMPRESORA') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            
        }

        if (tipo === 'PC') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.VELPROC = document.getElementById('vel_procesador').value;
            data.MARCA_IMPRE = document.getElementById('marca_impre').value;
            data.NS_IMPRE = document.getElementById('ns_impre').value;
            data.MDL_IMPRE = document.getElementById('mdl_impre').value;
            data.MOUSE = document.getElementById('mouse').value;
            data.TECLADO = document.getElementById('teclado').value;
            data.MONITOR1 = document.getElementById('monitor1').value;
            data.NS_MONITOR1 = document.getElementById('ns_monitor1').value;
            data.MONITOR2 = document.getElementById('monitor2').value;
            data.NS_MONITOR2 = document.getElementById('ns_monitor2').value;
            data.MAC_WIFI = document.getElementById('mac_wifi').value;
            data.MAC_ETHERNET = document.getElementById('mac_ethernet').value;
            data.T_MARCA = document.getElementById('tel_marca').value;
            data.T_SERIE = document.getElementById('tel_serie').value;
            data.IP_TEL = document.getElementById('ip_tel').value;
            data.EXTENSION = document.getElementById('extension').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            data.SOFTWARE = document.getElementById('software').value;
            data.LICENCIA = document.getElementById('licencia').value;
            data.OFFICE = document.getElementById('office').value;
            data.ANTIVIRUS = document.getElementById('antivirus').value;
            data.CrowdStrike = document.getElementById('crowdstrike').value;
            data.DMS = document.getElementById('dms').value;
        }

        if (tipo === 'MONITOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'TABLET') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.SOFTWARE = document.getElementById('software').value;
        }

        if (tipo === 'PANTALLA') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'TELEFONO') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.EXTENSION = document.getElementById('extension').value;
            
        }

        if (tipo === 'MULTIFUNCIONAL') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            
        }

        if (tipo === 'ETIQUETADORA') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'CONSOLA_JUEGOS') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            
        }

        if (tipo === 'WALKIE_TALKIE') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'CAMARA') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'DVR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'BOCINA') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'DIADEMAS') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'ROUTER') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
        }

        if (tipo === 'SERVIDOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.VELPROC = document.getElementById('vel_procesador').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            data.SOFTWARE = document.getElementById('software').value;
            data.ANTIVIRUS = document.getElementById('antivirus').value;
            data.CrowdStrike = document.getElementById('crowdstrike').value;
            data.DMS = document.getElementById('dms').value;
        }

        if (tipo === 'NASS') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
        }

        if (tipo === 'ACCESS_POINT') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            
        }

        if (tipo === 'ANTENA_TV') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'CHECADOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'VCI') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'CONMUTADOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'MODEM') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'NO BREAK') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'FORTINET') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'UPS') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'REPLICADOR_PUERTOS') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'HUB') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'DISCO_DURO') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
        }

        if (tipo === 'NC') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.VELPROC = document.getElementById('vel_procesador').value;
            data.MARCA_IMPRE = document.getElementById('marca_impre').value;
            data.NS_IMPRE = document.getElementById('ns_impre').value;
            data.MDL_IMPRE = document.getElementById('mdl_impre').value;
            data.MOUSE = document.getElementById('mouse').value;
            data.TECLADO = document.getElementById('teclado').value;
            data.MONITOR1 = document.getElementById('monitor1').value;
            data.NS_MONITOR1 = document.getElementById('ns_monitor1').value;
            data.MONITOR2 = document.getElementById('monitor2').value;
            data.NS_MONITOR2 = document.getElementById('ns_monitor2').value;
            data.MAC_WIFI = document.getElementById('mac_wifi').value;
            data.MAC_ETHERNET = document.getElementById('mac_ethernet').value;
            data.T_MARCA = document.getElementById('tel_marca').value;
            data.T_SERIE = document.getElementById('tel_serie').value;
            data.IP_TEL = document.getElementById('ip_tel').value;
            data.EXTENSION = document.getElementById('extension').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            data.SOFTWARE = document.getElementById('software').value;
            data.LICENCIA = document.getElementById('licencia').value;
            data.OFFICE = document.getElementById('office').value;
            data.ANTIVIRUS = document.getElementById('antivirus').value;
            data.CrowdStrike = document.getElementById('crowdstrike').value;
            data.DMS = document.getElementById('dms').value;
            
        }

        if (tipo === 'MULTIPLEXOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'VIDEO_WALL') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'SWITCH') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'NUC') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.RAM = document.getElementById('ram').value;
            data.DISCO_DURO = document.getElementById('almacenamiento').value;
            data.PROCESADOR = document.getElementById('procesador').value;
            data.VELPROC = document.getElementById('vel_procesador').value;
            data.MARCA_IMPRE = document.getElementById('marca_impre').value;
            data.NS_IMPRE = document.getElementById('ns_impre').value;
            data.MDL_IMPRE = document.getElementById('mdl_impre').value;
            data.MOUSE = document.getElementById('mouse').value;
            data.TECLADO = document.getElementById('teclado').value;
            data.MONITOR1 = document.getElementById('monitor1').value;
            data.NS_MONITOR1 = document.getElementById('ns_monitor1').value;
            data.MONITOR2 = document.getElementById('monitor2').value;
            data.NS_MONITOR2 = document.getElementById('ns_monitor2').value;
            data.MAC_WIFI = document.getElementById('mac_wifi').value;
            data.MAC_ETHERNET = document.getElementById('mac_ethernet').value;
            data.T_MARCA = document.getElementById('tel_marca').value;
            data.T_SERIE = document.getElementById('tel_serie').value;
            data.IP_TEL = document.getElementById('ip_tel').value;
            data.EXTENSION = document.getElementById('extension').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;
            data.SOFTWARE = document.getElementById('software').value;
            data.LICENCIA = document.getElementById('licencia').value;
            data.OFFICE = document.getElementById('office').value;
            data.ANTIVIRUS = document.getElementById('antivirus').value;
            data.CrowdStrike = document.getElementById('crowdstrike').value;
            data.DMS = document.getElementById('dms').value;

        }

        if (tipo === 'INTERCOMUNICADOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'PATCH_PANEL') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'PROYECTOR') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'TRANSMISOR_RE') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
        }

        if (tipo === 'ESCANER') {
            data.MARCA = document.getElementById('marca').value;
            data.SERIE = document.getElementById('serie').value;
            data.MODELO = document.getElementById('modelo').value;
            data.IP = document.getElementById('ip').value;
            data.TipoIP = document.getElementById('tipo_ip').value;

        }

        data.CORREO = document.getElementById('correo').value;
        data.NOMBRE = document.getElementById('nombre').value;
        data.DEPARTAMENTO = document.getElementById('departamento').value;
        data.PUESTO = document.getElementById('puesto').value;
        data.OBSERVACIONES = document.getElementById('observaciones').value;
        data.COSTO = document.getElementById('costo').value;
        data.PROVEEDOR = document.getElementById('proveedor').value;
        data.FechaCompra = document.getElementById('fecha-compra').value;
        data.NumFactura = document.getElementById('id-factura').value;
        data.ARRENDAMIENTO = document.getElementById('arrendamiento').value;
        data.ACTIVOF = document.getElementById('activofijo').value;

        // Agregar la condición
        if (data.ACTIVOF === "on") {
            data.ACTIVOF = "Si";
        } else if (data.ACTIVOF === null) {
            data.ACTIVOF = "No";
        }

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
// *     Sección: Botones PDF e IMG (unificado)  *
// ***********************************************

document.addEventListener('click', function (e) {
    // SUBIR o ACTUALIZAR PDF (mismo botón, distinta clase)
    if (e.target.closest('.btn-subir-pdf') || e.target.closest('.btn-actualizar-pdf')) {
        const btn = e.target.closest('.btn-subir-pdf') || e.target.closest('.btn-actualizar-pdf');
        const id = btn.dataset.id;
        const inputPDF = document.getElementById('input-pdf');
        inputPDF.dataset.id = id;
        inputPDF.click();
    }

    // SUBIR o ACTUALIZAR IMAGEN (mismo botón, distinta clase)
    if (e.target.closest('.btn-subir-img') || e.target.closest('.btn-actualizar-img')) {
        const btn = e.target.closest('.btn-subir-img') || e.target.closest('.btn-actualizar-img');
        const id = btn.dataset.id;
        const inputIMG = document.getElementById('input-img');
        inputIMG.dataset.id = id;
        inputIMG.click();
    }


    // SUBIR o ACTUALIZAR PDF FACTURA
    if (e.target.closest('.btn-subir-pdf-factura') || e.target.closest('.btn-actualizar-pdf-factura')) {
        const btn = e.target.closest('.btn-subir-pdf-factura') || e.target.closest('.btn-actualizar-pdf-factura');
        const id = btn.dataset.id;
        const inputPDFFactura = document.getElementById('input-pdf-factura');
        inputPDFFactura.dataset.id = id;
        inputPDFFactura.click();
    }
});

// Evento cambio input PDF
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
                cargarRegistros();
            })
            .catch(err => alert(err.message));
    }
});

// Evento cambio input Imagen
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
                cargarRegistros();
            })
            .catch(err => alert(err.message));
    }
});


// Evento cambio input PDF Factura
document.getElementById('input-pdf-factura').addEventListener('change', function () {
    const file = this.files[0];
    const id = this.dataset.id;
    if (file) {
        const formData = new FormData();
        formData.append('id', id);
        formData.append('pdfFacturaFile', file);

        fetch('/Inventario/SubirPDFFactura', {
            method: 'POST',
            body: formData
        })
            .then(response => {
                if (!response.ok) throw new Error('Error al subir PDF Factura');
                return response.json();
            })
            .then(data => {
                alert('PDF Factura subido correctamente');
                cargarRegistros();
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
        console.log(filaSeleccionada);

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
    const tipo = celdas[4]?.textContent.trim().toUpperCase();

    function setValor(id, valor) {
        const el = document.getElementById(id);
        if (el) el.value = valor;
    }

    setValor('id-modificar', celdas[0]?.textContent.trim());
    setValor('fecha-registro-modificar', formatearFecha(celdas[1]?.textContent.trim()));
    setValor('nomenclatura-modificar', celdas[2]?.textContent.trim());
    setValor('estado-modificar', celdas[3]?.textContent.trim());
    setValor('tipo-modificar', tipo);
    setValor('ubicacion-modificar', celdas[5]?.textContent.trim());
    setValor('marca-modificar', celdas[6]?.textContent.trim());
    setValor('serie-modificar', celdas[7]?.textContent.trim());
    setValor('modelo-modificar', celdas[8]?.textContent.trim());

    switch (tipo) {
        case 'CELULAR':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('sistema-modificar', celdas[11]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[12]?.textContent.trim());
            setValor('nombre-modificar', celdas[13]?.textContent.trim());
            setValor('departamento-modificar', celdas[14]?.textContent.trim());
            setValor('puesto-modificar', celdas[15]?.textContent.trim());
            setValor('observaciones-modificar', celdas[16]?.textContent.trim());
            setValor('costo-modificar', celdas[17]?.textContent.trim());
            setValor('proveedor-modificar', celdas[18]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[19]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[20]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[21]?.textContent.trim());
            setValor('activofijo-modificar', celdas[22]?.textContent.trim());


            break;

        case 'LAPTOP':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('vel_procesador-modificar', celdas[12]?.textContent.trim());
            setValor('marca_impre-modificar', celdas[13]?.textContent.trim());
            setValor('ns_impre-modificar', celdas[14]?.textContent.trim());
            setValor('mdl_impre-modificar', celdas[15]?.textContent.trim());
            setValor('mouse-modificar', celdas[16]?.textContent.trim());
            setValor('teclado-modificar', celdas[17]?.textContent.trim());
            setValor('monitor1-modificar', celdas[18]?.textContent.trim());
            setValor('ns_monitor1-modificar', celdas[19]?.textContent.trim());
            setValor('monitor2-modificar', celdas[20]?.textContent.trim());
            setValor('ns_monitor2-modificar', celdas[21]?.textContent.trim());
            setValor('mac_wifi-modificar', celdas[22]?.textContent.trim());
            setValor('mac_ethernet-modificar', celdas[23]?.textContent.trim());
            setValor('tel_marca-modificar', celdas[24]?.textContent.trim());
            setValor('tel_serie-modificar', celdas[25]?.textContent.trim());
            setValor('extension-modificar', celdas[26]?.textContent.trim());
            setValor('ip-modificar', celdas[27]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[28]?.textContent.trim());
            setValor('software-modificar', celdas[29]?.textContent.trim());
            setValor('licencia-modificar', celdas[30]?.textContent.trim());
            setValor('office-modificar', celdas[31]?.textContent.trim());
            setValor('antivirus-modificar', celdas[32]?.textContent.trim());
            setValor('crowdstrike-modificar', celdas[33]?.textContent.trim());
            setValor('dms-modificar', celdas[34]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[35]?.textContent.trim());
            setValor('nombre-modificar', celdas[36]?.textContent.trim());
            setValor('departamento-modificar', celdas[37]?.textContent.trim());
            setValor('puesto-modificar', celdas[38]?.textContent.trim());
            setValor('observaciones-modificar', celdas[39]?.textContent.trim());
            setValor('costo-modificar', celdas[40]?.textContent.trim());
            setValor('proveedor-modificar', celdas[41]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[42]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[43]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[44]?.textContent.trim());
            setValor('activofijo-modificar', celdas[45]?.textContent.trim());
            
            break;

        case 'IMPRESORA':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'PC':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('vel_procesador-modificar', celdas[12]?.textContent.trim());
            setValor('marca_impre-modificar', celdas[13]?.textContent.trim());
            setValor('ns_impre-modificar', celdas[14]?.textContent.trim());
            setValor('mdl_impre-modificar', celdas[15]?.textContent.trim());
            setValor('mouse-modificar', celdas[16]?.textContent.trim());
            setValor('teclado-modificar', celdas[17]?.textContent.trim());
            setValor('monitor1-modificar', celdas[18]?.textContent.trim());
            setValor('ns_monitor1-modificar', celdas[19]?.textContent.trim());
            setValor('monitor2-modificar', celdas[20]?.textContent.trim());
            setValor('ns_monitor2-modificar', celdas[21]?.textContent.trim());
            setValor('mac_wifi-modificar', celdas[22]?.textContent.trim());
            setValor('mac_ethernet-modificar', celdas[23]?.textContent.trim());
            setValor('tel_marca-modificar', celdas[24]?.textContent.trim());
            setValor('tel_serie-modificar', celdas[25]?.textContent.trim());
            setValor('extension-modificar', celdas[26]?.textContent.trim());
            setValor('ip-modificar', celdas[27]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[28]?.textContent.trim());
            setValor('software-modificar', celdas[29]?.textContent.trim());
            setValor('licencia-modificar', celdas[30]?.textContent.trim());
            setValor('office-modificar', celdas[31]?.textContent.trim());
            setValor('antivirus-modificar', celdas[32]?.textContent.trim());
            setValor('crowdstrike-modificar', celdas[33]?.textContent.trim());
            setValor('dms-modificar', celdas[34]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[35]?.textContent.trim());
            setValor('nombre-modificar', celdas[36]?.textContent.trim());
            setValor('departamento-modificar', celdas[37]?.textContent.trim());
            setValor('puesto-modificar', celdas[38]?.textContent.trim());
            setValor('observaciones-modificar', celdas[39]?.textContent.trim());
            setValor('costo-modificar', celdas[40]?.textContent.trim());
            setValor('proveedor-modificar', celdas[41]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[42]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[43]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[44]?.textContent.trim());
            setValor('activofijo-modificar', celdas[45]?.textContent.trim());

            break;

        case 'MONITOR':
            
            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'TABLET':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('software-modificar', celdas[12]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[13]?.textContent.trim());
            setValor('nombre-modificar', celdas[14]?.textContent.trim());
            setValor('departamento-modificar', celdas[15]?.textContent.trim());
            setValor('puesto-modificar', celdas[16]?.textContent.trim());
            setValor('observaciones-modificar', celdas[17]?.textContent.trim());
            setValor('costo-modificar', celdas[18]?.textContent.trim());
            setValor('proveedor-modificar', celdas[19]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[20]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[21]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[22]?.textContent.trim());
            setValor('activofijo-modificar', celdas[23]?.textContent.trim());

            break;

        case 'PANTALLA':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'TELEFONO':

            setValor('extension-modificar', celdas[9]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[10]?.textContent.trim());
            setValor('nombre-modificar', celdas[11]?.textContent.trim());
            setValor('departamento-modificar', celdas[12]?.textContent.trim());
            setValor('puesto-modificar', celdas[13]?.textContent.trim());
            setValor('observaciones-modificar', celdas[14]?.textContent.trim());
            setValor('costo-modificar', celdas[15]?.textContent.trim());
            setValor('proveedor-modificar', celdas[16]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[17]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[18]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[19]?.textContent.trim());
            setValor('activofijo-modificar', celdas[20]?.textContent.trim());

            break;

        case 'MULTIFUNCIONAL':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'ETIQUETADORA':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'CONSOLA_JUEGOS':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'WALKIE_TALKIE':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'CAMARA':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'DVR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'BOCINA':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'DIADEMAS':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'ROUTER':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());
            

            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'SERVIDOR':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('vel_procesador-modificar', celdas[12]?.textContent.trim());
            setValor('ip-modificar', celdas[13]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[14]?.textContent.trim());
            setValor('software-modificar', celdas[15]?.textContent.trim());
            setValor('antivirus-modificar', celdas[16]?.textContent.trim());
            setValor('crowdstrike-modificar', celdas[17]?.textContent.trim());
            setValor('dms-modificar', celdas[18]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[19]?.textContent.trim());
            setValor('nombre-modificar', celdas[20]?.textContent.trim());
            setValor('departamento-modificar', celdas[21]?.textContent.trim());
            setValor('puesto-modificar', celdas[22]?.textContent.trim());
            setValor('observaciones-modificar', celdas[23]?.textContent.trim());
            setValor('costo-modificar', celdas[24]?.textContent.trim());
            setValor('proveedor-modificar', celdas[25]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[26]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[27]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[28]?.textContent.trim());
            setValor('activofijo-modificar', celdas[29]?.textContent.trim());

            break;


        case 'NASS':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'ACCESS_POINT':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;

        case 'ANTENA_TV':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'CHECADOR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'VCI':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'CONMUTADOR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'MODEM':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'NO BREAK':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'FORTINET':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'UPS':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'REPLICADOR_PUERTOS':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'HUB':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'DISCO_DURO':
            setValor('almacenamiento-modificar', celdas[9]?.textContent.trim());
            
            // Resto de campos comunes
            setValor('correo-modificar', celdas[10]?.textContent.trim());
            setValor('nombre-modificar', celdas[11]?.textContent.trim());
            setValor('departamento-modificar', celdas[12]?.textContent.trim());
            setValor('puesto-modificar', celdas[13]?.textContent.trim());
            setValor('observaciones-modificar', celdas[14]?.textContent.trim());
            setValor('costo-modificar', celdas[15]?.textContent.trim());
            setValor('proveedor-modificar', celdas[16]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[17]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[18]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[19]?.textContent.trim());
            setValor('activofijo-modificar', celdas[20]?.textContent.trim());

            break;

        case 'NC':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('vel_procesador-modificar', celdas[12]?.textContent.trim());
            setValor('marca_impre-modificar', celdas[13]?.textContent.trim());
            setValor('ns_impre-modificar', celdas[14]?.textContent.trim());
            setValor('mdl_impre-modificar', celdas[15]?.textContent.trim());
            setValor('mouse-modificar', celdas[16]?.textContent.trim());
            setValor('teclado-modificar', celdas[17]?.textContent.trim());
            setValor('monitor1-modificar', celdas[18]?.textContent.trim());
            setValor('ns_monitor1-modificar', celdas[19]?.textContent.trim());
            setValor('monitor2-modificar', celdas[20]?.textContent.trim());
            setValor('ns_monitor2-modificar', celdas[21]?.textContent.trim());
            setValor('mac_wifi-modificar', celdas[22]?.textContent.trim());
            setValor('mac_ethernet-modificar', celdas[23]?.textContent.trim());
            setValor('tel_marca-modificar', celdas[24]?.textContent.trim());
            setValor('tel_serie-modificar', celdas[25]?.textContent.trim());
            setValor('extension-modificar', celdas[26]?.textContent.trim());
            setValor('ip-modificar', celdas[27]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[28]?.textContent.trim());
            setValor('software-modificar', celdas[29]?.textContent.trim());
            setValor('licencia-modificar', celdas[30]?.textContent.trim());
            setValor('office-modificar', celdas[31]?.textContent.trim());
            setValor('antivirus-modificar', celdas[32]?.textContent.trim());
            setValor('crowdstrike-modificar', celdas[33]?.textContent.trim());
            setValor('dms-modificar', celdas[34]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[35]?.textContent.trim());
            setValor('nombre-modificar', celdas[36]?.textContent.trim());
            setValor('departamento-modificar', celdas[37]?.textContent.trim());
            setValor('puesto-modificar', celdas[38]?.textContent.trim());
            setValor('observaciones-modificar', celdas[39]?.textContent.trim());
            setValor('costo-modificar', celdas[40]?.textContent.trim());
            setValor('proveedor-modificar', celdas[41]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[42]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[43]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[44]?.textContent.trim());
            setValor('activofijo-modificar', celdas[45]?.textContent.trim());

            break;

        case 'MULTIPLEXOR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'VIDEO_WALL':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'SWITCH':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'NUC':
            setValor('ram-modificar', celdas[9]?.textContent.trim());
            setValor('almacenamiento-modificar', celdas[10]?.textContent.trim());
            setValor('procesador-modificar', celdas[11]?.textContent.trim());
            setValor('vel_procesador-modificar', celdas[12]?.textContent.trim());
            setValor('marca_impre-modificar', celdas[13]?.textContent.trim());
            setValor('ns_impre-modificar', celdas[14]?.textContent.trim());
            setValor('mdl_impre-modificar', celdas[15]?.textContent.trim());
            setValor('mouse-modificar', celdas[16]?.textContent.trim());
            setValor('teclado-modificar', celdas[17]?.textContent.trim());
            setValor('monitor1-modificar', celdas[18]?.textContent.trim());
            setValor('ns_monitor1-modificar', celdas[19]?.textContent.trim());
            setValor('monitor2-modificar', celdas[20]?.textContent.trim());
            setValor('ns_monitor2-modificar', celdas[21]?.textContent.trim());
            setValor('mac_wifi-modificar', celdas[22]?.textContent.trim());
            setValor('mac_ethernet-modificar', celdas[23]?.textContent.trim());
            setValor('tel_marca-modificar', celdas[24]?.textContent.trim());
            setValor('tel_serie-modificar', celdas[25]?.textContent.trim());
            setValor('extension-modificar', celdas[26]?.textContent.trim());
            setValor('ip-modificar', celdas[27]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[28]?.textContent.trim());
            setValor('software-modificar', celdas[29]?.textContent.trim());
            setValor('licencia-modificar', celdas[30]?.textContent.trim());
            setValor('office-modificar', celdas[31]?.textContent.trim());
            setValor('antivirus-modificar', celdas[32]?.textContent.trim());
            setValor('crowdstrike-modificar', celdas[33]?.textContent.trim());
            setValor('dms-modificar', celdas[34]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[35]?.textContent.trim());
            setValor('nombre-modificar', celdas[36]?.textContent.trim());
            setValor('departamento-modificar', celdas[37]?.textContent.trim());
            setValor('puesto-modificar', celdas[38]?.textContent.trim());
            setValor('observaciones-modificar', celdas[39]?.textContent.trim());
            setValor('costo-modificar', celdas[40]?.textContent.trim());
            setValor('proveedor-modificar', celdas[41]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[42]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[43]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[44]?.textContent.trim());
            setValor('activofijo-modificar', celdas[45]?.textContent.trim());

            break;

        case 'INTERCOMUNICADOR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'PATCH_PANEL':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'PROYECTOR':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'TRANSMISOR_RE':

            setValor('correo-modificar', celdas[9]?.textContent.trim());
            setValor('nombre-modificar', celdas[10]?.textContent.trim());
            setValor('departamento-modificar', celdas[11]?.textContent.trim());
            setValor('puesto-modificar', celdas[12]?.textContent.trim());
            setValor('observaciones-modificar', celdas[13]?.textContent.trim());
            setValor('costo-modificar', celdas[14]?.textContent.trim());
            setValor('proveedor-modificar', celdas[15]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[16]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[17]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[18]?.textContent.trim());
            setValor('activofijo-modificar', celdas[19]?.textContent.trim());

            break;

        case 'ESCANER':
            setValor('ip-modificar', celdas[9]?.textContent.trim());
            setValor('tipo_ip-modificar', celdas[10]?.textContent.trim());

            // Resto de campos comunes
            setValor('correo-modificar', celdas[11]?.textContent.trim());
            setValor('nombre-modificar', celdas[12]?.textContent.trim());
            setValor('departamento-modificar', celdas[13]?.textContent.trim());
            setValor('puesto-modificar', celdas[14]?.textContent.trim());
            setValor('observaciones-modificar', celdas[15]?.textContent.trim());
            setValor('costo-modificar', celdas[16]?.textContent.trim());
            setValor('proveedor-modificar', celdas[17]?.textContent.trim());
            setValor('fecha-compra-modificar', formatearFecha(celdas[18]?.textContent.trim()));
            setValor('id-factura-modificar', celdas[19]?.textContent.trim());
            setValor('arrendamiento-modificar', celdas[20]?.textContent.trim());
            setValor('activofijo-modificar', celdas[21]?.textContent.trim());

            break;




    }

    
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
        
    }

    if (tipo === "LAPTOP") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.VELPROC = document.getElementById('vel_procesador-modificar').value || "";
        data.MARCA_IMPRE = document.getElementById('marca_impre-modificar').value || "";
        data.NS_IMPRE = document.getElementById('ns_impre-modificar').value || "";
        data.MDL_IMPRE = document.getElementById('mdl_impre-modificar').value || "";
        data.MOUSE = document.getElementById('mouse-modificar').value || "";
        data.TECLADO = document.getElementById('teclado-modificar').value || "";
        data.MONITOR1 = document.getElementById('monitor1-modificar').value || "";
        data.NS_MONITOR1 = document.getElementById('ns_monitor1-modificar').value || "";
        data.MONITOR2 = document.getElementById('monitor2-modificar').value || "";
        data.NS_MONITOR2 = document.getElementById('ns_monitor2-modificar').value || "";
        data.MAC_WIFI = document.getElementById('mac_wifi-modificar').value || "";
        data.MAC_ETHERNET = document.getElementById('mac_ethernet-modificar').value || "";
        data.T_MARCA = document.getElementById('tel_marca-modificar').value || "";
        data.T_SERIE = document.getElementById('tel_serie-modificar').value || "";
        data.IP_TEL = document.getElementById('ip_tel-modificar').value || "";
        data.EXTENSION = document.getElementById('extension-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
        data.LICENCIA = document.getElementById('licencia-modificar').value || "";
        data.OFFICE = document.getElementById('office-modificar').value || "";
        data.ANTIVIRUS = document.getElementById('antivirus-modificar').value || "";
        data.CrowdStrike = document.getElementById('crowdstrike-modificar').value || "";
        data.DMS = document.getElementById('dms-modificar').value || "";

    }

    if (tipo === "IMPRESORA") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        
    }

    if (tipo === "PC") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.VELPROC = document.getElementById('vel_procesador-modificar').value || "";
        data.MARCA_IMPRE = document.getElementById('marca_impre-modificar').value || "";
        data.NS_IMPRE = document.getElementById('ns_impre-modificar').value || "";
        data.MDL_IMPRE = document.getElementById('mdl_impre-modificar').value || "";
        data.MOUSE = document.getElementById('mouse-modificar').value || "";
        data.TECLADO = document.getElementById('teclado-modificar').value || "";
        data.MONITOR1 = document.getElementById('monitor1-modificar').value || "";
        data.NS_MONITOR1 = document.getElementById('ns_monitor1-modificar').value || "";
        data.MONITOR2 = document.getElementById('monitor2-modificar').value || "";
        data.NS_MONITOR2 = document.getElementById('ns_monitor2-modificar').value || "";
        data.MAC_WIFI = document.getElementById('mac_wifi-modificar').value || "";
        data.MAC_ETHERNET = document.getElementById('mac_ethernet-modificar').value || "";
        data.T_MARCA = document.getElementById('tel_marca-modificar').value || "";
        data.T_SERIE = document.getElementById('tel_serie-modificar').value || "";
        data.IP_TEL = document.getElementById('ip_tel-modificar').value || "";
        data.EXTENSION = document.getElementById('extension-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
        data.LICENCIA = document.getElementById('licencia-modificar').value || "";
        data.OFFICE = document.getElementById('office-modificar').value || "";
        data.ANTIVIRUS = document.getElementById('antivirus-modificar').value || "";
        data.CrowdStrike = document.getElementById('crowdstrike-modificar').value || "";
        data.DMS = document.getElementById('dms-modificar').value || "";

    }

    if (tipo === "MONITOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        
    }

    if (tipo === "TABLET") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
    }

    if (tipo === "PANTALLA") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "TELEFONO") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.EXTENSION = document.getElementById('extension-modificar').value || "";
        
    }

    if (tipo === "MULTIFUNCIONAL") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        
    }

    if (tipo === "ETIQUETADORA") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "CONSOLA_JUEGOS") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        
    }

    if (tipo === "WALKIE_TALKIE") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "CAMARA") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "DVR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "DIADEMAS") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "BOCINA") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "ROUTER") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        
    }

    if (tipo === "SERVIDOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.VELPROC = document.getElementById('vel_procesador-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
        data.ANTIVIRUS = document.getElementById('antivirus-modificar').value || "";
        data.CrowdStrike = document.getElementById('crowdstrike-modificar').value || "";
        data.DMS = document.getElementById('dms-modificar').value || "";

    }

    if (tipo === "NASS") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        
    }

    if (tipo === "ACCESS_POINT") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        
    }

    if (tipo === "ANTENA_TV") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "CHECADOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "VCI") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "CONMUTADOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "MODEM") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "NO BREAK") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "FORTINET") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "UPS") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "REPLICADOR_PUERTOS") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "HUB") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "DISCO_DURO") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        
    }

    if (tipo === "NC") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.VELPROC = document.getElementById('vel_procesador-modificar').value || "";
        data.MARCA_IMPRE = document.getElementById('marca_impre-modificar').value || "";
        data.NS_IMPRE = document.getElementById('ns_impre-modificar').value || "";
        data.MDL_IMPRE = document.getElementById('mdl_impre-modificar').value || "";
        data.MOUSE = document.getElementById('mouse-modificar').value || "";
        data.TECLADO = document.getElementById('teclado-modificar').value || "";
        data.MONITOR1 = document.getElementById('monitor1-modificar').value || "";
        data.NS_MONITOR1 = document.getElementById('ns_monitor1-modificar').value || "";
        data.MONITOR2 = document.getElementById('monitor2-modificar').value || "";
        data.NS_MONITOR2 = document.getElementById('ns_monitor2-modificar').value || "";
        data.MAC_WIFI = document.getElementById('mac_wifi-modificar').value || "";
        data.MAC_ETHERNET = document.getElementById('mac_ethernet-modificar').value || "";
        data.T_MARCA = document.getElementById('tel_marca-modificar').value || "";
        data.T_SERIE = document.getElementById('tel_serie-modificar').value || "";
        data.IP_TEL = document.getElementById('ip_tel-modificar').value || "";
        data.EXTENSION = document.getElementById('extension-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
        data.LICENCIA = document.getElementById('licencia-modificar').value || "";
        data.OFFICE = document.getElementById('office-modificar').value || "";
        data.ANTIVIRUS = document.getElementById('antivirus-modificar').value || "";
        data.CrowdStrike = document.getElementById('crowdstrike-modificar').value || "";
        data.DMS = document.getElementById('dms-modificar').value || "";

    }

    if (tipo === "MULTIPLEXOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "VIDEO_WALL") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "SWITCH") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "NUC") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.RAM = document.getElementById('ram-modificar').value || "";
        data.DISCO_DURO = document.getElementById('almacenamiento-modificar').value || "";
        data.PROCESADOR = document.getElementById('procesador-modificar').value || "";
        data.VELPROC = document.getElementById('vel_procesador-modificar').value || "";
        data.MARCA_IMPRE = document.getElementById('marca_impre-modificar').value || "";
        data.NS_IMPRE = document.getElementById('ns_impre-modificar').value || "";
        data.MDL_IMPRE = document.getElementById('mdl_impre-modificar').value || "";
        data.MOUSE = document.getElementById('mouse-modificar').value || "";
        data.TECLADO = document.getElementById('teclado-modificar').value || "";
        data.MONITOR1 = document.getElementById('monitor1-modificar').value || "";
        data.NS_MONITOR1 = document.getElementById('ns_monitor1-modificar').value || "";
        data.MONITOR2 = document.getElementById('monitor2-modificar').value || "";
        data.NS_MONITOR2 = document.getElementById('ns_monitor2-modificar').value || "";
        data.MAC_WIFI = document.getElementById('mac_wifi-modificar').value || "";
        data.MAC_ETHERNET = document.getElementById('mac_ethernet-modificar').value || "";
        data.T_MARCA = document.getElementById('tel_marca-modificar').value || "";
        data.T_SERIE = document.getElementById('tel_serie-modificar').value || "";
        data.IP_TEL = document.getElementById('ip_tel-modificar').value || "";
        data.EXTENSION = document.getElementById('extension-modificar').value || "";
        data.IP_TEL = document.getElementById('ip_tel-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";
        data.SOFTWARE = document.getElementById('software-modificar').value || "";
        data.LICENCIA = document.getElementById('licencia-modificar').value || "";
        data.OFFICE = document.getElementById('office-modificar').value || "";
        data.ANTIVIRUS = document.getElementById('antivirus-modificar').value || "";
        data.CrowdStrike = document.getElementById('crowdstrike-modificar').value || "";
        data.DMS = document.getElementById('dms-modificar').value || "";

    }

    if (tipo === "INTERCOMUNICADOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "PATCH_PANEL") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "PROYECTOR") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "TRANSMISOR_RE") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";

    }

    if (tipo === "ESCANER") {
        data.MARCA = document.getElementById('marca-modificar').value || "";
        data.SERIE = document.getElementById('serie-modificar').value || "";
        data.MODELO = document.getElementById('modelo-modificar').value || "";
        data.IP = document.getElementById('ip-modificar').value || "";
        data.TipoIP = document.getElementById('tipo_ip-modificar').value || "";

    }
    

    // Campos opcionales por tipo
    data.CORREO = document.getElementById('correo-modificar').value || "";
    data.NOMBRE = document.getElementById('nombre-modificar').value || "";
    data.DEPARTAMENTO = document.getElementById('departamento-modificar').value || "";
    data.PUESTO = document.getElementById('puesto-modificar').value || "";

    data.OBSERVACIONES = document.getElementById('observaciones-modificar').value || "";
    data.COSTO = document.getElementById('costo-modificar').value || "";
    data.PROVEEDOR = document.getElementById('proveedor-modificar').value || "";
    data.FechaCompra = document.getElementById('fecha-compra-modificar').value || "";
    data.NumFactura = document.getElementById('id-factura-modificar').value || "";
    data.ARRENDAMIENTO = document.getElementById('arrendamiento-modificar').value || "";
    data.ACTIVOF = document.getElementById('activofijo-modificar').checked ? "on" : null;

    // Agregar la condición
    if (data.ACTIVOF === "on") {
        data.ACTIVOF = "Si";
    } else if (data.ACTIVOF === null) {
        data.ACTIVOF = "No";
    }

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
        let serie = document.getElementById("serial").value.trim();
        const selectSucursal = document.getElementById("sucursales");
        let sucursal = permisosUsuario.sucursal; // Valor por defecto
        let tipo = permisosUsuario.tipo; // Nueva variable tipo

        // Si el select de sucursales existe, no está oculto y tiene un valor
        if (selectSucursal && selectSucursal.style.display !== "none" && selectSucursal.value) {
            sucursal = selectSucursal.value;
        }

        // Si no se ingresó serie, usar "SIN VALOR"
        if (!serie) {
            serie = "SIN-VALOR";
        }

        // Llamada al servidor con los tres parámetros
        fetch(`/Inventario/FiltrarPorSerieSucursal?sucursal=${encodeURIComponent(sucursal)}&serie=${encodeURIComponent(serie)}&tipo=${encodeURIComponent(tipo)}`)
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

            if (articulo.TIPO === "CELULAR" || articulo.TIPO === "CELULAR ") {
                columnas += `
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
                <td>${articulo.NumFactura}</td >
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "LAPTOP") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                <td>${articulo.MOUSE}</td>
                <td>${articulo.TECLADO}</td>
                <td>${articulo.MONITOR1}</td>
                <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                <td>${articulo.MONITOR2}</td>
                <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                <td>${articulo.MAC_WIFI}</td>
                <td>${articulo.MAC_ETHERNET}</td>
                <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                <td>${articulo.IP_TEL}</td>
                <td>${articulo.EXTENSION}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.LICENCIA}</td>
                <td>${articulo.OFFICE}</td>
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "IMPRESORA") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "PC") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                <td>${articulo.MOUSE}</td>
                <td>${articulo.TECLADO}</td>
                <td>${articulo.MONITOR1}</td>
                <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                <td>${articulo.MONITOR2}</td>
                <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                <td>${articulo.MAC_WIFI}</td>
                <td>${articulo.MAC_ETHERNET}</td>
                <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                <td>${articulo.IP_TEL}</td>
                <td>${articulo.EXTENSION}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.LICENCIA}</td>
                <td>${articulo.OFFICE}</td>
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "MONITOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "TABLET") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "PANTALLA") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "TELEFONO") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.EXTENSION}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "MULTIFUNCIONAL") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "ETIQUETADORA") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "CONSOLA_JUEGOS") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "WALKIE_TALKIE") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "CAMARA") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "DVR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "BOCINA") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "DIADEMAS") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "ROUTER") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "SERVIDOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "NASS") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "ACCESS_POINT") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "ANTENA_TV") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "CHECADOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "VCI") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "CONMUTADOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "MODEM") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "NO BREAK") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "FORTINET") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "UPS") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "REPLICADOR_PUERTOS") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "HUB") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "DISCO_DURO") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "NC") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                <td>${articulo.MOUSE}</td>
                <td>${articulo.TECLADO}</td>
                <td>${articulo.MONITOR1}</td>
                <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                <td>${articulo.MONITOR2}</td>
                <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                <td>${articulo.MAC_WIFI}</td>
                <td>${articulo.MAC_ETHERNET}</td>
                <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                <td>${articulo.IP_TEL}</td>
                <td>${articulo.EXTENSION}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.LICENCIA}</td>
                <td>${articulo.OFFICE}</td>
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "MULTIPLEXOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "VIDEO_WALL") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "SWITCH") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "NUC") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.RAM}</td>
                <td>${articulo.DISCO_DURO}</td> <!-- Usando DISCO_DURO como almacenamiento -->
                <td>${articulo.PROCESADOR}</td>
                <td>${articulo.VELPROC}</td> <!-- Usando VELPROC para velocidad del procesador -->
                <td>${articulo.MARCA_IMPRE}</td> <!-- Marca de la impresora -->
                <td>${articulo.NS_IMPRE}</td> <!-- Número de serie de la impresora -->
                <td>${articulo.MDL_IMPRE}</td> <!-- Modelo de la impresora -->
                <td>${articulo.MOUSE}</td>
                <td>${articulo.TECLADO}</td>
                <td>${articulo.MONITOR1}</td>
                <td>${articulo.NS_MONITOR1}</td> <!-- Número de serie del monitor 1 -->
                <td>${articulo.MONITOR2}</td>
                <td>${articulo.NS_MONITOR2}</td> <!-- Número de serie del monitor 2 -->
                <td>${articulo.MAC_WIFI}</td>
                <td>${articulo.MAC_ETHERNET}</td>
                <td>${articulo.T_MARCA}</td> <!-- Marca del teléfono -->
                <td>${articulo.T_SERIE}</td> <!-- Serie del teléfono -->
                <td>${articulo.IP_TEL}</td>
                <td>${articulo.EXTENSION}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.SOFTWARE}</td>
                <td>${articulo.LICENCIA}</td>
                <td>${articulo.OFFICE}</td>
                <td>${articulo.ANTIVIRUS}</td>
                <td>${articulo.CrowdStrike}</td>
                <td>${articulo.DMS}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>

            `;
            } else if (articulo.TIPO === "INTERCOMUNICADOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "PATCH_PANEL") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "PROYECTOR") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "TRANSMISOR_RE") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            } else if (articulo.TIPO === "ESCANER") {
                columnas += `
                <td>${articulo.MARCA}</td>
                <td>${articulo.SERIE}</td>
                <td>${articulo.MODELO}</td>
                <td>${articulo.IP}</td>
                <td>${articulo.TipoIP}</td> <!-- Tipo de IP -->
                <td>${articulo.CORREO}</td>
                <td>${articulo.NOMBRE}</td>
                <td>${articulo.DEPARTAMENTO}</td>
                <td>${articulo.PUESTO}</td>
                <td>${articulo.OBSERVACIONES}</td>
                <td>${articulo.COSTO}</td>
                <td>${articulo.PROVEEDOR}</td>
                <td>${articulo.FechaCompra}</td>
                <td>${articulo.NumFactura}</td> <!-- ID de factura -->
                <td>${articulo.ARRENDAMIENTO}</td>
                <td>${articulo.ACTIVOF}</td>
            `;
            }

            // 3. Botón PDF Factura
            const btnPDFactura = articulo.TienePDFactura
                ? `
                            <a href="/Inventario/VerPDFFactura?id=${articulo.ID}" target="_blank" title="Ver PDF Factura">
                                <img src="https://img.icons8.com/color/48/export-pdf.png" alt="Ver PDF Factura" width="40"/>
                            </a>
                            <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Actualizar PDF Factura" style="background:none;border:none;cursor:pointer;">
                                <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF Factura" width="40"/>
                            </button>
                            `
                : `
                            <button class="btn-subir-pdf-factura btn-actualizar" data-id="${articulo.ID}" title="Subir PDF Factura" style="background:none;border:none;cursor:pointer;">
                                <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF Factura" width="40"/>
                            </button>
                        `;

            // 1. Botón PDF Artículo
            const btnPDF = articulo.TienePDF
                ? `
                    <a href="/Inventario/VerPDF?id=${articulo.ID}" target="_blank" title="Ver PDF">
                        <img src="https://img.icons8.com/color/48/export-pdf.png" alt="PDF cargado" width="40"/>
                    </a>
                    <button class="btn-subir-pdf btn-actualizar-pdf" data-id="${articulo.ID}" title="Actualizar PDF" style="background:none;border:none;cursor:pointer;">
                        <img src="https://img.icons8.com/color/48/edit-file.png" alt="Actualizar PDF" width="40"/>
                    </button>
                    `
                                : `
                    <button class="btn-subir-pdf" data-id="${articulo.ID}" title="Subir PDF" style="background:none;border:none;cursor:pointer;">
                        <img src="https://img.icons8.com/color/48/new-by-copy.png" alt="Subir PDF" width="40"/>
                    </button>
                `;
            // 2. Botón Imagen
            const btnImagen = articulo.TieneImagen
                        ? `
                            <a href="/Inventario/VerImagen?id=${articulo.ID}" target="_blank" title="Ver Imagen">
                                <img src="https://img.icons8.com/fluency/48/image--v1.png" alt="Imagen cargada" width="40"/>
                            </a>
                            <button class="btn-subir-img btn-actualizar-img" data-id="${articulo.ID}" title="Actualizar Imagen" style="background:none;border:none;cursor:pointer;">
                                <img src="https://img.icons8.com/color/48/edit-image.png" alt="Actualizar Imagen" width="40"/>
                            </button>
                            `
                                        : `
                            <button class="btn-subir-img" data-id="${articulo.ID}" title="Subir Imagen" style="background:none;border:none;cursor:pointer;">
                                <img src="https://img.icons8.com/fluency/48/upload--v16.png" alt="Subir Imagen" width="40"/>
                            </button>
                        `;

                    



            fila.innerHTML = `
                ${columnas}

                <td>${btnPDFactura}</td>
                <td>${btnPDF}</td>
                <td>${btnImagen}</td>
            `;

            tbody.appendChild(fila);
        });
    }



});
