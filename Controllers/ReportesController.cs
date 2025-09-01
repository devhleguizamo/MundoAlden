using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Data.SqlClient;

using VACASIS_ALDEN.Models;
using VACASIS_ALDEN.Logica;
using System.Diagnostics;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using OfficeOpenXml;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media.Media3D;
using System.Web;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using System.Collections;

namespace VACASIS_ALDEN.Controllers
{
    public class ReportesController : Controller
    {

        private static readonly string connectionString = @"Data Source=13.77.103.149,1441;Initial Catalog=AldenBI;User ID=sa;Password=z6b47*ukZqmHy";
        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";
        //private static readonly string connectionString = @"Data Source=10.100.10.5,1441;Initial Catalog=AldenBI;User ID=sa;Password=z6b47*ukZqmHy";


        // GET: Reportes
        public ActionResult ReporteConsejoD()
        {
            return View();
        }
        public ActionResult ReporteConsejoR()
        {
            return View();
        }

        public ActionResult REPORTES()
        {
            return View();
        }

        public ActionResult LapPC()
        {
            return View();
        }















        [HttpGet]
        public JsonResult ObtenerMarcas()
        {
            try
            {
                List<string> marcas = new List<string>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT Marca FROM EmpresasSucursal";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            marcas.Add(reader["Marca"].ToString());
                        }
                    }
                }

                return Json(marcas, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }





