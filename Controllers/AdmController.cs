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

        [HttpGet]
        public ActionResult KeepAlive()
        {
            // Esto no hace nada más que responder OK para mantener la sesión viva
            return new HttpStatusCodeResult(200);
        }


        private static readonly string _connectionString = @"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8";

        [HttpPost]
        public JsonResult CrearUsuario(Usuarios model)
        {
            try
            {
                Console.WriteLine("📥 Datos recibidos en CrearUsuario:");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(model));

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    Console.WriteLine("✅ Conexión abierta correctamente");

                    // =====================================================
                    // 1️⃣ Determinar qué columnas activar según TipoAdicional
                    // =====================================================
                    string accsComisionista = "";
                    string accsVendedor = "";
                    string accsAutorizador = "";
                    string accsNominas = "";

                    string comi = "";

                    switch (model.TipoAdicional)
                    {
                        case "Accs_Comisionista":
                            accsComisionista = "ACCESO";
                            comi = "ACCESO";
                            break;
                        case "Accs_Vendedor":
                            accsVendedor = "ACCESO";
                            comi = "ACCESO";
                            break;
                        case "Accs_Autorizador":
                            accsAutorizador = "ACCESO";
                            comi = "ACCESO";
                            break;
                        case "Accs_Nominas":
                            accsNominas = "ACCESO";
                            comi = "ACCESO";
                            break;
                    }

                    // =======================================
                    // 2️⃣ Insert con todas las columnas juntas
                    // =======================================
                    string insertUsuario = @"
                INSERT INTO USUARIOS
                (NumEmpleado, Nombre, Empresa, Sucursal, Correo, Contraseña, Token, IdRol, Puesto, NSS, CURP, IdJefe, Nombre_Jefe, Estatus, PERFIL, 
                 Accs_Comisionista, Accs_Vendedor, Accs_Autorizador, Accs_Nominas, Accs_Comi)
                VALUES 
                (@NumEmpleado, @Nombre, @Empresa, @Sucursal, @Correo, @Contraseña, @Token, @Rol, @Puesto, @NSS, @CURP, @IdJefe, @NombreJefe, @Estatus, @Perfil,
                 @Accs_Comisionista, @Accs_Vendedor, @Accs_Autorizador, @Accs_Nominas, @Accs_Comi)";

                    using (SqlCommand cmd = new SqlCommand(insertUsuario, conn))
                    {
                        cmd.Parameters.AddWithValue("@NumEmpleado", model.NumEmpleado ?? "");
                        cmd.Parameters.AddWithValue("@Nombre", model.Nombre ?? "");
                        cmd.Parameters.AddWithValue("@Empresa", model.Empresa ?? "");
                        cmd.Parameters.AddWithValue("@Sucursal", model.Sucursal ?? "");
                        cmd.Parameters.AddWithValue("@Correo", model.Correo ?? "");
                        cmd.Parameters.AddWithValue("@Contraseña", "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4");
                        cmd.Parameters.AddWithValue("@Token", "NINGUNO");
                        cmd.Parameters.AddWithValue("@Rol", model.Rol);
                        cmd.Parameters.AddWithValue("@Puesto", model.Puesto ?? "");
                        cmd.Parameters.AddWithValue("@Perfil", model.Perfil ?? "");
                        cmd.Parameters.AddWithValue("@NSS", model.NSS ?? "");
                        cmd.Parameters.AddWithValue("@CURP", model.CURP ?? "");
                        cmd.Parameters.AddWithValue("@IdJefe", model.IdJefe ?? "");
                        cmd.Parameters.AddWithValue("@NombreJefe", model.Nombre_Jefe ?? "");
                        cmd.Parameters.AddWithValue("@Estatus", "ACTIVO");
                        cmd.Parameters.AddWithValue("@Accs_Comisionista", accsComisionista);
                        cmd.Parameters.AddWithValue("@Accs_Vendedor", accsVendedor);
                        cmd.Parameters.AddWithValue("@Accs_Autorizador", accsAutorizador);
                        cmd.Parameters.AddWithValue("@Accs_Nominas", accsNominas);
                        cmd.Parameters.AddWithValue("Accs_Comi", comi ?? "");

                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine("📝 Filas insertadas en USUARIOS: " + rowsAffected);
                    }
                }

                return Json(new { success = true });
            }
            catch (SqlException ex)
            {
                Console.WriteLine("❌ SQL ERROR:");
                Console.WriteLine(ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ General ERROR:");
                Console.WriteLine(ex.ToString());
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
                string query = "SELECT NumEmpleado, Nombre, Correo, Puesto, Estatus FROM USUARIOS ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(new Usuarios
                    {
                        NumEmpleado = reader["NumEmpleado"].ToString(),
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
                    string query = "SELECT * FROM USUARIOS WHERE Correo = @Correo ORDER BY Nombre";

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








        [HttpPost]
        public JsonResult ActualizarUsuario(Usuarios usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                    UPDATE USUARIOS
                    SET 
                        NumEmpleado = @NumEmpleado,
                        Nombre = @Nombre,
                        Empresa = @Empresa,
                        Sucursal = @Sucursal,
                        Correo = @Correo,
                        IdRol = @Rol,
                        Puesto = @Puesto,
                        NSS = @NSS,
                        CURP = @CURP,
                        IdJefe = @IdJefe,
                        Nombre_Jefe = @Nombre_Jefe,
                        Estatus = @Estatus
                    WHERE Correo = @NombreOriginal";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NumEmpleado", usuario.NumEmpleado ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Empresa", usuario.Empresa ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sucursal", usuario.Sucursal ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Correo", usuario.Correo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Rol", usuario.Rol ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Puesto", usuario.Puesto ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NSS", usuario.NSS ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CURP", usuario.CURP ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdJefe", usuario.IdJefe ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nombre_Jefe", usuario.Nombre_Jefe ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estatus", usuario.Estatus ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NombreOriginal", usuario.CorreoE);

                    conn.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se encontró el usuario para actualizar." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        [HttpPost]
        public JsonResult DarDeBajaUsuario(Usuarios usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                        UPDATE USUARIOS
                        SET Estatus = 'Baja'
                        WHERE Correo = @Correo";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Correo", usuario.Correo);

                    conn.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se encontró el usuario para dar de baja." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }








        [HttpPost]
        public JsonResult FiltrarUsuarios(Usuarios filtro)
        {
            List<Usuarios> usuarios = new List<Usuarios>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Armamos el query dinámico con WHERE según los filtros recibidos
                string query = @"SELECT NumEmpleado, Nombre, Correo, Puesto, Estatus 
                         FROM USUARIOS 
                         WHERE 1=1";

                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query += " AND Nombre LIKE @Nombre";

                if (!string.IsNullOrEmpty(filtro.Correo))
                    query += " AND Correo LIKE @Correo";

                if (!string.IsNullOrEmpty(filtro.Estatus))
                    query += " AND Estatus = @Estatus";

                query += " ORDER BY Nombre";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(filtro.Nombre))
                    cmd.Parameters.AddWithValue("@Nombre", "%" + filtro.Nombre + "%");

                if (!string.IsNullOrEmpty(filtro.Correo))
                    cmd.Parameters.AddWithValue("@Correo", "%" + filtro.Correo + "%");

                if (!string.IsNullOrEmpty(filtro.Estatus))
                    cmd.Parameters.AddWithValue("@Estatus", filtro.Estatus);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(new Usuarios
                    {
                        NumEmpleado = reader["NumEmpleado"].ToString(),
                        Nombre = reader["Nombre"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        Puesto = reader["Puesto"].ToString(),
                        Estatus = reader["Estatus"].ToString(),
                    });
                }
            }

            return Json(usuarios, JsonRequestBehavior.AllowGet);
        }


















        [HttpGet]
        public JsonResult ObtenerAccesosPorPerfil(string perfil)
        {
            var accesos = new List<object>();
            string palabraClave = "78E73102";

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                // 1. Obtener columnas tipo Accs_%
                var columnasCmd = new SqlCommand(@"
            SELECT COLUMN_NAME 
            FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = 'USUARIOS' 
              AND COLUMN_NAME LIKE 'Accs\_%' ESCAPE '\';", connection);

                var columnas = new List<string>();
                using (var reader = columnasCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        columnas.Add(reader.GetString(0));
                    }
                }

                // 2. Revisar si el perfil tiene acceso
                foreach (var col in columnas)
                {
                    var checkCmd = new SqlCommand($@"
                SELECT COUNT(*) 
                FROM USUARIOS 
                WHERE PERFIL = @perfil AND [{col}] LIKE @clave", connection);

                    checkCmd.Parameters.AddWithValue("@perfil", perfil);
                    checkCmd.Parameters.AddWithValue("@clave", "%" + palabraClave + "%");

                    int tieneAcceso = (int)checkCmd.ExecuteScalar();

                    accesos.Add(new
                    {
                        nombre = col,
                        activo = tieneAcceso > 0
                    });
                }
            }

            return Json(accesos, JsonRequestBehavior.AllowGet);
        }














        [HttpPost]
        public JsonResult ActualizarAcceso(string perfil, string acceso, bool activo)
        {
            string palabraClave = "78E73102";

            try
            {
                if (string.IsNullOrWhiteSpace(perfil) || string.IsNullOrWhiteSpace(acceso))
                    return Json(new { success = false, message = "Parámetros inválidos." });

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // 1) Validar que la columna exista en la tabla USUARIOS
                    using (var colCmd = new SqlCommand(@"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'USUARIOS' AND COLUMN_NAME = @colName", connection))
                    {
                        colCmd.Parameters.AddWithValue("@colName", acceso);
                        int exists = (int)colCmd.ExecuteScalar();
                        if (exists == 0)
                            return Json(new { success = false, message = "Acceso inválido (columna no existe)." });
                    }

                    // 2) Construir queries seguros (col ya validada)
                    string query;
                    if (activo)
                    {
                        // Agregar la clave si no existe
                        query = $@"
                    UPDATE USUARIOS
                    SET [{acceso}] = 
                        CASE 
                            WHEN [{acceso}] IS NULL OR [{acceso}] = '' THEN @clave
                            WHEN (',' + [{acceso}] + ',') NOT LIKE ('%,' + @clave + ',%') THEN [{acceso}] + ',' + @clave
                            ELSE [{acceso}]
                        END
                    WHERE PERFIL = @perfil;
                ";
                    }
                    else
                    {
                        // Quitar la clave limpiando ocurrencias y comas
                        // REPLACE en la cadena con delimitadores ',' + column + ','
                        query = $@"
                    UPDATE USUARIOS
                    SET [{acceso}] =
                        CASE 
                            WHEN REPLACE(',' + ISNULL([{acceso}], '') + ',', ',' + @clave + ',', ',') = ',' THEN ''
                            ELSE SUBSTRING(
                                    REPLACE(',' + ISNULL([{acceso}], '') + ',', ',' + @clave + ',', ','),
                                    2,
                                    LEN(REPLACE(',' + ISNULL([{acceso}], '') + ',', ',' + @clave + ',', ',')) - 2
                                 )
                        END
                    WHERE PERFIL = @perfil;
                ";
                    }

                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@perfil", perfil);
                        cmd.Parameters.AddWithValue("@clave", palabraClave);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Para debug puedes logear ex.Message en el servidor
                return Json(new { success = false, message = ex.Message });
            }
        }

















    }
}
