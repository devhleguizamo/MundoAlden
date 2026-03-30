// ===============================
// ESTADO GLOBAL
// ===============================
let empresaSeleccionada = null;
let sucursalSeleccionada = null;
let marcas = [];
let sucursales = [];

// ===============================
// CARGAR EMPRESAS (CON TOGGLER) - ✅ CORREGIDO
// ===============================
function cargarEmpresas() {
    console.log("📡 Cargando empresas...");

    return fetch("/ReporteBI/ObtenerAgencias")
        .then(r => {
            console.log("📥 Response status:", r.status);
            return r.ok ? r.json() : Promise.reject("Error al obtener agencias");
        })
        .then(empresas => {
            console.log("📦 Empresas recibidas:", empresas);

            const brandRow = document.getElementById("brandRow");
            if (!brandRow) {
                console.error("❌ #brandRow no encontrado");
                return;
            }

            brandRow.innerHTML = "";

            empresas.forEach(item => {

                const btn = document.createElement("button");
                btn.className = "btn btn-oval btn-white mx-1";
                btn.textContent = (item.empresa || "").toUpperCase();

                btn.addEventListener("click", async () => {

                    console.log("🖱️ Click en empresa:", item.empresa);

                    if (empresaSeleccionada === item.empresa) {

                        console.log("🔄 Deseleccionando empresa → Vista GLOBAL");

                        empresaSeleccionada = null;
                        sucursalSeleccionada = null;

                        document.querySelectorAll("#brandRow .btn").forEach(b => {
                            b.classList.remove("btn-blue");
                            b.classList.add("btn-white");
                        });

                        document.getElementById("sucursalPanel")?.classList.add("d-none");
                        document.getElementById("sucursalRow").innerHTML = "";

                        document.getElementById("filtroResumen")?.classList.add("d-none");

                        resetearTarjetas();

                        cargarInventarioContable();
                        cargarInventariosPropios(); // ✅ AGREGADO
                        cargarRefacciones();
                        cargarUnidadesFinanciadas();
                        cargarDPP();
                        cargarMenudeo();
                        actualizarFechaActualizacion();

                        return;
                    }

                    empresaSeleccionada = item.empresa;
                    sucursalSeleccionada = null;

                    document.querySelectorAll("#brandRow .btn").forEach(b => {
                        b.classList.remove("btn-blue");
                        b.classList.add("btn-white");
                    });

                    btn.classList.remove("btn-white");
                    btn.classList.add("btn-blue");

                    document.getElementById("filtroResumen")?.classList.add("d-none");

                    resetearTarjetas();

                    cargarInventarioContable();
                    cargarInventariosPropios(); // ✅ AGREGADO
                    cargarRefacciones();
                    cargarUnidadesFinanciadas();
                    cargarDPP();
                    cargarMenudeo();
                    actualizarFechaActualizacion();

                    await cargarSucursales(item.empresa);
                });

                brandRow.appendChild(btn);
            });

            console.log(`✅ ${empresas.length} empresas renderizadas`);
        })
        .catch(err => {
            console.error("❌ Error cargando empresas:", err);
        });
}

// ===============================
// CARGAR SUCURSALES
// ===============================
function cargarSucursales(empresa) {
    console.log("═══════════════════════════════════════");
    console.log("📍 CARGAR SUCURSALES");
    console.log("   Empresa:", empresa);

    const url = `/ReporteBI/ObtenerSucursales?empresa=${encodeURIComponent(empresa)}`;
    console.log("   URL:", url);

    return fetch(url)
        .then(r => {
            console.log("📥 Response status:", r.status);
            return r.ok ? r.json() : Promise.reject("Error al obtener sucursales");
        })
        .then(sucursales => {
            console.log("📦 Sucursales recibidas:", sucursales);

            const row = document.getElementById("sucursalRow");
            const panel = document.getElementById("sucursalPanel");

            if (!row) {
                console.error("❌ #sucursalRow no encontrado");
                return;
            }

            if (!panel) {
                console.error("❌ #sucursalPanel no encontrado");
                return;
            }

            row.innerHTML = "";
            console.log("🧹 sucursalRow limpiado");

            panel.classList.remove("d-none");
            console.log("👁️ Panel mostrado");

            sucursales.forEach((item, index) => {
                const nombreSucursal =
                    item.Agencia ||
                    item.agencia ||
                    item.AGENCIA ||
                    "";

                const wrapper = document.createElement("div");
                wrapper.className = "sucursal-item-wrapper mb-1";

                const btn = document.createElement("button");
                btn.className = "btn btn-oval btn-white mx-1";
                btn.textContent = nombreSucursal;

                btn.addEventListener("click", () => {
                    console.log("═══════════════════════════════════════");
                    console.log("🖱️ Click en sucursal:", nombreSucursal);

                    sucursalSeleccionada = nombreSucursal;

                    row.querySelectorAll(".btn").forEach(b => {
                        b.classList.remove("btn-blue");
                        b.classList.add("btn-white");
                    });

                    btn.classList.remove("btn-white");
                    btn.classList.add("btn-blue");

                    console.log("📊 Cargando datos filtrados...");
                    cargarDatosPlanPiso();
                });

                wrapper.appendChild(btn);
                row.appendChild(wrapper);

                console.log(`✅ Botón ${index + 1}: ${nombreSucursal}`);
            });
        })
        .catch(err => {
            console.error("❌ Error cargando sucursales:", err);
        });
}