        [HttpGet]
        public JsonResult ObtenerSucursal(string marca)
        {
            try
            {
                List<dynamic> sucursales = new List<dynamic>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Usamos LIKE para mayor flexibilidad en la búsqueda
                    string query = "SELECT DISTINCT SucursalNombre FROM EmpresasSucursal WHERE Marca LIKE '%' + @Marca + '%'";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Marca", marca.Trim()); // Limpiamos espacios

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sucursales.Add(new
                            {
                                nombre = reader["SucursalNombre"].ToString()
                            });
                        }
                    }
                }

                return Json(sucursales, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }










        [HttpGet]
        public JsonResult ObtenerMeses()
        {
            try
            {
                List<string> meses = new List<string>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Mes FROM Meses WHERE Estatus = 'Activo'";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            meses.Add(reader["Mes"].ToString());
                        }
                    }
                }

                return Json(meses, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }







        [HttpGet]
        public JsonResult ResumenPcLap()
        {
            try
            {
                var resumen = new Dictionary<string, int>();
                DataTable resultTable = new DataTable();

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // 1) Cargar la tabla principal
                    string queryTabla = "SELECT * FROM dbo.RepInvPC ORDER BY UBICACION";
                    SqlCommand cmdTabla = new SqlCommand(queryTabla, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmdTabla);
                    adapter.Fill(resultTable);

                    // 2) Totales de PC y Laptop
                    string queryTotales = @"
                        SELECT TIPO, SUM(TOTAL) AS TOTAL FROM [dbo].[RepInvPC] GROUP BY TIPO;
                        SELECT SUM(TOTAL) AS TOTAL FROM [dbo].[RepInvPC];
                    ";

                    using (SqlCommand cmdTotales = new SqlCommand(queryTotales, connection))
                    using (SqlDataReader reader = cmdTotales.ExecuteReader())
                    {
                        // Primer resultado: totales por tipo
                        while (reader.Read())
                        {
                            string tipo = reader["TIPO"].ToString();
                            int total = Convert.ToInt32(reader["TOTAL"]);
                            resumen[$"total{tipo}"] = total;
                        }

                        // Segundo resultado: total general
                        if (reader.NextResult() && reader.Read())
                        {
                            resumen["totalInventario"] = Convert.ToInt32(reader["TOTAL"]);
                        }
                    }

                    // 3) Totales por estatus
                    string queryEstatus = @"
                        SELECT
                            ISNULL(SUM([ACTIVO/B.ESTADO]),0) AS ActivoBuenEstado,
                            ISNULL(SUM([ACTIVO/OBSOLETO]),0) AS ActivoObsoleto,
                            ISNULL(SUM([EXTRAVIO/ROBO]),0) AS Extraviado,
                            ISNULL(SUM([INACTIVO/B.ESTADO]),0) AS InactivoBuenEstado,
                            ISNULL(SUM([INACTIVO/OBSOLETO]),0) AS InactivoObsoleto
                        FROM [dbo].[RepInvPC]
                        WHERE UBICACION NOT IN ('Corporativo','Hyundai Lomas Verdes_PENDIENTE');
                    ";

                    using (SqlCommand cmdEstatus = new SqlCommand(queryEstatus, connection))
                    using (SqlDataReader readerEstatus = cmdEstatus.ExecuteReader())
                    {
                        if (readerEstatus.Read())
                        {
                            resumen["ActivoBuenEstado"] = Convert.ToInt32(readerEstatus["ActivoBuenEstado"]);
                            resumen["ActivoObsoleto"] = Convert.ToInt32(readerEstatus["ActivoObsoleto"]);
                            resumen["Extraviado"] = Convert.ToInt32(readerEstatus["Extraviado"]);
                            resumen["InactivoBuenEstado"] = Convert.ToInt32(readerEstatus["InactivoBuenEstado"]);
                            resumen["InactivoObsoleto"] = Convert.ToInt32(readerEstatus["InactivoObsoleto"]);
                        }
                    }
                }

                // Convertir DataTable a JSON
                var headers = resultTable.Columns.Cast<DataColumn>()
                                    .Select(x => x.ColumnName)
                                    .ToList();

                var rows = resultTable.Rows.Cast<DataRow>()
                                  .Select(row => headers.ToDictionary(
                                      header => header,
                                      header => row[header].ToString()
                                  ))
                                  .ToList();

                return Json(new
                {
                    headers = headers,
                    data = rows,
                    resumen = resumen
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }














        // Clase actualizada sin la propiedad Orden
        public class GastoResultado
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal UB { get; set; }
        }
        public class GastoResultadoSemi
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class GastoResultadoRefa
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class GastoResultadoServi
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class GastoResultadoHYP
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class GastoResultadoGEN
        {
            public string Categoria { get; set; }
            public decimal Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class UnidadesLinea
        {
            public string Linea { get; set; }
            public int Unidades { get; set; }
            public decimal UBU { get; set; }

        }
        public class UnidadesLineaCanal
        {
            public string Canal { get; set; }
            public int Unidades { get; set; }
            public decimal UBU { get; set; }

        }
        public class UnidadesLineaIncentivos
        {
            public string Canal { get; set; }
            public int Presupuesto { get; set; }
            public decimal Real { get; set; }
        }
        public class UnidadesLineaSeguros
        {
            public string Categoria { get; set; }
            public int Venta { get; set; }
            public decimal UB { get; set; }
        }




        public class seminuevos
        {
            public string Mezcla { get; set; }
            public int Unidades { get; set; }
            public decimal UBU { get; set; }
        }
        public class seminuevosacumulado
        {
            public string Categoria { get; set; }
            public int Monto { get; set; }
            public decimal UB { get; set; }
        }
        public class seminuevosacumulado_1
        {
            public string Categoria { get; set; }
            public int Venta { get; set; }
            public decimal UB { get; set; }
        }





        public class refacciones
        {
            public string Categoria { get; set; }
            public int Venta { get; set; }
            public decimal UB { get; set; }
        }




        public class Servicio
        {
            public string Categoria { get; set; }
            public int Venta { get; set; }
            public decimal UB { get; set; }
        }


        public class HYP
        {
            public string Categoria { get; set; }
            public int Venta { get; set; }
            public decimal UB { get; set; }
        }

        //  ========= UTILIDAD DE LA OPERACION ==========

        [HttpGet]
        public JsonResult uti1(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult uti2(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult uti3(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult otrosgastos(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult otrosgastosacu(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult otrosgastosante(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }





        //  ========= UTILIDAD ANTES DE IMPUESTO ==========

        [HttpGet]
        public JsonResult costouti(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult costoutiacu(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult costoutiante(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }





        //  ========= UTILIDAD NETA ==========

        [HttpGet]
        public JsonResult impuestos1(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult impuestos2(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult impuestos3(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        [HttpGet]
        public JsonResult acunuevos(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT TOP 1 Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrEmpty(marca))
                    {
                        query += " AND Marca = @Marca";
                        parameters.Add(new SqlParameter("@Marca", marca));
                    }

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        query += " AND Agencia = @Sucursal";
                        parameters.Add(new SqlParameter("@Sucursal", sucursal));
                    }

                    if (!string.IsNullOrEmpty(mes))
                    {
                        query += " AND Mes = @Mes";
                        parameters.Add(new SqlParameter("@Mes", mes));
                    }

                    query += @"
                GROUP BY Línea 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    foreach (var param in parameters)
                        command.Parameters.Add(param);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultados.Add(new UnidadesLinea
                            {
                                Linea = reader["Línea"].ToString(),
                                Unidades = Convert.ToInt32(reader["Unidades"]),
                                UBU = Convert.ToDecimal(reader["UBU"])
                            });
                        }
                    }
                }

                return Json(resultados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult tablaresumen(string marca, string sucursal, int mes)
        {
            var lista = new List<Dictionary<string, object>>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // === Consulta dinámica a la vista RESUMEN ===
                string query = @"SELECT * FROM RESUMEN WHERE 1=1";

                if (!string.IsNullOrEmpty(marca))
                    query += " AND MARCA = @Marca";

                if (!string.IsNullOrEmpty(sucursal))
                    query += " AND AGENCIA = @Sucursal";

                if (mes > 0)
                    query += " AND MES = @Mes"; // Asegúrate que en RESUMEN exista una col Mes (o ajustamos el filtro)

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(marca))
                        cmd.Parameters.AddWithValue("@Marca", marca);

                    if (!string.IsNullOrEmpty(sucursal))
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                    if (mes > 0)
                        cmd.Parameters.AddWithValue("@Mes", mes);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();

                            // Convertir cada columna en clave-valor dinámico
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }

                            lista.Add(row);
                        }
                    }
                }
            }

            // Devuelve un JSON como lo espera tu JS
            return Json(lista, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult ObtenerMultiplesReportes(string marca = null, string sucursal = null, string mes = null, string[] modulos = null)
        {
            var resultado = new Dictionary<string, object>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();


                    // ======================== VEHICULOS NUEVOS ==============================

                    // ====== 1. Unidades por Línea ======
                    if (modulos == null || modulos.Contains("unidades"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Línea
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Línea, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Línea;";

                        cmd1.CommandText = query1;

                        var lista = new List<UnidadesLinea>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLinea
                                {
                                    Linea = reader["Línea"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["unidades"] = lista;
                    }

                    // ====== 2. Unidades por Línea Acumulado ======
                    if (modulos == null || modulos.Contains("mezcla"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Línea
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Línea, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Línea;";

                        cmd1.CommandText = query1;

                        var lista = new List<UnidadesLinea>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLinea
                                {
                                    Linea = reader["Línea"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["mezcla"] = lista;
                    }

                    // ====== 3. Unidades por Línea Mes Año Anterior ======
                    if (modulos == null || modulos.Contains("anterior"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Línea
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }

                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Línea, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Línea;";

                        cmd1.CommandText = query1;

                        var lista = new List<UnidadesLinea>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLinea
                                {
                                    Linea = reader["Línea"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["anterior"] = lista;
                    }

                    // ====== 4. Canal Bruta ======
                    if (modulos == null || modulos.Contains("canalbruta"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Canal, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_2_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Canal
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Canal, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Canal;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaCanal>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaCanal
                                {
                                    Canal = reader["Canal"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["canalbruta"] = lista;
                    }

                    // ====== 5. Canal Acumulado ======
                    if (modulos == null || modulos.Contains("canalacumulado"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Canal, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_2_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Canal
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Canal, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Canal;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaCanal>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaCanal
                                {
                                    Canal = reader["Canal"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["canalacumulado"] = lista;
                    }

                    // ====== 6. Canal Año Anterior ======
                    if (modulos == null || modulos.Contains("canalanterior"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Canal, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_2_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO - CORREGIDO
                        int año = DateTime.Now.Year - 1;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Canal
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Canal, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Canal;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaCanal>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaCanal
                                {
                                    Canal = reader["Canal"].ToString(),
                                    Unidades = Convert.ToInt32(reader["Unidades"]),
                                    UBU = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["canalanterior"] = lista;
                    }

                    // ====== 7. Incentivos ======
                    if (modulos == null || modulos.Contains("incentivos"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Incentivos, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_3_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Incentivos
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_3_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Incentivos, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Incentivos;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaIncentivos>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaIncentivos
                                {
                                    Canal = reader["Incentivos"].ToString(),
                                    Presupuesto = Convert.ToInt32(reader["Unidades"]),
                                    Real = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["incentivos"] = lista;
                    }

                    // ====== 8. Incentivos Acumulado ======
                    if (modulos == null || modulos.Contains("incentivosacumulados"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Incentivos, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_3_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Incentivos
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_3_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Incentivos, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Incentivos;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaIncentivos>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaIncentivos
                                {
                                    Canal = reader["Incentivos"].ToString(),
                                    Presupuesto = Convert.ToInt32(reader["Unidades"]),
                                    Real = Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["incentivosacumulados"] = lista;
                    }

                    // ====== 9. Incentivos Año Anterior ======
                    if (modulos == null || modulos.Contains("incentivosanterior"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Incentivos, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU, 0 AS Orden
                                FROM [dbo].[Nuevos_3_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year - 1;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Incentivos
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', SUM(Unidades), SUM(UBU), 1
                            FROM [dbo].[Nuevos_3_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Incentivos, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Incentivos;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaIncentivos>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaIncentivos
                                {
                                    Canal = reader["Incentivos"].ToString(),
                                    Presupuesto = reader["Unidades"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Unidades"]),
                                    Real = reader["UBU"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["incentivosanterior"] = lista;
                    }

                    // ====== 10. Seguros ======
                    if (modulos == null || modulos.Contains("seguros"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS VTA, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Nuevos_4_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Nuevos_4_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Categoria, VTA, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaSeguros>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaSeguros
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = Convert.ToInt32(reader["VTA"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["seguros"] = lista;
                    }

                    // ====== 11. Seguros Acumulados ======
                    if (modulos == null || modulos.Contains("segurosacumulados"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS VTA, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Nuevos_4_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Nuevos_4_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes <= @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Categoria, VTA, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaSeguros>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaSeguros
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = Convert.ToInt32(reader["VTA"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["segurosacumulados"] = lista;
                    }

                    // ====== 12. Seguros Año Anterior ======
                    if (modulos == null || modulos.Contains("segurosanterior"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS VTA, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Nuevos_4_1]
                                WHERE 1=1";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year - 1;
                        query += " AND Año = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Nuevos_4_1]
                            WHERE 1=1";

                        // Reaplicamos mismos filtros para la parte del UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND Mes = @Mes";
                        }
                        query += " AND Año = @Año";

                        query += @"
                            )
                            SELECT Categoria, VTA, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd.CommandText = query;

                        var lista = new List<UnidadesLineaSeguros>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new UnidadesLineaSeguros
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = Convert.ToInt32(reader["VTA"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["segurosanterior"] = lista;
                    }



                    // ====== 13. Gastos VARIABLES ======
                    if (modulos == null || modulos.Contains("gastos"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO ACTUAL
                        int año = DateTime.Now.Year;
                        query += " AND DEjercicio = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Orden, Categoria

                            UNION ALL

                            SELECT 999, 'SubTotal',
                                   SUM(ISNULL(Importe,0)),
                                   SUM(ISNULL(UB,0))
                            FROM [dbo].[Nuevos_5_1]
                            WHERE Tipo = 'VARIABLES'";

                        // Reaplicamos filtros para el UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo = @Mes";
                        }
                        query += " AND DEjercicio = @Año";

                        query += @"
                            )
                            SELECT Categoria, Presupuesto, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = reader["Presupuesto"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastos"] = lista;
                    }

                    // ====== 14. Gastos CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastos_1"))
                    {
                        string query = @"
                            WITH Datos AS (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo = @Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO ACTUAL
                        int año = DateTime.Now.Year;
                        query += " AND DEjercicio = @Año";
                        cmd.Parameters.AddWithValue("@Año", año);

                        query += @"
                            GROUP BY Orden, Categoria

                            UNION ALL

                            SELECT 999, 'SubTotal',
                                   SUM(ISNULL(Importe,0)),
                                   SUM(ISNULL(UB,0))
                            FROM [dbo].[Nuevos_5_1]
                            WHERE Tipo = 'CONTROLABLES'";

                        // Reaplicamos filtros para el UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo = @Mes";
                        }
                        query += " AND DEjercicio = @Año";

                        query += @"
                            )
                            SELECT Categoria, Presupuesto, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = reader["Presupuesto"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastos_1"] = lista;
                    }

                    // ====== 15. Gastos OTROS ======
                    if (modulos == null || modulos.Contains("gastos_2"))
                    {
                        string query = @"
                            DECLARE @Año INT = @ParamAño;

                            WITH Variables AS (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " AND DEjercicio=@Año GROUP BY Orden, Categoria ),";

                        // Controlables
                        query += @"
                            Controlables AS (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        if (!string.IsNullOrEmpty(marca)) query += " AND Marca=@Marca";
                        if (!string.IsNullOrEmpty(sucursal)) query += " AND Agencia=@Sucursal";
                        if (!string.IsNullOrEmpty(mes)) query += " AND DPeriodo=@Mes";
                        query += " AND DEjercicio=@Año GROUP BY Orden, Categoria ),";

                        // Otros
                        query += @"
                            Otros AS (
                                SELECT Orden, ISNULL(Categoria,'SIN CATEGORIA') AS Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'OTROS'";

                        if (!string.IsNullOrEmpty(marca)) query += " AND Marca=@Marca";
                        if (!string.IsNullOrEmpty(sucursal)) query += " AND Agencia=@Sucursal";
                        if (!string.IsNullOrEmpty(mes)) query += " AND DPeriodo=@Mes";
                        query += " AND DEjercicio=@Año GROUP BY Orden, Categoria ),";

                        // Total General
                        query += @"
                            TotalGeneral AS (
                                SELECT 'TOTAL' AS Categoria,
                                       SUM(Presupuesto) AS Presupuesto,
                                       SUM(UB) AS UB
                                FROM (
                                    SELECT Presupuesto, UB FROM Variables
                                    UNION ALL
                                    SELECT Presupuesto, UB FROM Controlables
                                    UNION ALL
                                    SELECT Presupuesto, UB FROM Otros
                                ) t
                            )
                            SELECT Categoria, Presupuesto, UB
                            FROM Otros
                            UNION ALL
                            SELECT Categoria, Presupuesto, UB
                            FROM TotalGeneral
                            ORDER BY Categoria;
                            ";

                        // Agregamos los parámetros
                        int año = DateTime.Now.Year;
                        cmd.Parameters.AddWithValue("@ParamAño", año);

                        var lista = new List<GastoResultado>();
                        cmd.CommandText = query;
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }

                        resultado["gastos_2"] = lista;
                    }



                    // ====== 16. Gastos Acumulados VARIABLES ======
                    if (modulos == null || modulos.Contains("gastosacumulados"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosacumulados"] = lista;
                    }

                    // ====== 17. Gastos Acumulados CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastosacumulados_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosacumulados_1"] = lista;
                    }

                    // ====== 18. Gastos Acumulados OTROS ======
                    if (modulos == null || modulos.Contains("gastosacumulados_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosacumulados_2"] = lista;
                    }


                    // ====== 19. Gastos Año Anterior VARIABLES ======
                    if (modulos == null || modulos.Contains("gastosanterior"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosanterior"] = lista;
                    }

                    // ====== 20. Gastos Año Anterior CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastosanterior_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosanterior_1"] = lista;
                    }

                    // ====== 21. Gastos Año Anterior OTROS ======
                    if (modulos == null || modulos.Contains("gastosanterior_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Nuevos_5_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultado>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    UB = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosanterior_2"] = lista;
                    }






                    // ======================== SEMINUEVOS ==============================

                    // ====== 22. Mezcla Seminuevos ======
                    if (modulos == null || modulos.Contains("mezclasemi"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Mezcla, 
                                       ISNULL(SUM(Unidades),0) AS Unidades, 
                                       ISNULL(SUM(UBU),0) AS UBU, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Mezcla
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Unidades),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Seminuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Mezcla, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Mezcla;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevos>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevos
                                {
                                    Mezcla = reader["Mezcla"].ToString(),
                                    Unidades = reader["Unidades"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Unidades"]),
                                    UBU = reader["UBU"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["mezclasemi"] = lista;
                    }

                    // ====== 23. Mezcla Seminuevos Acumulado ======
                    if (modulos == null || modulos.Contains("mezclasemiacu"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Mezcla, 
                                       ISNULL(SUM(Unidades),0) AS Unidades, 
                                       ISNULL(SUM(UBU),0) AS UBU, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Mezcla
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Unidades),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Seminuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Mezcla, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Mezcla;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevos>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevos
                                {
                                    Mezcla = reader["Mezcla"].ToString(),
                                    Unidades = reader["Unidades"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Unidades"]),
                                    UBU = reader["UBU"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["mezclasemiacu"] = lista;
                    }

                    // ====== 24. Mezcla Seminuevos Anterior ======
                    if (modulos == null || modulos.Contains("mezclasemiante"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Mezcla, 
                                       ISNULL(SUM(Unidades),0) AS Unidades, 
                                       ISNULL(SUM(UBU),0) AS UBU, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Mezcla
                            HAVING SUM(Unidades) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Unidades),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Seminuevos_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Mezcla, Unidades, UBU
                            FROM Datos
                            ORDER BY Orden, Mezcla;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevos>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevos
                                {
                                    Mezcla = reader["Mezcla"].ToString(),
                                    Unidades = reader["Unidades"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Unidades"]),
                                    UBU = reader["UBU"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UBU"])
                                });
                            }
                        }
                        resultado["mezclasemiante"] = lista;
                    }

                    // ====== 25. Seguros y Servicios Seminuevos ======
                    if (modulos == null || modulos.Contains("segurosemi"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS Monto, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_2_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Seminuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Monto, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevosacumulado>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevosacumulado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Monto = reader["Monto"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Monto"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["segurosemi"] = lista;
                    }

                    // ====== 26. Seguros y Servicios Seminuevos Acumulado ======
                    if (modulos == null || modulos.Contains("segurosemiacu"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS Monto, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_2_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Seminuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Monto, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevosacumulado>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevosacumulado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Monto = reader["Monto"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Monto"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["segurosemiacu"] = lista;
                    }

                    // ====== 27. Seguros y Servicios Seminuevos Acumulado Anterior ======
                    if (modulos == null || modulos.Contains("segurosemiante"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Vta),0) AS Monto, 
                                       ISNULL(SUM(UB),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Seminuevos_2_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Vta) + SUM(UB) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Vta),0), 
                                   ISNULL(SUM(UB),0), 
                                   1
                            FROM [dbo].[Seminuevos_2_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Sucursal = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Monto, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<seminuevosacumulado>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new seminuevosacumulado
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Monto = reader["Monto"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Monto"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["segurosemiante"] = lista;
                    }


                    // ====== 28. Gastos SemiNuevos VARIABLES ======
                    if (modulos == null || modulos.Contains("gastossemi"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemi"] = lista;
                    }

                    // ====== 29. Gastos SemiNuevos CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastossemi_1"))
                    {
                        string query = @"
                        SELECT Categoria, Presupuesto, UB
                        FROM (
                            SELECT Orden, Categoria,
                                   SUM(ISNULL(Importe,0)) AS Presupuesto,
                                   SUM(ISNULL(UB,0)) AS UB
                            FROM [dbo].[Seminuevos_3_1]
                            WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemi_1"] = lista;
                    }

                    // ====== 30. Gastos SemiNuevos OTROS ======
                    if (modulos == null || modulos.Contains("gastossemi_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemi_2"] = lista;
                    }

                    // ====== 31. Gastos Acumulados SemiNuevos VARIABLES ======
                    if (modulos == null || modulos.Contains("gastossemiacu"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiacu"] = lista;
                    }

                    // ====== 32. Gastos Acumulados SemiNuevos CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastossemiacu_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiacu_1"] = lista;
                    }

                    // ====== 33. Gastos Acumulados SemiNuevos OTROS ======
                    if (modulos == null || modulos.Contains("gastossemiacu_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiacu_2"] = lista;
                    }

                    // ====== 34. Gastos Año Anterior SemiNuevos VARIABLES ======
                    if (modulos == null || modulos.Contains("gastossemiante"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiante"] = lista;
                    }

                    // ====== 35. Gastos Año Anterior SemiNuevos CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastossemiante_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiante_1"] = lista;
                    }

                    // ====== 36. Gastos Año Anterior SemiNuevos OTROS ======
                    if (modulos == null || modulos.Contains("gastossemiante_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Seminuevos_3_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoSemi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoSemi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastossemiante_2"] = lista;
                    }






                    // ========================== REFACCIONES ==============================
                    // ====== 37. Mezcla Refacciones ======
                    if (modulos == null || modulos.Contains("mezclarefa"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Refacciones_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO ANTERIOR
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Refacciones_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<refacciones>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new refacciones
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclarefa"] = lista;
                    }

                    // ====== 38. Mezcla Seminuevos Acumulado ======
                    if (modulos == null || modulos.Contains("mezclarefaacu"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Refacciones_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO ANTERIOR
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Refacciones_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<refacciones>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new refacciones
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclarefaacu"] = lista;
                    }

                    // ====== 39. Mezcla Seminuevos Anterior ======
                    if (modulos == null || modulos.Contains("mezclarefaante"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Refacciones_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO ANTERIOR
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Refacciones_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<refacciones>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new refacciones
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclarefaante"] = lista;
                    }



                    // ====== 40. Gastos Refacciones VARIABLES ======
                    if (modulos == null || modulos.Contains("gastosrefa"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefa"] = lista;
                    }

                    // ====== 41. Gastos Refacciones CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastosrefa_1"))
                    {
                        string query = @"
                        SELECT Categoria, Presupuesto, UB
                        FROM (
                            SELECT Orden, Categoria,
                                   SUM(ISNULL(Importe,0)) AS Presupuesto,
                                   SUM(ISNULL(UB,0)) AS UB
                            FROM [dbo].[Refacciones_2_1]
                            WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefa_1"] = lista;
                    }

                    // ====== 42. Gastos Refacciones OTROS ======
                    if (modulos == null || modulos.Contains("gastosrefa_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefa_2"] = lista;
                    }

                    // ====== 43. Gastos Acumulados Refacciones VARIABLES ======
                    if (modulos == null || modulos.Contains("gastosrefaacu"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaacu"] = lista;
                    }

                    // ====== 44. Gastos Acumulados Refacciones CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastosrefaacu_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaacu_1"] = lista;
                    }

                    // ====== 45. Gastos Acumulados Refacciones OTROS ======
                    if (modulos == null || modulos.Contains("gastosrefaacu_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaacu_2"] = lista;
                    }

                    // ====== 46. Gastos Año Anterior Refacciones VARIABLES ======
                    if (modulos == null || modulos.Contains("gastosrefaante"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaante"] = lista;
                    }

                    // ====== 47. Gastos Año Anterior Refacciones CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastosrefaante_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaante_1"] = lista;
                    }

                    // ====== 48. Gastos Año Anterior Refacciones OTROS ======
                    if (modulos == null || modulos.Contains("gastosrefaante_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Refacciones_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoRefa>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoRefa
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastosrefaante_2"] = lista;
                    }






                    // ========================== SERVICIO ==============================
                    // ====== 49. Mezcla Servicio ======
                    if (modulos == null || modulos.Contains("mezclaserv"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Servicio_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Servicio_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<Servicio>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Servicio
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclaserv"] = lista;
                    }

                    // ====== 50. Mezcla Servicio Acumulado ======
                    if (modulos == null || modulos.Contains("mezclaservacu"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Servicio_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Servicio_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<Servicio>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Servicio
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclaservacu"] = lista;
                    }

                    // ====== 51. Mezcla Servicio Anterior ======
                    if (modulos == null || modulos.Contains("mezclaserviante"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[Servicio_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[Servicio_1_1]
                            WHERE 1=1";

                        // Reaplicamos filtros para UNION ALL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<Servicio>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Servicio
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclaserviante"] = lista;
                    }



                    // ====== 52. Gastos Servicio VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoservi"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoservi"] = lista;
                    }

                    // ====== 53. Gastos Servicio CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoservi_1"))
                    {
                        string query = @"
                        SELECT Categoria, Presupuesto, UB
                        FROM (
                            SELECT Orden, Categoria,
                                   SUM(ISNULL(Importe,0)) AS Presupuesto,
                                   SUM(ISNULL(UB,0)) AS UB
                            FROM [dbo].[Servicio_2_1]
                            WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoservi_1"] = lista;
                    }

                    // ====== 54. Gastos Servicio OTROS ======
                    if (modulos == null || modulos.Contains("gastoservi_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]

                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoservi_2"] = lista;
                    }

                    // ====== 55. Gastos Acumulados Servicio VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoserviacu"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviacu"] = lista;
                    }

                    // ====== 56. Gastos Acumulados Servicio CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoserviacu_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviacu_1"] = lista;
                    }

                    // ====== 57. Gastos Acumulados Servicio OTROS ======
                    if (modulos == null || modulos.Contains("gastoserviacu_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviacu_2"] = lista;
                    }

                    // ====== 58. Gastos Año Anterior Servicio VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoserviante"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviante"] = lista;
                    }

                    // ====== 59. Gastos Año Anterior Servicio CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoserviante_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviante_1"] = lista;
                    }

                    // ====== 60. Gastos Año Anterior Servicio OTROS ======
                    if (modulos == null || modulos.Contains("gastoserviante_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[Servicio_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoServi>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoServi
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoserviante_2"] = lista;
                    }






                    // ========================== HYP ==============================
                    // ====== 61. Mezcla HYP ======
                    if (modulos == null || modulos.Contains("mezclahp"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[ServicioHYP_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO (año actual - 1)
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[ServicioHYP_1_1]
                            WHERE 1=1";

                        // Reaplicamos los filtros para la fila TOTAL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<HYP>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new HYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclahp"] = lista;
                    }

                    // ====== 62. Mezcla HYP Acumulado ======
                    if (modulos == null || modulos.Contains("mezclahpacu"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[ServicioHYP_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes <= @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO (año actual - 1)
                        int año = DateTime.Now.Year;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[ServicioHYP_1_1]
                            WHERE 1=1";

                        // Reaplicamos los filtros para la fila TOTAL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año <= @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<HYP>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new HYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclahpacu"] = lista;
                    }

                    // ====== 63. Mezcla HYP Anterior ======
                    if (modulos == null || modulos.Contains("mezclahpante"))
                    {
                        string query1 = @"
                            WITH Datos AS (
                                SELECT Categoria, 
                                       ISNULL(SUM(Utilidad_Bruta),0) AS Venta, 
                                       ISNULL(SUM(UBU),0) AS UB, 
                                       0 AS Orden
                                FROM [dbo].[ServicioHYP_1_1]
                                WHERE 1=1";

                        var cmd1 = new SqlCommand();
                        cmd1.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                            cmd1.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                            cmd1.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                            cmd1.Parameters.AddWithValue("@Mes", mes);
                        }

                        // FILTRO PARA AÑO (año actual - 1)
                        int año = DateTime.Now.Year - 1;
                        query1 += " AND Año = @Año";
                        cmd1.Parameters.AddWithValue("@Año", año);

                        query1 += @"
                            GROUP BY Categoria
                            HAVING SUM(Utilidad_Bruta) + SUM(UBU) <> 0

                            UNION ALL

                            SELECT 'TOTAL', 
                                   ISNULL(SUM(Utilidad_Bruta),0), 
                                   ISNULL(SUM(UBU),0), 
                                   1
                            FROM [dbo].[ServicioHYP_1_1]
                            WHERE 1=1";

                        // Reaplicamos los filtros para la fila TOTAL
                        if (!string.IsNullOrEmpty(marca))
                        {
                            query1 += " AND Marca = @Marca";
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query1 += " AND Agencia = @Sucursal";
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query1 += " AND Mes = @Mes";
                        }
                        query1 += " AND Año = @Año";

                        query1 += @"
                            )
                            SELECT Categoria, Venta, UB
                            FROM Datos
                            ORDER BY Orden, Categoria;";

                        cmd1.CommandText = query1;

                        var lista = new List<HYP>();
                        using (var reader = cmd1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new HYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Venta = reader["Venta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Venta"]),
                                    UB = reader["UB"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["mezclahpante"] = lista;
                    }





                    // ====== 64. Gastos HYP VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoshp"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshp"] = lista;
                    }

                    // ====== 65. Gastos HYP CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoshp_1"))
                    {
                        string query = @"
                        SELECT Categoria, Presupuesto, UB
                        FROM (
                            SELECT Orden, Categoria,
                                   SUM(ISNULL(Importe,0)) AS Presupuesto,
                                   SUM(ISNULL(UB,0)) AS UB
                            FROM [dbo].[ServicioHYP_2_1]
                            WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshp_1"] = lista;
                    }

                    // ====== 66. Gastos HYP OTROS ======
                    if (modulos == null || modulos.Contains("gastoshp_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]

                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshp_2"] = lista;
                    }

                    // ====== 67. Gastos Acumulados HYP VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoshpacu"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpacu"] = lista;
                    }

                    // ====== 68. Gastos Acumulados HYP CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoshpacu_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpacu_1"] = lista;
                    }

                    // ====== 69. Gastos Acumulados HYP OTROS ======
                    if (modulos == null || modulos.Contains("gastoshpacu_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpacu_2"] = lista;
                    }

                    // ====== 70. Gastos Año Anterior HYP VARIABLES ======
                    if (modulos == null || modulos.Contains("gastoshpante"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpante"] = lista;
                    }

                    // ====== 71. Gastos Año Anterior HYP CONTROLABLES ======
                    if (modulos == null || modulos.Contains("gastoshpante_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpante_1"] = lista;
                    }

                    // ====== 72. Gastos Año Anterior HYP OTROS ======
                    if (modulos == null || modulos.Contains("gastoshpante_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[ServicioHYP_2_1]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoHYP>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoHYP
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["gastoshpante_2"] = lista;
                    }





                    // ========================== GENERAL ==============================
                    // ====== 73. Gastos Generales VARIABLES ======
                    if (modulos == null || modulos.Contains("general"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["general"] = lista;
                    }

                    // ====== 74. Gastos Generales CONTROLABLES ======
                    if (modulos == null || modulos.Contains("general_1"))
                    {
                        string query = @"
                        SELECT Categoria, Presupuesto, UB
                        FROM (
                            SELECT Orden, Categoria,
                                   SUM(ISNULL(Importe,0)) AS Presupuesto,
                                   SUM(ISNULL(UB,0)) AS UB
                            FROM [dbo].[GastosGenerales]
                            WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["general_1"] = lista;
                    }

                    // ====== 75. Gastos Generales OTROS ======
                    if (modulos == null || modulos.Contains("general_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]

                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["general_2"] = lista;
                    }

                    // ====== 76. Gastos Acumulados Generales VARIABLES ======
                    if (modulos == null || modulos.Contains("generalacumulado"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalacumulado"] = lista;
                    }

                    // ====== 77. Gastos Acumulados Generales CONTROLABLES ======
                    if (modulos == null || modulos.Contains("generalacumulado_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalacumulado_1"] = lista;
                    }

                    // ====== 78. Gastos Acumulados Generales OTROS ======
                    if (modulos == null || modulos.Contains("generalacumulado_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalacumulado_2"] = lista;
                    }

                    // ====== 79. Gastos Año Anterior Generales VARIABLES ======
                    if (modulos == null || modulos.Contains("generalanterior"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'VARIABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalanterior"] = lista;
                    }

                    // ====== 80. Gastos Año Anterior Generales CONTROLABLES ======
                    if (modulos == null || modulos.Contains("generalanterior_1"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'CONTROLABLES'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalanterior_1"] = lista;
                    }

                    // ====== 81. Gastos Año Anterior Generales OTROS ======
                    if (modulos == null || modulos.Contains("generalanterior_2"))
                    {
                        string query = @"
                            SELECT Categoria, Presupuesto, UB
                            FROM (
                                SELECT Orden, Categoria,
                                       SUM(ISNULL(Importe,0)) AS Presupuesto,
                                       SUM(ISNULL(UB,0)) AS UB
                                FROM [dbo].[GastosGenerales]
                                WHERE Tipo = 'OTROS'";

                        var cmd = new SqlCommand();
                        cmd.Connection = connection;

                        if (!string.IsNullOrEmpty(marca))
                        {
                            query += " AND Marca=@Marca";
                            cmd.Parameters.AddWithValue("@Marca", marca);
                        }
                        if (!string.IsNullOrEmpty(sucursal))
                        {
                            query += " AND Agencia=@Sucursal";
                            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                        }
                        if (!string.IsNullOrEmpty(mes))
                        {
                            query += " AND DPeriodo<=@Mes";
                            cmd.Parameters.AddWithValue("@Mes", mes);
                        }

                        int añoAnterior = DateTime.Now.Year - 1;
                        query += " AND DEjercicio=@AñoAnterior";
                        cmd.Parameters.AddWithValue("@AñoAnterior", añoAnterior);

                        query += " GROUP BY Orden, Categoria ) AS resultado ORDER BY Orden";
                        cmd.CommandText = query;

                        var lista = new List<GastoResultadoGEN>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new GastoResultadoGEN
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Presupuesto = Convert.ToDecimal(reader["Presupuesto"]),
                                    Real = Convert.ToDecimal(reader["UB"])
                                });
                            }
                        }
                        resultado["generalanterior_2"] = lista;
                    }






                    // ========================== GENERAL ==============================





                }

                return Json(resultado, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
              return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }











    }
}

