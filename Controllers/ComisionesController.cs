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


namespace VACASIS_ALDEN.Controllers
{
    public class ComisionesController : Controller
    {


        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";
        private static readonly string _connectionString2 = @"Data Source=10.110.0.5,1433;User ID=sa_web;Password=fV5YtXnEi*hP;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";
        private static readonly string _connectionString3 = @"Data Source=189.203.198.23;Initial Catalog=AldenBI;User ID=sa;Password=@ld3n";

        private static readonly string _connectionString2_Prueba = @"Data Source=20.122.118.113,1433;User ID=sa_web;Password=fV5YtXnEi*hP;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";






        // GET: Comisiones
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Comisionista()
        {
            return View();
        }







        [HttpPost]
        public ActionResult ObtenerVistaDinamica()
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

            try
            {

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // Nombre de tu vista en la base de datos
                    string nombreVista = "VistaInventarioGeneral";
                    string query = $"SELECT TOP 30 * FROM {nombreVista}";

                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // 1. Obtener encabezados (nombres de columnas)
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                        }

                        // 2. Obtener registros (datos de las filas)
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                // Manejar valores NULL
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
                            }
                            registros.Add(fila);
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    encabezados = encabezados,
                    registros = registros,
                    totalRegistros = registros.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Registrar el error
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");

                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista"
                }, JsonRequestBehavior.AllowGet);
            }
        }







    }
}