// ===============================
// CARGAR DATOS PLAN PISO
// ===============================
function cargarDatosPlanPiso() {
    if (!empresaSeleccionada || !sucursalSeleccionada) {
        console.warn("⚠️ Debe seleccionar empresa y sucursal");
        return;
    }

    console.log("📊 Cargando todos los módulos...");
    console.log("   Empresa:", empresaSeleccionada);
    console.log("   Sucursal:", sucursalSeleccionada);

    cargarInventarioContable();
    cargarInventariosPropios();
    cargarUnidadesFinanciadas();
    cargarDPP();
    cargarMenudeo();
    cargarRefacciones();
    actualizarFechaActualizacion();
}

// ===============================
// CARGAR INVENTARIO CONTABLE
// ===============================
function cargarInventarioContable() {
    let url;

    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerInventarioContableGlobal`;
        console.log("📊 Cargando Inventario GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerInventarioContable?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando Inventario FILTRADO:", { empresa: empresaSeleccionada, sucursal: sucursalSeleccionada });
    }

    console.log("   URL:", url);

    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 Inventario recibido:", data);

            if (data.success) {
                document.getElementById("invNuevos").textContent = formatearMoneda(data.data.nuevos);
                document.getElementById("invSeminuevos").textContent = formatearMoneda(data.data.seminuevos);

                console.log("✅ Tarjeta actualizada:");
                console.log("   Nuevos:", formatearMoneda(data.data.nuevos));
                console.log("   Seminuevos:", formatearMoneda(data.data.seminuevos));
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar inventario:", error);
        });
}

// ===============================
// CARGAR INVENTARIOS PROPIOS
// ===============================
function cargarInventariosPropios() {
    let url;

    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerInventariosPropiosGlobal`;
        console.log("📊 Cargando Inventarios Propios GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerInventariosPropios?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando Inventarios Propios FILTRADO:", {
            empresa: empresaSeleccionada,
            sucursal: sucursalSeleccionada
        });
    }

    console.log("   URL:", url);

    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 Inventarios Propios recibidos:", data);

            if (data.success) {
                document.getElementById("invPropiosLinea1").textContent =
                    formatearMoneda(data.data.nuevos);

                document.getElementById("invPropiosLinea2").textContent =
                    formatearMoneda(data.data.seminuevos);

                console.log("✅ Tarjeta Inventarios Propios actualizada:");
                console.log("   Nuevos:", formatearMoneda(data.data.nuevos));
                console.log("   Seminuevos:", formatearMoneda(data.data.seminuevos));
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar Inventarios Propios:", error);
        });
}

