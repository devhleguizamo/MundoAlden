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















    }
}

