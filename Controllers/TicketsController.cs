using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Web.Mvc;
using VACASIS_ALDEN.Models;

namespace VACASIS_ALDEN.Controllers
{
    public class TicketsController : Controller
    {
        private static readonly string _connectionString = @"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8";

        // ==========================
        //  VISTAS
        // ==========================
        public ActionResult DashboardTI(string nombre, string sucursal, string correo, bool? btnreasignacion)
        {
            ViewBag.Nombre = nombre ?? string.Empty;
            ViewBag.Sucursal = sucursal ?? string.Empty;
            ViewBag.Correo = correo ?? string.Empty;
            ViewBag.btnreasignacion = btnreasignacion ?? false;
            return View();
        }

        public ActionResult DashboardCORPO(string nombre, string sucursal, string correo, bool? btnreasignacion)
        {
            ViewBag.Nombre = nombre ?? string.Empty;
            ViewBag.Sucursal = sucursal ?? string.Empty;
            ViewBag.Correo = correo ?? string.Empty;
            ViewBag.btnreasignacion = btnreasignacion ?? false;
            return View();
        }

        public ActionResult DashboardCorporativo()
        {
            return View();
        }

        public ActionResult Detalle(string messageId, string correo, bool? btnreasignacion)
        {
            if (string.IsNullOrEmpty(messageId))
            {
                ViewBag.Error = "No se recibió el identificador del ticket.";
                return View("Error");
            }

            ViewBag.MessageId = messageId;
            ViewBag.Correo = correo;
            ViewBag.btnreasignacion = btnreasignacion ?? false;

            return View();
        }

