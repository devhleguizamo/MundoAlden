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
    public class AccesoController : Controller
    {


        private static readonly string _connectionString = @"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8;MultipleActiveResultSets=True;TrustServerCertificate=True;";
        //private static readonly string _connectionString2 = @"Data Source=192.168.101.52,1433;User ID=sa;Password=xmYmKg94zOuru8;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";
        private static readonly string _connectionString2 = @"Data Source=46.250.171.253;Initial Catalog=AldenBI;User ID=sa;Password=xmYmKg94zOuru8;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        private static readonly string _connectionString3 = @"Data Source=46.250.171.253;Initial Catalog=AldenBI;User ID=sa;Password=xmYmKg94zOuru8;MultipleActiveResultSets=True;TrustServerCertificate=True;";
        

        [HttpGet]
        public ActionResult KeepAlive()
        {
            // Esto no hace nada más que responder OK para mantener la sesión viva
            return new HttpStatusCodeResult(200);
        }


        public ActionResult Login()
        {
            return View();
        }



        [HttpPost]
        public ActionResult Login(string NumEmpleado, string Contraseña)
        {
            LO_Usuario logicaUsuario = new LO_Usuario();
            Usuarios usuario = logicaUsuario.EncontrarUsuario(NumEmpleado, Contraseña);

            if (usuario != null && !string.IsNullOrEmpty(usuario.NumEmpleado))
            {
                if (usuario.Estatus == "Baja")
                {
                    ViewBag.ErrorMessage = "El usuario ha sido dado de BAJA.";
                    ViewBag.ErrorIcon = "info";
                    return View("Login");
                }

                // Lista de correos sin encriptar
                var correosSinEncriptar = new List<string>
                {
                    "abraham_campos@alden.mx",
                    "acervantesr@kiasatelite.mx",
                    "acr@alden.mx",
                    "agandara@alden.mx",
                    "alabastida@mazdachurubusco.mx",
                    "caln@alden.mx",
                    "cln@alden.mx",
                    "cgarfias@hyundaipedregal.mx",
                    "ealvear@mazdaacapulco.mx",
                    "emarcial@alden.mx",
                    "evillegas@alden.mx",
                    "ghernandez@alden.mx",
                    "ghuerta@alden.mx",
                    "gmoran@mazdaacapulco.mx",
                    "hmedina@mazdapuebla.mx",
                    "jbravo@jalbra.mx",
                    "jdeleon@lexuspolanco.mx",
                    "jlopezv@alden.mx",
                    "lrivera@alden.mx",
                    "mario@mazdachurubusco.mx",
                    "mgh@alden.mx",
                    "mortegap1@isuzuvallejo.mx",
                    "ohernandezj@mazdaserdan.mx",
                    "ouribe@mazdalosfuertes.mx",
                    "raguilarh@alden.mx",
                    "rarredondo@aldyxa.mx",
                    "rclopez@mazdaserdan.mx",
                    "rhernandeze@alden.mx",
                    "rlojero@toyotasatelite.mx",
                    "rmargain@alden.mx",
                    "roberto_carro@alden.mx",
                    "rrodriguezr@alden.mx",
                    "rsoledad@alden.mx",
                    "ssantiago@mazdaoaxaca.mx",
                    "wendy_martinez@alden.mx",
                    "jap@mazdapuebla.mx",
                    "mario@mazdaacapulco.mx",
                    "mario@mazdachurubusco.mx",
                };

                bool esCorreoSinEncriptar = correosSinEncriptar.Contains(usuario.Correo.ToLower());

                // Si el usuario tiene contraseña por defecto y NO es de los correos sin encriptar, lo mandamos a cambiarla
                if (usuario.Contraseña == "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4" && !esCorreoSinEncriptar)
                {
                    return RedirectToAction("XPassword", "Acceso");
                }

                // En caso contrario, directo al menú
                return RedirectToAction("Menu", "Acceso");
            }
            else
            {
                bool correoExiste = logicaUsuario.CorreoExiste(NumEmpleado);
                if (correoExiste)
                {
                    ViewBag.ErrorMessage = "Password incorrecto.";
                    ViewBag.ErrorIcon = "warning";
                }
                else
                {
                    ViewBag.ErrorMessage = "El correo ingresado no existe en sistema.";
                    ViewBag.ErrorIcon = "error";
                }

                return View("Login");
            }
        }






        [HttpGet]
        public JsonResult ObtenerArticulosPorAgencia(string agencia)
        {
            try
            {
                using (var conexion = new SqlConnection(_connectionString))
                {
                    conexion.Open();
                    var query = @"SELECT DISTINCT TIPO 
                          FROM InventarioF WHERE UBICACION = @Agencia";
                    var comando = new SqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@Agencia", agencia);

                    var articulos = new List<string>();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            articulos.Add(lector["TIPO"].ToString());
                        }
                    }

                    return Json(articulos, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }









        // Método para encriptar la contraseña en SHA-256
        private string EncriptarSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        [HttpPost]
        public JsonResult RestablecerContrasena(string nuevaContrasena, string correo)
        {
            try
            {
                // Asegúrate de que nuevaContrasena sea segura
                if (string.IsNullOrEmpty(nuevaContrasena) || nuevaContrasena.Length < 8)
                {
                    return Json(new { error = "La contraseña debe tener al menos 8 caracteres." });
                }

                // Encriptar la nueva contraseña
                string contrasenaEncriptada = EncriptarSHA256(nuevaContrasena);

                // Conexión a la base de datos
                string connectionString = _connectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Consulta SQL actualizada para buscar por correo en lugar de por ID
                    string query = "UPDATE USUARIOS SET Contraseña = @Contrasena WHERE Correo = @Correo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Agregar parámetros a la consulta
                        command.Parameters.AddWithValue("@Contrasena", contrasenaEncriptada); // Contraseña encriptada
                        command.Parameters.AddWithValue("@Correo", correo); // Buscar por correo

                        int filasAfectadas = command.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                        {
                            // Redirigir al menú después de actualizar la contraseña
                            return Json(new { redirigir = true, url = Url.Action("Menu", "Acceso") });
                        }
                        else
                        {
                            return Json(new { error = "No se pudo actualizar la contraseña. Intenta de nuevo." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = "Error interno: " + ex.Message });
            }
        }











        public ActionResult Menu()
        {
            return View();
        }

        public ActionResult CerrarSesion()
        {
            return RedirectToAction("Login", "Acceso");
        }

        public ActionResult VacacionesEmpleado()
        {
            return View();
        }

        public ActionResult VacacionesJefe()
        {
            return View();
        }

        public ActionResult VacacionesGH()
        {
            return View();
        }

        public ActionResult VacacionesCorpo()
        {
            return View();
        }

        public ActionResult InventarioSistemas()
        {
            return View();
        }

        public ActionResult controlAsistencia()
        {
            return View();
        }

        public ActionResult controlAsistenciaMenu()
        {
            return View();
        }

        public ActionResult controlAsistenciaJefe()
        {
            return View();
        }

        public ActionResult controlAsistenciaGH()
        {
            return View();
        }

        public ActionResult controlAsistenciaCORPO()
        {
            return View();
        }
        public ActionResult reservacionesEmpleado()
        {
            return View();
        }
        public ActionResult CitasAldenAdmin()
        {
            return View();
        }

        public ActionResult AldenFiscal()
        {
            return View();
        }

        public ActionResult AldenReConsejo()
        {
            return View();
        }

        public ActionResult CitasAldenEmpleado()
        {
            return View();
        }

        public ActionResult MenuBI()
        {
            return View();
        }

        public ActionResult Financiero()
        {
            return View();
        }

        public ActionResult XPassword()
        {
            return View();
        }

        public ActionResult InventAdmin()
        {
            return View();
        }

        public ActionResult MenuPLD()
        {
            return View();
        }

        public ActionResult MenuPP()
        {
            return View();
        }
        public ActionResult ListasNegras()
        {
            return View();
        }
        public ActionResult Bitacora()
        {
            return View();
        }

        public ActionResult BitacoraAdmin()
        {
            return View();
        }

        public ActionResult PLAN_PISO()
        {
            return View();
        }

        public ActionResult MenInvt()
        {
            return View("Inventario/MenInvt");
        }

        public ActionResult MenuBovedadF()
        {
            return View();
        }

        public ActionResult Futbol()
        {
            return View();
        }

        public ActionResult lanzamiento()
        {
            return View();
        }

        public ActionResult DATA()
        {
            return View();
        }

        public ActionResult Comisiones()
        {
            return View();
        }

        public ActionResult CARTERAS()
        {
            return View();
        }

        public ActionResult REPORTES()
        {
            return View();
        }

        public ActionResult Monitor_Intelisis()
        {
            return View();
        }

        public ActionResult Herramientas(string nombre)
        {
            if (!string.IsNullOrEmpty(nombre))
            {
                ViewBag.NombreUsuario = nombre;
                ViewData["NombreUsuario"] = nombre;;
            }

            return View();
        }

        public ActionResult FirmaD()
        {
            return View();
        }


        [HttpPost]
        public JsonResult fiscal(string empresa, int ejercicio, int periodo, string reporte)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString2))
                {
                    using (SqlCommand command = new SqlCommand("spReporteFiscal", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Empresa", empresa);
                        command.Parameters.AddWithValue("@Ejercicio", ejercicio);
                        command.Parameters.AddWithValue("@Periodo", periodo);
                        command.Parameters.AddWithValue("@Reporte", reporte);

                        // Establecer el tiempo de espera de la consulta a 10 minutos (600 segundos)
                        command.CommandTimeout = 600; // 600 segundos = 10 minutos

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Proceso completado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }






        public ActionResult ExcelCarteras(string empresa, string reporte)
        {

            System.Diagnostics.Debug.WriteLine("Empresa: " + empresa);
            System.Diagnostics.Debug.WriteLine("Reporte: " + reporte);


            if (string.IsNullOrEmpty(empresa) || string.IsNullOrEmpty(reporte))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Los parámetros empresa y reporte son requeridos.");
            }

            string empresaReal = null;

            using (SqlConnection connection = new SqlConnection(_connectionString2))
            {
                string queryEmpresa = "SELECT Empresa FROM EmpresasFiscal WHERE NombreEmpresa = @NombreEmpresa";
                using (SqlCommand command = new SqlCommand(queryEmpresa, connection))
                {
                    command.Parameters.AddWithValue("@NombreEmpresa", empresa);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        empresaReal = result.ToString();
                    }
                }
            }

            if (string.IsNullOrEmpty(empresaReal))
            {
                return new HttpStatusCodeResult(HttpStatusCode.NotFound, "No se encontró la empresa especificada.");
            }

            ExcelPackage.LicenseContext = LicenseContext.Commercial;

            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(_connectionString2))
            {
                string query = "";

                if (reporte == "Carteras")
                {
                    query = "SELECT * FROM Cartera WHERE Empresa = @Empresa";
                }
                else if (reporte == "Modulos")
                {
                    query = "SELECT * FROM AldenDWHFiscal WHERE dempresa = @Empresa";
                }
                else if (reporte == "Emitidas")
                {
                    query = "SELECT * FROM Emitidas WHERE empresa = @Empresa";
                }
                else if (reporte == "Pagos")
                {
                    query = "SELECT * FROM Pagos WHERE empresa = @Empresa";
                }
                else if (reporte == "PendTimbrar")
                {
                    query = "SELECT * FROM PendientesTimbrar WHERE empresa = @Empresa";
                }
                else
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Tipo de reporte inválido.");
                }

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Empresa", empresaReal);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Reporte Fiscal");
                worksheet.Cells.LoadFromDataTable(dataTable, true);

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"ReporteFiscal_{reporte}.xlsx");
            }
        }






        public ActionResult ExcelCarterasConsejo(string empresa, string ejercicio, string periodo)
        {
            if (string.IsNullOrEmpty(empresa) || string.IsNullOrEmpty(ejercicio) || string.IsNullOrEmpty(periodo))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Todos los parámetros son requeridos.");
            }

            string empresaReal = null;

            using (SqlConnection connection = new SqlConnection(_connectionString2))
            {
                string queryEmpresa = "SELECT Empresa FROM EmpresasFiscal WHERE NombreEmpresa = @NombreEmpresa";
                using (SqlCommand command = new SqlCommand(queryEmpresa, connection))
                {
                    command.Parameters.AddWithValue("@NombreEmpresa", empresa);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    empresaReal = result?.ToString();
                }
            }

            if (string.IsNullOrEmpty(empresaReal))
            {
                return new HttpStatusCodeResult(HttpStatusCode.NotFound, "No se encontró la empresa especificada.");
            }

            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(_connectionString3))
            {
                string query = "SELECT * FROM AldenDWHConsejo WHERE DEmpresa = @Empresa AND DEjercicio = @Ejercicio AND DPeriodo = @Periodo";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Empresa", empresaReal);
                    command.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    command.Parameters.AddWithValue("@Periodo", periodo);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            if (dataTable.Rows.Count == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NoContent, "No se encontraron datos para los parámetros proporcionados.");
            }

            // Configurar la licencia de EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Reporte Consejo");
                worksheet.Cells.LoadFromDataTable(dataTable, true);

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReporteFiscal.xlsx");
            }
        }




        public ActionResult PlanPiso(string empresa)
        {
            if (string.IsNullOrEmpty(empresa))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Todos los parámetros son requeridos.");
            }

            string empresaReal = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string queryEmpresa = "SELECT Empresa FROM EmpresasFiscal WHERE NombreEmpresa = @NombreEmpresa";
                using (SqlCommand command = new SqlCommand(queryEmpresa, connection))
                {
                    command.Parameters.AddWithValue("@NombreEmpresa", empresa);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    empresaReal = result?.ToString();
                }
            }

            if (string.IsNullOrEmpty(empresaReal))
            {
                return new HttpStatusCodeResult(HttpStatusCode.NotFound, "No se encontró la empresa especificada.");
            }

            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(_connectionString3))
            {
                string query = "select * from VW_BI_PlanPiso_Toyota WHERE Empresa = @Empresa";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Empresa", empresaReal);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            if (dataTable.Rows.Count == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NoContent, "No se encontraron datos para los parámetros proporcionados.");
            }

            // Configurar la licencia de EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Plan Piso");
                worksheet.Cells.LoadFromDataTable(dataTable, true);

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlanPiso.xlsx");
            }
        }




        [HttpPost]
        public ActionResult SolicitudVacaciones(string numEmpleado, string nombreEmpleado, string fechaInicio, string fechaTermino, string IdJefe, string Nombre_Jefe, string Id_Empresa, string Empresa, string Sucursal, string StatusV, int diasVacaciones)
        {
            string connectionString = _connectionString;



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Comprobar el saldo de vacaciones del empleado
                string saldoSql = "SELECT Saldo FROM HVacaciones WHERE NumEmpleado = @NumEmpleado";
                using (SqlCommand saldoCommand = new SqlCommand(saldoSql, connection))
                {
                    saldoCommand.Parameters.AddWithValue("@NumEmpleado", numEmpleado);

                    int saldoVacaciones = (int)saldoCommand.ExecuteScalar();

                    if (saldoVacaciones <= 0)
                    {
                        return Json(new { message = "No puedes tomar vacaciones porque tu saldo de vacaciones es 0 o negativo." });
                    }

                    if (diasVacaciones > saldoVacaciones)
                    {
                        return Json(new { message = "Saldo de vacaciones insuficiente." });
                    }
                }

                // Comprobar si ya existe una solicitud pendiente para este empleado
                string checkSql = "SELECT COUNT(*) FROM SoliVacaciones WHERE NumEmpleado = @NumEmpleado AND StatusV = 'Pendiente'";
                using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@NumEmpleado", numEmpleado);

                    int count = (int)checkCommand.ExecuteScalar();

                    if (count > 0)
                    {
                        return Json(new { message = "Ya tienes una solicitud de vacaciones pendiente." });
                    }
                }

                // Si no hay solicitudes pendientes, proceder con la inserción
                string insertSql = "INSERT INTO SoliVacaciones (NumEmpleado, Nombre, FechaInicio, FechaTermino, Dias, IdJefe, Nombre_Jefe, Id_Empresa, Empresa, Sucursal, StatusV) VALUES (@NumEmpleado, @nombreEmpleado, @FechaInicio, @FechaTermino, @Dias, @IdJefe, @Nombre_Jefe, @Id_Empresa, @Empresa, @Sucursal, @StatusV)";
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.AddWithValue("@NumEmpleado", numEmpleado);
                    insertCommand.Parameters.AddWithValue("@nombreEmpleado", nombreEmpleado);
                    insertCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    insertCommand.Parameters.AddWithValue("@FechaTermino", fechaTermino);
                    insertCommand.Parameters.AddWithValue("@IdJefe", IdJefe);
                    insertCommand.Parameters.AddWithValue("@Nombre_Jefe", Nombre_Jefe);
                    insertCommand.Parameters.AddWithValue("@Id_Empresa", Id_Empresa);
                    insertCommand.Parameters.AddWithValue("@Empresa", Empresa);
                    insertCommand.Parameters.AddWithValue("@Sucursal", Sucursal);
                    insertCommand.Parameters.AddWithValue("@StatusV", StatusV);
                    insertCommand.Parameters.AddWithValue("@Dias", diasVacaciones);

                    int rowsAffected = insertCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        return Json(new { message = "¡Vacaciones solicitadas con éxito!" });
                    }
                    else
                    {
                        return Json(new { message = "Error al solicitar las vacaciones. Inténtalo de nuevo más tarde." });
                    }
                }
            }
        }



        [HttpPost]
        public ActionResult AceptarSolicitud(int id)
        {
            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE SoliVacaciones SET StatusV = 'ACEPTADO' WHERE ID = @Id";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    connection.Close();

                    if (rowsAffected > 0)
                    {
                        return Json(new { message = "" });
                    }
                    else
                    {
                        return Json(new { message = "" });
                    }
                }
            }
        }



        [HttpPost]
        public ActionResult RechazarSolicitud(int id, string comentario)
        {
            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE SoliVacaciones SET StatusV = 'RECHAZADO', COMENTARIOS = @Comentario WHERE ID = @ID";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@Comentario", comentario);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    connection.Close();

                    if (rowsAffected > 0)
                    {
                        return Json(new { message = "¡Vacaciones rechazadas!" });
                    }
                    else
                    {
                        return Json(new { message = "Error al rechazar las vacaciones. Inténtalo de nuevo más tarde." });
                    }
                }
            }
        }




        [HttpPost]
        public ActionResult BuscarVacaciones(string sucursal, DateTime? fechaInicio, DateTime? fechaTermino, string emp)
        {
            string connectionString = _connectionString;
            List<Tabla_historial> resultados = new List<Tabla_historial>();

            if (emp == "SELECCIONA EMPLEADO")
            {
                emp = null;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Base SQL query
                string sql = "SELECT NumEmpleado, Nombre, FechaInicio, FechaTermino, Dias, StatusV, COMENTARIOS, FoNomina FROM SoliVacaciones WHERE Sucursal = @Sucursal";

                // Add conditions based on parameters
                if (!string.IsNullOrEmpty(emp))
                {
                    sql += " AND Nombre = @Nombre";
                }

                if (fechaInicio.HasValue && fechaTermino.HasValue)
                {
                    sql += " AND FechaInicio BETWEEN @FechaInicio AND @FechaTermino";
                }

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    // Add parameters based on the conditions
                    command.Parameters.AddWithValue("@Sucursal", sucursal);

                    if (!string.IsNullOrEmpty(emp))
                    {
                        command.Parameters.AddWithValue("@Nombre", emp);
                    }

                    if (fechaInicio.HasValue && fechaTermino.HasValue)
                    {
                        command.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@FechaTermino", fechaTermino);
                    }

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_historial vacacion = new Tabla_historial
                            {
                                NumEmpleado = reader["NumEmpleado"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                FechaInicio = reader["FechaInicio"].ToString(),
                                FechaTermino = reader["FechaTermino"].ToString(),
                                Dias = reader["Dias"].ToString(),
                                StatusV = reader["StatusV"].ToString(),
                                COMENTARIOS = reader["COMENTARIOS"].ToString(),
                                FoNomina = reader["FoNomina"].ToString()
                            };

                            resultados.Add(vacacion);
                        }
                    }
                }
            }

            return Json(resultados);
        }


        public JsonResult ObtenerPosiciones()
        {
            var lista = new List<dynamic>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                string query = "SELECT NOMBRE, PJ, PG, PE, PP, GF, GC FROM Futbol";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string nombre = reader["NOMBRE"].ToString();
                    int pj = int.Parse(reader["PJ"].ToString());
                    int pg = int.Parse(reader["PG"].ToString());
                    int pe = int.Parse(reader["PE"].ToString());
                    int pp = int.Parse(reader["PP"].ToString());
                    int gf = int.Parse(reader["GF"].ToString());
                    int gc = int.Parse(reader["GC"].ToString());
                    int dg = gf - gc;
                    int pts = (pg * 3) + pe;

                    lista.Add(new
                    {
                        NOMBRE = nombre,
                        PJ = pj,
                        PG = pg,
                        PE = pe,
                        PP = pp,
                        GF = gf,
                        GC = gc,
                        DG = dg,
                        PTS = pts
                    });
                }

                reader.Close();
            }

            // Ordenar la lista
            var posiciones = lista
                .OrderByDescending(x => x.PTS)
                .ThenByDescending(x => x.DG)
                .ThenByDescending(x => x.GF)
                .Select((x, i) => new
                {
                    Pos = i + 1,
                    x.NOMBRE,
                    x.PJ,
                    x.PG,
                    x.PE,
                    x.PP,
                    x.GF,
                    x.GC,
                    x.DG,
                    x.PTS
                }).ToList();

            return Json(posiciones, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult GetCarreteImages()
        {
            try
            {
                string ruta = Server.MapPath("~/IMAGENES/carrete/");
                var archivos = Directory.GetFiles(ruta)
                    .Select(f => Url.Content("~/IMAGENES/carrete/" + Path.GetFileName(f)))
                    .ToList();

                return Json(archivos, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public ActionResult ObtenerEmpleadosPorSucursal(string sucursal)
        {
            string connectionString = _connectionString;
            List<Empleado> empleados = new List<Empleado>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT Nombre FROM SoliVacaciones WHERE Sucursal = @Sucursal";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", sucursal);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Empleado empleado = new Empleado
                            {
                                Nombre = reader["Nombre"].ToString()
                            };
                            empleados.Add(empleado);
                        }
                    }
                }
            }

            return Json(empleados, JsonRequestBehavior.AllowGet);
        }

        public class Empleado
        {
            public string Nombre { get; set; }
        }







        [HttpPost]
        public ActionResult BuscarVacacionesJefe(string Nombre, string fechaInicio, string fechaTermino)
        {
            string connectionString = _connectionString;
            List<Tabla_VacacionesJefe> resultados = new List<Tabla_VacacionesJefe>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT ID, Nombre, FechaInicio, FechaTermino, Dias, StatusV FROM SoliVacaciones WHERE FechaInicio BETWEEN @FechaInicio AND @FechaTermino AND Nombre_Jefe = @Nombre";


                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", Nombre);
                    command.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    command.Parameters.AddWithValue("@FechaTermino", fechaTermino);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_VacacionesJefe vacacion = new Tabla_VacacionesJefe();

                            vacacion.NombreSolicitante = reader["Nombre"].ToString();
                            vacacion.FechaInicio = reader["FechaInicio"].ToString();
                            vacacion.FechaTermino = reader["FechaTermino"].ToString();
                            vacacion.Dias = reader["Dias"].ToString();
                            vacacion.StatusV = reader["StatusV"].ToString();
                            vacacion.ID = reader["ID"].ToString();

                            resultados.Add(vacacion);
                        }
                    }
                }
            }

            return Json(resultados);
        }




        [HttpPost]
        public ActionResult BuscarVacacionesGH(string Sucursal, string fechaInicio, string fechaTermino, string lista_Empleado)
        {
            string connectionString = _connectionString;
            List<Tabla_VacacionesGH> resultados = new List<Tabla_VacacionesGH>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT NumEmpleado, Nombre, FechaInicio, FechaTermino, Dias, StatusV, COMENTARIOS, FoNomina FROM SoliVacaciones WHERE Sucursal = @Sucursal AND (@Nombre IS NULL OR Nombre = @Nombre) OR ((@FechaInicio IS NULL AND @FechaTermino IS NULL) OR (FechaInicio BETWEEN @FechaInicio AND @FechaTermino))";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", Sucursal);
                    command.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    command.Parameters.AddWithValue("@FechaTermino", fechaTermino);
                    command.Parameters.AddWithValue("@Nombre", lista_Empleado);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_VacacionesGH vacacion = new Tabla_VacacionesGH();

                            vacacion.NumEmpleado = reader["NumEmpleado"].ToString();
                            vacacion.Nombre = reader["Nombre"].ToString();
                            vacacion.FechaInicio = reader["FechaInicio"].ToString();
                            vacacion.FechaTermino = reader["FechaTermino"].ToString();
                            vacacion.Dias = reader["Dias"].ToString();
                            vacacion.StatusV = reader["StatusV"].ToString();
                            vacacion.Comentarios = reader["COMENTARIOS"].ToString();
                            vacacion.FoNomina = reader["FoNomina"].ToString();

                            resultados.Add(vacacion);
                        }
                    }
                }
            }

            return Json(resultados);
        }




        [HttpPost]
        public ActionResult BuscarRegistro(string Sucursal, string serial, string tipo)
        {
            string connectionString = _connectionString;

            List<Tabla_Inventario> resultados = new List<Tabla_Inventario>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Inventario WHERE Agencia = @Sucursal AND E_Serie = @Serial AND E_Tipo = @Tipo";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", Sucursal);
                    command.Parameters.AddWithValue("@Serial", serial);
                    command.Parameters.AddWithValue("@Tipo", tipo);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_Inventario inventario = new Tabla_Inventario();

                            // Lógica según el tipo de dispositivo
                            if (tipo == "CELULAR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_Proc = reader["E_Proc"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "LAPTOP")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_Proc = reader["E_Proc"].ToString();
                                inventario.E_VelProc = reader["E_VelProc"].ToString();
                                inventario.E_Impresora = reader["E_Impresora"].ToString();
                                inventario.E_Modelo_Impresora = reader["E_Modelo_Impresora"].ToString();
                                inventario.E_Monitor = reader["E_Monitor"].ToString();
                                inventario.E_Mouse = reader["E_Mouse"].ToString();
                                inventario.E_Teclado = reader["E_Teclado"].ToString();
                                inventario.T_Extencion = reader["T_Extencion"].ToString();
                                inventario.T_Marca = reader["T_Marca"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.SW_Office = reader["SW_Office"].ToString();
                                inventario.SW_AntiV = reader["SW_AntiV"].ToString();
                                inventario.SW_DMS = reader["SW_DMS"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "IMPRESORA")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "PC")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_Proc = reader["E_Proc"].ToString();
                                inventario.E_VelProc = reader["E_VelProc"].ToString();
                                inventario.E_Impresora = reader["E_Impresora"].ToString();
                                inventario.E_Modelo_Impresora = reader["E_Modelo_Impresora"].ToString();
                                inventario.E_Monitor = reader["E_Monitor"].ToString();
                                inventario.E_Mouse = reader["E_Mouse"].ToString();
                                inventario.E_Teclado = reader["E_Teclado"].ToString();
                                inventario.T_Extencion = reader["T_Extencion"].ToString();
                                inventario.T_Marca = reader["T_Marca"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.SW_Office = reader["SW_Office"].ToString();
                                inventario.SW_AntiV = reader["SW_AntiV"].ToString();
                                inventario.SW_DMS = reader["SW_DMS"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "MONITOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "TABLET")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_Proc = reader["E_Proc"].ToString();
                                inventario.E_VelProc = reader["E_VelProc"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "PANTALLA")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "TELEFONO")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.T_Extencion = reader["T_Extencion"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "MULTIFUNCIONAL")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "ETIQUETADORA")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "PROYECTOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "TRANSMISOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "CONSOLA_JUEGOS")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "VCI")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "REPLICADOR_PUERTOS")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "WALKIE_TALKIE")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "BOCINA")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "DIADEMA")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "MANOS_LIBRES")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "ROUTER")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "ANTENA_TV")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "SERVIDOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.E_Proc = reader["E_Proc"].ToString();
                                inventario.E_VelProc = reader["E_VelProc"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.SW_Office = reader["SW_Office"].ToString();
                                inventario.SW_AntiV = reader["SW_AntiV"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "NASS")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "ACCESS_POINT")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "CHECADOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "CONMUTADOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "MODEM")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "NO-BREAK")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "FORTINET")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "UPS")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "REPLICADOR-PUERTOS")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "HUB")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "DISCO-DURO")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Memoria = reader["E_Memoria"].ToString();
                                inventario.E_EDD = reader["E_EDD"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "NC")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Impresora = reader["E_Impresora"].ToString();
                                inventario.E_Modelo_Impresora = reader["E_Modelo_Impresora"].ToString();
                                inventario.E_Monitor = reader["E_Monitor"].ToString();
                                inventario.E_Mouse = reader["E_Mouse"].ToString();
                                inventario.E_Teclado = reader["E_Teclado"].ToString();
                                inventario.T_Extencion = reader["T_Extencion"].ToString();
                                inventario.T_Marca = reader["T_Marca"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_SO = reader["SW_SO"].ToString();
                                inventario.SW_Office = reader["SW_Office"].ToString();
                                inventario.SW_AntiV = reader["SW_AntiV"].ToString();
                                inventario.SW_DMS = reader["SW_DMS"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "MULTIPLEXOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "DVR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "VIDEO-WALL")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "SWITCH")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "NUC")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.E_Monitor = reader["E_Monitor"].ToString();
                                inventario.E_Mouse = reader["E_Mouse"].ToString();
                                inventario.E_Teclado = reader["E_Teclado"].ToString();
                                inventario.T_Extencion = reader["T_Extencion"].ToString();
                                inventario.T_Marca = reader["T_Marca"].ToString();
                                inventario.E_IP = reader["E_IP"].ToString();
                                inventario.E_TIPO_IP = reader["E_TIPO_IP"].ToString();
                                inventario.SW_Office = reader["SW_Office"].ToString();
                                inventario.SW_AntiV = reader["SW_AntiV"].ToString();
                                inventario.SW_DMS = reader["SW_DMS"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "INTERCOMUNICADOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "PATCH_PANEL")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "PROYECTOR")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }
                            else if (tipo == "TRANSMISOR_RE")
                            {
                                inventario.ID = reader["ID"].ToString();
                                inventario.Nomenclatura = reader["Nomenclatura"].ToString();
                                inventario.E_Estado = reader["E_Estado"].ToString();
                                inventario.E_Tipo = reader["E_Tipo"].ToString();
                                inventario.Agencia = reader["Agencia"].ToString();
                                inventario.E_Marca = reader["E_Marca"].ToString();
                                inventario.E_Serie = reader["E_Serie"].ToString();
                                inventario.E_Modelo = reader["E_Modelo"].ToString();
                                inventario.U_Correo = reader["U_Correo"].ToString();
                                inventario.U_Nombre = reader["U_Nombre"].ToString();
                                inventario.U_Usuario = reader["U_Usuario"].ToString();
                                inventario.Departamento = reader["Departamento"].ToString();
                                inventario.Puesto = reader["Puesto"].ToString();
                                inventario.Observaciones = reader["Observaciones"].ToString();
                                inventario.Proveedor = reader["Proveedor"].ToString();
                                inventario.NombreArchivo = reader["NombreArchivo"].ToString();
                            }



                            // Puedes añadir más condiciones para otros tipos si es necesario

                            resultados.Add(inventario);
                        }
                    }
                }
            }

            var response = new
            {
                tipo = tipo,
                resultados = resultados
            };

            return Json(response);
        }






        [HttpPost]
        public ActionResult buscarFechaAsis(string NumEmpleado, string fechaInicio, string fechaTermino)
        {
            string connectionString = _connectionString;
            List<Tabla_asistenciaControl> resultados = new List<Tabla_asistenciaControl>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Ajusta la consulta para filtrar por un rango de fechas
                string sql = @"SELECT ID, NUM_EMPLEADO, NOMBRE, FECHA, ENTRADA, SALIDA, ESTATUS 
                      FROM AsistenciaInfo 
                      WHERE FECHA >= @FechaInicio AND FECHA <= @FechaTermino 
                      AND NUM_EMPLEADO = @NumEmpleado 
                      ORDER BY FECHA DESC";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    // Convertir las fechas de formato "dd/MM/yyyy" a "yyyy-MM-dd"
                    DateTime fechaInicioConvertida;
                    DateTime fechaTerminoConvertida;

                    if (!DateTime.TryParseExact(fechaInicio, "d/M/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out fechaInicioConvertida))
                    {
                        // Si falla el primer formato, intentar con otro
                        fechaInicioConvertida = DateTime.Parse(fechaInicio);
                    }

                    if (!DateTime.TryParseExact(fechaTermino, "d/M/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out fechaTerminoConvertida))
                    {
                        fechaTerminoConvertida = DateTime.Parse(fechaTermino);
                    }

                    // Asegúrate de que los parámetros se agregan correctamente
                    command.Parameters.AddWithValue("@NumEmpleado", NumEmpleado);
                    command.Parameters.AddWithValue("@FechaInicio", fechaInicioConvertida.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@FechaTermino", fechaTerminoConvertida.ToString("yyyy-MM-dd"));

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_asistenciaControl asistencia = new Tabla_asistenciaControl();

                            // CORRECCIÓN: Cambiar reader["ESTATUS"] por reader["ID"]
                            asistencia.ID = reader["ID"].ToString();
                            asistencia.NUM_EMPLEADO = reader["NUM_EMPLEADO"].ToString();
                            asistencia.NOMBRE = reader["NOMBRE"].ToString();

                            // Convertir a DateTime seguro
                            if (reader["FECHA"] != DBNull.Value)
                            {
                                asistencia.FECHA = Convert.ToDateTime(reader["FECHA"]).ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                asistencia.FECHA = "";
                            }

                            asistencia.ENTRADA = reader["ENTRADA"]?.ToString() ?? "";
                            asistencia.SALIDA = reader["SALIDA"]?.ToString() ?? "";
                            asistencia.ESTATUS = reader["ESTATUS"]?.ToString() ?? "";

                            resultados.Add(asistencia);
                        }
                    }
                }
            }

            return Json(resultados);
        }




        [HttpPost]
        public ActionResult justificar(int id, string comentario)
        {
            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE AsistenciaInfo SET ESTATUS = 'RETARDO', COMENTARIOS = @Comentario WHERE ID = @ID";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@Comentario", comentario);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    connection.Close();

                    if (rowsAffected > 0)
                    {
                        return Json(new { message = "¡Registro Revisado!" });
                    }
                    else
                    {
                        return Json(new { message = "Error al revisar el registro. Inténtalo de nuevo más tarde." });
                    }
                }
            }
        }





        [HttpPost]
        public ActionResult buscarFechaAsisJefe(string NumEmpleado, string fechaInicio, string fechaTermino, string nombre)
        {
            string connectionString = _connectionString;
            List<Tabla_asistenciaControl> resultados = new List<Tabla_asistenciaControl>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Ajusta la consulta para filtrar por un rango de fechas
                string sql = @"SELECT ID, NUM_EMPLEADO, NOMBRE, FECHA, ENTRADA, SALIDA, ESTATUS FROM AsistenciaInfo WHERE FECHA >= @FechaInicio AND FECHA <= @FechaTermino AND JEFE = @Nombre_Jefe";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    // Asegúrate de que los parámetros se agregan correctamente
                    command.Parameters.AddWithValue("@NumEmpleado", NumEmpleado);
                    command.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    command.Parameters.AddWithValue("@FechaTermino", fechaTermino);
                    command.Parameters.AddWithValue("@Nombre_Jefe", nombre);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_asistenciaControl asistencia = new Tabla_asistenciaControl();

                            asistencia.ID = reader["ID"].ToString();
                            asistencia.NUM_EMPLEADO = reader["NUM_EMPLEADO"].ToString();
                            asistencia.NOMBRE = reader["NOMBRE"].ToString();
                            asistencia.FECHA = Convert.ToDateTime(reader["FECHA"]).ToString("yyyy-MM-dd");
                            asistencia.ENTRADA = reader["ENTRADA"].ToString();
                            asistencia.SALIDA = reader["SALIDA"].ToString();
                            asistencia.ESTATUS = reader["ESTATUS"].ToString();

                            resultados.Add(asistencia);
                        }
                    }
                }
            }

            return Json(resultados);
        }





        [HttpPost]
        public ActionResult filtroAsisGH(string sucursal, string fechaInicio, string fechaTermino, string estatus, string nombre)
        {
            string connectionString = _connectionString;

            List<Tabla_asistenciaControlGH> resultados = new List<Tabla_asistenciaControlGH>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"SELECT NUM_EMPLEADO, NOMBRE, FECHA, ENTRADA, SALIDA, ESTATUS, HORAS_TRABAJADAS, COMENTARIOS 
                       FROM AsistenciaInfo 
                       WHERE SUCURSAL = @Sucursal";

                List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Sucursal", sucursal)
        };

                // Forma 1: Búsqueda por fechas
                if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaTermino) && string.IsNullOrEmpty(estatus) && string.IsNullOrEmpty(nombre))
                {
                    sql += " AND FECHA BETWEEN @FechaInicio AND @FechaTermino ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@FechaInicio", fechaInicio));
                    parameters.Add(new SqlParameter("@FechaTermino", fechaTermino));
                }
                // Forma 2: Búsqueda por estatus
                else if (string.IsNullOrEmpty(fechaInicio) && string.IsNullOrEmpty(fechaTermino) && !string.IsNullOrEmpty(estatus) && string.IsNullOrEmpty(nombre))
                {
                    sql += " AND ESTATUS = @Estatus ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@Estatus", estatus));
                }
                // Forma 3: Búsqueda por fechas y estatus
                else if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaTermino) && !string.IsNullOrEmpty(estatus) && string.IsNullOrEmpty(nombre))
                {
                    sql += " AND FECHA BETWEEN @FechaInicio AND @FechaTermino AND ESTATUS = @Estatus ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@FechaInicio", fechaInicio));
                    parameters.Add(new SqlParameter("@FechaTermino", fechaTermino));
                    parameters.Add(new SqlParameter("@Estatus", estatus));
                }
                // Forma 4: Búsqueda por nombre
                else if (string.IsNullOrEmpty(fechaInicio) && string.IsNullOrEmpty(fechaTermino) && string.IsNullOrEmpty(estatus) && !string.IsNullOrEmpty(nombre))
                {
                    sql += " AND NOMBRE = @Nombre ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                }
                // Forma 5: Búsqueda por fechas, estatus y nombre
                else if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaTermino) && !string.IsNullOrEmpty(estatus) && !string.IsNullOrEmpty(nombre))
                {
                    sql += " AND FECHA BETWEEN @FechaInicio AND @FechaTermino AND ESTATUS = @Estatus AND NOMBRE = @Nombre ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@FechaInicio", fechaInicio));
                    parameters.Add(new SqlParameter("@FechaTermino", fechaTermino));
                    parameters.Add(new SqlParameter("@Estatus", estatus));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                }
                // Forma 6: Búsqueda por fechas y nombre
                else if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaTermino) && string.IsNullOrEmpty(estatus) && !string.IsNullOrEmpty(nombre))
                {
                    sql += " AND FECHA BETWEEN @FechaInicio AND @FechaTermino AND NOMBRE = @Nombre ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@FechaInicio", fechaInicio));
                    parameters.Add(new SqlParameter("@FechaTermino", fechaTermino));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                }
                // Forma 7: Búsqueda por estatus y nombre
                else if (string.IsNullOrEmpty(fechaInicio) && string.IsNullOrEmpty(fechaTermino) && !string.IsNullOrEmpty(estatus) && !string.IsNullOrEmpty(nombre))
                {
                    sql += " AND ESTATUS = @Estatus AND NOMBRE = @Nombre ORDER BY NOMBRE, FECHA DESC";
                    parameters.Add(new SqlParameter("@Estatus", estatus));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                }

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tabla_asistenciaControlGH vacacion = new Tabla_asistenciaControlGH
                            {
                                NUM_EMPLEADO = reader["NUM_EMPLEADO"].ToString(),
                                NOMBRE = reader["NOMBRE"].ToString(),
                                FECHA = Convert.ToDateTime(reader["FECHA"]).ToString("yyyy-MM-dd"),
                                ENTRADA = reader["ENTRADA"].ToString(),
                                SALIDA = reader["SALIDA"].ToString(),
                                ESTATUS = reader["ESTATUS"].ToString(),
                                HORAS_TRABAJADAS = reader["HORAS_TRABAJADAS"].ToString(),
                                JUSTIFICACION = reader["COMENTARIOS"].ToString(),
                            };

                            resultados.Add(vacacion);
                        }
                    }
                }
            }

            return Json(resultados);
        }


        [HttpPost]
        public ActionResult filtroAsisCORPO(string sucursal, string fechaInicio, string fechaTermino, string emp, string estatus)
        {
            if (string.IsNullOrEmpty(sucursal))
                return Json(new List<Tabla_asistenciaControlGH>());

            string connectionString = _connectionString;
            List<Tabla_asistenciaControlGH> resultados = new List<Tabla_asistenciaControlGH>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                StringBuilder sql = new StringBuilder(@"
                    SELECT 
                        NUM_EMPLEADO, 
                        NOMBRE, 
                        FECHA, 
                        ENTRADA, 
                        SALIDA, 
                        ESTATUS, 
                        HORAS_TRABAJADAS, 
                        COMENTARIOS
                    FROM AsistenciaInfo
                    WHERE SUCURSAL = @Sucursal");

                List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Sucursal", SqlDbType.NVarChar, 100) { Value = sucursal }
        };

                if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaTermino))
                {
                    sql.Append(" AND FECHA BETWEEN @FechaInicio AND @FechaTermino");
                    parameters.Add(new SqlParameter("@FechaInicio", SqlDbType.Date) { Value = DateTime.Parse(fechaInicio).Date });
                    parameters.Add(new SqlParameter("@FechaTermino", SqlDbType.Date) { Value = DateTime.Parse(fechaTermino).Date });
                }

                if (!string.IsNullOrEmpty(estatus))
                {
                    sql.Append(" AND ESTATUS = @Estatus");
                    parameters.Add(new SqlParameter("@Estatus", SqlDbType.NVarChar, 50) { Value = estatus });
                }

                if (!string.IsNullOrEmpty(emp))
                {
                    sql.Append(" AND NOMBRE LIKE @EmpNombre");
                    parameters.Add(new SqlParameter("@EmpNombre", SqlDbType.NVarChar, 200) { Value = emp + "%" });
                }

                sql.Append(" ORDER BY FECHA DESC");

                using (SqlCommand command = new SqlCommand(sql.ToString(), connection))
                {
                    command.CommandTimeout = 60;
                    command.Parameters.AddRange(parameters.ToArray());

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SequentialAccess))
                    {
                        // OPTIMIZACIÓN CLAVE: Obtener ordinales una sola vez
                        int numEmpleadoOrd = reader.GetOrdinal("NUM_EMPLEADO");
                        int nombreOrd = reader.GetOrdinal("NOMBRE");
                        int fechaOrd = reader.GetOrdinal("FECHA");
                        int entradaOrd = reader.GetOrdinal("ENTRADA");
                        int salidaOrd = reader.GetOrdinal("SALIDA");
                        int estatusOrd = reader.GetOrdinal("ESTATUS");
                        int horasOrd = reader.GetOrdinal("HORAS_TRABAJADAS");
                        int comentariosOrd = reader.GetOrdinal("COMENTARIOS");

                        // Pre-asignar capacidad si esperas muchos resultados
                        int estimatedCapacity = 1000;
                        resultados = new List<Tabla_asistenciaControlGH>(estimatedCapacity);

                        while (reader.Read())
                        {
                            resultados.Add(new Tabla_asistenciaControlGH
                            {
                                NUM_EMPLEADO = reader.IsDBNull(numEmpleadoOrd) ? string.Empty : reader.GetString(numEmpleadoOrd),
                                NOMBRE = reader.IsDBNull(nombreOrd) ? string.Empty : reader.GetString(nombreOrd),
                                FECHA = reader.IsDBNull(fechaOrd) ? string.Empty : reader.GetDateTime(fechaOrd).ToString("yyyy-MM-dd"),
                                ENTRADA = reader.IsDBNull(entradaOrd) ? string.Empty : reader.GetString(entradaOrd),
                                SALIDA = reader.IsDBNull(salidaOrd) ? string.Empty : reader.GetString(salidaOrd),
                                ESTATUS = reader.IsDBNull(estatusOrd) ? string.Empty : reader.GetString(estatusOrd),
                                HORAS_TRABAJADAS = reader.IsDBNull(horasOrd) ? string.Empty : reader.GetString(horasOrd),
                                JUSTIFICACION = reader.IsDBNull(comentariosOrd) ? string.Empty : reader.GetString(comentariosOrd)
                            });
                        }
                    }
                }
            }

            // OPTIMIZACIÓN: Usar MaxJsonLength para evitar errores con datos grandes
            return new JsonResult
            {
                Data = resultados,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }




        [HttpPost]
        public ActionResult ActualizarRegistroControl(string numEmpleado, string fecha, string nuevoEstatus, string entrada, string salida, string horasTrabajadas)
        {
            try
            {
                string connectionString = _connectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = @"
                UPDATE AsistenciaInfo 
                SET ESTATUS = @NuevoEstatus, 
                    ENTRADA = @Entrada, 
                    SALIDA = @Salida, 
                    HORAS_TRABAJADAS = @HorasTrabajadas,
                    COMENTARIOS = @Comentarios
                WHERE NUM_EMPLEADO = @NumEmpleado AND FECHA = @Fecha";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@NuevoEstatus", nuevoEstatus);
                        command.Parameters.AddWithValue("@Entrada", entrada);
                        command.Parameters.AddWithValue("@Salida", salida);
                        command.Parameters.AddWithValue("@HorasTrabajadas", horasTrabajadas);
                        command.Parameters.AddWithValue("@Comentarios", $"{nuevoEstatus}");
                        command.Parameters.AddWithValue("@NumEmpleado", numEmpleado);
                        command.Parameters.AddWithValue("@Fecha", fecha);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Json(new { success = true, message = "Registro actualizado correctamente" });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró el registro para actualizar" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar el registro: " + ex.Message });
            }
        }




        [HttpPost]
        public ActionResult ObtenerEmpleadosPorSucursalAsis(string sucursal)
        {
            string connectionString = _connectionString;
            List<Empleado> empleados = new List<Empleado>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                //string sql = @"SELECT U.Nombre FROM USUARIOS U INNER JOIN Empresas E ON U.Id_Empresa = E.Id_Empresa WHERE E.Sucursal = @Sucursal ORDER BY U.Nombre";
                string sql = @"SELECT DISTINCT NOMBRE FROM AsistenciaInfo WHERE SUCURSAL = @Sucursal ORDER BY NOMBRE";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", sucursal);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Empleado empleado = new Empleado
                            {
                                Nombre = reader["Nombre"].ToString()
                            };
                            empleados.Add(empleado);
                        }
                    }
                }
            }

            return Json(empleados, JsonRequestBehavior.AllowGet);
        }













        [HttpPost]
        public JsonResult RegistrarSolicitud(Usuarios solicitud)
        {
            bool insertUsuarios3 = false;
            bool insertLanzamiento = false;
            bool yaRegistrado = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        // 1. Validar si ya existe en Lanzamiento
                        string queryLanzamiento = "SELECT COUNT(*) FROM Lanzamiento WHERE Correo = @Correo";
                        using (SqlCommand cmdCheckLanzamiento = new SqlCommand(queryLanzamiento, conn, transaction))
                        {
                            cmdCheckLanzamiento.Parameters.AddWithValue("@Correo", solicitud.Correo);
                            int countLanzamiento = (int)cmdCheckLanzamiento.ExecuteScalar();
                            if (countLanzamiento > 0)
                            {
                                yaRegistrado = true;
                            }
                        }

                        if (yaRegistrado)
                        {
                            transaction.Rollback(); // No hacemos nada si ya está registrado
                            return Json(new { exito = false, mensaje = "Este correo ya se ha registrado." });
                        }

                        // 2. Validar si ya existe en USUARIOS
                        string queryUsuarios3 = "SELECT COUNT(*) FROM USUARIOS WHERE Correo = @Correo";
                        using (SqlCommand cmdCheckUsuarios3 = new SqlCommand(queryUsuarios3, conn, transaction))
                        {
                            cmdCheckUsuarios3.Parameters.AddWithValue("@Correo", solicitud.Correo);
                            int countUsuarios3 = (int)cmdCheckUsuarios3.ExecuteScalar();
                            if (countUsuarios3 == 0)
                            {
                                // Insertar en USUARIOS
                                string queryInsertUsuarios3 = @"INSERT INTO USUARIOS (NumEmpleado, Nombre, Sucursal, Correo, Contraseña, Token, Puesto, Estatus)
                                VALUES (@NumEmpleado, @Nombre, @Sucursal, @Correo, @Contraseña, @Token, @Puesto, @Estado)";

                                using (SqlCommand cmdInsertUsuarios3 = new SqlCommand(queryInsertUsuarios3, conn, transaction))
                                {
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@NumEmpleado", solicitud.NumEmpleado);
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Nombre", solicitud.Nombre);
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Sucursal", solicitud.Sucursal);
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Correo", solicitud.Correo);
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Contraseña", "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4");
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Token", "NINGUNO");
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Puesto", solicitud.Puesto);
                                    cmdInsertUsuarios3.Parameters.AddWithValue("@Estado", "ACTIVO");

                                    int rowsAffected1 = cmdInsertUsuarios3.ExecuteNonQuery();
                                    insertUsuarios3 = rowsAffected1 > 0;
                                }
                            }
                        }

                        // 3. Insertar siempre en Lanzamiento
                        string queryInsertLanzamiento = @"INSERT INTO Lanzamiento (NumEmpleado, Nombre, Sucursal, Correo, Puesto)
                                VALUES (@NumEmpleado, @Nombre, @Sucursal, @Correo, @Puesto)";

                        using (SqlCommand cmdInsertLanzamiento = new SqlCommand(queryInsertLanzamiento, conn, transaction))
                        {
                            cmdInsertLanzamiento.Parameters.AddWithValue("@NumEmpleado", solicitud.NumEmpleado);
                            cmdInsertLanzamiento.Parameters.AddWithValue("@Nombre", solicitud.Nombre);
                            cmdInsertLanzamiento.Parameters.AddWithValue("@Sucursal", solicitud.Sucursal);
                            cmdInsertLanzamiento.Parameters.AddWithValue("@Correo", solicitud.Correo);
                            cmdInsertLanzamiento.Parameters.AddWithValue("@Puesto", solicitud.Puesto);

                            int rowsAffected2 = cmdInsertLanzamiento.ExecuteNonQuery();
                            insertLanzamiento = rowsAffected2 > 0;
                        }

                        transaction.Commit();
                    }
                }

                return Json(new { exito = true, insertUsuarios3, insertLanzamiento });
            }
            catch (Exception ex)
            {
                return Json(new { exito = false, mensaje = ex.Message });
            }
        }























        [HttpPost]
        public JsonResult AgregarRegistroInv(
        string nomenclatura, string estado, string estadoLap, string estadoImpre, string estadoPC,
        string estadoMoni, string estadoTab, string estadoPant, string estadoTel,
        string estadoMulti, string estadoEtiq, string estadoPro, string estadoTran, string estadoBas,
        string estadoCJ, string estadoWT, string estadoBC, string estadoDM, string estadoML,
        string estadoRT, string estadoATV, string estadoSV, string estadoNS, string estadoAP,
        string estadoCH, string estadoVCI, string estadoCMT, string estadoMD, string estadoNB,
        string estadoFT, string estadoUPS, string estadoRDP,
        string estadoDVR, string estadoNC, string estadoMTR, string estadoVW, string estadoDD,
        string estadoHUB, string estadoST, string estadoNUC, string estadoITR, string estadoPP,
        string estadoFS, string estadoPY, string estadoTR,
        string tipo, string agencia, string marca,
        string serie, string modelo, string memoria, string edd, string proc, string ip,
        string correo, string nombre, string usuario, string departamento, string puesto,
        string observaciones, string proveedor, string velocidadProcesador,
        string impresora, string modeloImpresora, string monitor,
        string mouse, string teclado, string extencion, string marcaTelefono,
        string tipoIp, string so, string office, string antivirus, string AntiVLap, string AntiVPC,
        string AntiVSV, string AntiVNC, string AntiVNUC, string dms, string nombreArchivo = null)
        {

            // Validaciones iniciales
            if (string.IsNullOrEmpty(monitor)) monitor = "no";
            if (string.IsNullOrEmpty(mouse)) mouse = "no";
            if (string.IsNullOrEmpty(teclado)) teclado = "no";


            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();


                // Validar si la serie ya existe en la base de datos
                string checkSql = "SELECT COUNT(1) FROM Inventario WHERE E_Serie = @Serie";
                using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Serie", serie);
                    int count = (int)checkCommand.ExecuteScalar();
                    if (count > 0)
                    {
                        return Json(new { success = false, message = "El número de serie ya existe en el inventario." });
                    }
                }


                // Declarar la sentencia SQL
                string insertSql = "";

                // Declarar el comando SQL
                using (SqlCommand insertCommand = new SqlCommand())
                {
                    insertCommand.Connection = connection;

                    // Dependiendo del tipo, construir la sentencia SQL y asignar parámetros
                    switch (tipo.ToUpper())
                    {
                        case "CELULAR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_Proc, E_IP, U_Correo, U_Nombre, 
                                Departamento, Puesto, Observaciones, Proveedor 
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Proc, @IP, @Correo, @Nombre, 
                                @Departamento, @Puesto, @Observaciones, @Proveedor
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estado);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Proc", proc);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            insertCommand.Parameters.AddWithValue("@Proveedor", proveedor);

                            break;

                        case "LAPTOP":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_Proc, E_VelProc, E_Impresora, E_Modelo_Impresora,
                                E_Monitor, E_Mouse, E_Teclado, T_Extencion, T_Marca, E_IP, E_TIPO_IP,
                                SW_SO, SW_Office, SW_AntiV, SW_DMS, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones, Proveedor
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Proc,@VelocidadProcesador, @Impresora, @ModeloImpresora,
                                @Monitor, @Mouse, @Teclado, @Extencion, @MarcaTelefono, @IP, @TipoIp, 
                                @SO, @Office, @Antivirus, @DMS, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones, @Proveedor
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoLap);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Proc", proc);
                            insertCommand.Parameters.AddWithValue("@VelocidadProcesador", velocidadProcesador);
                            insertCommand.Parameters.AddWithValue("@Impresora", impresora);
                            insertCommand.Parameters.AddWithValue("@ModeloImpresora", modeloImpresora);
                            insertCommand.Parameters.AddWithValue("@Monitor", monitor);
                            insertCommand.Parameters.AddWithValue("@Mouse", mouse);
                            insertCommand.Parameters.AddWithValue("@Teclado", teclado);
                            insertCommand.Parameters.AddWithValue("@Extencion", extencion);
                            insertCommand.Parameters.AddWithValue("@MarcaTelefono", marcaTelefono);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Office", office);
                            insertCommand.Parameters.AddWithValue("@Antivirus", AntiVLap);
                            insertCommand.Parameters.AddWithValue("@DMS", dms);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            insertCommand.Parameters.AddWithValue("@Proveedor", proveedor);
                            break;

                        case "IMPRESORA":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_IP, E_TIPO_IP, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @IP, @E_TIPO_IP, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoImpre);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@E_TIPO_IP", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "PC":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_Proc, E_VelProc, E_Impresora, E_Modelo_Impresora,
                                E_Monitor, E_Mouse, E_Teclado, T_Extencion, T_Marca, E_IP, E_TIPO_IP,
                                SW_SO, SW_Office, SW_AntiV, SW_DMS, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones, Proveedor
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Proc,@VelocidadProcesador, @Impresora, @ModeloImpresora,
                                @Monitor, @Mouse, @Teclado, @Extencion, @MarcaTelefono, @IP, @TipoIp, 
                                @SO, @Office, @Antivirus, @DMS, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones, @Proveedor
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoPC);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Proc", proc);
                            insertCommand.Parameters.AddWithValue("@VelocidadProcesador", velocidadProcesador);
                            insertCommand.Parameters.AddWithValue("@Impresora", impresora);
                            insertCommand.Parameters.AddWithValue("@ModeloImpresora", modeloImpresora);
                            insertCommand.Parameters.AddWithValue("@Monitor", monitor);
                            insertCommand.Parameters.AddWithValue("@Mouse", mouse);
                            insertCommand.Parameters.AddWithValue("@Teclado", teclado);
                            insertCommand.Parameters.AddWithValue("@Extencion", extencion);
                            insertCommand.Parameters.AddWithValue("@MarcaTelefono", marcaTelefono);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Office", office);
                            insertCommand.Parameters.AddWithValue("@Antivirus", AntiVPC);
                            insertCommand.Parameters.AddWithValue("@DMS", dms);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            insertCommand.Parameters.AddWithValue("@Proveedor", proveedor);
                            break;

                        case "MONITOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones, Proveedor
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones, @Proveedor
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoMoni);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            insertCommand.Parameters.AddWithValue("@Proveedor", proveedor);
                            break;

                        case "TABLET":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_Proc, E_VelProc, SW_SO, U_Correo, U_Nombre,
                                U_Usuario, Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Proc,@VelocidadProcesador, @SO,
                                @Correo, @Nombre, @Usuario, @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoTab);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Proc", proc);
                            insertCommand.Parameters.AddWithValue("@VelocidadProcesador", velocidadProcesador);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "PANTALLA":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoPant);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "TELEFONO":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                T_Extencion, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Extencion, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoTel);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Extencion", extencion);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "MULTIFUNCIONAL":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                E_IP, E_TIPO_IP, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @IP, @TipoIp, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoMulti);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "ETIQUETADORA":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_IP, E_TIPO_IP, SW_SO, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @IP, @TipoIp, @SO, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoEtiq);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "TRANSMISOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoTran);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "BASE":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoBas);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "CONSOLA_JUEGOS":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoCJ);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "LAPIZ_DIGITAL":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoBas);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "VCI":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoVCI);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "REPLICADOR_PUERTOS":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoBas);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "WALKIE_TALKIE":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoWT);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "BOCINA":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoBC);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "DIADEMA":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoDM);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;
                        case "MANOS_LIBRES":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoML);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "ROUTER":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                E_IP, E_TIPO_IP, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @IP, @TipoIp, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoRT);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "ANTENA_TV":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoATV);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "SERVIDOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Memoria, E_EDD, E_Proc, E_VelProc, E_IP, E_TIPO_IP,
                                SW_SO, SW_Office, SW_AntiV, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Memoria, @EDD, @Proc,@VelocidadProcesador, @IP, @TipoIp, 
                                @SO, @Office, @Antivirus, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoSV);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Memoria", memoria);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Proc", proc);
                            insertCommand.Parameters.AddWithValue("@VelocidadProcesador", velocidadProcesador);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Office", office);
                            insertCommand.Parameters.AddWithValue("@Antivirus", AntiVSV);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "NASS":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_IP, E_TIPO_IP, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @IP, @TipoIp, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoNS);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "ACCESS_POINT":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                E_IP, E_TIPO_IP, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @IP, @TipoIp, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoAP);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "CHECADOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoCH);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "CONMUTADOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoCMT);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "MODEM":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoMD);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "NO-BREAK":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoNB);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "FORTINET":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoFT);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "UPS":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoUPS);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "REPLICADOR-PUERTOS":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoRDP);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "HUB":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo,
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoHUB);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "DISCO-DURO":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo,
                                E_EDD, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @EDD, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoDD);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@EDD", edd);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "NC":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Impresora, E_Modelo_Impresora, E_Monitor, E_Mouse, E_Teclado,
                                T_Extencion, T_Marca, E_IP, E_TIPO_IP,
                                SW_SO, SW_Office, SW_AntiV, SW_DMS, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Impresora, @ModeloImpresora,@Monitor, @Mouse, @Teclado,
                                @Extencion, @MarcaTelefono, @IP, @TipoIp, 
                                @SO, @Office, @Antivirus, @DMS, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoNC);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Impresora", impresora);
                            insertCommand.Parameters.AddWithValue("@ModeloImpresora", modeloImpresora);
                            insertCommand.Parameters.AddWithValue("@Monitor", monitor);
                            insertCommand.Parameters.AddWithValue("@Mouse", mouse);
                            insertCommand.Parameters.AddWithValue("@Teclado", teclado);
                            insertCommand.Parameters.AddWithValue("@Extencion", extencion);
                            insertCommand.Parameters.AddWithValue("@MarcaTelefono", marcaTelefono);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@SO", so);
                            insertCommand.Parameters.AddWithValue("@Office", office);
                            insertCommand.Parameters.AddWithValue("@Antivirus", AntiVNC);
                            insertCommand.Parameters.AddWithValue("@DMS", dms);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "MULTIPLEXOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoMTR);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "DVR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoDVR);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "VIDEO-WALL":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoVW);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "SWITCH":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoST);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "NUC":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                E_Monitor, E_Mouse, E_Teclado, T_Extencion, T_Marca, E_IP, E_TIPO_IP,
                                SW_Office, SW_AntiV, SW_DMS, U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Monitor, @Mouse, @Teclado, @Extencion, @MarcaTelefono, @IP, @TipoIp, 
                                @Office, @Antivirus, @DMS, @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoNUC);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Monitor", monitor);
                            insertCommand.Parameters.AddWithValue("@Mouse", mouse);
                            insertCommand.Parameters.AddWithValue("@Teclado", teclado);
                            insertCommand.Parameters.AddWithValue("@Extencion", extencion);
                            insertCommand.Parameters.AddWithValue("@MarcaTelefono", marcaTelefono);
                            insertCommand.Parameters.AddWithValue("@IP", ip);
                            insertCommand.Parameters.AddWithValue("@TipoIp", tipoIp);
                            insertCommand.Parameters.AddWithValue("@Office", office);
                            insertCommand.Parameters.AddWithValue("@Antivirus", AntiVNUC);
                            insertCommand.Parameters.AddWithValue("@DMS", dms);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "INTERCOMUNICADOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoITR);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "PATCH_PANEL":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoPP);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "PROYECTOR":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoPY);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;

                        case "TRANSMISOR_RE":
                            insertSql = @"
                            INSERT INTO Inventario (
                                NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, 
                                U_Correo, U_Nombre, U_Usuario, 
                                Departamento, Puesto, Observaciones
                            ) 
                            VALUES (
                                @Nomenclatura, @Estado, @Tipo, @Agencia, @Marca, @Serie, @Modelo, 
                                @Correo, @Nombre, @Usuario, 
                                @Departamento, @Puesto, @Observaciones
                            )";

                            insertCommand.Parameters.AddWithValue("@Nomenclatura", nomenclatura);
                            insertCommand.Parameters.AddWithValue("@Estado", estadoTR);
                            insertCommand.Parameters.AddWithValue("@Tipo", tipo);
                            insertCommand.Parameters.AddWithValue("@Agencia", agencia);
                            insertCommand.Parameters.AddWithValue("@Marca", marca);
                            insertCommand.Parameters.AddWithValue("@Serie", serie);
                            insertCommand.Parameters.AddWithValue("@Modelo", modelo);
                            insertCommand.Parameters.AddWithValue("@Correo", correo);
                            insertCommand.Parameters.AddWithValue("@Nombre", nombre);
                            insertCommand.Parameters.AddWithValue("@Usuario", usuario);
                            insertCommand.Parameters.AddWithValue("@Departamento", departamento);
                            insertCommand.Parameters.AddWithValue("@Puesto", puesto);
                            insertCommand.Parameters.AddWithValue("@Observaciones", observaciones);
                            break;


                        default:
                            return Json(new { success = false, message = "Tipo no reconocido." });
                    }



                    // Asignar la consulta SQL final al comando
                    insertCommand.CommandText = insertSql;

                    // Ejecutar el comando
                    int rowsAffected = insertCommand.ExecuteNonQuery();

                    // Verificar si la inserción fue exitosa
                    if (rowsAffected > 0)
                    {
                        return Json(new { success = true, tipo = tipo });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Error al agregar el registro." });
                    }
                }
            }
        }


        [HttpGet]
        public JsonResult ObtenerDatosActualizados(string tipo, string agencia, string upload)
        {
            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query;
                string orderByClause = "ORDER BY ID DESC";

                // Determina la consulta SQL basada en el tipo de artículo
                if (tipo == "CELULAR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CELULAR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "LAPTOP")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'LAPTOP' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "IMPRESORA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'IMPRESORA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PC")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PC' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MONITOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MONITOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TABLET")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TABLET' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PANTALLA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PANTALLA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TELEFONO")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TELEFONO' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MULTIFUNCIONAL")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MULTIFUNCIONAL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ETIQUETADORA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ETIQUETADORA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PROYECTOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PROYECTOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TRANSMISOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TRANSMISOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "CONSOLA_JUEGOS")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CONSOLA_JUEGOS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VCI")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VCI' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VIDEO_WALL")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VIDEO_WALL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "WALKIE_TALKIE")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'WALKIE_TALKIE' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "BOCINA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'BOCINA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DIADEMA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DIADEMA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MANOS_LIBRES")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MANOS_LIBRES' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ROUTER")  // RT - ROUTER
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ROUTER' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ANTENA_TV")  // ATV - ANTENA_TV
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ANTENA_TV' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "SERVIDOR")  // SV - SERVIDOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'SERVIDOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NASS")  // NS - NASS
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NASS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ACCESS_POINT")  // AP - ACCESS_POINT
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ACCESS_POINT' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "CHECADOR")  // CH - CHECADOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CHECADOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "CONMUTADOR")  // CMT - CONMUTADOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CONMUTADOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MODEM")  // MD - MODEM
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MODEM' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NO-BREAK")  // NB - NO-BREAK
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NO-BREAK' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "FORTINET")  // FT - FORTINET
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'FORTINET' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "UPS")  // UPS - UPS
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'UPS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "REPLICADOR-PUERTOS")  // RDP - REPLICADOR_PUERTOS
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'REPLICADOR-PUERTOS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "HUB")  // HUB - HUB
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'HUB' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DISCO-DURO")  // DD - DISCO-DURO
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DISCO-DURO' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NC")  // NC - NC
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NC' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MULTIPLEXOR")  // MTR - MULTIPLEXOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MULTIPLEXOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DVR")  // DVR - DVR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DVR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VIDEO-WALL")  // VW - VIDEO-WALL
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VIDEO-WALL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "SWITCH")  // ST - SWITCH
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'SWITCH' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NUC")  // NUC
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NUC' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "INTERCOMUNICADOR")  // ITR - INTERCOMUNICADOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'INTERCOMUNICADOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PATCH_PANEL")  // PP - PATCH_PANEL
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PATCH_PANEL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PROYECTOR")  // PY - PROYECTOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PROYECTOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TRANSMISOR_RE")  // TR - TRANSMISOR_RE
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TRANSMISOR_RE' AND Agencia = @Agencia {orderByClause}";
                }




                else
                {
                    query = $"SELECT * FROM ROL WHERE Agencia = @Agencia {orderByClause}"; // Para tipos desconocidos
                }



                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Agrega el parámetro agencia al comando
                    command.Parameters.AddWithValue("@Agencia", agencia);

                    SqlDataReader reader = command.ExecuteReader();
                    var result = new List<object>();

                    while (reader.Read())
                    {
                        result.Add(new
                        {
                            ID = reader["ID"],
                            Nomenclatura = reader.IsDBNull(reader.GetOrdinal("Nomenclatura")) ? "" : reader["Nomenclatura"].ToString(),
                            E_Estado = reader.IsDBNull(reader.GetOrdinal("E_Estado")) ? "" : reader["E_Estado"].ToString(),
                            tipo = reader.IsDBNull(reader.GetOrdinal("E_Tipo")) ? "" : reader["E_Tipo"].ToString(),
                            Agencia = reader.IsDBNull(reader.GetOrdinal("Agencia")) ? "" : reader["Agencia"].ToString(),
                            E_Marca = reader.IsDBNull(reader.GetOrdinal("E_Marca")) ? "" : reader["E_Marca"].ToString(),
                            E_Serie = reader.IsDBNull(reader.GetOrdinal("E_Serie")) ? "" : reader["E_Serie"].ToString(),
                            E_Modelo = reader.IsDBNull(reader.GetOrdinal("E_Modelo")) ? "" : reader["E_Modelo"].ToString(),
                            E_Memoria = reader.IsDBNull(reader.GetOrdinal("E_Memoria")) ? "" : reader["E_Memoria"].ToString(),
                            E_EDD = reader.IsDBNull(reader.GetOrdinal("E_EDD")) ? "" : reader["E_EDD"].ToString(),
                            E_Proc = reader.IsDBNull(reader.GetOrdinal("E_Proc")) ? "" : reader["E_Proc"].ToString(),
                            E_VelProc = reader.IsDBNull(reader.GetOrdinal("E_VelProc")) ? "" : reader["E_VelProc"].ToString(),
                            E_Impresora = reader.IsDBNull(reader.GetOrdinal("E_Impresora")) ? "" : reader["E_Impresora"].ToString(),
                            E_SN_Impresora = reader.IsDBNull(reader.GetOrdinal("E_SN_Impresora")) ? "" : reader["E_SN_Impresora"].ToString(),
                            E_Modelo_Impresora = reader.IsDBNull(reader.GetOrdinal("E_Modelo_Impresora")) ? "" : reader["E_Modelo_Impresora"].ToString(),
                            E_Monitor = reader.IsDBNull(reader.GetOrdinal("E_Monitor")) ? "" : reader["E_Monitor"].ToString(),
                            E_Mouse = reader.IsDBNull(reader.GetOrdinal("E_Mouse")) ? "" : reader["E_Mouse"].ToString(),
                            E_Teclado = reader.IsDBNull(reader.GetOrdinal("E_Teclado")) ? "" : reader["E_Teclado"].ToString(),
                            T_Extencion = reader.IsDBNull(reader.GetOrdinal("T_Extencion")) ? "" : reader["T_Extencion"].ToString(),
                            T_Marca = reader.IsDBNull(reader.GetOrdinal("T_Marca")) ? "" : reader["T_Marca"].ToString(),
                            E_IP = reader.IsDBNull(reader.GetOrdinal("E_IP")) ? "" : reader["E_IP"].ToString(),
                            E_TIPO_IP = reader.IsDBNull(reader.GetOrdinal("E_TIPO_IP")) ? "" : reader["E_TIPO_IP"].ToString(),
                            SW_SO = reader.IsDBNull(reader.GetOrdinal("SW_SO")) ? "" : reader["SW_SO"].ToString(),
                            SW_Office = reader.IsDBNull(reader.GetOrdinal("SW_Office")) ? "" : reader["SW_Office"].ToString(),
                            SW_AntiV = reader.IsDBNull(reader.GetOrdinal("SW_AntiV")) ? "" : reader["SW_AntiV"].ToString(),
                            SW_DMS = reader.IsDBNull(reader.GetOrdinal("SW_DMS")) ? "" : reader["SW_DMS"].ToString(),
                            U_Correo = reader.IsDBNull(reader.GetOrdinal("U_Correo")) ? "" : reader["U_Correo"].ToString(),
                            U_Nombre = reader.IsDBNull(reader.GetOrdinal("U_Nombre")) ? "" : reader["U_Nombre"].ToString(),
                            U_Usuario = reader.IsDBNull(reader.GetOrdinal("U_Usuario")) ? "" : reader["U_Usuario"].ToString(),
                            Departamento = reader.IsDBNull(reader.GetOrdinal("Departamento")) ? "" : reader["Departamento"].ToString(),
                            Puesto = reader.IsDBNull(reader.GetOrdinal("Puesto")) ? "" : reader["Puesto"].ToString(),
                            Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones")) ? "" : reader["Observaciones"].ToString(),
                            Proveedor = reader.IsDBNull(reader.GetOrdinal("Proveedor")) ? "" : reader["Proveedor"].ToString(),
                            FechaCompra = reader.IsDBNull(reader.GetOrdinal("FechaCompra")) ? "" : reader["FechaCompra"].ToString(),
                            NumFactura = reader.IsDBNull(reader.GetOrdinal("NumFactura")) ? "" : reader["NumFactura"].ToString(),
                            Costo = reader.IsDBNull(reader.GetOrdinal("Costo")) ? "" : reader["Costo"].ToString(),
                            NombreArchivo = reader.IsDBNull(reader.GetOrdinal("NombreArchivo")) ? "" : reader["NombreArchivo"].ToString()
                        });

                    }

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
        }


        [HttpGet]
        public JsonResult upload(string tipo, string agencia)
        {
            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query;
                string orderByClause = "ORDER BY ID";

                // Determina la consulta SQL basada en el tipo de artículo
                if (tipo == "CELULAR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CELULAR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "LAPTOP")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'LAPTOP' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "IMPRESORA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'IMPRESORA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PC")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PC' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MONITOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MONITOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TABLET")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TABLET' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PANTALLA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PANTALLA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TELEFONO")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TELEFONO' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MULTIFUNCIONAL")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MULTIFUNCIONAL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ETIQUETADORA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ETIQUETADORA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "PROYECTOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'PROYECTOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "TRANSMISOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'TRANSMISOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "CONSOLA_JUEGOS")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CONSOLA_JUEGOS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VCI")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VCI' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VIDEO_WALL")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VIDEO_WALL' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "WALKIE_TALKIE")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'WALKIE_TALKIE' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "BOCINA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'BOCINA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DIADEMA")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DIADEMA' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MANOS_LIBRES")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MANOS_LIBRES' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ROUTER")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ROUTER' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ANTENA_TV")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ANTENA_TV' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "SERVIDOR")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'SERVIDOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NASS")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NASS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "ACCESS_POINT")
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'ACCESS_POINT' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "REPLICADOR-PUERTOS") // RDP - REPLICADOR_PUERTOS
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'REPLICADOR-PUERTOS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MODEM") // MD - MODEM
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MODEM' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "FORTINET") // FT - FORTINET
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'FORTINET' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "UPS") // UPS - UPS
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'UPS' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NO-BREAK") // NB - NO-BREAK
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NO-BREAK' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "CONMUTADOR") // CMT - CONMUTADOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'CONMUTADOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "HUB") // HUB - HUB
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'HUB' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DISCO-DURO") // DD - DISCO-DURO
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DISCO-DURO' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "NC") // NC - NC
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'NC' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "MULTIPLEXOR") // MTR - MULTIPLEXOR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'MULTIPLEXOR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "DVR") // DVR - DVR
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'DVR' AND Agencia = @Agencia {orderByClause}";
                }
                else if (tipo == "VIDEO-WALL") // VW - VIDEO-WALL
                {
                    query = $"SELECT * FROM Inventario WHERE E_Tipo = 'VIDEO-WALL' AND Agencia = @Agencia {orderByClause}";
                }

                else
                {
                    query = $"SELECT * FROM ROL WHERE Agencia = @Agencia {orderByClause}"; // Para tipos desconocidos
                }




                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Agrega el parámetro agencia al comando
                    command.Parameters.AddWithValue("@Agencia", agencia);

                    SqlDataReader reader = command.ExecuteReader();
                    var result = new List<object>();

                    while (reader.Read())
                    {
                        if (tipo == "CELULAR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_IP = reader["E_IP"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "LAPTOP")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_VelProc = reader["E_VelProc"],  // Campo específico para LAPTOP
                                E_Impresora = reader["E_Impresora"],  // Campo específico para LAPTOP
                                E_Modelo_Impresora = reader["E_Modelo_Impresora"],  // Campo específico para LAPTOP
                                E_Monitor = reader["E_Monitor"],  // Campo específico para LAPTOP
                                E_Mouse = reader["E_Mouse"],  // Campo específico para LAPTOP
                                E_Teclado = reader["E_Teclado"],  // Campo específico para LAPTOP
                                T_Extencion = reader["T_Extencion"],  // Campo específico para LAPTOP
                                T_Marca = reader["T_Marca"],  // Campo específico para LAPTOP
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],  // Campo específico para LAPTOP
                                SW_SO = reader["SW_SO"],  // Campo específico para LAPTOP
                                SW_Office = reader["SW_Office"],  // Campo específico para LAPTOP
                                SW_AntiV = reader["SW_AntiV"],  // Campo específico para LAPTOP
                                SW_DMS = reader["SW_DMS"],  // Campo específico para LAPTOP
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "IMPRESORA")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],  // Campo específico para LAPTOP
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "PC")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_VelProc = reader["E_VelProc"],
                                E_Impresora = reader["E_Impresora"],
                                E_Modelo_Impresora = reader["E_Modelo_Impresora"],
                                E_Monitor = reader["E_Monitor"],
                                E_Mouse = reader["E_Mouse"],
                                E_Teclado = reader["E_Teclado"],
                                T_Extencion = reader["T_Extencion"],
                                T_Marca = reader["T_Marca"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                SW_SO = reader["SW_SO"],
                                SW_Office = reader["SW_Office"],
                                SW_AntiV = reader["SW_AntiV"],
                                SW_DMS = reader["SW_DMS"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "MONITOR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }

                        else if (tipo == "TABLET")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_VelProc = reader["E_VelProc"],
                                SW_SO = reader["SW_SO"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "PANTALLA")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "TELEFONO")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                T_Extencion = reader["T_Extencion"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "MULTIFUNCIONAL")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "ETIQUETADORA")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                SW_SO = reader["SW_SO"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "PROYECTOR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "TRANSMISOR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "CONSOLA_JUEGOS")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "VCI")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "REPLICADOR_PUERTOS")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "VIDEO-WALL")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "WALKIE_TALKIE")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "BOCINA")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "DIADEMA")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "MANOS_LIBRES")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "ROUTER")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "ANTENA_TV")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "SERVIDOR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_VelProc = reader["E_VelProc"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],  // Campo específico para LAPTOP
                                SW_SO = reader["SW_SO"],  // Campo específico para LAPTOP
                                SW_Office = reader["SW_Office"],  // Campo específico para LAPTOP
                                SW_AntiV = reader["SW_AntiV"],  // Campo específico para LAPTOP
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "NASS")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "ACCESS_POINT")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "CHECADOR")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para LAPTOP
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "REPLICADOR-PUERTOS") // RDP - REPLICADOR_PUERTOS
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para REPLICADOR_PUERTOS
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "MODEM") // MD - MODEM
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para MODEM
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "FORTINET") // FT - FORTINET
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para FORTINET
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "UPS") // UPS - UPS
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para UPS
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "NO-BREAK") // NB - NO-BREAK
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para NO-BREAK
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "CONMUTADOR") // CMT - CONMUTADOR
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],  // Campo específico para CONMUTADOR
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        else if (tipo == "HUB")
                        {
                            result.Add(new
                            {
                                ID = reader["ID"],
                                Nomenclatura = reader["Nomenclatura"],
                                E_Estado = reader["E_Estado"],
                                tipo = reader["E_Tipo"],
                                agencia = reader["Agencia"],
                                E_Marca = reader["E_Marca"],
                                E_Serie = reader["E_Serie"],
                                E_Modelo = reader["E_Modelo"],
                                E_Memoria = reader["E_Memoria"],
                                E_EDD = reader["E_EDD"],
                                E_Proc = reader["E_Proc"],
                                E_VelProc = reader["E_VelProc"],
                                E_Impresora = reader["E_Impresora"],
                                E_Modelo_Impresora = reader["E_Modelo_Impresora"],
                                E_Monitor = reader["E_Monitor"],
                                E_Mouse = reader["E_Mouse"],
                                E_Teclado = reader["E_Teclado"],
                                T_Extencion = reader["T_Extencion"],
                                T_Marca = reader["T_Marca"],
                                E_IP = reader["E_IP"],
                                E_TIPO_IP = reader["E_TIPO_IP"],
                                SW_SO = reader["SW_SO"],
                                SW_Office = reader["SW_Office"],
                                SW_AntiV = reader["SW_AntiV"],
                                SW_DMS = reader["SW_DMS"],
                                U_Correo = reader["U_Correo"],
                                U_Nombre = reader["U_Nombre"],
                                U_Usuario = reader["U_Usuario"],
                                Departamento = reader["Departamento"],
                                Puesto = reader["Puesto"],
                                Observaciones = reader["Observaciones"],
                                Proveedor = reader["Proveedor"],
                                NombreArchivo = reader["NombreArchivo"]
                            });
                        }
                        // Puedes añadir más condiciones para otros tipos
                    }

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
        }

















        [HttpPost]
        public JsonResult ModificarRegistroInv(
        int id, string nomenclatura, string estadoM, string estadoTel, string tipo, string agencia, string marca,
        string serie, string modelo, string memoriaM, string edd, string proc, string velProc,
        string impresora, string snImpresora, string modeloImpresora, string monitor,
        string mouse, string teclado, string extencion, string marcaTelefono, string ip,
        string tipoIp, string swSo, string swOffice, string swAntiV, string swDms,
        string correo, string nombre, string usuario, string departamento, string puesto,
        string observaciones, string proveedor)
        {
            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Comprobar el valor actual de Num_Int
                string checkSql = "SELECT Num_Int FROM Inventario WHERE ID = @Id";
                SqlCommand checkCommand = new SqlCommand(checkSql, connection);
                checkCommand.Parameters.AddWithValue("@Id", id);

                object result = checkCommand.ExecuteScalar();
                int numInt = result == DBNull.Value ? 0 : Convert.ToInt32(result);

                // Validar el valor de Num_Int
                if (numInt == 0)
                {
                    numInt = 1; // Si está vacío o es null, asignar 1
                }
                else if (numInt == 1)
                {
                    numInt += 1; // Si ya tiene un valor, sumar 1
                }
                else if (numInt >= 2)
                {
                    return Json(new { success = false, message = "Ya no tiene más intentos permitidos." });
                }

                // Construir la parte dinámica de la consulta basada en el tipo
                string updateSql = "UPDATE Inventario SET Num_Int = @NumInt, ";
                List<SqlParameter> parameters = new List<SqlParameter>();

                // Lista de columnas actualizables
                List<string> columnsToUpdate = new List<string>();

                // Añadir campos a actualizar según el tipo
                if (tipo == "CELULAR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("E_Proc = @Proc");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Proc", proc));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "LAPTOP")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("E_Proc = @Proc");
                    columnsToUpdate.Add("E_VelProc = @VelocidadProcesador");
                    columnsToUpdate.Add("E_Modelo_Impresora = @ModeloImpresora");
                    columnsToUpdate.Add("E_Monitor = @Monitor");
                    columnsToUpdate.Add("E_Mouse = @Mouse");
                    columnsToUpdate.Add("E_Teclado = @Teclado");
                    columnsToUpdate.Add("T_Extencion = @Extencion");
                    columnsToUpdate.Add("T_Marca = @MarcaTelefono");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("SW_Office = @Office");
                    columnsToUpdate.Add("SW_AntiV = @Antivirus");
                    columnsToUpdate.Add("SW_DMS = @DMS");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Proc", proc));
                    parameters.Add(new SqlParameter("@VelocidadProcesador", velProc));
                    parameters.Add(new SqlParameter("@ModeloImpresora", modeloImpresora));
                    parameters.Add(new SqlParameter("@Monitor", monitor));
                    parameters.Add(new SqlParameter("@Mouse", mouse));
                    parameters.Add(new SqlParameter("@Teclado", teclado));
                    parameters.Add(new SqlParameter("@Extencion", extencion));
                    parameters.Add(new SqlParameter("@MarcaTelefono", marcaTelefono));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Office", swOffice));
                    parameters.Add(new SqlParameter("@Antivirus", swAntiV));
                    parameters.Add(new SqlParameter("@DMS", swDms));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "IMPRESORA")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "PC")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("E_Proc = @Proc");
                    columnsToUpdate.Add("E_VelProc = @VelocidadProcesador");
                    columnsToUpdate.Add("E_Modelo_Impresora = @ModeloImpresora");
                    columnsToUpdate.Add("E_Monitor = @Monitor");
                    columnsToUpdate.Add("E_Mouse = @Mouse");
                    columnsToUpdate.Add("E_Teclado = @Teclado");
                    columnsToUpdate.Add("T_Extencion = @Extencion");
                    columnsToUpdate.Add("T_Marca = @MarcaTelefono");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("SW_Office = @Office");
                    columnsToUpdate.Add("SW_AntiV = @Antivirus");
                    columnsToUpdate.Add("SW_DMS = @DMS");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Proc", proc));
                    parameters.Add(new SqlParameter("@VelocidadProcesador", velProc));
                    parameters.Add(new SqlParameter("@ModeloImpresora", modeloImpresora));
                    parameters.Add(new SqlParameter("@Monitor", monitor));
                    parameters.Add(new SqlParameter("@Mouse", mouse));
                    parameters.Add(new SqlParameter("@Teclado", teclado));
                    parameters.Add(new SqlParameter("@Extencion", extencion));
                    parameters.Add(new SqlParameter("@MarcaTelefono", marcaTelefono));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Office", swOffice));
                    parameters.Add(new SqlParameter("@Antivirus", swAntiV));
                    parameters.Add(new SqlParameter("@DMS", swDms));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "MONITOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "TABLET")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("E_Proc = @Proc");
                    columnsToUpdate.Add("E_VelProc = @VelocidadProcesador");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Proc", proc));
                    parameters.Add(new SqlParameter("@VelocidadProcesador", velProc));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "PANTALLA")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "TELEFONO")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("T_Extencion = @Extencion");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Extencion", extencion));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "MULTIFUNCIONAL")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "ETIQUETADORA")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "PROYECTOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "TRANSMISOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "BASE")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "CONSOLA_JUEGOS")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "WALKIE_TALKIE")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "BOCINA")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "DIADEMA")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "MANOS_LIBRES")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "ROUTER")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "ANTENA_TV")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "SERVIDOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Memoria = @Memoria");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("E_Proc = @Proc");
                    columnsToUpdate.Add("E_VelProc = @VelocidadProcesador");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("SW_Office = @Office");
                    columnsToUpdate.Add("SW_AntiV = @Antivirus");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Memoria", memoriaM));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Proc", proc));
                    parameters.Add(new SqlParameter("@VelocidadProcesador", velProc));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Office", swOffice));
                    parameters.Add(new SqlParameter("@Antivirus", swAntiV));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "NASS")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "ACCESS_POINT")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "CHECADOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "VCI")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "CONMUTADOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "MODEM")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "NO-BREAK")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "FORTINET")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "UPS")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "REPLICADOR-PUERTOS")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "HUB")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "DISCO-DURO")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_EDD = @EDD");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@EDD", edd));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "NC")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Modelo_Impresora = @ModeloImpresora");
                    columnsToUpdate.Add("E_Monitor = @Monitor");
                    columnsToUpdate.Add("E_Mouse = @Mouse");
                    columnsToUpdate.Add("E_Teclado = @Teclado");
                    columnsToUpdate.Add("T_Extencion = @Extencion");
                    columnsToUpdate.Add("T_Marca = @MarcaTelefono");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("SW_SO = @SO");
                    columnsToUpdate.Add("SW_Office = @Office");
                    columnsToUpdate.Add("SW_AntiV = @Antivirus");
                    columnsToUpdate.Add("SW_DMS = @DMS");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@ModeloImpresora", modeloImpresora));
                    parameters.Add(new SqlParameter("@Monitor", monitor));
                    parameters.Add(new SqlParameter("@Mouse", mouse));
                    parameters.Add(new SqlParameter("@Teclado", teclado));
                    parameters.Add(new SqlParameter("@Extencion", extencion));
                    parameters.Add(new SqlParameter("@MarcaTelefono", marcaTelefono));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@SO", swSo));
                    parameters.Add(new SqlParameter("@Office", swOffice));
                    parameters.Add(new SqlParameter("@Antivirus", swAntiV));
                    parameters.Add(new SqlParameter("@DMS", swDms));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "MULTIPLEXOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "DVR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "VIDEO-WALL")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "SWITCH")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "NUC")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("E_Monitor = @Monitor");
                    columnsToUpdate.Add("E_Mouse = @Mouse");
                    columnsToUpdate.Add("E_Teclado = @Teclado");
                    columnsToUpdate.Add("T_Extencion = @Extencion");
                    columnsToUpdate.Add("T_Marca = @MarcaTelefono");
                    columnsToUpdate.Add("E_IP = @IP");
                    columnsToUpdate.Add("E_TIPO_IP = @TipoIp");
                    columnsToUpdate.Add("SW_Office = @Office");
                    columnsToUpdate.Add("SW_AntiV = @Antivirus");
                    columnsToUpdate.Add("SW_DMS = @DMS");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Monitor", monitor));
                    parameters.Add(new SqlParameter("@Mouse", mouse));
                    parameters.Add(new SqlParameter("@Teclado", teclado));
                    parameters.Add(new SqlParameter("@Extencion", extencion));
                    parameters.Add(new SqlParameter("@MarcaTelefono", marcaTelefono));
                    parameters.Add(new SqlParameter("@IP", ip));
                    parameters.Add(new SqlParameter("@TipoIp", tipoIp));
                    parameters.Add(new SqlParameter("@Office", swOffice));
                    parameters.Add(new SqlParameter("@Antivirus", swAntiV));
                    parameters.Add(new SqlParameter("@DMS", swDms));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "INTERCOMUNICADOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "PATCH_PANEL")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "PROYECTOR")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }
                else if (tipo == "TRANSMISOR_RE")
                {
                    columnsToUpdate.Add("NOMENCLATURA = @Nomenclatura");
                    columnsToUpdate.Add("E_Estado = @Estado");
                    columnsToUpdate.Add("E_Tipo = @Tipo");
                    columnsToUpdate.Add("Agencia = @Agencia");
                    columnsToUpdate.Add("E_Marca = @Marca");
                    columnsToUpdate.Add("E_Serie = @Serie");
                    columnsToUpdate.Add("E_Modelo = @Modelo");
                    columnsToUpdate.Add("U_Correo = @Correo");
                    columnsToUpdate.Add("U_Nombre = @Nombre");
                    columnsToUpdate.Add("U_Usuario = @Usuario");
                    columnsToUpdate.Add("Departamento = @Departamento");
                    columnsToUpdate.Add("Puesto = @Puesto");
                    columnsToUpdate.Add("Observaciones = @Observaciones");

                    // Añadir parámetros
                    parameters.Add(new SqlParameter("@Nomenclatura", nomenclatura));
                    parameters.Add(new SqlParameter("@Estado", estadoM));
                    parameters.Add(new SqlParameter("@Tipo", tipo));
                    parameters.Add(new SqlParameter("@Agencia", agencia));
                    parameters.Add(new SqlParameter("@Marca", marca));
                    parameters.Add(new SqlParameter("@Serie", serie));
                    parameters.Add(new SqlParameter("@Modelo", modelo));
                    parameters.Add(new SqlParameter("@Correo", correo));
                    parameters.Add(new SqlParameter("@Nombre", nombre));
                    parameters.Add(new SqlParameter("@Usuario", usuario));
                    parameters.Add(new SqlParameter("@Departamento", departamento));
                    parameters.Add(new SqlParameter("@Puesto", puesto));
                    parameters.Add(new SqlParameter("@Observaciones", observaciones));
                }



                if (columnsToUpdate.Count == 0)
                {
                    return Json(new { success = false, message = "Tipo no válido." });
                }

                updateSql += string.Join(", ", columnsToUpdate) + " WHERE ID = @Id";

                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    // Añadir el parámetro de Num_Int y ID
                    updateCommand.Parameters.Add(new SqlParameter("@NumInt", numInt));
                    updateCommand.Parameters.Add(new SqlParameter("@Id", id));

                    // Añadir todos los parámetros dinámicos
                    updateCommand.Parameters.AddRange(parameters.ToArray());

                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        return Json(new { success = true, message = "Registro modificado correctamente." });
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se pudo modificar el registro." });
                    }
                }
            }
        }


        private bool ValidarNumInt(int id, SqlConnection connection)
        {
            string query = "SELECT Num_Int FROM Inventario WHERE ID = @Id";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                object result = command.ExecuteScalar();

                // Verificamos si el resultado es DBNull y si es nulo
                if (result != DBNull.Value && result != null)
                {
                    int numInt = Convert.ToInt32(result);
                    return numInt == 1;
                }
                else
                {
                    // Si el valor es DBNull o nulo, devolvemos false
                    return false;
                }
            }
        }





        [HttpPost]
        public JsonResult UploadPDF(int id)
        {
            // Define la cadena de conexión
            string connectionString = _connectionString;

            try
            {
                // Verificar si se ha recibido un archivo
                if (Request != null && Request.Files.Count > 0)
                {
                    var file = Request.Files[0]; // Obtén el primer archivo

                    // Verificar que el archivo sea un PDF
                    if (file.ContentType != "application/pdf")
                    {
                        return Json(new { success = false, message = "Solo se permiten archivos PDF." });
                    }

                    using (var memoryStream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(memoryStream);
                        byte[] fileData = memoryStream.ToArray();

                        // Guardar archivo en la base de datos
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string updateSql = @"UPDATE Inventario 
                                                SET ArchivoPDF = @ArchivoPDF, NombreArchivo = @NombreArchivo, 
                                                    FechaSubida = @FechaSubida, Extension = @Extension
                                                WHERE ID = @ID";

                            using (SqlCommand command = new SqlCommand(updateSql, connection))
                            {
                                command.Parameters.AddWithValue("@ArchivoPDF", fileData);
                                command.Parameters.AddWithValue("@NombreArchivo", file.FileName);
                                command.Parameters.AddWithValue("@FechaSubida", DateTime.Now);
                                command.Parameters.AddWithValue("@Extension", Path.GetExtension(file.FileName));
                                command.Parameters.AddWithValue("@ID", id);

                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    return Json(new { success = true });
                                }
                                else
                                {
                                    return Json(new { success = false, message = "Error al actualizar la base de datos." });
                                }
                            }
                        }
                    }
                }
                else
                {
                    return Json(new { success = false, message = "No se ha recibido ningún archivo." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public ActionResult DownloadPDF(int id)
        {
            // Define la cadena de conexión
            string connectionString = _connectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ArchivoPDF, NombreArchivo FROM Inventario WHERE ID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                byte[] fileData = reader["ArchivoPDF"] as byte[];
                                string fileName = reader["NombreArchivo"].ToString();

                                if (fileData != null && !string.IsNullOrEmpty(fileName))
                                {
                                    return File(fileData, "application/pdf", fileName);
                                }
                                else
                                {
                                    return new HttpStatusCodeResult(404, "Archivo no encontrado.");
                                }
                            }
                            else
                            {
                                return new HttpStatusCodeResult(404, "Registro no encontrado.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error interno del servidor: " + ex.Message);
            }
        }



















































        [HttpPost]
        public ActionResult GuardarCita(string FechaCita, string HoraInicio, string HoraTermino, string Area, string Solicitante, string Sala, string correo, string Sucursal)
        {
            try
            {
                // Generar un IdCancelacion único alfanumérico de 10 caracteres
                string IdCancelacion = GenerateRandomString(10);

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Validar si existe una cita en la misma sala cuyo horario choque con el solicitado
                    string validationQuery = @"
                    SELECT HoraInicio, HoraTermino 
                    FROM Citas 
                    WHERE FechaCita = @FechaCita 
                    AND Sala = @Sala 
                    AND Sucursal = @Sucursal  -- 🔹 Validar dentro de la misma sucursal
                    AND (
                        (@HoraInicio < HoraTermino AND @HoraInicio >= HoraInicio) OR
                        (@HoraTermino > HoraInicio AND @HoraTermino <= HoraTermino) OR
                        (@HoraInicio <= HoraInicio AND @HoraTermino >= HoraTermino)
                    )";

                    using (SqlCommand validationCommand = new SqlCommand(validationQuery, connection))
                    {
                        validationCommand.Parameters.AddWithValue("@FechaCita", FechaCita);
                        validationCommand.Parameters.AddWithValue("@HoraInicio", HoraInicio);
                        validationCommand.Parameters.AddWithValue("@HoraTermino", HoraTermino);
                        validationCommand.Parameters.AddWithValue("@Sala", Sala);
                        validationCommand.Parameters.AddWithValue("@Sucursal", Sucursal); // 🔹 Nuevo parámetro

                        using (SqlDataReader reader = validationCommand.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                string conflictMessage = "El horario solicitado ya está ocupado en esta sala: ";
                                while (reader.Read())
                                {
                                    conflictMessage += $"({reader["HoraInicio"]} - {reader["HoraTermino"]}), ";
                                }

                                // Retornar mensaje de conflicto
                                return Json(new { success = false, message = conflictMessage.TrimEnd(',', ' ') });
                            }
                        }
                    }

                    // Insertar nueva cita con Sucursal
                    string insertQuery = "INSERT INTO Citas (FechaCita, HoraInicio, HoraTermino, Area, Solicitante, Sala, IdCancelacion, Correo, Sucursal) VALUES (@FechaCita, @HoraInicio, @HoraTermino, @Area, @Solicitante, @Sala, @IdCancelacion, @Correo, @Sucursal)";
                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@FechaCita", FechaCita);
                        insertCommand.Parameters.AddWithValue("@HoraInicio", HoraInicio);
                        insertCommand.Parameters.AddWithValue("@HoraTermino", HoraTermino);
                        insertCommand.Parameters.AddWithValue("@Area", Area);
                        insertCommand.Parameters.AddWithValue("@Solicitante", Solicitante);
                        insertCommand.Parameters.AddWithValue("@Sala", Sala);
                        insertCommand.Parameters.AddWithValue("@IdCancelacion", IdCancelacion);
                        insertCommand.Parameters.AddWithValue("@Correo", correo);
                        insertCommand.Parameters.AddWithValue("@Sucursal", Sucursal); // 🔹 Insertando la sucursal

                        insertCommand.ExecuteNonQuery();
                    }
                }

                // Respuesta en caso de éxito
                return Json(new { success = true, message = "Cita guardada correctamente", IdCancelacion = IdCancelacion });
            }
            catch (Exception ex)
            {
                // Respuesta en caso de error
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }



        // Método para generar un string aleatorio de longitud 'length' con letras y números
        private string GenerateRandomString(int length)
        {
            const string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            char[] randomChars = new char[length];

            for (int i = 0; i < length; i++)
            {
                randomChars[i] = validChars[random.Next(validChars.Length)];
            }

            return new string(randomChars);
        }






        

        [HttpGet]
        public JsonResult ObtenerCitas(string sucursal)
        {
            try
            {
                string connectionString = _connectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Incluir sucursal en la consulta para filtrar las citas
                    string query = "SELECT FechaCita, HoraInicio, HoraTermino, Area, Solicitante, Sala FROM Citas WHERE Sucursal = @Sucursal";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                    SqlDataReader reader = cmd.ExecuteReader();
                    var citas = new List<object>();

                    while (reader.Read())
                    {
                        citas.Add(new
                        {
                            FechaCita = reader["FechaCita"] != DBNull.Value
                                ? Convert.ToDateTime(reader["FechaCita"]).ToString("yyyy-MM-dd")
                                : null,
                            HoraInicio = reader["HoraInicio"] != DBNull.Value
                                ? TimeSpan.Parse(reader["HoraInicio"].ToString()).ToString(@"hh\:mm")
                                : null,
                            HoraTermino = reader["HoraTermino"] != DBNull.Value
                                ? TimeSpan.Parse(reader["HoraTermino"].ToString()).ToString(@"hh\:mm")
                                : null,
                            Area = reader["Area"]?.ToString() ?? "",
                            Solicitante = reader["Solicitante"]?.ToString() ?? "",
                            Sala = reader["Sala"]?.ToString() ?? ""
                        });
                    }

                    return Json(citas, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = $"Error al obtener las citas: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }








        [HttpPost]
        public ActionResult EditarCita(string FechaCita, string HoraInicio, string HoraTermino, string Area, string Sala, string Solicitante, string Codigo)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Validar si existe una cita en la misma sala cuyo horario choque con el solicitado
                    string validationQuery = @"
                    SELECT HoraInicio, HoraTermino 
                    FROM Citas 
                    WHERE FechaCita = @FechaCita 
                    AND Sala = @Sala 
                    AND IdCancelacion <> @Codigo 
                    AND (
                        (@HoraInicio < HoraTermino AND @HoraInicio >= HoraInicio) OR
                        (@HoraTermino > HoraInicio AND @HoraTermino <= HoraTermino) OR
                        (@HoraInicio <= HoraInicio AND @HoraTermino >= HoraTermino)
                    )";

                    using (SqlCommand validationCommand = new SqlCommand(validationQuery, connection))
                    {
                        validationCommand.Parameters.AddWithValue("@FechaCita", FechaCita);
                        validationCommand.Parameters.AddWithValue("@HoraInicio", HoraInicio);
                        validationCommand.Parameters.AddWithValue("@HoraTermino", HoraTermino);
                        validationCommand.Parameters.AddWithValue("@Sala", Sala);
                        validationCommand.Parameters.AddWithValue("@Codigo", Codigo);

                        using (SqlDataReader reader = validationCommand.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                string conflictMessage = "El horario solicitado ya está ocupado en esta sala: ";
                                while (reader.Read())
                                {
                                    conflictMessage += $"({reader["HoraInicio"]} - {reader["HoraTermino"]}), ";
                                }

                                // Retornar mensaje de conflicto
                                return Json(new { success = false, message = conflictMessage.TrimEnd(',', ' ') });
                            }
                        }
                    }

                    // Actualizar cita
                    string updateQuery = @"
                    UPDATE Citas 
                    SET FechaCita = @FechaCita, 
                        HoraInicio = @HoraInicio, 
                        HoraTermino = @HoraTermino, 
                        Area = @Area, 
                        Sala = @Sala, 
                        Solicitante = @Solicitante
                    WHERE IdCancelacion = @Codigo";

                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@FechaCita", FechaCita);
                        updateCommand.Parameters.AddWithValue("@HoraInicio", HoraInicio);
                        updateCommand.Parameters.AddWithValue("@HoraTermino", HoraTermino);
                        updateCommand.Parameters.AddWithValue("@Area", Area);
                        updateCommand.Parameters.AddWithValue("@Sala", Sala);
                        updateCommand.Parameters.AddWithValue("@Solicitante", Solicitante);
                        updateCommand.Parameters.AddWithValue("@Codigo", Codigo);

                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            return Json(new { success = false, message = "No se encontró ninguna cita con el código proporcionado." });
                        }
                    }
                }

                return Json(new { success = true, message = "Cita editada correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }





        [HttpPost]
        public ActionResult CancelarCita(string codigo)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string deleteQuery = "DELETE FROM Citas WHERE IdCancelacion = @Codigo";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Codigo", codigo);

                        int rowsAffected = deleteCommand.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            return Json(new { success = false, message = "No se encontró ninguna cita con el código proporcionado." });
                        }
                    }
                }

                return Json(new { success = true, message = "Cita cancelada correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }








        [HttpPost]
        public JsonResult GetReportLink(string buttonId)
        {
            string connectionString = _connectionString;
            string link = string.Empty;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT Link FROM Reportes WHERE ButtonId = @ButtonId"; // Ajusta el nombre de la tabla y columna
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ButtonId", buttonId);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        link = reader["Link"].ToString();
                    }
                    connection.Close();
                }
            }

            if (!string.IsNullOrEmpty(link))
            {
                return Json(new { success = true, url = link });
            }
            else
            {
                return Json(new { success = false, message = "No se encontró un enlace para este botón." });
            }
        }









        [HttpGet]
        public JsonResult InventarioAdmin(string agencia, string articulo, string id)
        {
            string connectionString = _connectionString;


            var resultados = new List<dynamic>();

            string query = "SELECT * FROM Inventario WHERE 1=1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(agencia))
            {
                query += " AND Agencia = @Agencia";
                parameters.Add(new SqlParameter("@Agencia", agencia));
            }

            if (!string.IsNullOrEmpty(articulo))
            {
                query += " AND E_Tipo = @E_Tipo";
                parameters.Add(new SqlParameter("@E_Tipo", articulo));
            }

            if (!string.IsNullOrEmpty(id))
            {
                query += " AND E_Serie = @E_Serie";
                parameters.Add(new SqlParameter("@E_Serie", id));
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Agregar los parámetros
                        command.Parameters.AddRange(parameters.ToArray());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                var resultadoDinamico = new Dictionary<string, object>();




                                if ((!string.IsNullOrEmpty(articulo) && articulo == "CELULAR" && !string.IsNullOrEmpty(id)) ||
                                (!string.IsNullOrEmpty(articulo) && articulo == "CELULAR" && !string.IsNullOrEmpty(agencia)) ||
                                (!string.IsNullOrEmpty(articulo) && articulo == "CELULAR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "LAPTOP" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "LAPTOP" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "LAPTOP"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "IMPRESORA" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "IMPRESORA" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "IMPRESORA"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "PC" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PC" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PC"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "TABLET" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TABLET" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TABLET"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "PANTALLA" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PANTALLA" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PANTALLA"))
                                {
                                    resultadoDinamico["Nomenclatura"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "TELEFONO" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TELEFONO" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TELEFONO"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "MULTIFUNCIONAL" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MULTIFUNCIONAL" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MULTIFUNCIONAL"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "ETIQUETADORA" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ETIQUETADORA" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ETIQUETADORA"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "CONSOLA_JUEGOS" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CONSOLA_JUEGOS" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CONSOLA_JUEGOS"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR_PUERTOS" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR_PUERTOS" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR_PUERTOS"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "VIDEO-WALL" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "VIDEO-WALL" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "VIDEO-WALL"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "WALKIE_TALKIE" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "WALKIE_TALKIE" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "WALKIE_TALKIE"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "BOCINA" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "BOCINA" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "BOCINA"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "DIADEMA" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DIADEMA" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DIADEMA"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "MANOS_LIBRES" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MANOS_LIBRES" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MANOS_LIBRES"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "ROUTER" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ROUTER" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ROUTER"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "ANTENA_TV" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ANTENA_TV" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ANTENA_TV"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "SERVIDOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "SERVIDOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "SERVIDOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "NASS" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NASS" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NASS"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "ACCESS_POINT" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ACCESS_POINT" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "ACCESS_POINT"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "CHECADOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CHECADOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CHECADOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "VCI" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "VCI" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "VCI"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "CONMUTADOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CONMUTADOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "CONMUTADOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "MODEM" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MODEM" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MODEM"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "NO-BREAK" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NO-BREAK" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NO-BREAK"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "FORTINET" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "FORTINET" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "FORTINET"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "UPS" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "UPS" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "UPS"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR-PUERTOS" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR-PUERTOS" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "REPLICADOR-PUERTOS"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "HUB" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "HUB" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "HUB"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "DISCO-DURO" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DISCO-DURO" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DISCO-DURO"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "NC" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NC" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NC"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "MULTIPLEXOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MULTIPLEXOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "MULTIPLEXOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "DVR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DVR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "DVR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((articulo == "SWITCH" && !string.IsNullOrEmpty(id)) ||
                                    (articulo == "SWITCH" && !string.IsNullOrEmpty(agencia)) ||
                                    (articulo == "SWITCH"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                    // Agregar una propiedad para saber si tiene un archivo PDF
                                    resultadoDinamico["TienePDF"] = reader["ArchivoPDF"] != DBNull.Value;
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "NUC" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NUC" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "NUC"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "INTERCOMUNICADOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "INTERCOMUNICADOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "INTERCOMUNICADOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "PATCH_PANEL" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PATCH_PANEL" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PATCH_PANEL"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "PROYECTOR"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

                                if ((!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR_RE" && !string.IsNullOrEmpty(id)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR_RE" && !string.IsNullOrEmpty(agencia)) ||
                                    (!string.IsNullOrEmpty(articulo) && articulo == "TRANSMISOR_RE"))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];

                                }
                                else if (!string.IsNullOrEmpty(agencia) && articulo.Equals(""))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }
                                else if ((!string.IsNullOrEmpty(id)))
                                {
                                    resultadoDinamico["NOMENCLATURA"] = reader["NOMENCLATURA"];
                                    resultadoDinamico["E_Estado"] = reader["E_Estado"];
                                    resultadoDinamico["E_Tipo"] = reader["E_Tipo"];
                                    resultadoDinamico["Agencia"] = reader["Agencia"];
                                    resultadoDinamico["E_Marca"] = reader["E_Marca"];
                                    resultadoDinamico["E_Serie"] = reader["E_Serie"];
                                    resultadoDinamico["E_Modelo"] = reader["E_Modelo"];
                                    resultadoDinamico["E_Memoria"] = reader["E_Memoria"];
                                    resultadoDinamico["E_EDD"] = reader["E_EDD"];
                                    resultadoDinamico["E_Proc"] = reader["E_Proc"];
                                    resultadoDinamico["E_VelProc"] = reader["E_VelProc"];
                                    resultadoDinamico["E_Modelo_Impresora"] = reader["E_Modelo_Impresora"];
                                    resultadoDinamico["E_Monitor"] = reader["E_Monitor"];
                                    resultadoDinamico["E_Mouse"] = reader["E_Mouse"];
                                    resultadoDinamico["E_Teclado"] = reader["E_Teclado"];
                                    resultadoDinamico["T_Extencion"] = reader["T_Extencion"];
                                    resultadoDinamico["T_Marca"] = reader["T_Marca"];
                                    resultadoDinamico["E_IP"] = reader["E_IP"];
                                    resultadoDinamico["E_TIPO_IP"] = reader["E_TIPO_IP"];
                                    resultadoDinamico["SW_SO"] = reader["SW_SO"];
                                    resultadoDinamico["SW_Office"] = reader["SW_Office"];
                                    resultadoDinamico["SW_AntiV"] = reader["SW_AntiV"];
                                    resultadoDinamico["SW_DMS"] = reader["SW_DMS"];
                                    resultadoDinamico["U_Correo"] = reader["U_Correo"];
                                    resultadoDinamico["U_Nombre"] = reader["U_Nombre"];
                                    resultadoDinamico["U_Usuario"] = reader["U_Usuario"];
                                    resultadoDinamico["Departamento"] = reader["Departamento"];
                                    resultadoDinamico["Puesto"] = reader["Puesto"];
                                    resultadoDinamico["Observaciones"] = reader["Observaciones"];
                                    resultadoDinamico["Proveedor"] = reader["Proveedor"];
                                    resultadoDinamico["FechaCompra"] = reader["FechaCompra"];
                                    resultadoDinamico["NumFactura"] = reader["NumFactura"];
                                    resultadoDinamico["Costo"] = reader["Costo"];
                                }

















                                // Agregar el resultado dinámico a la lista
                                resultados.Add(resultadoDinamico);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Error: " + ex.Message });
                }
            }

            return Json(resultados, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult EliminarInventario(string id)
        {
            string connectionString = _connectionString;
            string mensaje = "";

            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { success = false, message = "El ID del registro no puede estar vacío." });
                }

                string query = "DELETE FROM Inventario WHERE E_Serie = @E_Serie";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@E_Serie", id);

                        // Ejecutar el comando
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            mensaje = "El registro se eliminó correctamente.";
                            return Json(new { success = true, message = mensaje });
                        }
                        else
                        {
                            mensaje = "No se encontró ningún registro con el ID proporcionado.";
                            return Json(new { success = false, message = mensaje });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return Json(new { success = false, message = "Error al eliminar el registro: " + ex.Message });
            }
        }



        [HttpGet]
        public JsonResult ObtenerRegistroPorId(string id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM Inventario WHERE E_Serie = @Id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var registro = new
                                {
                                    ID = reader["ID"]?.ToString(),
                                    FechaRegistro = reader["FechaRegistro"]?.ToString(),
                                    NOMENCLATURA = reader["NOMENCLATURA"]?.ToString(),
                                    ESTADO = reader["ESTADO"]?.ToString(),
                                    TIPO = reader["TIPO"]?.ToString(),
                                    UBICACION = reader["UBICACION"]?.ToString(),
                                    MARCA = reader["MARCA"]?.ToString(),
                                    SERIE = reader["SERIE"]?.ToString(),
                                    MODELO = reader["MODELO"]?.ToString(),
                                    RAM = reader["RAM"]?.ToString(),
                                    DISCO_DURO = reader["DISCO_DURO"]?.ToString(),
                                    PROCESADOR = reader["PROCESADOR"]?.ToString(),
                                    VELPROC = reader["VELPROC"]?.ToString(),
                                    IP = reader["IP"]?.ToString(),
                                    TipoIP = reader["TipoIP"]?.ToString(),
                                    MARCA_IMPRE = reader["MARCA_IMPRE"]?.ToString(),
                                    NS_IMPRE = reader["NS_IMPRE"]?.ToString(),
                                    MDL_IMPRE = reader["MDL_IMPRE"]?.ToString(),
                                    MOUSE = reader["MOUSE"]?.ToString(),
                                    TECLADO = reader["TECLADO"]?.ToString(),
                                    MONITOR1 = reader["MONITOR1"]?.ToString(),
                                    NS_MONITOR1 = reader["NS_MONITOR1"]?.ToString(),
                                    MONITOR2 = reader["MONITOR2"]?.ToString(),
                                    NS_MONITOR2 = reader["NS_MONITOR2"]?.ToString(),
                                    MAC_WIFI = reader["MAC_WIFI"]?.ToString(),
                                    MAC_ETHERNET = reader["MAC_ETHERNET"]?.ToString(),
                                    T_MARCA = reader["T_Marca"]?.ToString(),
                                    T_SERIE = reader["T_Serie"]?.ToString(),
                                    EXTENSION = reader["EXTENSION"]?.ToString(),
                                    SOFTWARE = reader["SOFTWARE"]?.ToString(),
                                    OFFICE = reader["OFFICE"]?.ToString(),
                                    ANTIVIRUS = reader["ANTIVIRUS"]?.ToString(),
                                    CrowdStrike = reader["CrowdStrike"]?.ToString(),
                                    CORREO = reader["CORREO"]?.ToString(),
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    USUARIO = reader["USUARIO"]?.ToString(),
                                    DEPARTAMENTO = reader["DEPARTAMENTO"]?.ToString(),
                                    PUESTO = reader["PUESTO"]?.ToString(),
                                    OBSERVACIONES = reader["OBSERVACIONES"]?.ToString(),
                                    COSTO = reader["COSTO"]?.ToString(),
                                    PROVEEDOR = reader["PROVEEDOR"]?.ToString(),
                                    FechaCompra = reader["FechaCompra"]?.ToString(),
                                    NumFactura = reader["NumFactura"]?.ToString(),
                                    ARRENDAMIENTO = reader["ARRENDAMIENTO"]?.ToString(),
                                    ACTIVOF = reader["ACTIVOF"]?.ToString()
                                };

                                return Json(registro, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }

                return Json(new { success = false, message = "Registro no encontrado." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al obtener el registro: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }








        [HttpPost]
        public JsonResult ActualizarRegistroAdm(
            string nomenclatura,
            string estado,
            string tipo,
            string agencia,
            string marca,
            string serie,
            string modelo,
            string memoria,
            string ram,
            string procesador,
            string velocidadProcesador,
            string modeloImpresora,
            string extension,
            string marcaTelefono,
            string ip,
            string tipoIp,
            string sistemaOperativo,
            string office,
            string dms,
            string antivirus,
            string correo,
            string nombre,
            string usuario,
            string departamento,
            string puesto,
            string observaciones,
            string impresora,
            string proveedor,
            string fechaCompra,
            string numFactura,
            string costo)
        {
            try
            {
                if (string.IsNullOrEmpty(serie))
                {
                    return Json(new { success = false, message = "El ID del registro es obligatorio." });
                }

                // Conexión a la base de datos
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Consulta para actualizar el registro
                    var query = @"
                        UPDATE Inventario
                        SET 
                            NOMENCLATURA = @Nomenclatura,
                            E_Estado = @Estado,
                            E_Tipo = @Tipo,
                            Agencia = @Agencia,
                            E_Marca = @Marca,
                            E_Modelo = @Modelo,
                            E_Memoria = @Memoria,
                            E_EDD = @RAM, -- Asumiendo que RAM corresponde a E_EDD
                            E_Proc = @Procesador,
                            E_VelProc = @VelocidadProcesador,
                            E_Modelo_Impresora = @ModeloImpresora,
                            T_Extencion = @Extension,
                            T_Marca = @MarcaTelefono,
                            E_IP = @IP,
                            E_TIPO_IP = @TipoIp,
                            SW_SO = @SistemaOperativo,
                            SW_Office = @Office,
                            SW_AntiV = @Antivirus,
                            SW_DMS = @DMS,
                            U_Correo = @Correo,
                            U_Nombre = @Nombre,
                            U_Usuario = @Usuario,
                            Departamento = @Departamento,
                            Puesto = @Puesto,
                            Observaciones = @Observaciones,
                            E_Impresora = @Impresora,
                            Proveedor = @proveedor,
                            FechaCompra = @fechaCompra,
                            NumFactura = @numFactura,
                            Costo = @costo

                        WHERE 
                            E_Serie = @Serie";


                    using (var command = new SqlCommand(query, connection))
                    {
                        // Asignar los parámetros
                        command.Parameters.AddWithValue("@Nomenclatura", nomenclatura ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Estado", estado ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Tipo", tipo ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Agencia", agencia ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Marca", marca ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Serie", serie ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Modelo", modelo ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Memoria", memoria ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@RAM", ram ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Procesador", procesador ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@VelocidadProcesador", velocidadProcesador ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ModeloImpresora", modeloImpresora ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Extension", extension ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@MarcaTelefono", marcaTelefono ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@IP", ip ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@TipoIP", tipoIp ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@SistemaOperativo", sistemaOperativo ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Office", office ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@DMS", dms ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Antivirus", antivirus ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Correo", correo ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Nombre", nombre ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Usuario", usuario ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Departamento", departamento ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Puesto", puesto ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Observaciones", observaciones ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Impresora", impresora ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@proveedor", proveedor ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@fechaCompra", fechaCompra ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@numFactura", numFactura ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@costo", costo ?? (object)DBNull.Value);



                        // Ejecutar el comando
                        var filasAfectadas = command.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return Json(new { success = true, message = "El registro se actualizó correctamente." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró el registro para actualizar." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                return Json(new { success = false, message = "Ocurrió un error: " + ex.Message });
            }
        }







        [HttpGet]
        public ActionResult DescargarArchivo(string id)
        {
            string connectionString = _connectionString;
            byte[] fileData;
            string contentType = "application/pdf";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ArchivoPDF FROM Inventario WHERE E_Serie = @E_Serie";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@E_Serie", id);
                    connection.Open();
                    var result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        fileData = (byte[])result;
                        return File(fileData, contentType, $"Documento_{id}.pdf");
                    }
                    else
                    {
                        return HttpNotFound("El archivo PDF no fue encontrado.");
                    }
                }
            }
        }

        // Clase para representar el archivo PDF
        public class Archivo
        {
            public string NombreArchivo { get; set; }
            public byte[] ArchivoPDF { get; set; }
        }











        [HttpPost]
        public JsonResult UploadPDF2(string id)
        {
            string connectionString = _connectionString;

            try
            {
                // Verificar si se ha recibido un archivo
                if (Request != null && Request.Files.Count > 0)
                {
                    var file = Request.Files[0]; // Obtén el primer archivo

                    // Verificar que el archivo sea un PDF
                    if (file.ContentType != "application/pdf")
                    {
                        return Json(new { success = false, message = "Solo se permiten archivos PDF." });
                    }

                    using (var memoryStream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(memoryStream);
                        byte[] fileData = memoryStream.ToArray();

                        // Guardar archivo en la base de datos
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string updateSql = @"UPDATE Inventario 
                                        SET ArchivoPDF = @ArchivoPDF, NombreArchivo = @NombreArchivo, 
                                            FechaSubida = @FechaSubida, Extension = @Extension
                                        WHERE E_Serie = @ID";

                            using (SqlCommand command = new SqlCommand(updateSql, connection))
                            {
                                command.Parameters.AddWithValue("@ArchivoPDF", fileData);
                                command.Parameters.AddWithValue("@NombreArchivo", file.FileName);
                                command.Parameters.AddWithValue("@FechaSubida", DateTime.Now);
                                command.Parameters.AddWithValue("@Extension", Path.GetExtension(file.FileName));
                                command.Parameters.AddWithValue("@ID", id);

                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    return Json(new { success = true });
                                }
                                else
                                {
                                    return Json(new { success = false, message = "Error al actualizar la base de datos." });
                                }
                            }
                        }
                    }
                }
                else
                {
                    return Json(new { success = false, message = "No se ha recibido ningún archivo." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }




        // Acción para actualizar el token
        [HttpPost]
        public ActionResult ActualizarToken(string correo, string token)
        {
            // Verificar que el correo y token no sean nulos o vacíos
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(token))
            {
                return Json(new { success = false, message = "Correo o token no pueden estar vacíos." });
            }

            try
            {
                // Generar el string de actualización de token
                string query = "UPDATE USUARIOS SET Token = @Token WHERE Correo = @Correo";

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Token", token);
                    command.Parameters.AddWithValue("@Correo", correo);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    // Verificar si la actualización del token fue exitosa
                    if (rowsAffected > 0)
                    {
                        // Llamar al método para actualizar la contraseña
                        ActualizarContrasena(correo);
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se encontró un usuario con ese correo." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ocurrió un error: " + ex.Message });
            }
        }

        // Método separado para actualizar la contraseña
        private void ActualizarContrasena(string correo)
        {
            try
            {
                // Contraseña predeterminada que se actualizará
                string nuevaContraseña = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4";

                // Generar el string de actualización de la contraseña
                string query = "UPDATE USUARIOS SET Contraseña = @Contraseña WHERE Correo = @Correo";

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Contraseña", nuevaContraseña);
                    command.Parameters.AddWithValue("@Correo", correo);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar la contraseña: " + ex.Message);
            }
        }




        [HttpPost]
        public JsonResult Reg_Bitacora(DateTime Fecha, TimeSpan HoraEntrada, TimeSpan HoraSalida, string Nombre, string Cargo, string Empresa, string MotivoEntrada, string sucursal)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(_connectionString))
                {
                    conexion.Open();
                    string query = "INSERT INTO Bitacora (FECHA, ENTRADA, SALIDA, NOMBRE, CARGO, EMPRESA, MOTIVO, AGENCIA) VALUES (@FECHA, @ENTRADA, @SALIDA, @NOMBRE, @CARGO, @EMPRESA, @MOTIVO, @AGENCIA)";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@FECHA", Fecha);
                        cmd.Parameters.AddWithValue("@ENTRADA", HoraEntrada);
                        cmd.Parameters.AddWithValue("@SALIDA", HoraSalida);
                        cmd.Parameters.AddWithValue("@NOMBRE", Nombre);
                        cmd.Parameters.AddWithValue("@CARGO", Cargo);
                        cmd.Parameters.AddWithValue("@EMPRESA", Empresa);
                        cmd.Parameters.AddWithValue("@MOTIVO", MotivoEntrada);
                        cmd.Parameters.AddWithValue("@AGENCIA", sucursal);
                        cmd.ExecuteNonQuery();
                    }
                }
                return Json(new { mensaje = "Registro agregado con éxito" });
            }
            catch (Exception ex)
            {
                return Json(new { mensaje = "Error: " + ex.Message });
            }
        }


        [HttpGet]
        public JsonResult ObtenerBitacora(string agencia)
        {
            try
            {
                List<object> registros = new List<object>();

                using (SqlConnection conexion = new SqlConnection(_connectionString))
                {
                    conexion.Open();
                    string query = "SELECT FECHA, NOMBRE, CARGO, EMPRESA, ENTRADA, SALIDA, MOTIVO FROM Bitacora WHERE AGENCIA = @agencia ORDER BY FECHA DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@agencia", agencia ?? (object)DBNull.Value);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                registros.Add(new
                                {
                                    Fecha = ((DateTime)reader["FECHA"]).ToString("yyyy-MM-dd"),
                                    Nombre = reader["NOMBRE"].ToString(),
                                    Cargo = reader["CARGO"].ToString(),
                                    Empresa = reader["EMPRESA"].ToString(),
                                    Entrada = reader["ENTRADA"].ToString(),
                                    Salida = reader["SALIDA"].ToString(),
                                    Motivo = reader["MOTIVO"].ToString()
                                });
                            }
                        }
                    }
                }
                return Json(registros, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }









        [HttpPost]
        public ActionResult PDF_Bitacora(HttpPostedFileBase file, string MesAnio, string Sucursal)
        {
            if (file == null || file.ContentLength == 0)
            {
                return Json(new { success = false, message = "Archivo no válido." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                string uploadsFolder = Server.MapPath("~/uploads/");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string filePath = Path.Combine(uploadsFolder, Path.GetFileName(file.FileName));
                file.SaveAs(filePath);

                string rutaBD = "/uploads/" + file.FileName;

                // Guardar en la base de datos
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "INSERT INTO PDF_Bitacora (MesAnio, RutaArchivo, FechaSubida, Agencia) VALUES (@MesAnio, @RutaArchivo, GETDATE(), @Agencia)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MesAnio", MesAnio);
                        cmd.Parameters.AddWithValue("@Agencia", Sucursal);
                        cmd.Parameters.AddWithValue("@RutaArchivo", rutaBD);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }

                return Json(new { success = true, message = "PDF subido correctamente.", rutaArchivo = rutaBD }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        [HttpGet]
        public ActionResult PDF_Bitacora()
        {
            List<object> listaPDFs = new List<object>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT MesAnio, RutaArchivo FROM PDF_Bitacora";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaPDFs.Add(new
                            {
                                MesAnio = reader["MesAnio"].ToString(),
                                RutaArchivo = reader["RutaArchivo"].ToString()
                            });
                        }
                    }
                    conn.Close();
                }
            }

            return Json(listaPDFs, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult ObtenerPDFs()
        {
            List<object> pdfs = new List<object>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT MesAnio, RutaArchivo FROM PDF_Bitacora";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                pdfs.Add(new
                                {
                                    MesAnio = reader["MesAnio"].ToString(),
                                    RutaArchivo = reader["RutaArchivo"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(pdfs, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }







        [HttpPost]
        public ActionResult FiltrarBitacora(string empresa, string mes)
        {
            List<object> registros = new List<object>();
            string pdfRuta = null;

            // Extraer año y mes como números
            int año = int.Parse(mes.Split('-')[0]); // "2025-04" -> 2025
            int mesNumerico = int.Parse(mes.Split('-')[1]); // "2025-04" -> 4

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // 🔹 Buscar registros en la tabla Bitacora
                string query = @"
            SELECT FECHA, ENTRADA, SALIDA, NOMBRE, CARGO, MOTIVO  
            FROM Bitacora 
            WHERE AGENCIA = @Empresa 
            AND YEAR(FECHA) = @Año 
            AND MONTH(FECHA) = @Mes";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Empresa", empresa);
                    cmd.Parameters.AddWithValue("@Año", año);
                    cmd.Parameters.AddWithValue("@Mes", mesNumerico);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            registros.Add(new
                            {
                                Fecha = Convert.ToDateTime(reader["FECHA"]).ToString("yyyy-MM-dd"),
                                HoraEntrada = reader["ENTRADA"].ToString(),
                                HoraSalida = reader["SALIDA"].ToString(),
                                Nombre = reader["NOMBRE"].ToString(),
                                Cargo = reader["CARGO"].ToString(),
                                MotivoEntrada = reader["MOTIVO"].ToString()
                            });
                        }
                    }
                }

                // 🔹 Buscar archivo PDF en PDF_Bitacora
                string queryPDF = @"
            SELECT RutaArchivo FROM PDF_Bitacora 
            WHERE Agencia = @Empresa 
            AND MesAnio LIKE '%' + @MesTexto + '%'";

                using (SqlCommand cmdPDF = new SqlCommand(queryPDF, conn))
                {
                    // Convertimos "2025-04" a "abril 2025"
                    string mesTexto = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mesNumerico) + " " + año;
                    cmdPDF.Parameters.AddWithValue("@Empresa", empresa);
                    cmdPDF.Parameters.AddWithValue("@MesTexto", mesTexto);

                    object result = cmdPDF.ExecuteScalar();
                    if (result != null)
                    {
                        pdfRuta = result.ToString();
                    }
                }

                conn.Close();
            }

            return Json(new { registros, pdf = pdfRuta }, JsonRequestBehavior.AllowGet);
        }





        [HttpPost]
        public JsonResult GetMenuButtons(string menu, string email)
        {
            try
            {
                List<dynamic> authorizedButtons = new List<dynamic>();

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // 1. Primero obtenemos todos los botones del menú solicitado
                    DataTable dtButtons = new DataTable();
                    string query = @"SELECT ButtonId, Nombre, Link, Seccion 
                           FROM Reportes 
                           WHERE MENU = @Menu 
                           ORDER BY Seccion, Nombre";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Menu", menu);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dtButtons);
                        }
                    }

                    // 2. Verificamos acceso para cada botón
                    foreach (DataRow row in dtButtons.Rows)
                    {
                        string buttonId = row["ButtonId"].ToString();
                        string accessColumn = "Accs_" + buttonId;

                        // Consulta para verificar acceso
                        string accessQuery = $"SELECT 1 FROM USUARIOS WHERE Correo = @Email AND [{accessColumn}] = '78E73102'";

                        using (SqlCommand cmdAccess = new SqlCommand(accessQuery, connection))
                        {
                            cmdAccess.Parameters.AddWithValue("@Email", email);

                            object result = cmdAccess.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                authorizedButtons.Add(new
                                {
                                    ButtonId = buttonId,
                                    Nombre = row["Nombre"].ToString(),
                                    Link = row["Link"].ToString(),
                                    Seccion = row["Seccion"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    buttons = authorizedButtons
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Error en GetMenuButtons: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Error al cargar los botones. Por favor intente nuevamente."
                }, JsonRequestBehavior.AllowGet);
            }
        }






        // API para obtener las sucursales
        [HttpGet]
        public JsonResult ObtenerSucursales()
        {
            List<string> sucursales = new List<string>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string consulta = "SELECT DISTINCT Sucursal FROM USUARIOS";

                using (SqlCommand command = new SqlCommand(consulta, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sucursales.Add(reader["Sucursal"].ToString());
                        }
                    }
                }
            }

            return Json(sucursales, JsonRequestBehavior.AllowGet);
        }

        // API para obtener los registros de la bitácora por sucursal
        [HttpGet]
        public JsonResult ObtenerRegistrosPorSucursal(string sucursal)
        {
            List<RegistroBitacora> registros = new List<RegistroBitacora>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string consulta = "SELECT Fecha, Nombre, Cargo, Empresa, Entrada, Salida, Motivo " +
                                  "FROM Bitacora WHERE AGENCIA = @Sucursal";

                using (SqlCommand command = new SqlCommand(consulta, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", sucursal);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var registro = new RegistroBitacora
                            {
                                Fecha = reader["Fecha"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Cargo = reader["Cargo"].ToString(),
                                Empresa = reader["Empresa"].ToString(),
                                Entrada = reader["Entrada"].ToString(),
                                Salida = reader["Salida"].ToString(),
                                Motivo = reader["Motivo"].ToString()
                            };
                            registros.Add(registro);
                        }
                    }
                }
            }

            return Json(registros, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public ActionResult GetCandadosData(string filtro = "xpAntesAfectar")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString2))
                {
                    // Consulta específica para las columnas que necesitas
                    string sql = @"
                    SELECT 
                        Agencia,
                        Nombre,
                        FechaModificacion
                    FROM Candados 
                    WHERE Nombre = @Nombre 
                    ORDER BY FechaModificacion DESC";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Nombre", filtro);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Obtener los nombres de las columnas
                            var headers = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                headers.Add(reader.GetName(i));
                            }

                            // Obtener los datos
                            var data = new List<Dictionary<string, object>>();

                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();

                                foreach (var header in headers)
                                {
                                    if (reader[header] != DBNull.Value)
                                    {
                                        // Manejar fechas específicamente para formato JSON
                                        if (reader[header] is DateTime dateValue)
                                        {
                                            // Convertir a formato JSON "/Date(timestamp)/"
                                            long timestamp = (long)(dateValue.ToUniversalTime()
                                                - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                                            row[header] = $"/Date({timestamp})/";
                                        }
                                        else
                                        {
                                            row[header] = reader[header];
                                        }
                                    }
                                    else
                                    {
                                        row[header] = null;
                                    }
                                }

                                data.Add(row);
                            }

                            return Json(new
                            {
                                success = true,
                                headers = headers,
                                data = data,
                                timestamp = DateTime.Now,
                                totalRecords = data.Count
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message,
                    timestamp = DateTime.Now
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // Método alternativo si quieres convertir las fechas en el servidor
        [HttpPost]
        public ActionResult GetCandadosDataFormatted(string filtro = "xpAntesAfectar")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString2))
                {
                    string sql = @"
                    SELECT 
                        Agencia,
                        Nombre,
                        FechaModificacion
                    FROM Candados 
                    WHERE Nombre = @Nombre 
                    ORDER BY FechaModificacion DESC";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Nombre", filtro);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            var headers = new List<string> { "Agencia", "Nombre", "FechaModificacion" };
                            var data = new List<Dictionary<string, object>>();

                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();

                                // Agencia
                                row["Agencia"] = reader["Agencia"] != DBNull.Value ?
                                    reader["Agencia"].ToString() : null;

                                // Nombre
                                row["Nombre"] = reader["Nombre"] != DBNull.Value ?
                                    reader["Nombre"].ToString() : null;

                                // FechaModificacion - formateada directamente
                                if (reader["FechaModificacion"] != DBNull.Value)
                                {
                                    DateTime fecha = Convert.ToDateTime(reader["FechaModificacion"]);
                                    row["FechaModificacion"] = fecha.ToString("yyyy-MM-dd HH:mm:ss.fff");
                                }
                                else
                                {
                                    row["FechaModificacion"] = null;
                                }

                                data.Add(row);
                            }

                            return Json(new
                            {
                                success = true,
                                headers = headers,
                                data = data,
                                timestamp = DateTime.Now.ToString("HH:mm:ss"),
                                totalRecords = data.Count
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message,
                    timestamp = DateTime.Now.ToString("HH:mm:ss")
                }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        public ActionResult TieneAccesoHerramienta(string herramienta, string usuarioNombre)
        {
            bool tieneAcceso = false;

            try
            {
                // 🔐 Prioridad 1: Usar el nombre pasado como parámetro
                // Prioridad 2: Obtener de la sesión
                string usuario = !string.IsNullOrEmpty(usuarioNombre)
                    ? usuarioNombre
                    : Session["Usuario"]?.ToString();

                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(herramienta))
                {
                    return Json(new { tieneAcceso = false }, JsonRequestBehavior.AllowGet);
                }

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string sql = $@"
                SELECT {herramienta}
                FROM USUARIOS
                WHERE Correo = @Usuario
            ";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Usuario", usuario);

                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            // CORRECCIÓN: Convertir "ACCESO" a true
                            if (result.ToString().Trim().ToUpper() == "ACCESO")
                            {
                                tieneAcceso = true;
                            }
                            else
                            {
                                // Por si acaso también acepta valores booleanos
                                tieneAcceso = Convert.ToBoolean(result);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 🔴 Loguear error (opcional)
                // Logger.Error(ex);
                tieneAcceso = false;
            }

            return Json(new { tieneAcceso }, JsonRequestBehavior.AllowGet);
        }












    }



    // Clase para representar los registros de la bitácora
    public class RegistroBitacora
    {
        public string Fecha { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public string Empresa { get; set; }
        public string Entrada { get; set; }
        public string Salida { get; set; }
        public string Motivo { get; set; }
    }

    



}

