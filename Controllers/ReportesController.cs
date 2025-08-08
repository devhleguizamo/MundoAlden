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





















        // ============= INFORMACION DE CARD'S ============ //

        [HttpGet]
        public JsonResult ObtenerUnidadesPorLinea(int mes)
        {
            mes = 7;
            try
            {
                List<UnidadesLinea> resultados = new List<UnidadesLinea>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT Línea, SUM(Unidades) AS Unidades, SUM(UBU) AS UBU 
                           FROM [dbo].[Nuevos_unidades_1_1] 
                           WHERE Mes = @Mes 
                           GROUP BY Línea 
                           HAVING SUM(Unidades) + SUM(UBU) <> 0 
                           ORDER BY Línea";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Mes", mes);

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

        // Clase auxiliar para el modelo
        public class UnidadesLinea
        {
            public string Linea { get; set; }
            public int Unidades { get; set; }
            public decimal UBU { get; set; }
        }













    }
}

