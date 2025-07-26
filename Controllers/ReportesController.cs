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

        private static readonly string connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";
        private static readonly string _connectionString2 = @"Data Source=10.110.0.5,1433;User ID=sa_web;Password=fV5YtXnEi*hP;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";
        private static readonly string _connectionString3 = @"Data Source=189.203.198.23;Initial Catalog=AldenBI;User ID=sa;Password=@ld3n";

        private static readonly string _connectionString2_Prueba = @"Data Source=20.122.118.113,1433;User ID=sa_web;Password=fV5YtXnEi*hP;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";


        // GET: Reportes
        public ActionResult ReporteConsejoD()
        {
            return View();
        }

        public ActionResult REPORTES()
        {
            return View();
        }














        [HttpGet]
        public JsonResult ObtenerMarcas()
        {
            try
            {
                List<dynamic> marcas = new List<dynamic>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, Nombre FROM Marcas"; 
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            marcas.Add(new
                            {
                                id = reader["Id"],
                                nombre = reader["Nombre"].ToString()
                            });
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
        public JsonResult ObtenerAgencias(int marcaId)
        {
            try
            {
                List<dynamic> agencias = new List<dynamic>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, Nombre FROM Agencias WHERE MarcaId = @MarcaId"; // Ajusta según tu esquema
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MarcaId", marcaId);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            agencias.Add(new
                            {
                                id = reader["Id"],
                                nombre = reader["Nombre"].ToString()
                            });
                        }
                    }
                }

                return Json(agencias, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ObtenerSucursales(int agenciaId)
        {
            try
            {
                List<dynamic> sucursales = new List<dynamic>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, Nombre FROM Sucursales WHERE AgenciaId = @AgenciaId"; // Ajusta según tu esquema
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@AgenciaId", agenciaId);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sucursales.Add(new
                            {
                                id = reader["Id"],
                                nombre = reader["Nombre"].ToString()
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















    }
}