// ===============================
// CARGAR REFACCIONES
// ===============================
function cargarRefacciones() {
    let url;

    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerRefaccionesGlobal`;
        console.log("📊 Cargando Refacciones GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerRefacciones?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando Refacciones FILTRADO:", {
            empresa: empresaSeleccionada,
            sucursal: sucursalSeleccionada
        });
    }

    console.log("   URL:", url);

    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 Refacciones recibidas:", data);

            if (data.success) {
                document.getElementById("refaccionesLineaOcupada").textContent =
                    formatearMoneda(data.data.lineaOcupada);

                document.getElementById("refaccionesLineaCredito").textContent =
                    formatearMoneda(data.data.lineaCredito);

                document.getElementById("refaccionesDisponible").textContent =
                    formatearMoneda(data.data.disponible);

                console.log("✅ Tarjeta Refacciones actualizada:");
                console.log("   Línea Ocupada:", formatearMoneda(data.data.lineaOcupada));
                console.log("   Línea de Crédito:", formatearMoneda(data.data.lineaCredito));
                console.log("   Disponible:", formatearMoneda(data.data.disponible));
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar refacciones:", error);
        });
}

// ===============================
// CARGAR UNIDADES FINANCIADAS
// ===============================
function cargarUnidadesFinanciadas() {
    let url;

    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerUnidadesFinanciadasGlobal`;
        console.log("📊 Cargando Unidades Financiadas GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerUnidadesFinanciadas?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando Unidades Financiadas FILTRADO:", {
            empresa: empresaSeleccionada,
            sucursal: sucursalSeleccionada
        });
    }

    console.log("   URL:", url);

    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 Unidades Financiadas recibidas:", data);

            if (data.success) {
                // NUEVOS PLANTA
                document.getElementById("finNuevos").textContent =
                    formatearMoneda(data.data.nuevosPlanta);
                document.getElementById("lineaCreditoNuevos").textContent =
                    formatearMoneda(data.data.lineaCreditoNuevosPlanta);
                document.getElementById("disponibleNuevos").textContent =
                    formatearMoneda(data.data.disponibleNuevosPlanta);

                // NUEVOS OTRAS FINANCIERAS
                document.getElementById("finNuevosOtras").textContent =
                    formatearMoneda(data.data.nuevosOtras);
                document.getElementById("lineaCreditoNuevosOtras").textContent =
                    formatearMoneda(data.data.lineaCreditoNuevosOtras);
                document.getElementById("disponibleNuevosOtras").textContent =
                    formatearMoneda(data.data.disponibleNuevosOtras);

                // SEMINUEVOS
                document.getElementById("finSeminuevosCompra").textContent =
                    formatearMoneda(data.data.seminuevos);
                document.getElementById("lineaCreditoSeminuevos").textContent =
                    formatearMoneda(data.data.lineaCreditoSeminuevos);
                document.getElementById("disponibleSeminuevos").textContent =
                    formatearMoneda(data.data.disponibleSeminuevos);

                // SEMINUEVOS OTRAS FINANCIERAS
                document.getElementById("finSeminuevosOtras").textContent =
                    formatearMoneda(data.data.seminuevosOtras);
                document.getElementById("lineaCreditoSeminuevosOtras").textContent =
                    formatearMoneda(data.data.lineaCreditoSeminuevosOtras);
                document.getElementById("disponibleSeminuevosOtras").textContent =
                    formatearMoneda(data.data.disponibleSeminuevosOtras);

                console.log("✅ Tarjeta Unidades Financiadas actualizada");
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar unidades financiadas:", error);
        });
}

