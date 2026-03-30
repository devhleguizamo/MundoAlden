using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using ClosedXML.Excel;

namespace VACASIS_ALDEN.Controllers
{
    public class ReporteBIController : Controller
    {
        // Toda la información viene de ReportesBI
        private string connectionStringReportesBI = @"Server=ALDENWEB;Database=ReportesBI;User Id=sa;Password=xmYmKg94zOuru8;Encrypt=False;TrustServerCertificate=True;";

        public ActionResult ReporteBI_Ventas()
        {
            return View();
        }

        // ===============================
        // EMPRESAS
        // ===============================
        [HttpGet]
        public JsonResult ObtenerAgencias()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    var query = @"SELECT DISTINCT EMPRESA FROM dbo.AGENCIAS ORDER BY EMPRESA";
                    var cmd = new SqlCommand(query, conexion);
                    var lista = new List<object>();
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(new { empresa = lector["EMPRESA"].ToString() });
                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // SUCURSALES POR EMPRESA
        // ===============================
        [HttpGet]
        public JsonResult ObtenerSucursales(string empresa)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    var query = @"
                        SELECT ID, AGENCIA, SUCURSAL_BD
                        FROM dbo.AGENCIAS
                        WHERE EMPRESA = @empresa
                        ORDER BY AGENCIA";
                    var cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    var lista = new List<object>();
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(new
                            {
                                agenciaId = Convert.ToInt32(lector["ID"]),
                                agencia = lector["AGENCIA"].ToString(),
                                sucursalBd = lector["SUCURSAL_BD"].ToString()  // ✅ nombre real en WEB_VentasCanc
                            });
                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // ÁREAS POR SUCURSAL
        // ===============================
        [HttpGet]
        public JsonResult ObtenerAreas(string agencia)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    // ✅ Buscar por SUCURSAL_BD (nombre real en WEB_VentasCanc) igual que el Comparativo
                    var query = @"
                        SELECT AR.ID, AR.NOMBRE
                        FROM dbo.AGENCIA_AREA AA
                        INNER JOIN dbo.AGENCIAS A  ON AA.AGENCIA_ID = A.ID
                        INNER JOIN dbo.AREA    AR ON AA.AREA_ID    = AR.ID
                        WHERE UPPER(LTRIM(RTRIM(A.SUCURSAL_BD))) = UPPER(LTRIM(RTRIM(@agencia)))
                           OR UPPER(LTRIM(RTRIM(A.AGENCIA)))     = UPPER(LTRIM(RTRIM(@agencia)))
                        ORDER BY AR.NOMBRE";
                    var cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@agencia", agencia);
                    var lista = new List<object>();
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(new
                            {
                                areaId = Convert.ToInt32(lector["ID"]),
                                nombre = lector["NOMBRE"].ToString()
                            });
                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // TABLA PRINCIPAL DE VENTAS - POR MES
        // Devuelve columnas dinámicas por mes
        // ===============================
        [HttpGet]
        public JsonResult ObtenerVentas(
            int ejercicio = 2026,
            string marca = null,
            string sucursal = null,
            string area = null,
            int? mes = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    // Query con desglose por Periodo (mes)
                    // Mapeo DMov → Área:
                    // FEL Unidad / CE Unidad       = Nuevos      (con unidades)
                    // FEL Usados / CE Usados       = Seminuevos  (con unidades)
                    // FEL Refacc / CE Refacc       = Refacciones (sin unidades)
                    // FEL Servicio / CE Servicio   = Servicio    (sin unidades)
                    // FEL Seguro / CE Seguro       = HYP         (sin unidades)
                    var query = @"
                        SELECT
                            Area,
                            Tipo,
                            Periodo,
                            SUM(Conteo) AS Unidades,
                            SUM(Total)  AS Ventas
                        FROM dbo.WEB_VentasCanc
                        WHERE Ejercicio = @Ejercicio
                          AND DMov IN (
                              'FEL Unidad',  'CE Unidad',
                              'FEL Usados',  'CE Usados',
                              'FEL Refacc',  'CE Refacc',
                              'FEL Servicio', 'CE Servicio',
                              'FEL Seguro',   'CE Seguro'
                          )
                          AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Mes      IS NULL OR Periodo  = @Mes)
                        GROUP BY Area, Tipo, Periodo
                        ORDER BY
                            CASE Area
                                WHEN 'Nuevos'      THEN 1
                                WHEN 'Seminuevos'  THEN 2
                                WHEN 'Refacciones' THEN 3
                                WHEN 'Servicio'    THEN 4
                                WHEN 'HYP'         THEN 5
                                ELSE 6
                            END,
                            CASE Tipo
                                WHEN 'Cancelación' THEN 1
                                WHEN 'Facturación' THEN 2
                                ELSE 3
                            END,
                            Periodo";

                    var cmd = new SqlCommand(query, conexion);
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmd.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmd.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmd.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                    cmd.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    // Meses con datos (ordenados)
                    var mesesConDatos = dt.AsEnumerable()
                        .Select(r => Convert.ToInt32(r["Periodo"]))
                        .Distinct()
                        .OrderBy(m => m)
                        .ToList();

                    var ordenAreas = new[] { "Nuevos", "Seminuevos", "Refacciones", "Servicio", "HYP" };
                    // Solo Nuevos y Seminuevos muestran unidades
                    bool sumaUnidadesPorArea(string a) => a == "Nuevos" || a == "Seminuevos";

                    var areasConDatos = dt.AsEnumerable()
                        .Select(r => r["Area"].ToString())
                        .Distinct()
                        .OrderBy(a => Array.IndexOf(ordenAreas, a) < 0 ? 99 : Array.IndexOf(ordenAreas, a))
                        .ToList();

                    // Totales generales por mes
                    var totalUnidPorMes = new Dictionary<int, decimal>();
                    var totalVentasPorMes = new Dictionary<int, decimal>();
                    decimal totalUnidGlobal = 0;
                    decimal totalVentasGlobal = 0;

                    foreach (var m in mesesConDatos)
                    {
                        totalUnidPorMes[m] = 0;
                        totalVentasPorMes[m] = 0;
                    }

                    // Precalcular totales generales (solo Nuevos y Seminuevos para unidades)
                    foreach (var areaNombre in areasConDatos)
                    {
                        foreach (var m in mesesConDatos)
                        {
                            var filasAreaMes = dt.AsEnumerable()
                                .Where(r => r["Area"].ToString() == areaNombre && Convert.ToInt32(r["Periodo"]) == m)
                                .ToList();

                            decimal vFact = filasAreaMes.Where(r => r["Tipo"].ToString() == "Facturación").Sum(r => Convert.ToDecimal(r["Ventas"]));
                            decimal vCanc = filasAreaMes.Where(r => r["Tipo"].ToString() == "Cancelación").Sum(r => Convert.ToDecimal(r["Ventas"]));
                            decimal uMes = filasAreaMes.Sum(r => Convert.ToDecimal(r["Unidades"]));

                            totalVentasPorMes[m] += (vFact - vCanc);
                            if (sumaUnidadesPorArea(areaNombre)) totalUnidPorMes[m] += uMes;
                        }
                    }
                    totalVentasGlobal = totalVentasPorMes.Values.Sum();
                    totalUnidGlobal = totalUnidPorMes.Values.Sum();

                    var resultado = new List<Dictionary<string, object>>();

