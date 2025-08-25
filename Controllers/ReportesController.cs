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

namespace VACASIS_ALDEN.Controllers
{
    public class ReportesController : Controller
    {

        private static readonly string connectionString = @"Data Source=13.77.103.149,1441;Initial Catalog=AldenBI;User ID=sa;Password=z6b47*ukZqmHy";
        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";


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



















        [HttpGet]
        public JsonResult ObtenerUnidadesPorLinea(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                List<UnidadesLinea> resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Consulta base
                    string query = @"
                SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_1_1] 
                WHERE 1=1";

                    // Lista de parámetros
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

                    // Agregar parámetros a la consulta
                    foreach (var param in parameters)
                    {
                        command.Parameters.Add(param);
                    }

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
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

        // Clase auxiliar
        public class UnidadesLinea
        {
            public string Linea { get; set; }
            public int Unidades { get; set; }
            public decimal UBU { get; set; }
            
        }



        [HttpGet]
        public JsonResult ObtenerMezclaUtilidadBruta(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult ObtenerMezclaMesAñoAnterior(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult canalbruta(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Canal, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_2_1] 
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
                GROUP BY Canal 
                HAVING SUM(Unidades) + SUM(UBU) <> 0 
                ORDER BY Canal";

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
                                Linea = reader["Canal"].ToString(),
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
        public JsonResult canalacumulado(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult canalanterior(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult incentivos(string marca = null, string sucursal = null, string mes = null)
        {
            try
            {
                var resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Incentivos, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                FROM [dbo].[Nuevos_unidades_3_1] 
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
                GROUP BY Incentivos 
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
                                Linea = reader["Incentivos"].ToString(),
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
        public JsonResult incentivosacumulado(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult incentivosanterior(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult seguros(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult segurosacumulados(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult segurosanterior(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastos(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastosacumulados(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastosanterior(string marca = null, string sucursal = null, string mes = null)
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




        //  ========= VEHICULOS SEMINUEVOS ==========

        [HttpGet]
        public JsonResult mezclasemi(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclasemiacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclasemiante(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult segurosemi(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult segurosemiacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult segurosemiante(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastossemi(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastossemiacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastossemiante(string marca = null, string sucursal = null, string mes = null)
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




        //  ========= REFACCCIONES ==========

        [HttpGet]
        public JsonResult mezclarefa(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclarefaacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclarefaante(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastosrefa(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastosrefaacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastosrefaante(string marca = null, string sucursal = null, string mes = null)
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




        //  ========= SERVICIO ==========

        [HttpGet]
        public JsonResult mezclaserv(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclaservacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclaserviante(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoservi(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoserviacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoserviante(string marca = null, string sucursal = null, string mes = null)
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





        //  ========= HOJALATERIA Y PINTURA ==========

        [HttpGet]
        public JsonResult mezclahp(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclahpacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult mezclahpante(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoshp(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoshpacu(string marca = null, string sucursal = null, string mes = null)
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
        public JsonResult gastoshpante(string marca = null, string sucursal = null, string mes = null)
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









    }
}