        // ==========================
        //  DATA PRINCIPAL (TABLERO)
        // ==========================
        [HttpGet]
        public ActionResult GetTickets(string Sucursal)
        {
            var result = new List<TicketDTO>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT ID,
                       ASUNTO,
                       SOLICITUD,
                       USUARIO,
                       ESTATUS,
                       INICIO,
                       SUCURSAL,
                       CIERRE 
                FROM Tickets_Tablero
                WHERE SUCURSAL = @Sucursal
                ORDER BY INICIO DESC;
                
            ", conn))
            {
                cmd.Parameters.Add("@Sucursal", SqlDbType.VarChar).Value = (object)Sucursal ?? DBNull.Value;

                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        DateTime? fechaInicio = rdr["INICIO"] != DBNull.Value
                            ? (DateTime?)Convert.ToDateTime(rdr["INICIO"])
                            : null;

                        var t = new TicketDTO
                        {
                            Id = rdr["ID"] != DBNull.Value ? Convert.ToInt32(rdr["ID"]) : 0,
                            Titulo = rdr["ASUNTO"] != DBNull.Value ? rdr["ASUNTO"].ToString() : string.Empty,
                            Descripcion = rdr["SOLICITUD"] != DBNull.Value ? rdr["SOLICITUD"].ToString() : string.Empty,
                            Cliente = rdr["USUARIO"] != DBNull.Value ? rdr["USUARIO"].ToString() : string.Empty,
                            Estatus = rdr["ESTATUS"] != DBNull.Value ? rdr["ESTATUS"].ToString() : string.Empty,
                            FechaInicio = fechaInicio,
                            FechaTexto = fechaInicio.HasValue ? fechaInicio.Value.ToString("dd/MM/yyyy") : "--/--/----",
                            FechaISO = fechaInicio.HasValue ? fechaInicio.Value.ToString("yyyy-MM-dd") : string.Empty,
                            Sucursal = rdr["SUCURSAL"] != DBNull.Value ? rdr["SUCURSAL"].ToString() : string.Empty
                        };

                        result.Add(t);
                    }
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // ==========================
        //  MIS TICKETS (TABLERO)
        // ==========================
        [HttpGet]
        public ActionResult GetMisTickets(string correo)
        {
            var result = new List<TicketDTO>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT ID,
                       ASUNTO,
                       SOLICITUD,
                       USUARIO,
                       ESTATUS_REASIGNADO,
                       INICIO,
                       SUCURSAL,
                       CIERRE 
                FROM Tickets_Tablero
                WHERE USUARIO = @correo
                ORDER BY INICIO DESC
            ", conn))
            {
                cmd.Parameters.Add("@correo", SqlDbType.VarChar).Value = (object)correo ?? DBNull.Value;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        DateTime? fechaInicio = rdr["INICIO"] != DBNull.Value
                            ? (DateTime?)Convert.ToDateTime(rdr["INICIO"])
                            : null;
                        var t = new TicketDTO
                        {
                            Id = rdr["ID"] != DBNull.Value ? Convert.ToInt32(rdr["ID"]) : 0,
                            Titulo = rdr["ASUNTO"] != DBNull.Value ? rdr["ASUNTO"].ToString() : string.Empty,
                            Descripcion = rdr["SOLICITUD"] != DBNull.Value ? rdr["SOLICITUD"].ToString() : string.Empty,
                            Cliente = rdr["USUARIO"] != DBNull.Value ? rdr["USUARIO"].ToString() : string.Empty,
                            Estatus = rdr["ESTATUS_REASIGNADO"] != DBNull.Value ? rdr["ESTATUS_REASIGNADO"].ToString() : "ABIERTO",
                            FechaInicio = fechaInicio,
                            FechaTexto = fechaInicio.HasValue ? fechaInicio.Value.ToString("dd/MM/yyyy") : "--/--/----",
                            FechaISO = fechaInicio.HasValue ? fechaInicio.Value.ToString("yyyy-MM-dd") : string.Empty,
                            Sucursal = rdr["SUCURSAL"] != DBNull.Value ? rdr["SUCURSAL"].ToString() : string.Empty
                        };
                        result.Add(t);
                    }
                }
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        

        // ==========================
        //  DATA CORPO (TABLERO)
        // ==========================
        [HttpGet]
        public ActionResult GetTicketsCORPO(string Sucursal)
        {
            var result = new List<TicketDTO>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT 
                    ID,
                    CLAVE,           -- 🔹 AGREGAR ESTA COLUMNA
                    ASUNTO,
                    SOLICITUD,
                    USUARIO,
                    ESTATUS_REASIGNADO,
                    INICIO,
                    CIERRE,
                    SUCURSAL,
                    AREA,
                    CATEGORIA
                FROM Tickets_Tablero
                WHERE REASIGNADO = 'SI' OR SUCURSAL = 'Corporativo'
                ORDER BY INICIO DESC;
            ", conn))
            {
                cmd.Parameters.Add("@Sucursal", SqlDbType.VarChar).Value =
                    string.IsNullOrEmpty(Sucursal) ? (object)DBNull.Value : Sucursal;

                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var estatus = rdr["ESTATUS_REASIGNADO"] != DBNull.Value
                            ? rdr["ESTATUS_REASIGNADO"].ToString()
                            : "ABIERTO";

                        DateTime? fechaInicio = rdr["INICIO"] != DBNull.Value
                            ? (DateTime?)Convert.ToDateTime(rdr["INICIO"])
                            : null;

                        DateTime? fechaCierre = rdr["CIERRE"] != DBNull.Value
                            ? (DateTime?)Convert.ToDateTime(rdr["CIERRE"])
                            : null;

                        DateTime? fechaReferencia;

                        if (!string.IsNullOrWhiteSpace(estatus)
                            && estatus.Trim().ToUpper().Contains("CERRAD")
                            && fechaCierre.HasValue)
                        {
                            fechaReferencia = fechaCierre;
                        }
                        else
                        {
                            fechaReferencia = fechaInicio;
                        }

                        var t = new TicketDTO
                        {
                            Id = rdr["ID"] != DBNull.Value
                                ? Convert.ToInt32(rdr["ID"])
                                : 0,

                            // 🔹 AGREGAR CLAVE AL DTO
                            Clave = rdr["CLAVE"] != DBNull.Value
                                ? rdr["CLAVE"].ToString()
                                : string.Empty,

                            Titulo = rdr["ASUNTO"] != DBNull.Value
                                ? rdr["ASUNTO"].ToString()
                                : string.Empty,

                            Descripcion = rdr["SOLICITUD"] != DBNull.Value
                                ? rdr["SOLICITUD"].ToString()
                                : string.Empty,

                            Cliente = rdr["USUARIO"] != DBNull.Value
                                ? rdr["USUARIO"].ToString()
                                : string.Empty,

                            Estatus = estatus,

                            FechaInicio = fechaInicio,

                            FechaTexto = fechaReferencia.HasValue
                                ? fechaReferencia.Value.ToString("dd/MM/yyyy")
                                : "--/--/----",

                            FechaISO = fechaReferencia.HasValue
                                ? fechaReferencia.Value.ToString("yyyy-MM-dd")
                                : string.Empty,

                            Sucursal = rdr["SUCURSAL"] != DBNull.Value
                                ? rdr["SUCURSAL"].ToString()
                                : string.Empty,

                            Area = rdr["AREA"] != DBNull.Value
                                ? rdr["AREA"].ToString()
                                : string.Empty,

                            Categoria = rdr["CATEGORIA"] != DBNull.Value
                                ? rdr["CATEGORIA"].ToString()
                                : string.Empty
                        };

                        result.Add(t);
                    }
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // ==========================
        //  OBTENER SUCURSALES CON ACCESO
        // ==========================
        [HttpGet]
        public ActionResult GetSucursalesUsuario(string usuario)
        {
            var sucursales = new List<string>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT 
                    s.Sucursal
                FROM 
                    dbo.TI_AGENCIA t
                CROSS APPLY (
                    VALUES 
                        ('Mazda Churubusco', CAST(t.[Mazda Churubusco] AS varchar(100))),
                        ('Mazda Serdan', CAST(t.[Mazda Serdan] AS varchar(100))),
                        ('Mazda Puebla', CAST(t.[Mazda Puebla] AS varchar(100))),
                        ('Mazda Oaxaca', CAST(t.[Mazda Oaxaca] AS varchar(100))),
                        ('Mazda Los Fuertes', CAST(t.[Mazda Los Fuertes] AS varchar(100))),
                        ('Mazda Acapulco', CAST(t.[Mazda Acapulco] AS varchar(100))),
                        ('Baic Oaxaca', CAST(t.[Baic Oaxaca] AS varchar(100))),
                        ('Lexus Polanco', CAST(t.[Lexus Polanco] AS varchar(100))),
                        ('Toyota Satelite', CAST(t.[Toyota Satelite] AS varchar(100))),
                        ('Kia Satelite', CAST(t.[Kia Satelite] AS varchar(100))),
                        ('Isuzu Norte', CAST(t.[Isuzu Norte] AS varchar(100))),
                        ('Isuzu Poniente', CAST(t.[Isuzu Poniente] AS varchar(100))),
                        ('Isuzu Vallejo', CAST(t.[Isuzu Vallejo] AS varchar(100))),
                        ('Hyundai Pedregal', CAST(t.[Hyundai Pedregal] AS varchar(100))),
                        ('Hyundai Lomas Verdes', CAST(t.[Hyundai Lomas Verdes] AS varchar(100))),
                        ('Chirey Lomas Verdes', CAST(t.[Chirey Lomas Verdes] AS varchar(100))),
                        ('Volkswagen Aldyxa', CAST(t.[Volkswagen Aldyxa] AS varchar(100))),
                        ('Audi Satelite', CAST(t.[Audi Satelite] AS varchar(100))),
                        ('Honda Santa Clara', CAST(t.[Honda Santa Clara] AS varchar(100))),
                        ('Gac Ecatepec', CAST(t.[Gac Ecatepec] AS varchar(100))),
                        ('Changan Pedregal', CAST(t.[Changan Pedregal] AS varchar(100))),
                        ('Mazda Tlaxcala', t.[Mazda Tlaxcala]),
                        ('Mazda Salina Cruz', t.[Mazda Salina Cruz]),
                        ('Changan Oaxaca', t.[Changan Oaxaca]),
                        ('Toyota Esmeralda', CAST(t.[Toyota Esmeralda] AS varchar(100)))  -- Agregado al final
                ) AS s(Sucursal, Asistencia)
                WHERE 
                    s.Asistencia = 'si'
                    AND t.Nombre = @nombre
                ORDER BY 
                    s.Sucursal
            ", conn))
            {
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = (object)usuario ?? DBNull.Value;
                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        sucursales.Add(rdr["Sucursal"].ToString());
                    }
                }
            }

            return Json(sucursales, JsonRequestBehavior.AllowGet);
        }


