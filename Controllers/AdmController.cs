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
using System.Web.Caching;

using Dapper;


namespace VACASIS_ALDEN.Controllers
{
    public class AdmController : Controller
    {
        // GET: Adm
        public ActionResult AdmUser()
        {
            return View();
        }


        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";

        [HttpPost]
        public JsonResult CrearUsuario(Usuarios model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                        INSERT INTO USUARIOS3
                        (NumEmpleado, Nombre, Empresa, Sucursal, Correo, Contraseña, Token, IdRol, Puesto, NSS, CURP, IdJefe, Nombre_Jefe, Estatus)
                        VALUES 
                        (@NumEmpleado, @Nombre, @Empresa, @Sucursal, @Correo, @Contraseña, @Token, @Rol, @Puesto, @NSS, @CURP, @IdJefe, @NombreJefe, @Estatus)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NumEmpleado", model.NumEmpleado ?? "");
                    cmd.Parameters.AddWithValue("@Nombre", model.Nombre ?? "");
                    cmd.Parameters.AddWithValue("@Empresa", model.Empresa ?? "");
                    cmd.Parameters.AddWithValue("@Sucursal", model.Sucursal ?? "");
                    cmd.Parameters.AddWithValue("@Correo", model.Correo ?? "");
                    cmd.Parameters.AddWithValue("@Contraseña", "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4");
                    cmd.Parameters.AddWithValue("@Token", "NINGUNO");
                    cmd.Parameters.AddWithValue("@Rol", model.Rol ?? "");
                    cmd.Parameters.AddWithValue("@Puesto", model.Puesto ?? "");
                    cmd.Parameters.AddWithValue("@NSS", model.NSS ?? "");
                    cmd.Parameters.AddWithValue("@CURP", model.CURP ?? "");
                    cmd.Parameters.AddWithValue("@IdJefe", model.IdJefe ?? "");
                    cmd.Parameters.AddWithValue("@NombreJefe", model.Nombre_Jefe ?? "");
                    cmd.Parameters.AddWithValue("@Estatus", "ACTIVO");

                    conn.Open();

                    // Ejecutar el INSERT
                    int rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("Filas afectadas: " + rowsAffected);

                    // Validar cuántos registros hay después del insert
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM USUARIOS3", conn);
                    int total = (int)checkCmd.ExecuteScalar();
                    Console.WriteLine("Total usuarios después del insert: " + total);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }






        [HttpGet]
        public JsonResult ObtenerUsuarios()
        {
            List<Usuarios> usuarios = new List<Usuarios>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Nombre, Correo, Puesto, Estatus FROM USUARIOS3";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(new Usuarios
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        Puesto = reader["Puesto"].ToString(),
                        Estatus = reader["Estatus"].ToString(),
                    });
                }
            }

            return Json(usuarios, JsonRequestBehavior.AllowGet); // IMPORTANTE en .NET Framework
        }













        [HttpGet]
        public JsonResult ObtenerUsuarioPorNombre(string Correo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT * FROM USUARIOS3 WHERE Correo = @Correo";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Correo", Correo);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        var usuario = new
                        {
                            NumEmpleado = reader["NumEmpleado"]?.ToString(),
                            Nombre = reader["Nombre"]?.ToString(),
                            Empresa = reader["Empresa"]?.ToString(),
                            Sucursal = reader["Sucursal"]?.ToString(),
                            Correo = reader["Correo"]?.ToString(),
                            Rol = reader["IdRol"]?.ToString(),
                            Puesto = reader["Puesto"]?.ToString(),
                            NSS = reader["NSS"]?.ToString(),
                            CURP = reader["CURP"]?.ToString(),
                            IdJefe = reader["IdJefe"]?.ToString(),
                            Nombre_Jefe = reader["Nombre_Jefe"]?.ToString(),
                            Estatus = reader["Estatus"]?.ToString()
                        };

                        return Json(new { success = true, data = usuario }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { success = false, message = "Usuario no encontrado" }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }






    }
}