// ===============================
// CARGAR DPP
// ===============================
function cargarDPP() {
    let url;
    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerDPPGlobal`;
        console.log("📊 Cargando DPP GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerDPP?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando DPP FILTRADO:", {
            empresa: empresaSeleccionada,
            sucursal: sucursalSeleccionada
        });
    }
    console.log("   URL:", url);
    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 DPP recibido:", data);
            if (data.success) {
                document.getElementById("lineaCreditoDpp").textContent =
                    formatearMoneda(data.data.lineaCreditoDpp);

                document.getElementById("dppNoCobrado").textContent =
                    formatearMoneda(data.data.dppNoCobrado);

                document.getElementById("dppCobrado").textContent =
                    formatearMoneda(data.data.dppCobrado);

                document.getElementById("disponibleDpp").textContent =
                    formatearMoneda(data.data.disponibleDpp);

                console.log("✅ Tarjeta DPP actualizada");
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar DPP:", error);
        });
}

// ===============================
// CARGAR MENUDEO
// ===============================
function cargarMenudeo() {
    let url;

    if (!empresaSeleccionada && !sucursalSeleccionada) {
        url = `/ReporteBI/ObtenerMenudeoGlobal`;
        console.log("📊 Cargando Menudeo GLOBAL (sin filtros)");
    } else {
        url = `/ReporteBI/ObtenerMenudeo?empresa=${encodeURIComponent(empresaSeleccionada || '')}&sucursal=${encodeURIComponent(sucursalSeleccionada || '')}`;
        console.log("📊 Cargando Menudeo FILTRADO:", {
            empresa: empresaSeleccionada,
            sucursal: sucursalSeleccionada
        });
    }

    console.log("   URL:", url);

    fetch(url)
        .then(response => response.json())
        .then(data => {
            console.log("📦 Menudeo recibido:", data);

            if (data.success) {
                document.getElementById("menudeoEntregadoCobrado").textContent =
                    formatearMoneda(data.data.entregadoCobrado);
                document.getElementById("menudeoEntregadoNoCobrado").textContent =
                    formatearMoneda(data.data.entregadoNoCobrado);
                document.getElementById("menudeoTotal").textContent =
                    formatearMoneda(data.data.total);
                document.getElementById("menudeoCobradoNoEntregado").textContent =
                    formatearMoneda(data.data.cobradoNoEntregado);
                document.getElementById("menudeoSotTotal").textContent =
                    formatearMoneda(data.data.sotTotal);
                document.getElementById("menudeoNoCobradoNoEntregado").textContent =
                    formatearMoneda(data.data.noCobradoNoEntregado);

                console.log("✅ Tarjeta Menudeo actualizada");
            } else {
                console.error("❌ Error en respuesta:", data.mensaje);
            }
        })
        .catch(error => {
            console.error("❌ Error al cargar menudeo:", error);
        });
}

// ===============================
// RESETEAR TARJETAS
// ===============================
function resetearTarjetas() {
    console.log("🔄 Reseteando tarjetas...");

    document.getElementById("invNuevos").textContent = "$0.00";
    document.getElementById("invSeminuevos").textContent = "$0.00";
    document.getElementById("invPropiosLinea1").textContent = "$0.00";
    document.getElementById("invPropiosLinea2").textContent = "$0.00";

    document.getElementById("finNuevos").textContent = "$0.00";
    document.getElementById("lineaCreditoNuevos").textContent = "$0.00";
    document.getElementById("disponibleNuevos").textContent = "$0.00";

    document.getElementById("finNuevosOtras").textContent = "$0.00";
    document.getElementById("lineaCreditoNuevosOtras").textContent = "$0.00";
    document.getElementById("disponibleNuevosOtras").textContent = "$0.00";

    document.getElementById("finSeminuevosCompra").textContent = "$0.00";
    document.getElementById("lineaCreditoSeminuevos").textContent = "$0.00";
    document.getElementById("disponibleSeminuevos").textContent = "$0.00";

    document.getElementById("finSeminuevosOtras").textContent = "$0.00";
    document.getElementById("lineaCreditoSeminuevosOtras").textContent = "$0.00";
    document.getElementById("disponibleSeminuevosOtras").textContent = "$0.00";

    document.getElementById("lineaCreditoDpp").textContent = "$0.00";

    document.getElementById("menudeoEntregadoCobrado").textContent = "$0.00";
    document.getElementById("menudeoEntregadoNoCobrado").textContent = "$0.00";
    document.getElementById("menudeoTotal").textContent = "$0.00";
    document.getElementById("menudeoCobradoNoEntregado").textContent = "$0.00";
    document.getElementById("menudeoSotTotal").textContent = "$0.00";
    document.getElementById("menudeoNoCobradoNoEntregado").textContent = "$0.00";

    document.getElementById("refaccionesLineaOcupada").textContent = "$0.00";
    document.getElementById("refaccionesLineaCredito").textContent = "$0.00";
    document.getElementById("refaccionesDisponible").textContent = "$0.00";
}

// ===============================
// ACTUALIZAR FECHA
// ===============================
function actualizarFechaActualizacion() {
    const fechaActualizacion = document.getElementById("fechaActualizacion");
    const ahora = new Date();
    const opciones = {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        hour12: false
    };
    const fechaFormateada = ahora.toLocaleString('es-MX', opciones);
    fechaActualizacion.textContent = `Datos actualizados: ${fechaFormateada}`;
}

// ===============================
// FORMATEAR MONEDA
// ===============================
function formatearMoneda(valor) {
    if (valor === null || valor === undefined || isNaN(valor)) {
        return "$0.00";
    }

    return new Intl.NumberFormat('es-MX', {
        style: 'currency',
        currency: 'MXN',
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(valor);
}

// ===============================
// EVENT LISTENERS DE BOTONES
// ===============================
function configurarEventListeners() {
    console.log("📌 Configurando event listeners...");

    // NUEVOS PLANTA EXCEL
    document.getElementById("btnExcelFinNuevos")?.addEventListener("click", () => {
        console.log("🔽 Exportando Nuevos Planta a Excel...");

        let url = '/ReporteBI/ExportarNuevosPlantaExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // Inventario Contable
    document.getElementById("btnExcelNuevos")?.addEventListener("click", () => {
        alert("Exportar Inventario Nuevos - Por implementar");
    });

    document.getElementById("btnExcelSeminuevos")?.addEventListener("click", () => {
        alert("Exportar Inventario Seminuevos - Por implementar");
    });

    // Inventarios Propios
    document.getElementById("btnExcelInvPropiosLinea1")?.addEventListener("click", () => {
        console.log("🔽 Exportando Inventarios Propios Nuevos a Excel...");

        let url = '/ReporteBI/ExportarInvPropiosNuevosExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    document.getElementById("btnExcelInvPropiosLinea2")?.addEventListener("click", () => {
        console.log("🔽 Exportando Inventarios Propios Seminuevos a Excel...");

        let url = '/ReporteBI/ExportarInvPropiosSeminuevosExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // Unidades Financiadas
    document.getElementById("btnDetalleFinNuevosOtras")?.addEventListener("click", () => {
        console.log("🔽 Exportando Nuevos Otras Financieras a Excel...");

        let url = '/ReporteBI/ExportarNuevosOtrasExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // SEMINUEVOS EXCEL
    document.getElementById("btnDetalleFinSeminuevosCompra")?.addEventListener("click", () => {
        console.log("🔽 Exportando Seminuevos a Excel...");

        let url = '/ReporteBI/ExportarSeminuevosExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    document.getElementById("btnDetalleFinSeminuevosOtras")?.addEventListener("click", () => {
        console.log("🔽 Exportando Seminuevos Otras Financieras a Excel...");

        let url = '/ReporteBI/ExportarSeminuevosOtrasExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // DPP
    document.getElementById("btnExcelDppNoCobrado")?.addEventListener("click", () => {
        console.log("🔽 Exportando DPP No Cobrado a Excel...");

        let url = '/ReporteBI/ExportarDPPNoCobradoExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    document.getElementById("btnDetalleDppCobrado")?.addEventListener("click", () => {
        console.log("🔽 Exportando DPP Cobrado a Excel...");

        let url = '/ReporteBI/ExportarDPPCobradoExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // MENUDEO 1: ENTREGADO COBRADO
    document.getElementById("btnExcelEntregadoCobrado")?.addEventListener("click", () => {
        console.log("🔽 Exportando Menudeo Entregado Cobrado a Excel...");

        let url = '/ReporteBI/ExportarMenudeoEntCobExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // MENUDEO 2: ENTREGADO NO COBRADO
    document.getElementById("btnDetalleEntregadoNoCobrado")?.addEventListener("click", () => {
        console.log("🔽 Exportando Menudeo Entregado No Cobrado a Excel...");

        let url = '/ReporteBI/ExportarMenudeoEntNoCobExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // MENUDEO 3: COBRADO NO ENTREGADO
    document.getElementById("btnDetalleCobradoNoEntregado")?.addEventListener("click", () => {
        console.log("🔽 Exportando Menudeo Cobrado No Entregado a Excel...");

        let url = '/ReporteBI/ExportarMenudeoCobNoEntExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // MENUDEO 4: NO COBRADO NO ENTREGADO
    document.getElementById("btnDetalleNoCobradoNoEntregado")?.addEventListener("click", () => {
        console.log("🔽 Exportando Menudeo No Cobrado No Entregado a Excel...");

        let url = '/ReporteBI/ExportarMenudeoNoCobNoEntExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    // REFACCIONES EXCEL
    document.getElementById("btnExcelLineaOcupada")?.addEventListener("click", () => {
        console.log("🔽 Exportando Refacciones a Excel...");

        let url = '/ReporteBI/ExportarRefaccionesExcel';
        let params = [];

        if (empresaSeleccionada)
            params.push(`empresa=${encodeURIComponent(empresaSeleccionada)}`);

        if (sucursalSeleccionada)
            params.push(`sucursal=${encodeURIComponent(sucursalSeleccionada)}`);

        if (params.length > 0)
            url += '?' + params.join('&');

        console.log("📊 URL:", url);

        const link = document.createElement('a');
        link.href = url;
        link.download = '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    });

    console.log("✅ Event listeners configurados");
}

// ===============================
// INICIALIZACIÓN
// ===============================
document.addEventListener("DOMContentLoaded", async () => {
    console.log("🚀 PlanPiso - Iniciando...");

    try {
        await cargarEmpresas();
        configurarEventListeners();

        console.log("📊 Cargando datos iniciales...");
        cargarInventarioContable();
        cargarInventariosPropios();
        cargarRefacciones();
        cargarUnidadesFinanciadas();
        cargarDPP();
        cargarMenudeo();

        actualizarFechaActualizacion();
    } catch (error) {
        console.error("❌ Error en carga inicial:", error);
    }
});