        // El endpoint GetTickets ya existe y funciona bien para cargar por sucursal

        // ==========================
        //  LOOKUPS: AREAS / CATEGORIAS
        // ==========================
        /// <summary>
        /// Catálogo de Áreas. Si quieres traer todas las columnas, cambia el SELECT.
        /// </summary>
        [HttpGet]
        public JsonResult GetAreas()
        {
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT AREA 
            FROM Tickets_Areas
            WHERE AREA IS NOT NULL AND AREA != '';", cn))  // 🔹 Filtrar valores vacíos
                {
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            string areaValue = rd["AREA"]?.ToString()?.Trim() ?? "";

                            // 🔹 Solo agregar si no está vacío
                            if (!string.IsNullOrWhiteSpace(areaValue))
                            {
                                items.Add(new
                                {
                                    area = areaValue
                                });
                            }
                        }
                    }
                }

                // 🔹 Debug en servidor
                System.Diagnostics.Debug.WriteLine($"GetAreas devolviendo {items.Count} items");

                return Json(items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en GetAreas: {ex.Message}");
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Catálogo de Categorías (Tipo de reporte) con tu SQL especial (CASE + ORDER BY).
        /// Devuelve una lista como: [{ Categoria: "SOPORTE" }, { Categoria: "  REDES" }, ...]
        /// </summary>
        [HttpGet]
        public JsonResult GetCategorias()
        {
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT 
                        CASE 
                            WHEN t1.subtipo = 0 THEN UPPER(t1.nombre)
                            ELSE '  ' + UPPER(t1.nombre)
                        END as categoria
                    FROM Tickets_TipoReporte t1
                    WHERE t1.deleted = 0
                    AND (t1.subtipo = 0 OR t1.subtipo = 1)
                    ORDER BY 
                        CASE 
                            WHEN t1.subtipo = 0 THEN t1.id 
                            ELSE t1.padre 
                        END,
                        t1.subtipo,
                        t1.id;", cn))
                {
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            items.Add(new
                            {
                                Categoria = rd["categoria"]?.ToString() ?? ""
                            });
                        }
                    }
                }
                return Json(items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // (Opcional) Alias para compatibilidad si en algún punto llamaste /Tickets/GetTiposReporte
        [HttpGet]
        public JsonResult GetTiposReporte()
        {
            return GetCategorias();
        }

        // ==========================
        //  UPDATE ESTATUS + AREA/CATEGORIA
        // ==========================
        [HttpPost]
        public async Task<ActionResult> ActualizarEstatus()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                    requestBody = await reader.ReadToEndAsync();

                var model = JsonConvert.DeserializeObject<TicketUpdateModel>(requestBody);
                if (model == null)
                    return Json(new { success = false, message = "Datos incompletos." });

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"
                        UPDATE Tickets_Historico
                        SET ASIGNADO = @Asignado,
                            ESTATUS  = @Estatus,
                            AREA     = COALESCE(@Area, AREA),
                            CATEGORIA= COALESCE(@Categoria, CATEGORIA)
                        WHERE ID = @Id;";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", model.ID);
                        command.Parameters.AddWithValue("@Estatus", (object)model.ESTATUS ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Asignado", (object)model.CORREO ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Area", (object)model.AREA ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Categoria", (object)model.CATEGORIA ?? DBNull.Value);

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return Json(new { success = true, message = "Actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error al actualizar el ticket: {ex.Message}" });
            }
        }


        // ======================
        //  UPDATE ESTATUS CORPO
        // ======================
        [HttpPost]
        public async Task<ActionResult> ActualizarEstatusCORPO()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                    requestBody = await reader.ReadToEndAsync();

                var model = JsonConvert.DeserializeObject<TicketUpdateModel>(requestBody);
                if (model == null)
                    return Json(new { success = false, message = "Datos incompletos." });

                // Obtener la fecha y hora actual del servidor de la aplicación
                var fechaActual = DateTime.Now; // o DateTime.UtcNow si necesitas UTC

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"
                        UPDATE Tickets_Historico
                        SET 
                            ASIGNADO = @Asignado,
                            NOMBRE_REASIGNADO = @Asignado,
                            INICIO_REASIGNADO = @InicioReasignado,
                            ESTATUS_REASIGNADO = @Estatus,
                            AREA = COALESCE(@Area, AREA),
                            CATEGORIA = COALESCE(@Categoria, CATEGORIA)
                        WHERE ID = @Id;";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", model.ID);
                        command.Parameters.AddWithValue("@Estatus", (object)model.ESTATUS ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Asignado", (object)model.CORREO ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Area", (object)model.AREA ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Categoria", (object)model.CATEGORIA ?? DBNull.Value);
                        command.Parameters.AddWithValue("@InicioReasignado", fechaActual); // <-- Aquí va la fecha desde C#

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return Json(new { success = true, message = "Actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error al actualizar el ticket: {ex.Message}" });
            }
        }

        public class TicketUpdateModel
        {
            public int ID { get; set; }
            public string ESTATUS { get; set; }
            public string CORREO { get; set; }
            // Guardamos texto porque en Tickets_Historico existen columnas AREA y CATEGORIA (varchar)
            public string AREA { get; set; }
            public string CATEGORIA { get; set; }
        }

        // ==========================
        //  UTILIDADES VARIAS
        // ==========================
        [HttpGet]
        public async Task<ActionResult> ObtenerMessageId(int id)
        {
            try
            {
                string messageId = null;

                using (var conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    var sql = @"
                    SELECT TOP 1 CLAVE
                    FROM Tickets_Historico
                    WHERE ID = @Id
                ";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        var result = await cmd.ExecuteScalarAsync();
                        if (result != null && result != System.DBNull.Value)
                        {
                            messageId = result.ToString();
                        }
                    }
                }

                if (string.IsNullOrEmpty(messageId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No se encontró MessageId para este ticket."
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    success = true,
                    messageId = messageId
                }, JsonRequestBehavior.AllowGet);
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error consultando MessageId: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ObtenerDatosHeader(string clave)
        {
            if (string.IsNullOrEmpty(clave))
            {
                return Json(new { success = false, message = "Clave no proporcionada." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    var sql = @"
                SELECT 
                    SUCURSAL,
                    USUARIO,
                    ASIGNADO,
                    INICIO,
                    ID,
                    SOLICITUD,
                    ESTATUS,
                    ASUNTO
                FROM Tickets_Historico
                WHERE CLAVE = @Clave";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Clave", clave);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var ticket = new
                                {
                                    SUCURSAL = reader["SUCURSAL"]?.ToString(),
                                    USUARIO = reader["USUARIO"]?.ToString(),
                                    ASIGNADO = reader["ASIGNADO"]?.ToString(),
                                    INICIO = reader["INICIO"]?.ToString(),
                                    ID = reader["ID"]?.ToString(),
                                    SOLICITUD = reader["SOLICITUD"]?.ToString(),
                                    ESTATUS = reader["ESTATUS"]?.ToString(),
                                    ASUNTO = reader["ASUNTO"]?.ToString()
                                };

                                return Json(new { success = true, ticket }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }

                return Json(new { success = false, message = "No se encontró información para la clave indicada." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetMensajes(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return Json(new { items = new object[0] }, JsonRequestBehavior.AllowGet);
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT ID, USUARIO, RESPUESTA, CLAVE, FECHA
                    FROM Tickets_Detalle
                    WHERE CLAVE = @Clave
                    ORDER BY ID ASC;", cn))
                {
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            items.Add(new
                            {
                                ID = rd["ID"],
                                USUARIO = rd["USUARIO"]?.ToString(),
                                RESPUESTA = rd["RESPUESTA"]?.ToString(),
                                CLAVE = rd["CLAVE"]?.ToString(),
                                FECHA = rd["FECHA"] != DBNull.Value
                                    ? Convert.ToDateTime(rd["FECHA"]).ToString("dd/MM/yyyy HH:mm")
                                    : ""
                            });
                        }
                    }
                }
                return Json(new { items }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message, items = new object[0] }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Responder()
        {
            string body = null;
            try
            {
                using (var sr = new StreamReader(Request.InputStream))
                    body = sr.ReadToEnd();
            }
            catch { }

            string clave = Request["CLAVE"];
            string usuario = Request["USUARIO"];
            string respuesta = Request["RESPUESTA"];

            // Intenta parsear JSON si viene como JSON
            if (!string.IsNullOrWhiteSpace(body))
            {
                try
                {
                    dynamic data = JsonConvert.DeserializeObject(body);
                    clave = clave ?? (string)data?.CLAVE;
                    usuario = usuario ?? (string)data?.USUARIO;
                    respuesta = respuesta ?? (string)data?.RESPUESTA;
                }
                catch { }
            }

            if (string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(respuesta))
                return Json(new { success = false, message = "Faltan parámetros." });

            try
            {
                // Obtener la fecha y hora actual desde la aplicación
                var fechaActual = DateTime.Now; // o DateTime.UtcNow si prefieres UTC

                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Tickets_Detalle (USUARIO, RESPUESTA, CLAVE, FECHA)
                    VALUES (@Usuario, @Respuesta, @Clave, @FechaRespuesta);", cn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Respuesta", respuesta);
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    cmd.Parameters.AddWithValue("@FechaRespuesta", fechaActual); // <-- Fecha desde C#

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetArchivos(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return Json(new { items = new object[0] }, JsonRequestBehavior.AllowGet);

            var items = new List<object>();

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT ID, MessageId, AttachmentId, FileName, ContentType, SizeBytes, CreatedAt
            FROM Tickets_Archivos
            WHERE MessageId = @Clave
            ORDER BY CreatedAt DESC;", cn))
                {
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            items.Add(new
                            {
                                ID = rd["ID"],
                                MessageId = rd["MessageId"]?.ToString(),
                                AttachmentId = rd["AttachmentId"]?.ToString(),
                                FileName = rd["FileName"]?.ToString(),
                                ContentType = rd["ContentType"]?.ToString(),
                                SizeBytes = rd["SizeBytes"] != DBNull.Value ? Convert.ToInt32(rd["SizeBytes"]) : 0,
                                CreatedAt = rd["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(rd["CreatedAt"]).ToString("yyyy-MM-dd HH:mm") : ""
                            });
                        }
                    }
                }

                return Json(new { items }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message, items = new object[0] }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult DescargarArchivo(string attachmentId = null, int? id = null)
        {
            if (string.IsNullOrEmpty(attachmentId) && !id.HasValue)
                return new HttpStatusCodeResult(400, "Parámetro requerido: attachmentId o id.");

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT TOP 1 FileName, ContentType, ContentBytes
            FROM Tickets_Archivos
            WHERE (@AttachmentId IS NOT NULL AND AttachmentId = @AttachmentId)
               OR (@Id IS NOT NULL AND ID = @Id);", cn))
                {
                    cmd.Parameters.AddWithValue("@AttachmentId", (object)attachmentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", (object)id ?? DBNull.Value);

                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                            return HttpNotFound("Archivo no encontrado.");

                        var fileName = (rd["FileName"] as string) ?? "archivo";
                        var contentType = (rd["ContentType"] as string);
                        var bytes = rd["ContentBytes"] as byte[];

                        if (bytes == null || bytes.Length == 0)
                            return new HttpStatusCodeResult(404, "Archivo sin contenido almacenado.");

                        if (string.IsNullOrWhiteSpace(contentType))
                            contentType = "application/octet-stream";

                        return File(bytes, contentType, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error al descargar: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> SubirArchivo()
        {
            try
            {
                string clave = Request.Form["clave"] ?? Request.QueryString["clave"];

                if (string.IsNullOrWhiteSpace(clave))
                {
                    return Json(new { ok = false, msg = "Falta la clave del ticket (MessageId)." });
                }

                if (Request?.Files == null || Request.Files.Count == 0)
                {
                    return Json(new { ok = false, msg = "No se recibieron archivos." });
                }

                var saved = 0;
                var errors = new List<string>();

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var httpFile = Request.Files[i];
                    if (httpFile == null || httpFile.ContentLength <= 0) continue;

                    try
                    {
                        var fileName = Path.GetFileName(httpFile.FileName ?? "archivo");
                        var contentType = httpFile.ContentType ?? "application/octet-stream";

                        byte[] bytes;
                        using (var ms = new MemoryStream())
                        {
                            await httpFile.InputStream.CopyToAsync(ms);
                            bytes = ms.ToArray();
                        }

                        if (bytes.Length > 100 * 1024 * 1024) // 100 MB
                        {
                            errors.Add($"El archivo {fileName} supera el tamaño máximo permitido (100 MB)");
                            continue;
                        }

                        using (var cn = new SqlConnection(_connectionString))
                        {
                            await cn.OpenAsync();

                            using (var cmd = new SqlCommand(@"
                        INSERT INTO Tickets_Archivos
                            (MessageId, AttachmentId, FileName, ContentType, SizeBytes, ContentBytes, CreatedAt)
                        VALUES
                            (@MessageId, @AttachmentId, @FileName, @ContentType, @SizeBytes, @ContentBytes, GETDATE());
                    ", cn))
                            {
                                cmd.Parameters.AddWithValue("@MessageId", clave);
                                cmd.Parameters.AddWithValue("@AttachmentId", DBNull.Value);
                                cmd.Parameters.AddWithValue("@FileName", (object)fileName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ContentType", (object)contentType ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@SizeBytes", bytes.Length);
                                cmd.Parameters.Add("@ContentBytes", System.Data.SqlDbType.VarBinary, bytes.Length).Value = bytes;

                                await cmd.ExecuteNonQueryAsync();
                            }
                        }

                        saved++;
                    }
                    catch (SqlException sqlEx)
                    {
                        errors.Add($"Error SQL al guardar {httpFile.FileName}: {sqlEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Error al procesar {httpFile.FileName}: {ex.Message}");
                    }
                }

                if (saved == 0)
                {
                    var errorMsg = errors.Count > 0
                        ? string.Join("; ", errors)
                        : "Los archivos estaban vacíos o no se pudieron procesar.";
                    return Json(new { ok = false, msg = errorMsg });
                }

                var responseMsg = $"Se cargaron {saved} archivo(s).";
                if (errors.Count > 0)
                {
                    responseMsg += $" Advertencias: {string.Join("; ", errors)}";
                }

                return Json(new { ok = true, msg = responseMsg, count = saved });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = $"Error general: {ex.Message}" });
            }
        }







        // ===============================================
        // AGREGAR ESTOS MÉTODOS AL CONTROLADOR TicketsController
        // ===============================================

        /// <summary>
        /// Valida si la categoría del ticket coincide con las categorías especiales (padre = 6)
        /// </summary>
        [HttpGet]
        public JsonResult ValidarCategoriaEspecial(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return Json(new { success = false, message = "Clave no proporcionada." }, JsonRequestBehavior.AllowGet);

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // 1. Obtener la categoría actual del ticket
                    string categoriaTicket = null;
                    using (var cmd = new SqlCommand(@"
                SELECT CATEGORIA 
                FROM Tickets_Historico 
                WHERE CLAVE = @Clave", conn))
                    {
                        cmd.Parameters.AddWithValue("@Clave", clave);
                        var result = cmd.ExecuteScalarAsync().Result;
                        if (result != null && result != DBNull.Value)
                        {
                            categoriaTicket = result.ToString()?.Trim();
                        }
                    }

                    if (string.IsNullOrWhiteSpace(categoriaTicket))
                    {
                        return Json(new
                        {
                            success = true,
                            esEspecial = false,
                            message = "El ticket no tiene categoría asignada."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    // 2. Verificar si existe en las categorías especiales
                    using (var cmd = new SqlCommand(@"
                SELECT CASE 
                    WHEN subtipo = 0 THEN UPPER(nombre) 
                    ELSE '  ' + UPPER(nombre) 
                END as categoria 
                FROM Tickets_TipoReporte 
                WHERE deleted = 0 
                    AND padre = 6 
                    AND (subtipo = 0 OR subtipo = 1)
                ORDER BY 
                    CASE WHEN subtipo = 0 THEN id ELSE padre END, 
                    subtipo, 
                    id", conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string catEspecial = reader["categoria"]?.ToString()?.Trim();
                                if (!string.IsNullOrWhiteSpace(catEspecial) &&
                                    catEspecial.Equals(categoriaTicket, StringComparison.OrdinalIgnoreCase))
                                {
                                    return Json(new
                                    {
                                        success = true,
                                        esEspecial = true,
                                        categoria = categoriaTicket
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                        }
                    }

                    return Json(new
                    {
                        success = true,
                        esEspecial = false,
                        categoria = categoriaTicket
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Obtiene los módulos de la tabla Tickets_ModyMovIntelisis
        /// </summary>
        [HttpGet]
        public JsonResult GetModulos()
        {
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT DISTINCT MODULOS 
            FROM Tickets_ModyMovIntelisis 
            WHERE MODULOS IS NOT NULL AND MODULOS != ''
            ORDER BY MODULOS", cn))
                {
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            string valor = rd["MODULOS"]?.ToString()?.Trim();
                            if (!string.IsNullOrWhiteSpace(valor))
                            {
                                items.Add(new { modulo = valor });
                            }
                        }
                    }
                }
                return Json(items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Obtiene los movimientos de la tabla Tickets_ModyMovIntelisis
        /// </summary>
        [HttpGet]
        public JsonResult GetMovimientos()
        {
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT DISTINCT MOVIMIENTOS 
            FROM Tickets_ModyMovIntelisis 
            WHERE MOVIMIENTOS IS NOT NULL AND MOVIMIENTOS != ''
            ORDER BY MOVIMIENTOS", cn))
                {
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            string valor = rd["MOVIMIENTOS"]?.ToString()?.Trim();
                            if (!string.IsNullOrWhiteSpace(valor))
                            {
                                items.Add(new { movimiento = valor });
                            }
                        }
                    }
                }
                return Json(items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Obtiene los errores de la tabla Tickets_ModyMovIntelisis
        /// </summary>
        [HttpGet]
        public JsonResult GetErrores()
        {
            var items = new List<object>();
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
            SELECT DISTINCT ERRORES 
            FROM Tickets_ModyMovIntelisis 
            WHERE ERRORES IS NOT NULL AND ERRORES != ''
            ORDER BY ERRORES", cn))
                {
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            string valor = rd["ERRORES"]?.ToString()?.Trim();
                            if (!string.IsNullOrWhiteSpace(valor))
                            {
                                items.Add(new { error = valor });
                            }
                        }
                    }
                }
                return Json(items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> GuardarFormularioEscalacion()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                    requestBody = await reader.ReadToEndAsync();
                var model = JsonConvert.DeserializeObject<FormularioEscalacionModel>(requestBody);
                if (model == null || string.IsNullOrWhiteSpace(model.CLAVE))
                    return Json(new { success = false, message = "Datos incompletos." });
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Validar si ya existe una reasignación
                    var checkQuery = @"
                        SELECT REASIGNADO 
                        FROM Tickets_Historico 
                        WHERE CLAVE = @Clave";

                    string estadoReasignacion;
                    using (var checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Clave", model.CLAVE);
                        var result = await checkCommand.ExecuteScalarAsync();
                        estadoReasignacion = result?.ToString();
                    }

                    // Verificar si ya está reasignado
                    if (estadoReasignacion == "SI")
                    {
                        return Json(new { success = false, message = "Ya existe una documentación de escalación para este ticket." });
                    }

                    // Insertar en Tickets_Formulario
                    var query = @"
                        INSERT INTO Tickets_Formulario 
                            (CLAVE, USUARIO, PUESTO, CONSECUTIVO, PROBLEMA, PRE_SOLUCION)
                        VALUES 
                            (@Clave, @Usuario, @Puesto, @Consecutivo, @Problema, @PreSolucion);
        
                        UPDATE Tickets_Historico 
                        SET REASIGNADO = 'SI', ESTATUS_REASIGNADO = 'ABIERTO', ESTATUS = 'ESCALADO' 
                        WHERE CLAVE = @Clave;";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Clave", model.CLAVE);
                        command.Parameters.AddWithValue("@Usuario", (object)model.USUARIO ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Puesto", (object)model.PUESTO ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Consecutivo", (object)model.CONSECUTIVO ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Problema", (object)model.PROBLEMA ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PreSolucion", (object)model.PRE_SOLUCION ?? DBNull.Value);
                        await command.ExecuteNonQueryAsync();
                    }
                }
                return Json(new { success = true, message = "SE ESCALÓ TU TICKET" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }


        /// <summary>
        /// Reasigna el ticket de manera simple (escenario 2)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> ReasignarTicketSimple()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                    requestBody = await reader.ReadToEndAsync();

                var model = JsonConvert.DeserializeObject<ReasignarSimpleModel>(requestBody);

                if (model == null || string.IsNullOrWhiteSpace(model.CLAVE))
                    return Json(new { success = false, message = "Clave no proporcionada." });

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"
                UPDATE Tickets_Historico 
                SET REASIGNADO = 'SI', ESTATUS_REASIGNADO = 'ABIERTO', ESTATUS = 'ESCALADO' 
                WHERE CLAVE = @Clave;";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Clave", model.CLAVE);
                        await command.ExecuteNonQueryAsync();
                    }
                }

                return Json(new { success = true, message = "SE ESCALÓ TU TICKET" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // Modelos para los endpoints
        public class FormularioEscalacionModel
        {
            public string CLAVE { get; set; }
            public string USUARIO { get; set; }
            public string PUESTO { get; set; }
            public string CONSECUTIVO { get; set; }  // Módulo + Movimiento + Error
            public string PROBLEMA { get; set; }
            public string PRE_SOLUCION { get; set; }
        }

        public class ReasignarSimpleModel
        {
            public string CLAVE { get; set; }
        }






        // ===============================================
        // AGREGAR ESTE MÉTODO AL CONTROLADOR TicketsController
        // ===============================================

        [HttpGet]
        public JsonResult ObtenerFormularioEscalacion(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return Json(new { success = false, message = "Clave no proporcionada." }, JsonRequestBehavior.AllowGet);

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Primero verificar si está reasignado
                    string reasignado = null;
                    using (var cmd = new SqlCommand(@"
                SELECT REASIGNADO 
                FROM Tickets_Historico 
                WHERE CLAVE = @Clave", conn))
                    {
                        cmd.Parameters.AddWithValue("@Clave", clave);
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            reasignado = result.ToString()?.Trim().ToUpper();
                        }
                    }

                    // Si no está reasignado, retornar
                    if (reasignado != "SI")
                    {
                        return Json(new
                        {
                            success = true,
                            tieneFormulario = false,
                            reasignado = false
                        }, JsonRequestBehavior.AllowGet);
                    }

                    // Buscar el formulario
                    using (var cmd = new SqlCommand(@"
                SELECT TOP 1
                    ID,
                    CLAVE,
                    USUARIO,
                    PUESTO,
                    CONSECUTIVO,
                    PROBLEMA,
                    PRE_SOLUCION
                FROM Tickets_Formulario
                WHERE CLAVE = @Clave
                ORDER BY ID DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@Clave", clave);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var formulario = new
                                {
                                    ID = reader["ID"],
                                    CLAVE = reader["CLAVE"]?.ToString(),
                                    USUARIO = reader["USUARIO"]?.ToString(),
                                    PUESTO = reader["PUESTO"]?.ToString(),
                                    CONSECUTIVO = reader["CONSECUTIVO"]?.ToString(),
                                    PROBLEMA = reader["PROBLEMA"]?.ToString(),
                                    PRE_SOLUCION = reader["PRE_SOLUCION"]?.ToString()
                                };

                                return Json(new
                                {
                                    success = true,
                                    tieneFormulario = true,
                                    reasignado = true,
                                    formulario = formulario
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }

                    // Si está reasignado pero no tiene formulario (escalación simple)
                    return Json(new
                    {
                        success = true,
                        tieneFormulario = false,
                        reasignado = true,
                        message = "Ticket escalado sin formulario detallado"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }








        // ==========================
        //  CERRAR TICKET (cálculos en C#)
        // ==========================
        public class CerrarTicketModel
        {
            public string CLAVE { get; set; }
            public string USUARIO { get; set; }
        }

        // Normaliza un TimeSpan para que sea válido en SQL Server time(7)
        // - Evita negativos
        // - Si supera 24h, hace módulo de 24h (time no soporta duración > 24h)
        private static TimeSpan? ToSqlTimeOrNull(TimeSpan? ts)
        {
            if (!ts.HasValue) return null;
            var val = ts.Value;
            if (val < TimeSpan.Zero) val = TimeSpan.Zero;
            if (val >= TimeSpan.FromDays(1))
                val = TimeSpan.FromTicks(val.Ticks % TimeSpan.TicksPerDay);
            return val;
        }

        [HttpPost]
        public async Task<ActionResult> CerrarTicket()
        {
            try
            {
                // Leer JSON del body
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                    requestBody = await reader.ReadToEndAsync();

                var model = JsonConvert.DeserializeObject<CerrarTicketModel>(requestBody);
                if (model == null || string.IsNullOrWhiteSpace(model.CLAVE))
                    return Json(new { success = false, message = "Parámetros incompletos (CLAVE requerido)." });

                // Tiempos calculados en C#
                var ahora = DateTime.Now;     // instante exacto de cierre
                var hoy = ahora.Date;        // para columna DATE (CIERRE)

                // Datos actuales del ticket
                int? idHistorico = null;
                string estatusActual = null;
                string reasignadoFlag = null;
                DateTime? inicio = null;
                DateTime? inicioReasignado = null;

                using (var cn = new SqlConnection(_connectionString))
                {
                    await cn.OpenAsync();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            // 1) Leer estado actual
                            using (var cmd = new SqlCommand(@"
                                SELECT TOP 1 ID, ESTATUS, REASIGNADO, INICIO, INICIO_REASIGNADO
                                FROM Tickets_Historico
                                WHERE CLAVE = @Clave;", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Clave", model.CLAVE);
                                using (var rd = await cmd.ExecuteReaderAsync())
                                {
                                    if (!await rd.ReadAsync())
                                    {
                                        tx.Rollback();
                                        return Json(new { success = false, message = "No se encontró el ticket." });
                                    }

                                    idHistorico = rd["ID"] != DBNull.Value ? Convert.ToInt32(rd["ID"]) : (int?)null;
                                    estatusActual = rd["ESTATUS"] as string;
                                    reasignadoFlag = rd["REASIGNADO"] as string;
                                    inicio = rd["INICIO"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rd["INICIO"]) : null;
                                    inicioReasignado = rd["INICIO_REASIGNADO"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rd["INICIO_REASIGNADO"]) : null;
                                }
                            }

                            // 2) Idempotencia
                            if (!string.IsNullOrWhiteSpace(estatusActual) &&
                                estatusActual.Trim().Equals("CERRADO", StringComparison.OrdinalIgnoreCase))
                            {
                                tx.Commit();
                                return Json(new { success = true, message = "El ticket ya estaba cerrado." });
                            }

                            // 3) Calcular duraciones en C#
                            //    TIEMPO = ahora - INICIO (para columna time(7))
                            TimeSpan? tsTotal = (inicio.HasValue) ? (ahora - inicio.Value) : (TimeSpan?)null;
                            tsTotal = ToSqlTimeOrNull(tsTotal);

                            //    Duración reasignación (si aplica). Tu tabla no tiene columna de duración,
                            //    pero calculamos por si luego la agregas o la necesitas para otra cosa.
                            TimeSpan? tsReasignado = (inicioReasignado.HasValue) ? (ahora - inicioReasignado.Value) : (TimeSpan?)null;
                            tsReasignado = ToSqlTimeOrNull(tsReasignado);

                            bool esReasignado = string.Equals((reasignadoFlag ?? "").Trim(), "SI", StringComparison.OrdinalIgnoreCase);

                            // 4) UPDATE según si está reasignado
                            if (esReasignado)
                            {
                                using (var cmd = new SqlCommand(@"
                                    UPDATE Tickets_Historico
                                    SET ESTATUS = 'CERRADO',
                                        CIERRE  = @CierreDate,       -- DATE (del lado C#)
                                        TIEMPO  = @Tiempo,           -- TIME(7) (calculado en C#)
                                        CIERRE_REASIGNADO = @Ahora,  -- DATETIME (C#)
                                        ESTATUS_REASIGNADO = 'CERRADO'
                                    WHERE CLAVE = @Clave;", cn, tx))
                                {
                                    cmd.Parameters.Add("@CierreDate", SqlDbType.Date).Value = hoy;
                                    if (tsTotal.HasValue)
                                        cmd.Parameters.Add("@Tiempo", SqlDbType.Time).Value = tsTotal.Value;
                                    else
                                        cmd.Parameters.Add("@Tiempo", SqlDbType.Time).Value = (object)DBNull.Value;

                                    cmd.Parameters.Add("@Ahora", SqlDbType.DateTime).Value = ahora;
                                    cmd.Parameters.AddWithValue("@Clave", model.CLAVE);

                                    var rows = await cmd.ExecuteNonQueryAsync();
                                    if (rows == 0)
                                    {
                                        tx.Rollback();
                                        return Json(new { success = false, message = "No fue posible cerrar el ticket (reasignado)." });
                                    }
                                }

                            }
                            else
                            {
                                using (var cmd = new SqlCommand(@"
                                    UPDATE Tickets_Historico
                                    SET ESTATUS = 'CERRADO',
                                        ESTATUS_REASIGNADO = 'CERRADO',
                                        CIERRE  = @CierreDate,   -- DATE (C#)
                                        TIEMPO  = @Tiempo        -- TIME(7) (C#)
                                    WHERE CLAVE = @Clave;", cn, tx))
                                {
                                    cmd.Parameters.Add("@CierreDate", SqlDbType.Date).Value = hoy;
                                    if (tsTotal.HasValue)
                                        cmd.Parameters.Add("@Tiempo", SqlDbType.Time).Value = tsTotal.Value;
                                    else
                                        cmd.Parameters.Add("@Tiempo", SqlDbType.Time).Value = (object)DBNull.Value;

                                    cmd.Parameters.AddWithValue("@Clave", model.CLAVE);

                                    var rows = await cmd.ExecuteNonQueryAsync();
                                    if (rows == 0)
                                    {
                                        tx.Rollback();
                                        return Json(new { success = false, message = "No fue posible cerrar el ticket." });
                                    }
                                }
                            }

                            // 5️⃣ Registrar mensaje en el hilo (detalle de cierre)
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO Tickets_Detalle (USUARIO, RESPUESTA, CLAVE, FECHA)
                                VALUES (@Usuario, @Respuesta, @Clave, GETDATE());", cn, tx))  // ← Agregado ()
                            {
                                var correo = string.IsNullOrWhiteSpace(model.USUARIO)
                                    ? "sistema@alden.mx"
                                    : model.USUARIO.Trim();

                                var mensajeCierre = $"🧩 [Cierre de Ticket] ✅ Acción realizada por: {correo} ({ahora:dd/MM/yyyy HH:mm})";

                                cmd.Parameters.AddWithValue("@Usuario", correo);
                                cmd.Parameters.AddWithValue("@Respuesta", mensajeCierre);
                                cmd.Parameters.AddWithValue("@Clave", model.CLAVE);
                                // Ya no necesitas este parámetro @Fecha si usas GETDATE()
                                // cmd.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = ahora;

                                await cmd.ExecuteNonQueryAsync();
                            }


                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                return Json(new { success = true, message = "Ticket cerrado" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al cerrar: " + ex.Message });
            }
        }



















    }
}