                    foreach (var areaNombre in areasConDatos)
                    {
                        bool sumaUnid = sumaUnidadesPorArea(areaNombre);

                        // Calcular totales del área por mes
                        var ventasPorMes = new Dictionary<int, decimal>();
                        var unidPorMes = new Dictionary<int, decimal>();
                        foreach (var m in mesesConDatos)
                        {
                            var filasAreaMes = dt.AsEnumerable()
                                .Where(r => r["Area"].ToString() == areaNombre && Convert.ToInt32(r["Periodo"]) == m)
                                .ToList();

                            decimal vFact = filasAreaMes.Where(r => r["Tipo"].ToString() == "Facturación").Sum(r => Convert.ToDecimal(r["Ventas"]));
                            decimal vCanc = filasAreaMes.Where(r => r["Tipo"].ToString() == "Cancelación").Sum(r => Convert.ToDecimal(r["Ventas"]));
                            ventasPorMes[m] = vFact - vCanc;

                            unidPorMes[m] = sumaUnid ? filasAreaMes.Sum(r => Convert.ToDecimal(r["Unidades"])) : 0;
                        }

                        // Fila resumen del área
                        var filaResumen = new Dictionary<string, object>
                        {
                            ["Area"] = areaNombre,
                            ["Tipo"] = "resumen",
                            ["EsResumen"] = true,
                            ["TotalUnid"] = sumaUnid ? (object)unidPorMes.Values.Sum() : 0,  // ✅ FIX: era ventasPorMes
                            ["TotalVentas"] = ventasPorMes.Values.Sum()
                        };
                        foreach (var m in mesesConDatos)
                        {
                            filaResumen[$"Unid_{m}"] = sumaUnid ? (object)unidPorMes[m] : 0;
                            filaResumen[$"Ventas_{m}"] = ventasPorMes[m];
                        }
                        resultado.Add(filaResumen);

                        // Sub-filas Cancelación y Facturación
                        foreach (var tipo in new[] { "Cancelación", "Facturación" })
                        {
                            var filaSub = new Dictionary<string, object>
                            {
                                ["Area"] = areaNombre,
                                ["Tipo"] = tipo,
                                ["EsResumen"] = false,
                                ["TotalUnid"] = 0m,
                                ["TotalVentas"] = 0m
                            };

                            decimal totalVSub = 0, totalUSub = 0;
                            foreach (var m in mesesConDatos)
                            {
                                var fila = dt.AsEnumerable().FirstOrDefault(r =>
                                    r["Area"].ToString() == areaNombre &&
                                    r["Tipo"].ToString() == tipo &&
                                    Convert.ToInt32(r["Periodo"]) == m);

                                decimal u = fila != null ? Convert.ToDecimal(fila["Unidades"]) : 0;
                                decimal v = fila != null ? Convert.ToDecimal(fila["Ventas"]) : 0;

                                filaSub[$"Unid_{m}"] = sumaUnid ? (object)u : 0;
                                filaSub[$"Ventas_{m}"] = v;
                                totalVSub += v;
                                if (sumaUnid) totalUSub += u;
                            }
                            filaSub["TotalUnid"] = sumaUnid ? (object)totalUSub : 0;
                            filaSub["TotalVentas"] = totalVSub;
                            resultado.Add(filaSub);
                        }
                    }

                    // Fila TOTAL GENERAL
                    var filaTotal = new Dictionary<string, object>
                    {
                        ["Area"] = "TOTAL GENERAL",
                        ["Tipo"] = "total",
                        ["EsResumen"] = true,
                        ["TotalUnid"] = totalUnidGlobal,
                        ["TotalVentas"] = totalVentasGlobal
                    };
                    foreach (var m in mesesConDatos)
                    {
                        filaTotal[$"Unid_{m}"] = totalUnidPorMes[m];
                        filaTotal[$"Ventas_{m}"] = totalVentasPorMes[m];
                    }
                    resultado.Add(filaTotal);

                    // Metadata: qué meses vienen en la respuesta
                    return Json(new
                    {
                        meses = mesesConDatos,
                        filas = resultado
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // KPIs: Venta mes actual + Acumuladas
        // ✅ USA LOS MISMOS PERIODOS QUE ObtenerVentas → KPIs SIEMPRE cuadran con la tabla
        // ===============================
        [HttpGet]
        public JsonResult ObtenerVentasKPI(
            int ejercicio = 2026,
            string marca = null,
            string sucursal = null,
            string area = null,
            int? mes = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    // ── Paso 1: obtener los periodos con datos reales (idénticos a los de la tabla) ──
                    var queryPeriodos = @"
                        SELECT DISTINCT Periodo
                        FROM dbo.WEB_VentasCanc
                        WHERE Ejercicio = @Ejercicio
                          AND DMov IN (
                              'FEL Unidad',  'CE Unidad',
                              'FEL Usados',  'CE Usados',
                              'FEL Refacc',  'CE Refacc',
                              'FEL Servicio', 'CE Servicio',
                              'FEL Seguro',   'CE Seguro'
                          )
                          AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Mes      IS NULL OR Periodo = @Mes)
                        ORDER BY Periodo";

                    var cmdP = new SqlCommand(queryPeriodos, conexion);
                    cmdP.CommandTimeout = 60;
                    cmdP.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdP.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmdP.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmdP.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                    cmdP.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                    var periodos = new List<int>();
                    using (var lector = cmdP.ExecuteReader())
                        while (lector.Read())
                            periodos.Add(Convert.ToInt32(lector["Periodo"]));

                    if (!periodos.Any())
                        return Json(new { VentasAcumuladas = 0m, VentasMesActual = 0m }, JsonRequestBehavior.AllowGet);

                    int periodoMax = periodos.Max();  // último mes con datos reales

                    // ── Paso 2: neto por mes con CASE WHEN (mismo cálculo que la tabla) ──
                    var inPeriodos = string.Join(",", periodos);

                    var queryKPI = $@"
                        SELECT
                            Periodo,
                            SUM(CASE WHEN Tipo = 'Facturación' THEN  Total
                                     WHEN Tipo = 'Cancelación'  THEN -Total
                                     ELSE 0
                                END) AS NetoMes
                        FROM dbo.WEB_VentasCanc
                        WHERE Ejercicio = @Ejercicio
                          AND Periodo IN ({inPeriodos})
                          AND DMov IN (
                              'FEL Unidad',  'CE Unidad',
                              'FEL Usados',  'CE Usados',
                              'FEL Refacc',  'CE Refacc',
                              'FEL Servicio', 'CE Servicio',
                              'FEL Seguro',   'CE Seguro'
                          )
                          AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                        GROUP BY Periodo
                        ORDER BY Periodo";

                    var cmdK = new SqlCommand(queryKPI, conexion);
                    cmdK.CommandTimeout = 60;
                    cmdK.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdK.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmdK.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmdK.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);

                    decimal ventasAcumuladas = 0;
                    decimal ventasMesActual = 0;

                    using (var lector = cmdK.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            int periodo = Convert.ToInt32(lector["Periodo"]);
                            decimal neto = lector["NetoMes"] == DBNull.Value ? 0m : Convert.ToDecimal(lector["NetoMes"]);
                            ventasAcumuladas += neto;                          // suma todos los meses con datos
                            if (periodo == periodoMax) ventasMesActual = neto; // solo el último mes con datos (o el filtrado)
                        }
                    }

                    return Json(new
                    {
                        VentasAcumuladas = ventasAcumuladas,
                        VentasMesActual = ventasMesActual
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // GRÁFICA GLOBAL: Ventas por mes
        // ===============================
        [HttpGet]
        public JsonResult ObtenerVentasResumen(
            int ejercicio = 2026,
            string marca = null,
            string sucursal = null,
            string area = null,
            int? mes = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    var query = @"
                        SELECT
                            Periodo AS Mes,
                            SUM(Total) AS VentasMesActual,
                            SUM(SUM(Total)) OVER (ORDER BY Periodo) AS VentasAcumuladas
                        FROM dbo.WEB_VentasCanc
                        WHERE Ejercicio = @Ejercicio
                          AND Tipo = 'Facturación'
                          AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Mes      IS NULL OR Periodo  = @Mes)
                        GROUP BY Periodo
                        ORDER BY Periodo";

                    var cmd = new SqlCommand(query, conexion);
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmd.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmd.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmd.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                    cmd.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    var lista = dt.AsEnumerable().Select(r => new
                    {
                        Mes = Convert.ToInt32(r["Mes"]),
                        VentasMesActual = Convert.ToDecimal(r["VentasMesActual"]),
                        VentasAcumuladas = Convert.ToDecimal(r["VentasAcumuladas"])
                    }).ToList();

                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // GRÁFICA DISTRIBUCIÓN: Ventas por área
        // ===============================
        [HttpGet]
        public JsonResult ObtenerVentasPorArea(
            int ejercicio = 2026,
            string marca = null,
            string sucursal = null,
            string area = null,
            int? mes = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    var query = @"
                        SELECT
                            Area,
                            SUM(Total) AS TotalVentas
                        FROM dbo.WEB_VentasCanc
                        WHERE Ejercicio = @Ejercicio
                          AND Tipo = 'Facturación'
                          AND DMov IN (
                              'FEL Unidad', 'FEL Usados',
                              'FEL Refacc',  'CE Refacc',
                              'FEL Servicio', 'CE Servicio',
                              'FEL Seguro',   'CE Seguro'
                          )
                          AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                          AND (@Mes      IS NULL OR Periodo  = @Mes)
                        GROUP BY Area
                        ORDER BY
                            CASE Area
                                WHEN 'Nuevos'      THEN 1
                                WHEN 'Seminuevos'  THEN 2
                                WHEN 'Refacciones' THEN 3
                                WHEN 'Servicio'    THEN 4
                                WHEN 'HyP'         THEN 5
                                ELSE 6
                            END";

                    var cmd = new SqlCommand(query, conexion);
                    cmd.CommandTimeout = 60;
                    cmd.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmd.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmd.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmd.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                    cmd.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    var lista = dt.AsEnumerable().Select(r => new
                    {
                        Area = r["Area"].ToString(),
                        TotalVentas = Convert.ToDecimal(r["TotalVentas"])
                    }).ToList();

                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // EXPORTAR EXCEL
        // ===============================
        [HttpGet]
        public ActionResult ExportarVentasExcel(
            int ejercicio = 2026,
            string marca = null,
            string sucursal = null,
            string area = null,
            int? mes = null)
        {
            using (var conexion = new SqlConnection(connectionStringReportesBI))
            {
                conexion.Open();
                var query = @"
                    SELECT Area, Tipo,
                           SUM(Conteo) AS Unidades,
                           SUM(Total)  AS Ventas
                    FROM dbo.WEB_VentasCanc
                    WHERE Ejercicio = @Ejercicio
                      AND DMov IN (
                          'FEL Unidad',  'CE Unidad',
                          'FEL Usados',  'CE Usados',
                          'FEL Refacc',  'CE Refacc',
                          'FEL Servicio', 'CE Servicio',
                          'FEL Seguro',   'CE Seguro'
                      )
                      AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Mes      IS NULL OR Periodo  = @Mes)
                    GROUP BY Area, Tipo
                    ORDER BY
                        CASE Area
                            WHEN 'Nuevos'      THEN 1
                            WHEN 'Seminuevos'  THEN 2
                            WHEN 'Refacciones' THEN 3
                            WHEN 'Servicio'    THEN 4
                            WHEN 'HyP'         THEN 5
                            ELSE 6
                        END, Tipo";

                var cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Ejercicio", ejercicio);
                cmd.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                cmd.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                cmd.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                cmd.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                using (var wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Ventas");
                    using (var ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);
                        return File(ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"Ventas_{ejercicio}.xlsx");
                    }
                }
            }
        }

        // ===============================
        // EXPORTAR DETALLE EXCEL
        // ===============================
        [HttpGet]
        public FileResult ExportarVentasDetalle(
            int ejercicio = 2026,
            string marca = "",
            string sucursal = "",
            string area = "",
            int? mes = null)
        {
            using (var conexion = new SqlConnection(connectionStringReportesBI))
            {
                conexion.Open();

                var sql = @"
                    SELECT *
                    FROM dbo.WEB_VentasCanc
                    WHERE Ejercicio = @Ejercicio
                      AND DMov IN (
                          'FEL Unidad',  'CE Unidad',
                          'FEL Usados',  'CE Usados',
                          'FEL Refacc',  'CE Refacc',
                          'FEL Servicio', 'CE Servicio',
                          'FEL Seguro',   'CE Seguro'
                      )
                      AND (@Marca    IS NULL OR UPPER(LTRIM(RTRIM(Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Marca)))    COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Sucursal IS NULL OR UPPER(LTRIM(RTRIM(Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Sucursal))) COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Area     IS NULL OR UPPER(LTRIM(RTRIM(Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI = UPPER(LTRIM(RTRIM(@Area)))     COLLATE SQL_Latin1_General_CP1_CI_AI)
                      AND (@Mes      IS NULL OR Periodo  = @Mes)
                    ORDER BY Area, Tipo, Periodo";

                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmd.Parameters.AddWithValue("@Marca", string.IsNullOrEmpty(marca) ? (object)DBNull.Value : marca);
                    cmd.Parameters.AddWithValue("@Sucursal", string.IsNullOrEmpty(sucursal) ? (object)DBNull.Value : sucursal);
                    cmd.Parameters.AddWithValue("@Area", string.IsNullOrEmpty(area) ? (object)DBNull.Value : area);
                    cmd.Parameters.AddWithValue("@Mes", mes.HasValue ? (object)mes.Value : DBNull.Value);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        // Quitar columnas innecesarias
                        foreach (var col in new[] { "Marca", "Empresa", "DMovID" })
                            if (dt.Columns.Contains(col))
                                dt.Columns.Remove(col);

                        using (var wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(dt, "DetalleVentas");
                            using (var stream = new MemoryStream())
                            {
                                wb.SaveAs(stream);
                                return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    $"VentasDetalle_{ejercicio}.xlsx");
                            }
                        }
                    }
                }
            }
        }

        // ===============================
        // VERIFICAR SUCURSAL (debug)
        // ===============================
        [HttpGet]
        public JsonResult VerificarNombreSucursal(string sucursal)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();
                    var cmd = new SqlCommand(
                        "SELECT DISTINCT Sucursal FROM dbo.WEB_VentasCanc WHERE Sucursal LIKE @b ORDER BY Sucursal",
                        conexion);
                    cmd.Parameters.AddWithValue("@b", "%" + sucursal + "%");
                    var lista = new List<string>();
                    using (var lector = cmd.ExecuteReader())
                        while (lector.Read())
                            lista.Add(lector["Sucursal"].ToString());
                    return Json(new { buscado = sucursal, encontrados = lista }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        // ============================================
        // VISTA: PLAN PISO (NUEVA)
        // ============================================
        public ActionResult ReporteBI_PlanPiso()
        {
            return View();
        }

        // ============================================
        // EXPORTAR NUEVOS PLANTA A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarNuevosPlantaExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[UniFinNuevos]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Nuevos Planta");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "NuevosPlanta";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Nuevos Planta: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR SEMINUEVOS A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarSeminuevosExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[UniFinSemiuevos]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Seminuevos");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "Seminuevos";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Seminuevos: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }


        // ============================================
        //  NUEVO: EXPORTAR NUEVOS OTRAS FINANCIERAS A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarNuevosOtrasExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[UniFinNuevosOtras]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Nuevos Otras Financieras");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "NuevosOtrasFinancieras";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Nuevos Otras: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ====================================================
        //  NUEVO: EXPORTAR SEMINUEVOS OTRAS FINANCIERAS A EXCEL
        // ====================================================
        [HttpGet]
        public ActionResult ExportarSeminuevosOtrasExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[UniFinSeminuevosOtras]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Seminuevos Otras Financieras");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "SeminuevosOtrasFinancieras";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Seminuevos Otras: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR REFACCIONES A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarRefaccionesExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[RefaccionesFin]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Refacciones");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "Refacciones";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Refacciones: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR MENUDEO ENTREGADO COBRADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarMenudeoEntCobExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[MenudeoEntCob]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Menudeo Entregado Cobrado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "MenudeoEntregadoCobrado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Menudeo Entregado Cobrado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR MENUDEO ENTREGADO NO COBRADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarMenudeoEntNoCobExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[MenudeoEntNoCob]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Menudeo Entregado No Cobrado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "MenudeoEntregadoNoCobrado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Menudeo Entregado No Cobrado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR MENUDEO COBRADO NO ENTREGADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarMenudeoCobNoEntExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[MenudeoCobNoEnt]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Menudeo Cobrado No Entregado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "MenudeoCobradoNoEntregado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Menudeo Cobrado No Entregado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // EXPORTAR MENUDEO NO COBRADO NO ENTREGADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarMenudeoNoCobNoEntExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[MenudeoNoCobNoEnt]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Menudeo No Cobrado No Entregado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "MenudeoNoCobradoNoEntregado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Menudeo No Cobrado No Entregado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        //  NUEVO: EXPORTAR DPP NO COBRADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarDPPNoCobradoExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[DPPNoCobrado]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("DPP No Cobrado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "DPPNoCobrado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando DPP No Cobrado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        //  NUEVO: EXPORTAR DPP COBRADO A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarDPPCobradoExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
        SELECT *
        FROM [dbo].[DPPCobrado]
        WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Empresa))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
            AND UPPER(LTRIM(RTRIM(Agencia))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Saldo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("DPP Cobrado");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Saldo"))
                                {
                                    var saldoColumnIndex = dt.Columns["Saldo"].Ordinal + 1;
                                    worksheet.Column(saldoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "DPPCobrado";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando DPP Cobrado: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        // INVENTARIO CONTABLE - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerInventarioContableGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal montoNuevos = 0;
                    decimal montoSeminuevos = 0;

                    var queryNuevos = @"
        SELECT ISNULL(SUM(Monto), 0)
        FROM [dbo].[InvContNuevos]";

                    using (var cmdNuevos = new SqlCommand(queryNuevos, conexion))
                    {
                        var result = cmdNuevos.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            montoNuevos = Convert.ToDecimal(result);
                    }

                    var querySeminuevos = @"
        SELECT ISNULL(SUM(Monto), 0)
        FROM [dbo].[InvContSeminuevos]";

                    using (var cmdSeminuevos = new SqlCommand(querySeminuevos, conexion))
                    {
                        var result = cmdSeminuevos.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            montoSeminuevos = Convert.ToDecimal(result);
                    }

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            nuevos = montoNuevos,
                            seminuevos = montoSeminuevos
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // INVENTARIO CONTABLE - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerInventarioContable(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal montoNuevos = 0;
                    decimal montoSeminuevos = 0;

                    if (string.IsNullOrEmpty(empresa) && string.IsNullOrEmpty(sucursal))
                    {
                        var queryNuevos = @"
            SELECT ISNULL(SUM(Monto),0)
            FROM [dbo].[InvContNuevos]";

                        using (var cmd = new SqlCommand(queryNuevos, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                montoNuevos = Convert.ToDecimal(result);
                        }

                        var querySeminuevos = @"
            SELECT ISNULL(SUM(Monto),0)
            FROM [dbo].[InvContSeminuevos]";

                        using (var cmd = new SqlCommand(querySeminuevos, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                montoSeminuevos = Convert.ToDecimal(result);
                        }
                    }
                    else
                    {
                        var queryNuevos = @"
            SELECT ISNULL(SUM(Monto),0)
            FROM [dbo].[InvContNuevos]
            WHERE 1=1";

                        if (!string.IsNullOrEmpty(empresa))
                            queryNuevos += @"
                AND UPPER(LTRIM(RTRIM(Empresa))) =
                    UPPER(LTRIM(RTRIM(@empresa)))";

                        if (!string.IsNullOrEmpty(sucursal))
                            queryNuevos += @"
                AND UPPER(LTRIM(RTRIM(Agencia))) =
                    UPPER(LTRIM(RTRIM(@agencia)))";

                        using (var cmd = new SqlCommand(queryNuevos, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);

                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                montoNuevos = Convert.ToDecimal(result);
                        }

                        var querySeminuevos = @"
            SELECT ISNULL(SUM(Monto),0)
            FROM [dbo].[InvContSeminuevos]
            WHERE 1=1";

                        if (!string.IsNullOrEmpty(empresa))
                            querySeminuevos += @"
                AND UPPER(LTRIM(RTRIM(Empresa))) =
                    UPPER(LTRIM(RTRIM(@empresa)))";

                        if (!string.IsNullOrEmpty(sucursal))
                            querySeminuevos += @"
                AND UPPER(LTRIM(RTRIM(Agencia))) =
                    UPPER(LTRIM(RTRIM(@agencia)))";

                        using (var cmd = new SqlCommand(querySeminuevos, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);

                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                montoSeminuevos = Convert.ToDecimal(result);
                        }
                    }

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            nuevos = montoNuevos,
                            seminuevos = montoSeminuevos
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // REFACCIONES - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerRefaccionesGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lineaCredito = 0;
                    decimal lineaOcupada = 0;
                    decimal disponible = 0;

                    var queryLineaCredito = @"
        SELECT ISNULL(SUM(LCREFACC), 0) AS Total
        FROM [dbo].[AGENCIAS]";

                    using (var cmd = new SqlCommand(queryLineaCredito, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lineaCredito = Convert.ToDecimal(result);
                    }

                    var queryLineaOcupada = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[RefaccionesFin]";

                    using (var cmd = new SqlCommand(queryLineaOcupada, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lineaOcupada = Convert.ToDecimal(result);
                    }

                    disponible = lineaCredito - lineaOcupada;

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCredito = lineaCredito,
                            lineaOcupada = lineaOcupada,
                            disponible = disponible
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // REFACCIONES - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerRefacciones(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lineaCredito = 0;
                    decimal lineaOcupada = 0;
                    decimal disponible = 0;

                    if (string.IsNullOrEmpty(empresa) && string.IsNullOrEmpty(sucursal))
                    {
                        var queryLineaCredito = @"
            SELECT ISNULL(SUM(LCREFACC), 0) AS Total
            FROM [dbo].[AGENCIAS]";

                        using (var cmd = new SqlCommand(queryLineaCredito, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                lineaCredito = Convert.ToDecimal(result);
                        }

                        var queryLineaOcupada = @"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[RefaccionesFin]";

                        using (var cmd = new SqlCommand(queryLineaOcupada, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                lineaOcupada = Convert.ToDecimal(result);
                        }
                    }
                    else
                    {
                        var whereClause = " WHERE 1=1";

                        if (!string.IsNullOrEmpty(empresa))
                        {
                            whereClause += @"
                AND UPPER(LTRIM(RTRIM(EMPRESA))) = 
                    UPPER(LTRIM(RTRIM(@empresa)))";
                        }

                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            whereClause += @"
                AND UPPER(LTRIM(RTRIM(AGENCIA))) = 
                    UPPER(LTRIM(RTRIM(@agencia)))";
                        }

                        var queryLineaCredito = $@"
            SELECT ISNULL(SUM(LCREFACC), 0) AS Total
            FROM [dbo].[AGENCIAS]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryLineaCredito, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                lineaCredito = Convert.ToDecimal(result);
                        }

                        var queryLineaOcupada = $@"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[RefaccionesFin]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryLineaOcupada, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                lineaOcupada = Convert.ToDecimal(result);
                        }
                    }

                    disponible = lineaCredito - lineaOcupada;

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCredito = lineaCredito,
                            lineaOcupada = lineaOcupada,
                            disponible = disponible
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        //  ACTUALIZADO: UNIDADES FINANCIADAS - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerUnidadesFinanciadasGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lcNuevosPlanta = 0;
                    decimal lcNuevosOtras = 0;
                    decimal lcSeminuevos = 0;
                    decimal saldoNuevosPlanta = 0;
                    decimal saldoNuevosOtras = 0;
                    decimal saldoSeminuevos = 0;
                    decimal saldoSeminuevosOtras = 0;

                    var queryNuevosPlanta = @"
SELECT ISNULL(SUM(LCNuePlanta), 0) AS Total
FROM [dbo].[AGENCIAS]";

                    using (var cmd = new SqlCommand(queryNuevosPlanta, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcNuevosPlanta = Convert.ToDecimal(result);
                    }

                    var querySaldoNuevosPlanta = @"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinNuevos]";

                    using (var cmd = new SqlCommand(querySaldoNuevosPlanta, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoNuevosPlanta = Convert.ToDecimal(result);
                    }

                    var queryNuevosOtras = @"
SELECT ISNULL(SUM(LCNueOtras), 0) AS Total
FROM [dbo].[AGENCIAS]";

                    using (var cmd = new SqlCommand(queryNuevosOtras, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcNuevosOtras = Convert.ToDecimal(result);
                    }

                    var querySaldoNuevosOtras = @"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinNuevosOtras]";

                    using (var cmd = new SqlCommand(querySaldoNuevosOtras, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoNuevosOtras = Convert.ToDecimal(result);
                    }

                    var queryLCSeminuevos = @"
SELECT ISNULL(SUM(LCSem), 0) AS Total
FROM [dbo].[AGENCIAS]";

                    using (var cmd = new SqlCommand(queryLCSeminuevos, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcSeminuevos = Convert.ToDecimal(result);
                    }

                    var querySaldoSeminuevos = @"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinSemiuevos]";

                    using (var cmd = new SqlCommand(querySaldoSeminuevos, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoSeminuevos = Convert.ToDecimal(result);
                    }

                    var querySaldoSeminuevosOtras = @"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinSeminuevosOtras]";

                    using (var cmd = new SqlCommand(querySaldoSeminuevosOtras, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoSeminuevosOtras = Convert.ToDecimal(result);
                    }

                    // CALCULAR DISPONIBLES
                    decimal disponibleNuevosPlanta = lcNuevosPlanta - saldoNuevosPlanta;
                    decimal disponibleNuevosOtras = lcNuevosOtras - saldoNuevosOtras;
                    decimal disponibleSeminuevos = lcSeminuevos - saldoSeminuevos;
                    decimal disponibleSeminuevosOtras = 0 - saldoSeminuevosOtras;  // CORREGIDO

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCreditoNuevosPlanta = lcNuevosPlanta,
                            lineaCreditoNuevosOtras = lcNuevosOtras,
                            lineaCreditoSeminuevos = lcSeminuevos,
                            lineaCreditoSeminuevosOtras = 0,
                            nuevosPlanta = saldoNuevosPlanta,
                            nuevosOtras = saldoNuevosOtras,
                            seminuevos = saldoSeminuevos,
                            seminuevosOtras = saldoSeminuevosOtras,
                            disponibleNuevosPlanta = disponibleNuevosPlanta,
                            disponibleNuevosOtras = disponibleNuevosOtras,
                            disponibleSeminuevos = disponibleSeminuevos,
                            disponibleSeminuevosOtras = disponibleSeminuevosOtras  // CORREGIDO
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        //  ACTUALIZADO: UNIDADES FINANCIADAS - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerUnidadesFinanciadas(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lcNuevosPlanta = 0;
                    decimal lcNuevosOtras = 0;
                    decimal lcSeminuevos = 0;
                    decimal saldoNuevosPlanta = 0;
                    decimal saldoNuevosOtras = 0;
                    decimal saldoSeminuevos = 0;
                    decimal saldoSeminuevosOtras = 0;

                    string whereClause = " WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        whereClause += @"
    AND UPPER(LTRIM(RTRIM(EMPRESA))) = 
        UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        whereClause += @"
    AND UPPER(LTRIM(RTRIM(AGENCIA))) = 
        UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    var queryNuevosPlanta = $@"
SELECT ISNULL(SUM(LCNuePlanta), 0) AS Total
FROM [dbo].[AGENCIAS]
{whereClause}";

                    using (var cmd = new SqlCommand(queryNuevosPlanta, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcNuevosPlanta = Convert.ToDecimal(result);
                    }

                    var querySaldoNuevosPlanta = $@"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinNuevos]
{whereClause}";

                    using (var cmd = new SqlCommand(querySaldoNuevosPlanta, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoNuevosPlanta = Convert.ToDecimal(result);
                    }

                    var queryNuevosOtras = $@"
SELECT ISNULL(SUM(LCNueOtras), 0) AS Total
FROM [dbo].[AGENCIAS]
{whereClause}";

                    using (var cmd = new SqlCommand(queryNuevosOtras, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcNuevosOtras = Convert.ToDecimal(result);
                    }

                    var querySaldoNuevosOtras = $@"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinNuevosOtras]
{whereClause}";

                    using (var cmd = new SqlCommand(querySaldoNuevosOtras, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoNuevosOtras = Convert.ToDecimal(result);
                    }

                    var queryLCSeminuevos = $@"
SELECT ISNULL(SUM(LCSem), 0) AS Total
FROM [dbo].[AGENCIAS]
{whereClause}";

                    using (var cmd = new SqlCommand(queryLCSeminuevos, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcSeminuevos = Convert.ToDecimal(result);
                    }

                    var querySaldoSeminuevos = $@"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinSemiuevos]
{whereClause}";

                    using (var cmd = new SqlCommand(querySaldoSeminuevos, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoSeminuevos = Convert.ToDecimal(result);
                    }

                    var querySaldoSeminuevosOtras = $@"
SELECT ISNULL(SUM(Saldo), 0) AS Total
FROM [dbo].[UniFinSeminuevosOtras]
{whereClause}";

                    using (var cmd = new SqlCommand(querySaldoSeminuevosOtras, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            saldoSeminuevosOtras = Convert.ToDecimal(result);
                    }

                    //  CALCULAR DISPONIBLES
                    decimal disponibleNuevosPlanta = lcNuevosPlanta - saldoNuevosPlanta;
                    decimal disponibleNuevosOtras = lcNuevosOtras - saldoNuevosOtras;
                    decimal disponibleSeminuevos = lcSeminuevos - saldoSeminuevos;
                    decimal disponibleSeminuevosOtras = 0 - saldoSeminuevosOtras;  // CORREGIDO

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCreditoNuevosPlanta = lcNuevosPlanta,
                            lineaCreditoNuevosOtras = lcNuevosOtras,
                            lineaCreditoSeminuevos = lcSeminuevos,
                            lineaCreditoSeminuevosOtras = 0,
                            nuevosPlanta = saldoNuevosPlanta,
                            nuevosOtras = saldoNuevosOtras,
                            seminuevos = saldoSeminuevos,
                            seminuevosOtras = saldoSeminuevosOtras,
                            disponibleNuevosPlanta = disponibleNuevosPlanta,
                            disponibleNuevosOtras = disponibleNuevosOtras,
                            disponibleSeminuevos = disponibleSeminuevos,
                            disponibleSeminuevosOtras = disponibleSeminuevosOtras  // CORREGIDO
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        // ============================================
        // MENUDEO - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerMenudeoGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal entregadoCobrado = 0;
                    decimal entregadoNoCobrado = 0;
                    decimal cobradoNoEntregado = 0;
                    decimal noCobradoNoEntregado = 0;

                    var queryEntCob = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[MenudeoEntCob]";

                    using (var cmd = new SqlCommand(queryEntCob, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            entregadoCobrado = Convert.ToDecimal(result);
                    }

                    var queryEntNoCob = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[MenudeoEntNoCob]";

                    using (var cmd = new SqlCommand(queryEntNoCob, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            entregadoNoCobrado = Convert.ToDecimal(result);
                    }

                    var queryCobNoEnt = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[MenudeoCobNoEnt]";

                    using (var cmd = new SqlCommand(queryCobNoEnt, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            cobradoNoEntregado = Convert.ToDecimal(result);
                    }

                    var queryNoCobNoEnt = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[MenudeoNoCobNoEnt]";

                    using (var cmd = new SqlCommand(queryNoCobNoEnt, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            noCobradoNoEntregado = Convert.ToDecimal(result);
                    }

                    decimal total = entregadoCobrado + entregadoNoCobrado;
                    decimal sotTotal = total + cobradoNoEntregado;

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            entregadoCobrado = entregadoCobrado,
                            entregadoNoCobrado = entregadoNoCobrado,
                            total = total,
                            cobradoNoEntregado = cobradoNoEntregado,
                            sotTotal = sotTotal,
                            noCobradoNoEntregado = noCobradoNoEntregado
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // MENUDEO - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerMenudeo(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal entregadoCobrado = 0;
                    decimal entregadoNoCobrado = 0;
                    decimal cobradoNoEntregado = 0;
                    decimal noCobradoNoEntregado = 0;

                    if (string.IsNullOrEmpty(empresa) && string.IsNullOrEmpty(sucursal))
                    {
                        var queryEntCob = @"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoEntCob]";

                        using (var cmd = new SqlCommand(queryEntCob, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                entregadoCobrado = Convert.ToDecimal(result);
                        }

                        var queryEntNoCob = @"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoEntNoCob]";

                        using (var cmd = new SqlCommand(queryEntNoCob, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                entregadoNoCobrado = Convert.ToDecimal(result);
                        }

                        var queryCobNoEnt = @"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoCobNoEnt]";

                        using (var cmd = new SqlCommand(queryCobNoEnt, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                cobradoNoEntregado = Convert.ToDecimal(result);
                        }

                        var queryNoCobNoEnt = @"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoNoCobNoEnt]";

                        using (var cmd = new SqlCommand(queryNoCobNoEnt, conexion))
                        {
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                noCobradoNoEntregado = Convert.ToDecimal(result);
                        }
                    }
                    else
                    {
                        var whereClause = " WHERE 1=1";

                        if (!string.IsNullOrEmpty(empresa))
                        {
                            whereClause += @"
                AND UPPER(LTRIM(RTRIM(EMPRESA))) = 
                    UPPER(LTRIM(RTRIM(@empresa)))";
                        }

                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            whereClause += @"
                AND UPPER(LTRIM(RTRIM(AGENCIA))) = 
                    UPPER(LTRIM(RTRIM(@agencia)))";
                        }

                        var queryEntCob = $@"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoEntCob]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryEntCob, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                entregadoCobrado = Convert.ToDecimal(result);
                        }

                        var queryEntNoCob = $@"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoEntNoCob]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryEntNoCob, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                entregadoNoCobrado = Convert.ToDecimal(result);
                        }

                        var queryCobNoEnt = $@"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoCobNoEnt]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryCobNoEnt, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                cobradoNoEntregado = Convert.ToDecimal(result);
                        }

                        var queryNoCobNoEnt = $@"
            SELECT ISNULL(SUM(Saldo), 0) AS Total
            FROM [dbo].[MenudeoNoCobNoEnt]
            {whereClause}";

                        using (var cmd = new SqlCommand(queryNoCobNoEnt, conexion))
                        {
                            if (!string.IsNullOrEmpty(empresa))
                                cmd.Parameters.AddWithValue("@empresa", empresa);
                            if (!string.IsNullOrEmpty(sucursal))
                                cmd.Parameters.AddWithValue("@agencia", sucursal);

                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                noCobradoNoEntregado = Convert.ToDecimal(result);
                        }
                    }

                    decimal total = entregadoCobrado + entregadoNoCobrado;
                    decimal sotTotal = total + cobradoNoEntregado;

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            entregadoCobrado = entregadoCobrado,
                            entregadoNoCobrado = entregadoNoCobrado,
                            total = total,
                            cobradoNoEntregado = cobradoNoEntregado,
                            sotTotal = sotTotal,
                            noCobradoNoEntregado = noCobradoNoEntregado
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // DPP - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerDPPGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lcDPP = 0;
                    decimal dppNoCobrado = 0;      //  NUEVO
                    decimal dppCobrado = 0;        //  NUEVO

                    var queryLC = @"
        SELECT ISNULL(SUM(LCDPP), 0) AS Total
        FROM [dbo].[AGENCIAS]";

                    using (var cmd = new SqlCommand(queryLC, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcDPP = Convert.ToDecimal(result);
                    }

                    //  NUEVO: Saldo DPP No Cobrado
                    var queryNoCobrado = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[DPPNoCobrado]";

                    using (var cmd = new SqlCommand(queryNoCobrado, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            dppNoCobrado = Convert.ToDecimal(result);
                    }

                    //  NUEVO: Saldo DPP Cobrado
                    var queryCobrado = @"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[DPPCobrado]";

                    using (var cmd = new SqlCommand(queryCobrado, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            dppCobrado = Convert.ToDecimal(result);
                    }

                    decimal disponibleDpp = lcDPP - (dppNoCobrado + dppCobrado);  //  NUEVO

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCreditoDpp = lcDPP,
                            dppNoCobrado = dppNoCobrado,    //  CAMBIO (era 0)
                            dppCobrado = dppCobrado,        //  CAMBIO (era 0)
                            disponibleDpp = disponibleDpp   //  CAMBIO (era lcDPP)
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // DPP - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerDPP(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal lcDPP = 0;
                    decimal dppNoCobrado = 0;
                    decimal dppCobrado = 0;

                    string whereClause = " WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        whereClause += @"
            AND UPPER(LTRIM(RTRIM(EMPRESA))) = 
                UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        whereClause += @"
            AND UPPER(LTRIM(RTRIM(AGENCIA))) = 
                UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    var queryLC = $@"
        SELECT ISNULL(SUM(LCDPP), 0) AS Total
        FROM [dbo].[AGENCIAS]
        {whereClause}";

                    using (var cmd = new SqlCommand(queryLC, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            lcDPP = Convert.ToDecimal(result);
                    }

                    //  NUEVO: DPP No Cobrado filtrado
                    var queryNoCobrado = $@"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[DPPNoCobrado]
        {whereClause}";

                    using (var cmd = new SqlCommand(queryNoCobrado, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            dppNoCobrado = Convert.ToDecimal(result);
                    }

                    //  NUEVO: DPP Cobrado filtrado
                    var queryCobrado = $@"
        SELECT ISNULL(SUM(Saldo), 0) AS Total
        FROM [dbo].[DPPCobrado]
        {whereClause}";

                    using (var cmd = new SqlCommand(queryCobrado, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            dppCobrado = Convert.ToDecimal(result);
                    }

                    decimal disponibleDpp = lcDPP - (dppNoCobrado + dppCobrado);

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            lineaCreditoDpp = lcDPP,
                            dppNoCobrado = dppNoCobrado,
                            dppCobrado = dppCobrado,
                            disponibleDpp = disponibleDpp
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        //  NUEVO: EXPORTAR INVENTARIOS PROPIOS NUEVOS A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarInvPropiosNuevosExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
SELECT *
FROM [dbo].[InvPropiosNuevos]
WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
    AND UPPER(LTRIM(RTRIM(Empresa))) = 
        UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
    AND UPPER(LTRIM(RTRIM(Agencia))) = 
        UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Costo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Inventarios Propios Nuevos");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Costo"))
                                {
                                    var costoColumnIndex = dt.Columns["Costo"].Ordinal + 1;
                                    worksheet.Column(costoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "InventariosPropiosNuevos";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Inventarios Propios Nuevos: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        //  NUEVO: EXPORTAR INVENTARIOS PROPIOS SEMINUEVOS A EXCEL
        // ============================================
        [HttpGet]
        public ActionResult ExportarInvPropiosSeminuevosExcel(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    var query = @"
SELECT *
FROM [dbo].[InvPropiosSeminuevos]
WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        query += @"
    AND UPPER(LTRIM(RTRIM(Empresa))) = 
        UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += @"
    AND UPPER(LTRIM(RTRIM(Agencia))) = 
        UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    query += " ORDER BY Empresa, Agencia, Costo DESC";

                    using (var cmd = new SqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);

                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Inventarios Propios Seminuevos");
                                worksheet.Cell(1, 1).InsertTable(dt);

                                var headerRow = worksheet.Row(1);
                                headerRow.Style.Font.Bold = true;
                                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                                headerRow.Style.Font.FontColor = XLColor.White;
                                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                                worksheet.Columns().AdjustToContents();

                                if (dt.Columns.Contains("Costo"))
                                {
                                    var costoColumnIndex = dt.Columns["Costo"].Ordinal + 1;
                                    worksheet.Column(costoColumnIndex).Style.NumberFormat.Format = "$#,##0.00";
                                }

                                string nombreArchivo = "InventariosPropiosSeminuevos";
                                if (!string.IsNullOrEmpty(empresa))
                                    nombreArchivo += $"_{empresa}";
                                if (!string.IsNullOrEmpty(sucursal))
                                    nombreArchivo += $"_{sucursal}";
                                nombreArchivo += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                                using (var stream = new MemoryStream())
                                {
                                    workbook.SaveAs(stream);
                                    stream.Position = 0;

                                    return File(
                                        stream.ToArray(),
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                        nombreArchivo
                                    );
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exportando Inventarios Propios Seminuevos: {ex.Message}");
                TempData["Error"] = $"Error al exportar: {ex.Message}";
                return RedirectToAction("ReporteBI_PlanPiso");
            }
        }

        // ============================================
        //  NUEVO: INVENTARIOS PROPIOS - GLOBAL
        // ============================================
        [HttpGet]
        public JsonResult ObtenerInventariosPropiosGlobal()
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal costoNuevos = 0;
                    decimal costoSeminuevos = 0;

                    var queryNuevos = @"
SELECT ISNULL(SUM(Costo), 0) AS Total
FROM [dbo].[InvPropiosNuevos]";

                    using (var cmd = new SqlCommand(queryNuevos, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            costoNuevos = Convert.ToDecimal(result);
                    }

                    var querySeminuevos = @"
SELECT ISNULL(SUM(Costo), 0) AS Total
FROM [dbo].[InvPropiosSeminuevos]";

                    using (var cmd = new SqlCommand(querySeminuevos, conexion))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            costoSeminuevos = Convert.ToDecimal(result);
                    }

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            nuevos = costoNuevos,
                            seminuevos = costoSeminuevos
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        //  NUEVO: INVENTARIOS PROPIOS - FILTRADO
        // ============================================
        [HttpGet]
        public JsonResult ObtenerInventariosPropios(string empresa = null, string sucursal = null)
        {
            try
            {
                using (var conexion = new SqlConnection(connectionStringReportesBI))
                {
                    conexion.Open();

                    decimal costoNuevos = 0;
                    decimal costoSeminuevos = 0;

                    //  NORMALIZAR PARÁMETROS (convertir "" a null)
                    if (string.IsNullOrWhiteSpace(empresa)) empresa = null;
                    if (string.IsNullOrWhiteSpace(sucursal)) sucursal = null;

                    //  CONSTRUIR WHERE DINÁMICO
                    string whereClause = " WHERE 1=1";

                    if (!string.IsNullOrEmpty(empresa))
                    {
                        whereClause += " AND UPPER(LTRIM(RTRIM(EMPRESA))) = UPPER(LTRIM(RTRIM(@empresa)))";
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        whereClause += " AND UPPER(LTRIM(RTRIM(AGENCIA))) = UPPER(LTRIM(RTRIM(@agencia)))";
                    }

                    //  QUERY NUEVOS CON WHERE DINÁMICO
                    var queryNuevos = $@"
SELECT ISNULL(SUM(Costo), 0) AS Total
FROM [dbo].[InvPropiosNuevos]
{whereClause}";

                    using (var cmd = new SqlCommand(queryNuevos, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            costoNuevos = Convert.ToDecimal(result);
                    }

                    //  QUERY SEMINUEVOS CON WHERE DINÁMICO
                    var querySeminuevos = $@"
SELECT ISNULL(SUM(Costo), 0) AS Total
FROM [dbo].[InvPropiosSeminuevos]
{whereClause}";

                    using (var cmd = new SqlCommand(querySeminuevos, conexion))
                    {
                        if (!string.IsNullOrEmpty(empresa))
                            cmd.Parameters.AddWithValue("@empresa", empresa);
                        if (!string.IsNullOrEmpty(sucursal))
                            cmd.Parameters.AddWithValue("@agencia", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            costoSeminuevos = Convert.ToDecimal(result);
                    }

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            nuevos = costoNuevos,
                            seminuevos = costoSeminuevos
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = true,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // VISTA: COMPARATIVO VENTAS (NUEVA)
        // ============================================
        public ActionResult ReporteBI_ComparativoVentas()
        {
            return View();
        }

        // ============================================
        // KPIs VENTAS DIARIAS
        // ============================================
        public ActionResult ObtenerKPIsVentasDiarias(int ejercicio, int mes,
            string marca = null, string sucursal = null, string tipo = null)
        {
            try
            {
                using (var conn = new SqlConnection(connectionStringReportesBI))
                {
                    conn.Open();

                    int objAlden = 0;
                    int objMarca = 0;
                    int objMarcaNal = 0;

                    string sqlObjetivos;
                    SqlCommand cmdObjetivos;

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        sqlObjetivos = @"
                            SELECT ISNULL(o.ObjetivoAlden, 0),
                                   ISNULL(o.ObjetivoMarca, 0),
                                   ISNULL(o.ObjetivoMarcaNal, 0)
                            FROM [dbo].[AGENCIAS_OBJETIVOS] o
                            INNER JOIN [dbo].[AGENCIAS] a ON a.ID = o.ID
                            WHERE a.SUCURSAL_BD = @Sucursal
                              AND o.Ejercicio   = @Ejercicio
                              AND o.Periodo     = @Periodo";

                        cmdObjetivos = new SqlCommand(sqlObjetivos, conn);
                        cmdObjetivos.Parameters.AddWithValue("@Sucursal", sucursal);
                        cmdObjetivos.Parameters.AddWithValue("@Ejercicio", ejercicio);
                        cmdObjetivos.Parameters.AddWithValue("@Periodo", mes);
                    }
                    else if (!string.IsNullOrEmpty(marca))
                    {
                        sqlObjetivos = @"
                            SELECT ISNULL(SUM(o.ObjetivoAlden), 0),
                                   ISNULL(SUM(o.ObjetivoMarca), 0),
                                   ISNULL(SUM(o.ObjetivoMarcaNal), 0)
                            FROM [dbo].[AGENCIAS_OBJETIVOS] o
                            INNER JOIN [dbo].[AGENCIAS] a ON a.ID = o.ID
                            WHERE a.EMPRESA   = @Empresa
                              AND o.Ejercicio = @Ejercicio
                              AND o.Periodo   = @Periodo";

                        cmdObjetivos = new SqlCommand(sqlObjetivos, conn);
                        cmdObjetivos.Parameters.AddWithValue("@Empresa", marca);
                        cmdObjetivos.Parameters.AddWithValue("@Ejercicio", ejercicio);
                        cmdObjetivos.Parameters.AddWithValue("@Periodo", mes);
                    }
                    else
                    {
                        sqlObjetivos = @"
                            SELECT ISNULL(SUM(o.ObjetivoAlden), 0),
                                   ISNULL(SUM(o.ObjetivoMarca), 0),
                                   ISNULL(SUM(o.ObjetivoMarcaNal), 0)
                            FROM [dbo].[AGENCIAS_OBJETIVOS] o
                            WHERE o.Ejercicio = @Ejercicio
                              AND o.Periodo   = @Periodo";

                        cmdObjetivos = new SqlCommand(sqlObjetivos, conn);
                        cmdObjetivos.Parameters.AddWithValue("@Ejercicio", ejercicio);
                        cmdObjetivos.Parameters.AddWithValue("@Periodo", mes);
                    }

                    using (var rdrObj = cmdObjetivos.ExecuteReader())
                    {
                        if (rdrObj.Read())
                        {
                            objAlden = Convert.ToInt32(rdrObj[0]);
                            objMarca = Convert.ToInt32(rdrObj[1]);
                            objMarcaNal = Convert.ToInt32(rdrObj[2]);
                        }
                    }

                    string whereBase = @"
                        WHERE Tipo IN ('Facturación', 'Cancelación')
                          AND DMov IN ('CE Unidad','CE Usados','FEL Unidad','FEL Usados')
                          AND Area IN ('Nuevos','Seminuevos')";

                    if (!string.IsNullOrEmpty(marca))
                        whereBase += " AND Marca = @Marca";
                    if (!string.IsNullOrEmpty(sucursal))
                        whereBase += " AND Sucursal = @Sucursal";
                    if (!string.IsNullOrEmpty(tipo))
                    {
                        if (tipo == "NUE") whereBase += " AND Area = 'Nuevos'";
                        if (tipo == "SEM") whereBase += " AND Area = 'Seminuevos'";
                    }

                    DateTime hoy = DateTime.Now;
                    bool esMesActual = (ejercicio == hoy.Year && mes == hoy.Month);
                    int diaHoy = esMesActual ? hoy.Day : DateTime.DaysInMonth(ejercicio, mes);

                    string sqlActual = $@"
                        SELECT ISNULL(SUM(Conteo), 0)
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @Ejercicio
                          AND Periodo   = @Mes
                          AND Dia       <= @DiaHoy";

                    var cmdActual = new SqlCommand(sqlActual, conn);
                    cmdActual.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdActual.Parameters.AddWithValue("@Mes", mes);
                    cmdActual.Parameters.AddWithValue("@DiaHoy", diaHoy);
                    if (!string.IsNullOrEmpty(marca)) cmdActual.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdActual.Parameters.AddWithValue("@Sucursal", sucursal);

                    int unidadesMes = Convert.ToInt32(cmdActual.ExecuteScalar());

                    string sqlAnterior = $@"
                        SELECT ISNULL(SUM(Conteo), 0)
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @EjercicioAnt
                          AND Periodo   = @Mes
                          AND Dia       <= @DiaHoy";

                    var cmdAnterior = new SqlCommand(sqlAnterior, conn);
                    cmdAnterior.Parameters.AddWithValue("@EjercicioAnt", ejercicio - 1);
                    cmdAnterior.Parameters.AddWithValue("@Mes", mes);
                    cmdAnterior.Parameters.AddWithValue("@DiaHoy", diaHoy);
                    if (!string.IsNullOrEmpty(marca)) cmdAnterior.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdAnterior.Parameters.AddWithValue("@Sucursal", sucursal);

                    int unidadesAnioAnterior = Convert.ToInt32(cmdAnterior.ExecuteScalar());

                    string sqlMejorVenta = $@"
                        SELECT TOP 1 Dia, SUM(Conteo) AS TotalDia
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @Ejercicio
                          AND Periodo   = @Mes
                          AND Dia       <= @DiaHoy
                        GROUP BY Dia
                        ORDER BY TotalDia DESC";

                    var cmdMejorVenta = new SqlCommand(sqlMejorVenta, conn);
                    cmdMejorVenta.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdMejorVenta.Parameters.AddWithValue("@Mes", mes);
                    cmdMejorVenta.Parameters.AddWithValue("@DiaHoy", diaHoy);
                    if (!string.IsNullOrEmpty(marca)) cmdMejorVenta.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdMejorVenta.Parameters.AddWithValue("@Sucursal", sucursal);

                    int mejorDiaUnidades = 0;
                    int mejorDia = diaHoy;

                    using (var rdr = cmdMejorVenta.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            mejorDia = Convert.ToInt32(rdr["Dia"]);
                            mejorDiaUnidades = Convert.ToInt32(rdr["TotalDia"]);
                        }
                    }

                    double variacionPct = 0;
                    if (unidadesAnioAnterior != 0)
                        variacionPct = Math.Round(
                            ((double)(unidadesMes - unidadesAnioAnterior) / unidadesAnioAnterior) * 100, 1);

                    var resultado = new
                    {
                        UnidadesMes = unidadesMes,
                        UnidadesAnioAnterior = unidadesAnioAnterior,
                        VariacionPorcentual = variacionPct,
                        MejorDiaUnidades = mejorDiaUnidades,
                        MejorDiaFecha = $"{mejorDia:D2}/{mes:D2}/{ejercicio}",
                        ObjetivoAlden = objAlden,
                        ObjetivoMarca = objMarca,
                        ObjetivoMarcaNal = objMarcaNal
                    };

                    return Json(resultado, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // GRÁFICA: VENTAS DIARIAS ACUMULADAS
        // ============================================
        public ActionResult ObtenerVentasDiarias(int ejercicio, int mes,
            string marca = null, string sucursal = null, string tipo = null)
        {
            try
            {
                using (var conn = new SqlConnection(connectionStringReportesBI))
                {
                    conn.Open();

                    string whereBase = @"
                        WHERE Tipo IN ('Facturación', 'Cancelación')
                          AND DMov IN ('CE Unidad','CE Usados','FEL Unidad','FEL Usados')
                          AND Area IN ('Nuevos','Seminuevos')";

                    if (!string.IsNullOrEmpty(marca))
                        whereBase += " AND Marca = @Marca";
                    if (!string.IsNullOrEmpty(sucursal))
                        whereBase += " AND Sucursal = @Sucursal";
                    if (!string.IsNullOrEmpty(tipo))
                    {
                        if (tipo == "NUE") whereBase += " AND Area = 'Nuevos'";
                        if (tipo == "SEM") whereBase += " AND Area = 'Seminuevos'";
                    }

                    DateTime hoy = DateTime.Now;
                    bool esMesActual = (ejercicio == hoy.Year && mes == hoy.Month);
                    int diaHoy = esMesActual ? hoy.Day : DateTime.DaysInMonth(ejercicio, mes);

                    string sqlActual = $@"
                        SELECT Dia,
                               SUM(SUM(Conteo)) OVER (ORDER BY Dia ROWS UNBOUNDED PRECEDING) AS Acumulado
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @Ejercicio
                          AND Periodo   = @Mes
                        GROUP BY Dia
                        ORDER BY Dia";

                    var cmdActual = new SqlCommand(sqlActual, conn);
                    cmdActual.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdActual.Parameters.AddWithValue("@Mes", mes);
                    //  FIX: pasar marca y sucursal
                    if (!string.IsNullOrEmpty(marca)) cmdActual.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdActual.Parameters.AddWithValue("@Sucursal", sucursal);

                    var datosActual = new Dictionary<int, int>();
                    using (var reader = cmdActual.ExecuteReader())
                        while (reader.Read())
                            datosActual[Convert.ToInt32(reader[0])] = Convert.ToInt32(reader[1]);

                    string sqlAnterior = $@"
                        SELECT Dia,
                               SUM(SUM(Conteo)) OVER (ORDER BY Dia ROWS UNBOUNDED PRECEDING) AS Acumulado
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @EjercicioAnt
                          AND Periodo   = @Mes
                        GROUP BY Dia
                        ORDER BY Dia";

                    var cmdAnterior = new SqlCommand(sqlAnterior, conn);
                    cmdAnterior.Parameters.AddWithValue("@EjercicioAnt", ejercicio - 1);
                    cmdAnterior.Parameters.AddWithValue("@Mes", mes);
                    //  FIX: pasar marca y sucursal
                    if (!string.IsNullOrEmpty(marca)) cmdAnterior.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdAnterior.Parameters.AddWithValue("@Sucursal", sucursal);

                    var datosAnterior = new Dictionary<int, int>();
                    using (var reader = cmdAnterior.ExecuteReader())
                        while (reader.Read())
                            datosAnterior[Convert.ToInt32(reader[0])] = Convert.ToInt32(reader[1]);

                    var sb = new System.Text.StringBuilder();
                    sb.Append("[");

                    int ultimoAcumActual = 0;
                    int ultimoAcumAnterior = 0;

                    for (int dia = 1; dia <= diaHoy; dia++)
                    {
                        if (datosActual.ContainsKey(dia)) ultimoAcumActual = datosActual[dia];
                        if (datosAnterior.ContainsKey(dia)) ultimoAcumAnterior = datosAnterior[dia];

                        string act = ultimoAcumActual.ToString();
                        string ant = ultimoAcumAnterior > 0 ? ultimoAcumAnterior.ToString() : "null";

                        sb.Append($"{{\"Dia\":{dia},\"Actual\":{act},\"AnioAnterior\":{ant}}}");
                        if (dia < diaHoy) sb.Append(",");
                    }

                    sb.Append("]");
                    return Content(sb.ToString(), "application/json");
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ============================================
        // TABLA RESUMEN DIARIO — 10 columnas
        // ============================================
        public ActionResult ObtenerResumenDiario(int ejercicio, int mes,
            string marca = null, string sucursal = null, string tipo = null)
        {
            try
            {
                using (var conn = new SqlConnection(connectionStringReportesBI))
                {
                    conn.Open();

                    string whereBase = @"
                        WHERE Tipo IN ('Facturación', 'Cancelación')
                          AND DMov IN ('CE Unidad','CE Usados','FEL Unidad','FEL Usados')
                          AND Area IN ('Nuevos','Seminuevos')";

                    if (!string.IsNullOrEmpty(marca))
                        whereBase += " AND Marca = @Marca";
                    if (!string.IsNullOrEmpty(sucursal))
                        whereBase += " AND Sucursal = @Sucursal";
                    if (!string.IsNullOrEmpty(tipo))
                    {
                        if (tipo == "NUE") whereBase += " AND Area = 'Nuevos'";
                        if (tipo == "SEM") whereBase += " AND Area = 'Seminuevos'";
                    }

                    DateTime hoy = DateTime.Now;
                    bool esMesActual = (ejercicio == hoy.Year && mes == hoy.Month);
                    int diaHoy = esMesActual ? hoy.Day : DateTime.DaysInMonth(ejercicio, mes);

                    int mesAnt = mes == 1 ? 12 : mes - 1;
                    int anioAnt = mes == 1 ? ejercicio - 1 : ejercicio;

                    string sqlVentasActual = $@"
                        SELECT Dia, SUM(Conteo) AS Total
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @Ejercicio
                          AND Periodo   = @Mes
                        GROUP BY Dia
                        ORDER BY Dia";

                    var cmdVA = new SqlCommand(sqlVentasActual, conn);
                    cmdVA.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    cmdVA.Parameters.AddWithValue("@Mes", mes);
                    //  FIX: pasar marca y sucursal
                    if (!string.IsNullOrEmpty(marca)) cmdVA.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdVA.Parameters.AddWithValue("@Sucursal", sucursal);

                    var ventasActual = new Dictionary<int, int>();
                    using (var rdr = cmdVA.ExecuteReader())
                        while (rdr.Read())
                            ventasActual[Convert.ToInt32(rdr["Dia"])] = Convert.ToInt32(rdr["Total"]);

                    string sqlVentasAnioAnt = $@"
                        SELECT Dia, SUM(Conteo) AS Total
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @EjercicioAnt
                          AND Periodo   = @Mes
                        GROUP BY Dia
                        ORDER BY Dia";

                    var cmdVAA = new SqlCommand(sqlVentasAnioAnt, conn);
                    cmdVAA.Parameters.AddWithValue("@EjercicioAnt", ejercicio - 1);
                    cmdVAA.Parameters.AddWithValue("@Mes", mes);
                    //  FIX: pasar marca y sucursal
                    if (!string.IsNullOrEmpty(marca)) cmdVAA.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdVAA.Parameters.AddWithValue("@Sucursal", sucursal);

                    var ventasAnioAnt = new Dictionary<int, int>();
                    using (var rdr = cmdVAA.ExecuteReader())
                        while (rdr.Read())
                            ventasAnioAnt[Convert.ToInt32(rdr["Dia"])] = Convert.ToInt32(rdr["Total"]);

                    string sqlVentasMesAnt = $@"
                        SELECT Dia, SUM(Conteo) AS Total
                        FROM [dbo].[WEB_VentasCanc]
                        {whereBase}
                          AND Ejercicio = @AnioMesAnt
                          AND Periodo   = @MesAnt
                        GROUP BY Dia
                        ORDER BY Dia";

                    var cmdVMA = new SqlCommand(sqlVentasMesAnt, conn);
                    cmdVMA.Parameters.AddWithValue("@AnioMesAnt", anioAnt);
                    cmdVMA.Parameters.AddWithValue("@MesAnt", mesAnt);
                    //  FIX: pasar marca y sucursal
                    if (!string.IsNullOrEmpty(marca)) cmdVMA.Parameters.AddWithValue("@Marca", marca);
                    if (!string.IsNullOrEmpty(sucursal)) cmdVMA.Parameters.AddWithValue("@Sucursal", sucursal);

                    var ventasMesAnt = new Dictionary<int, int>();
                    using (var rdr = cmdVMA.ExecuteReader())
                        while (rdr.Read())
                            ventasMesAnt[Convert.ToInt32(rdr["Dia"])] = Convert.ToInt32(rdr["Total"]);

                    var resultado = new System.Text.StringBuilder();
                    resultado.Append("[");

                    int acumActual = 0;
                    int acumAnioAnt = 0;
                    int acumMesAnt = 0;

                    for (int dia = 1; dia <= diaHoy; dia++)
                    {
                        int diarioActual = ventasActual.ContainsKey(dia) ? ventasActual[dia] : 0;
                        int diarioAnioAnt = ventasAnioAnt.ContainsKey(dia) ? ventasAnioAnt[dia] : 0;
                        int diarioMesAnt = ventasMesAnt.ContainsKey(dia) ? ventasMesAnt[dia] : 0;

                        acumActual += diarioActual;
                        acumAnioAnt += diarioAnioAnt;
                        acumMesAnt += diarioMesAnt;

                        double varAcumAnioAnt = CalcularVariacion(acumActual, acumAnioAnt);
                        double varAcumMesAnt = CalcularVariacion(acumActual, acumMesAnt);
                        double varDiarioAnioAnt = CalcularVariacion(diarioActual, diarioAnioAnt);
                        double varDiarioMesAnt = CalcularVariacion(diarioActual, diarioMesAnt);

                        string fechaStr = $"{dia:D2}/{mes:D2}/{ejercicio}";
                        if (dia > 1) resultado.Append(",");

                        resultado.Append($@"{{
                            ""Fecha"":""{fechaStr}"",
                            ""UnidadesMesActual"":{acumActual},
                            ""UnidadesMesAnioAnterior"":{acumAnioAnt},
                            ""VarUnidadesMesAnio"":{varAcumAnioAnt},
                            ""UnidadesMesMesAnterior"":{acumMesAnt},
                            ""VarUnidadesMesMes"":{varAcumMesAnt},
                            ""UnidadesDiariasActual"":{diarioActual},
                            ""UnidadesDiariasAnioAnterior"":{diarioAnioAnt},
                            ""VarUnidadesDiariasAnio"":{varDiarioAnioAnt},
                            ""UnidadesDiariasMesAnterior"":{diarioMesAnt}
                        }}");
                    }

                    resultado.Append("]");
                    return Content(resultado.ToString(), "application/json");
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private static double CalcularVariacion(int actual, int anterior)
        {
            if (anterior != 0)
                return Math.Round(((double)(actual - anterior) / anterior) * 100, 0);

            if (actual > 0) return actual * 100.0;
            if (actual < 0) return actual * 100.0;
            return 0;
        }

    }
}


