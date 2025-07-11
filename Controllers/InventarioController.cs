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
using Newtonsoft.Json;


using Dapper;
using System.Web.UI.WebControls;


namespace VACASIS_ALDEN.Controllers
{
    public class InventarioController : Controller
    {
        [HttpGet]
        public ActionResult KeepAlive()
        {
            // Esto no hace nada más que responder OK para mantener la sesión viva
            return new HttpStatusCodeResult(200);
        }

        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n; MultipleActiveResultSets=True;";

        public ActionResult MenInvt()
        {
            return View();
        }

        public ActionResult invent_CELULAR()
        {
            return View();
        }

        public ActionResult invent_LAPTOP()
        {
            return View();
        }

        public ActionResult invent_IMPRESORA()
        {
            return View();
        }

        public ActionResult invent_PC()
        {
            return View();
        }

        public ActionResult invent_MONITOR()
        {
            return View();
        }

        public ActionResult invent_TABLET()
        {
            return View();
        }

        public ActionResult invent_PANTALLA()
        {
            return View();
        }

        public ActionResult invent_TELEFONO()
        {
            return View();
        }

        public ActionResult invent_MULTIFUNCIONAL()
        {
            return View();
        }

        public ActionResult invent_ETIQUETADORA()
        {
            return View();
        }

        public ActionResult invent_PROYECTOR()
        {
            return View();
        }

        public ActionResult invent_TRANSMISOR()
        {
            return View();
        }

        public ActionResult invent_REPLICADOR_PUERTOS()
        {
            return View();
        }

        public ActionResult invent_WALKIE_TALKIE()
        {
            return View();
        }

        public ActionResult invent_CAMARA()
        {
            return View();
        }

        public ActionResult invent_CONSOLA_JUEGOS()
        {
            return View();
        }

        public ActionResult invent_BOCINA()
        {
            return View();
        }

        public ActionResult invent_DIADEMAS()
        {
            return View();
        }

        public ActionResult invent_MANOS_LIBRES()
        {
            return View();
        }

        public ActionResult invent_ROUTER()
        {
            return View();
        }

        public ActionResult invent_ANTENA_TV()
        {
            return View();
        }

        public ActionResult invent_SERVIDOR()
        {
            return View();
        }

        public ActionResult invent_NASS()
        {
            return View();
        }

        public ActionResult invent_ACCESS_POINT()
        {
            return View();
        }

        public ActionResult invent_CHECADOR()
        {
            return View();
        }

        public ActionResult invent_VCI()
        {
            return View();
        }

        public ActionResult invent_CONMUTADOR()
        {
            return View();
        }

        public ActionResult invent_MODEM()
        {
            return View();
        }

        public ActionResult invent_NO_BREAK()
        {
            return View();
        }

        public ActionResult invent_FORTINET()
        {
            return View();
        }

        public ActionResult invent_UPS()
        {
            return View();
        }

        public ActionResult invent_HUB()
        {
            return View();
        }

        public ActionResult invent_DISCO_DURO()
        {
            return View();
        }

        public ActionResult invent_VIDEO_WALL()
        {
            return View();
        }

        public ActionResult invent_NC()
        {
            return View();
        }

        public ActionResult invent_MULTIPLEXOR()
        {
            return View();
        }

        public ActionResult invent_DVR()
        {
            return View();
        }

        public ActionResult invent_SWITCH()
        {
            return View();
        }

        public ActionResult invent_INTERCOMUNICADOR()
        {
            return View();
        }

        public ActionResult invent_PATCH_PANEL()
        {
            return View();
        }

        public ActionResult invent_TRANSMISOR_RE()
        {
            return View();
        }
        public ActionResult invent_NUC()
        {
            return View();
        }

        public ActionResult invent_ESCANER()
        {
            return View();
        }

        public ActionResult Inventario(string tipo)
        {
            if (string.IsNullOrEmpty(tipo))
            {
                return RedirectToAction("Error"); // Manejo de error si no hay tipo
            }

            // Pasa el tipo de producto a la vista
            ViewBag.TipoProducto = tipo.ToUpper(); // Ej: "NUC", "ESCANER", etc.
            return View("Inventario"); // Nombre de tu vista genérica
        }










        [HttpGet]
        public JsonResult ObtenerArticulosPorTipo(string tipo, string ubicacion)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = $"SELECT * FROM dbo.{tipo} WHERE UBICACION = @Ubicacion ORDER BY ID DESC";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Ubicacion", ubicacion);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    var articulos = new List<Dictionary<string, object>>();

                    // Leer los datos base de la tabla por tipo
                    while (reader.Read())
                    {
                        var fila = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var nombreColumna = reader.GetName(i);
                            var valor = reader.GetValue(i);

                            if (valor is DateTime fecha)
                                fila[nombreColumna] = fecha.ToString("yyyy-MM-dd");
                            else
                                fila[nombreColumna] = valor;
                        }

                        articulos.Add(fila);
                    }

                    reader.Close(); // ¡Importante! Cierra el lector antes de ejecutar otra consulta

                    // Agregar contenido adicional desde InventarioF
                    foreach (var fila in articulos)
                    {
                        if (fila.ContainsKey("ID"))
                        {
                            int id = Convert.ToInt32(fila["ID"]);
                            var infoExtra = ObtenerContenidoInventarioF(id, con);
                            fila["TienePDFactura"] = infoExtra.TienePDFactura;
                            fila["TienePDF"] = infoExtra.TienePDF;
                            fila["TieneImagen"] = infoExtra.TieneImagen;
                        }
                    }

                    return Json(articulos, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private (bool TienePDFactura, bool TienePDF, bool TieneImagen) ObtenerContenidoInventarioF(int id, SqlConnection con)
        {
            var query = "SELECT PDFactura, PDFContenido, ImagenContenido FROM InventarioF WHERE ID = @ID";
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bool tieneFactura = !(reader["PDFactura"] is DBNull);
                        bool tienePDF = !(reader["PDFContenido"] is DBNull);
                        bool tieneImagen = !(reader["ImagenContenido"] is DBNull);
                        return (tieneFactura, tienePDF, tieneImagen);
                    }
                }
            }

            return (false, false, false);
        }




        [HttpGet]
        public JsonResult ObtenerMenu(string UBI)
        {
            List<Articulo> menuItems = new List<Articulo>();


            using (SqlConnection connection = new SqlConnection(_connectionString)) { 
                
                

                string query = "SELECT ID, TIPO, ICON, REFERENCIA FROM MENU WHERE UBICACION = @UBI";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UBI", UBI);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    menuItems.Add(new Articulo
                    {
                        TIPO = reader["TIPO"].ToString(),
                        ICON = reader["ICON"].ToString(),
                        REFERENCIA = reader["REFERENCIA"].ToString()
                    });
                }

            }
            return Json(menuItems, JsonRequestBehavior.AllowGet);
        }






        [HttpGet]
        public ActionResult ObtenerUltimos30Registros(string sucursal, string tipo)
        {
            string connectionString = _connectionString;
            List<Articulo> articulos = new List<Articulo>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, FechaRegistro, NOMENCLATURA, ESTADO, TIPO, UBICACION, MARCA, SERIE, MODELO, RAM, DISCO_DURO, PROCESADOR, VELPROC, " +
                               "MARCA_IMPRE, NS_IMPRE, MDL_IMPRE, MOUSE, TECLADO, MONITOR1, NS_MONITOR1, MONITOR2, NS_MONITOR2, MAC_WIFI, MAC_ETHERNET, " +
                               "T_MARCA, T_SERIE, EXTENSION, IP, TipoIP, SOFTWARE, LICENCIA, OFFICE, ANTIVIRUS, CrowdStrike, DMS, CORREO, NOMBRE, " +
                               "USUARIO, DEPARTAMENTO, PUESTO, OBSERVACIONES, COSTO, PROVEEDOR, FechaCompra, NumFactura, ARRENDAMIENTO, " +
                               "ACTIVOF, PDFContenido, ImagenContenido, PDFactura, IP_TEL " +
                               "FROM InventarioF WHERE UBICACION = @Sucursal AND TIPO = @Tipo ORDER BY ID DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", sucursal);
                    command.Parameters.AddWithValue("@Tipo", tipo);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Articulo articulo = new Articulo
                            {
                                ID = reader["ID"].ToString(),
                                FechaRegistro = reader["FechaRegistro"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaRegistro"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NOMENCLATURA = reader["NOMENCLATURA"].ToString(),
                                ESTADO = reader["ESTADO"].ToString(),
                                TIPO = reader["TIPO"].ToString(),
                                UBICACION = reader["UBICACION"].ToString(),
                                MARCA = reader["MARCA"].ToString(),
                                SERIE = reader["SERIE"].ToString(),
                                MODELO = reader["MODELO"].ToString(),
                                RAM = reader["RAM"].ToString(),
                                DISCO_DURO = reader["DISCO_DURO"].ToString(),
                                PROCESADOR = reader["PROCESADOR"].ToString(),
                                VELPROC = reader["VELPROC"].ToString(),
                                MARCA_IMPRE = reader["MARCA_IMPRE"].ToString(),
                                NS_IMPRE = reader["NS_IMPRE"].ToString(),
                                MDL_IMPRE = reader["MDL_IMPRE"].ToString(),
                                MOUSE = reader["MOUSE"].ToString(),
                                TECLADO = reader["TECLADO"].ToString(),
                                MONITOR1 = reader["MONITOR1"].ToString(),
                                NS_MONITOR1 = reader["NS_MONITOR1"].ToString(),
                                MONITOR2 = reader["MONITOR2"].ToString(),
                                NS_MONITOR2 = reader["NS_MONITOR2"].ToString(),
                                MAC_WIFI = reader["MAC_WIFI"].ToString(),
                                MAC_ETHERNET = reader["MAC_ETHERNET"].ToString(),
                                T_MARCA = reader["T_MARCA"].ToString(),
                                T_SERIE = reader["T_SERIE"].ToString(),
                                EXTENSION = reader["EXTENSION"].ToString(),
                                IP = reader["IP"].ToString(),
                                TipoIP = reader["TipoIP"].ToString(),
                                SOFTWARE = reader["SOFTWARE"].ToString(),
                                LICENCIA = reader["LICENCIA"].ToString(),
                                OFFICE = reader["OFFICE"].ToString(),
                                ANTIVIRUS = reader["ANTIVIRUS"].ToString(),
                                CrowdStrike = reader["CrowdStrike"].ToString(),
                                DMS = reader["DMS"].ToString(),
                                CORREO = reader["CORREO"].ToString(),
                                NOMBRE = reader["NOMBRE"].ToString(),
                                USUARIO = reader["USUARIO"].ToString(),
                                DEPARTAMENTO = reader["DEPARTAMENTO"].ToString(),
                                PUESTO = reader["PUESTO"].ToString(),
                                OBSERVACIONES = reader["OBSERVACIONES"].ToString(),
                                COSTO = reader["COSTO"].ToString(),
                                PROVEEDOR = reader["PROVEEDOR"].ToString(),
                                FechaCompra = reader["FechaCompra"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaCompra"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NumFactura = reader["NumFactura"].ToString(),
                                ARRENDAMIENTO = reader["ARRENDAMIENTO"].ToString(),
                                ACTIVOF = reader["ACTIVOF"].ToString(),
                                TienePDF = !Convert.IsDBNull(reader["PDFContenido"]),
                                TieneImagen = !Convert.IsDBNull(reader["ImagenContenido"]),
                                TienePDFactura = !Convert.IsDBNull(reader["PDFactura"]),
                                IP_TEL = !Convert.IsDBNull(reader["IP_TEL"]),
                            };
                            articulos.Add(articulo);
                        }
                    }
                }
            }

            return Json(articulos, JsonRequestBehavior.AllowGet);
        }










        [HttpPost]
        public ActionResult IngresarArticulo(Articulo datos)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Validar si ya existe por NOMENCLATURA
                    string queryValidarNomenclatura = "SELECT COUNT(*) FROM InventarioF WHERE NOMENCLATURA = @Nomenclatura";
                    using (SqlCommand cmdValidar = new SqlCommand(queryValidarNomenclatura, conn))
                    {
                        cmdValidar.Parameters.AddWithValue("@Nomenclatura", datos.NOMENCLATURA ?? "");
                        int existeNomenclatura = (int)cmdValidar.ExecuteScalar();

                        if (existeNomenclatura > 0)
                        {
                            return Json(new { success = false, tipo = "nomenclatura", message = "Ya existe un registro con esta NOMENCLATURA." });
                        }
                    }

                    // Validar si ya existe por SERIE
                    string queryValidarSerie = "SELECT COUNT(*) FROM InventarioF WHERE SERIE = @Serie";
                    using (SqlCommand cmdValidar = new SqlCommand(queryValidarSerie, conn))
                    {
                        cmdValidar.Parameters.AddWithValue("@Serie", datos.SERIE ?? "");
                        int existeSerie = (int)cmdValidar.ExecuteScalar();

                        if (existeSerie > 0)
                        {
                            return Json(new { success = false, tipo = "serie", message = "Ya existe un registro con esta SERIE." });
                        }
                    }

                    // Insertar si todo está bien
                    string queryInsert = @"
                        INSERT INTO InventarioF (
                            FechaRegistro, NOMENCLATURA, ESTADO, TIPO, UBICACION,
                            MARCA, SERIE, MODELO, RAM, DISCO_DURO,
                            PROCESADOR, VELPROC, MARCA_IMPRE, NS_IMPRE, MDL_IMPRE, MOUSE, TECLADO, MONITOR1,
                            NS_MONITOR1, MONITOR2, NS_MONITOR2, MAC_WIFI, MAC_ETHERNET, T_MARCA,
                            T_SERIE, EXTENSION, IP, TipoIP, SOFTWARE, LICENCIA, OFFICE, ANTIVIRUS,
                            CrowdStrike, DMS, CORREO, NOMBRE, USUARIO, DEPARTAMENTO, PUESTO,
                            OBSERVACIONES, COSTO, PROVEEDOR, FechaCompra, NumFactura, ARRENDAMIENTO, ACTIVOF
                        )
                        VALUES (
                            @FechaRegistro, @Nomenclatura, @Estado, @Tipo, @Ubicacion,
                            @Marca, @Serie, @Modelo, @RAM, @DISCO_DURO,
                            @PROCESADOR, @VELPROC, @MARCA_IMPRE, @NS_IMPRE, @MDL_IMPRE, @MOUSE, @TECLADO, @MONITOR1,
                            @NS_MONITOR1, @MONITOR2, @NS_MONITOR2, @MAC_WIFI, @MAC_ETHERNET, @T_MARCA,
                            @T_SERIE, @EXTENSION, @IP, @TipoIP, @SOFTWARE, @LICENCIA, @OFFICE, @ANTIVIRUS,
                            @CrowStrike, @DMS, @CORREO, @NOMBRE, @USUARIO, @DEPARTAMENTO, @PUESTO,
                            @OBSERVACIONES, @COSTO, @PROVEEDOR, @FechaCompra, @NumFactura, @ARRENDAMIENTO, @ACTIVOF
                        )";

                    using (SqlCommand cmd = new SqlCommand(queryInsert, conn))
                    {
                        cmd.Parameters.AddWithValue("@FechaRegistro", datos.FechaRegistro ?? "");
                        cmd.Parameters.AddWithValue("@Nomenclatura", datos.NOMENCLATURA ?? "");
                        cmd.Parameters.AddWithValue("@Estado", datos.ESTADO ?? "");
                        cmd.Parameters.AddWithValue("@Tipo", datos.TIPO ?? "");
                        cmd.Parameters.AddWithValue("@Ubicacion", datos.UBICACION ?? "");
                        cmd.Parameters.AddWithValue("@Marca", datos.MARCA ?? "");
                        cmd.Parameters.AddWithValue("@Serie", datos.SERIE ?? "");
                        cmd.Parameters.AddWithValue("@Modelo", datos.MODELO ?? "");
                        cmd.Parameters.AddWithValue("@RAM", datos.RAM ?? "");
                        cmd.Parameters.AddWithValue("@DISCO_DURO", datos.DISCO_DURO ?? "");
                        cmd.Parameters.AddWithValue("@PROCESADOR", datos.PROCESADOR ?? "");
                        cmd.Parameters.AddWithValue("@VELPROC", datos.VELPROC ?? "");
                        cmd.Parameters.AddWithValue("@MARCA_IMPRE", datos.MARCA_IMPRE ?? "");
                        cmd.Parameters.AddWithValue("@NS_IMPRE", datos.NS_IMPRE ?? "");
                        cmd.Parameters.AddWithValue("@MDL_IMPRE", datos.MDL_IMPRE ?? "");
                        cmd.Parameters.AddWithValue("@MOUSE", datos.MOUSE ?? "");
                        cmd.Parameters.AddWithValue("@TECLADO", datos.TECLADO ?? "");
                        cmd.Parameters.AddWithValue("@MONITOR1", datos.MONITOR1 ?? "");
                        cmd.Parameters.AddWithValue("@NS_MONITOR1", datos.NS_MONITOR1 ?? "");
                        cmd.Parameters.AddWithValue("@MONITOR2", datos.MONITOR2 ?? "");
                        cmd.Parameters.AddWithValue("@NS_MONITOR2", datos.NS_MONITOR2 ?? "");
                        cmd.Parameters.AddWithValue("@MAC_WIFI", datos.MAC_WIFI ?? "");
                        cmd.Parameters.AddWithValue("@MAC_ETHERNET", datos.MAC_ETHERNET ?? "");
                        cmd.Parameters.AddWithValue("@T_MARCA", datos.T_MARCA ?? "");
                        cmd.Parameters.AddWithValue("@T_SERIE", datos.T_SERIE ?? "");
                        cmd.Parameters.AddWithValue("@EXTENSION", datos.EXTENSION ?? "");
                        cmd.Parameters.AddWithValue("@IP", datos.IP ?? "");
                        cmd.Parameters.AddWithValue("@TipoIP", datos.TipoIP ?? "");
                        cmd.Parameters.AddWithValue("@SOFTWARE", datos.SOFTWARE ?? "");
                        cmd.Parameters.AddWithValue("@LICENCIA", datos.LICENCIA ?? "");
                        cmd.Parameters.AddWithValue("@OFFICE", datos.OFFICE ?? "");
                        cmd.Parameters.AddWithValue("@ANTIVIRUS", datos.ANTIVIRUS ?? "");
                        cmd.Parameters.AddWithValue("@CrowStrike", datos.CrowdStrike ?? "");
                        cmd.Parameters.AddWithValue("@DMS", datos.DMS ?? "");
                        cmd.Parameters.AddWithValue("@CORREO", datos.CORREO ?? "");
                        cmd.Parameters.AddWithValue("@NOMBRE", datos.NOMBRE ?? "");
                        cmd.Parameters.AddWithValue("@USUARIO", datos.USUARIO ?? "");
                        cmd.Parameters.AddWithValue("@DEPARTAMENTO", datos.DEPARTAMENTO ?? "");
                        cmd.Parameters.AddWithValue("@PUESTO", datos.PUESTO ?? "");
                        cmd.Parameters.AddWithValue("@OBSERVACIONES", datos.OBSERVACIONES ?? "");
                        cmd.Parameters.AddWithValue("@COSTO", datos.COSTO ?? "");
                        cmd.Parameters.AddWithValue("@PROVEEDOR", datos.PROVEEDOR ?? "");
                        cmd.Parameters.AddWithValue("@FechaCompra", datos.FechaCompra ?? "");
                        cmd.Parameters.AddWithValue("@NumFactura", datos.NumFactura ?? "");
                        cmd.Parameters.AddWithValue("@ARRENDAMIENTO", datos.ARRENDAMIENTO ?? "");
                        cmd.Parameters.AddWithValue("@ACTIVOF", datos.ACTIVOF ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, tipo = "error", message = ex.Message });
            }
        }









        [HttpPost]
        public ActionResult ActualizarArticulo(Articulo datos)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Verificar si la nomenclatura ya existe en otro registro
                    string queryVerificaNomenclatura = @"
                        SELECT COUNT(*) FROM InventarioF 
                        WHERE NOMENCLATURA = @NOMENCLATURA AND ID <> @ID";
                    using (SqlCommand cmd = new SqlCommand(queryVerificaNomenclatura, connection))
                    {
                        cmd.Parameters.AddWithValue("@NOMENCLATURA", datos.NOMENCLATURA ?? "");
                        cmd.Parameters.AddWithValue("@ID", datos.ID);
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            return Json(new { success = false, message = "La nomenclatura ya está registrada en otro artículo." });
                        }
                    }

                    // Verificar si la serie ya existe en otro registro
                    string queryVerificaSerie = @"
                        SELECT COUNT(*) FROM InventarioF 
                        WHERE SERIE = @SERIE AND ID <> @ID";
                    using (SqlCommand cmd = new SqlCommand(queryVerificaSerie, connection))
                    {
                        cmd.Parameters.AddWithValue("@SERIE", datos.SERIE ?? "");
                        cmd.Parameters.AddWithValue("@ID", datos.ID);
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            return Json(new { success = false, message = "La serie ya está registrada en otro artículo." });
                        }
                    }

                    // Si pasa las validaciones, entonces se hace el UPDATE
                    string query = @"UPDATE InventarioF
                        SET 
                            TIPO = @TIPO,
                            FechaRegistro = @FechaRegistro,
                            NOMENCLATURA = @NOMENCLATURA,
                            ESTADO = @ESTADO,
                            UBICACION = @UBICACION,
                            MARCA = @MARCA,
                            SERIE = @SERIE,
                            MODELO = @MODELO,
                            CORREO = @CORREO,
                            NOMBRE = @NOMBRE,
                            DEPARTAMENTO = @DEPARTAMENTO,
                            PUESTO = @PUESTO,
                            RAM = @RAM,
                            DISCO_DURO = @DISCO_DURO,
                            PROCESADOR = @PROCESADOR,
                            VELPROC = @VELPROC,
                            MARCA_IMPRE = @MARCA_IMPRE,
                            NS_IMPRE = @NS_IMPRE,
                            MDL_IMPRE = @MDL_IMPRE,
                            MOUSE = @MOUSE,
                            TECLADO = @TECLADO,
                            MONITOR1 = @MONITOR1,
                            NS_MONITOR1 = @NS_MONITOR1,
                            MONITOR2 = @MONITOR2,
                            NS_MONITOR2 = @NS_MONITOR2,
                            MAC_WIFI = @MAC_WIFI,
                            MAC_ETHERNET = @MAC_ETHERNET,
                            T_MARCA = @T_MARCA,
                            T_SERIE = @T_SERIE,
                            EXTENSION = @EXTENSION,
                            IP = @IP,
                            TipoIP = @TipoIP,
                            SOFTWARE = @SOFTWARE,
                            LICENCIA = @LICENCIA,
                            OFFICE = @OFFICE,
                            ANTIVIRUS = @ANTIVIRUS,
                            CrowdStrike = @CrowdStrike,
                            DMS = @DMS,
                            USUARIO = @USUARIO,
                            OBSERVACIONES = @OBSERVACIONES,
                            COSTO = @COSTO,
                            PROVEEDOR = @PROVEEDOR,
                            FechaCompra = @FechaCompra,
                            NumFactura = @NumFactura,
                            ARRENDAMIENTO = @ARRENDAMIENTO,
                            ACTIVOF = @ACTIVOF
                        WHERE ID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", datos.ID);
                        command.Parameters.AddWithValue("@TIPO", datos.TIPO ?? "");
                        command.Parameters.AddWithValue("@FechaRegistro", datos.FechaRegistro ?? "");
                        command.Parameters.AddWithValue("@NOMENCLATURA", datos.NOMENCLATURA ?? "");
                        command.Parameters.AddWithValue("@ESTADO", datos.ESTADO ?? "");
                        command.Parameters.AddWithValue("@UBICACION", datos.UBICACION ?? "");
                        command.Parameters.AddWithValue("@MARCA", datos.MARCA ?? "");
                        command.Parameters.AddWithValue("@SERIE", datos.SERIE ?? "");
                        command.Parameters.AddWithValue("@MODELO", datos.MODELO ?? "");
                        command.Parameters.AddWithValue("@CORREO", datos.CORREO ?? "");
                        command.Parameters.AddWithValue("@NOMBRE", datos.NOMBRE ?? "");
                        command.Parameters.AddWithValue("@DEPARTAMENTO", datos.DEPARTAMENTO ?? "");
                        command.Parameters.AddWithValue("@PUESTO", datos.PUESTO ?? "");
                        command.Parameters.AddWithValue("@RAM", datos.RAM ?? "");
                        command.Parameters.AddWithValue("@DISCO_DURO", datos.DISCO_DURO ?? "");
                        command.Parameters.AddWithValue("@PROCESADOR", datos.PROCESADOR ?? "");
                        command.Parameters.AddWithValue("@VELPROC", datos.VELPROC ?? "");
                        command.Parameters.AddWithValue("@MARCA_IMPRE", datos.MARCA_IMPRE ?? "");
                        command.Parameters.AddWithValue("@NS_IMPRE", datos.NS_IMPRE ?? "");
                        command.Parameters.AddWithValue("@MDL_IMPRE", datos.MDL_IMPRE ?? "");
                        command.Parameters.AddWithValue("@MOUSE", datos.MOUSE ?? "");
                        command.Parameters.AddWithValue("@TECLADO", datos.TECLADO ?? "");
                        command.Parameters.AddWithValue("@MONITOR1", datos.MONITOR1 ?? "");
                        command.Parameters.AddWithValue("@NS_MONITOR1", datos.NS_MONITOR1 ?? "");
                        command.Parameters.AddWithValue("@MONITOR2", datos.MONITOR2 ?? "");
                        command.Parameters.AddWithValue("@NS_MONITOR2", datos.NS_MONITOR2 ?? "");
                        command.Parameters.AddWithValue("@MAC_WIFI", datos.MAC_WIFI ?? "");
                        command.Parameters.AddWithValue("@MAC_ETHERNET", datos.MAC_ETHERNET ?? "");
                        command.Parameters.AddWithValue("@T_MARCA", datos.T_MARCA ?? "");
                        command.Parameters.AddWithValue("@T_SERIE", datos.T_SERIE ?? "");
                        command.Parameters.AddWithValue("@EXTENSION", datos.EXTENSION ?? "");
                        command.Parameters.AddWithValue("@IP", datos.IP ?? "");
                        command.Parameters.AddWithValue("@TipoIP", datos.TipoIP ?? "");
                        command.Parameters.AddWithValue("@SOFTWARE", datos.SOFTWARE ?? "");
                        command.Parameters.AddWithValue("@LICENCIA", datos.LICENCIA ?? "");
                        command.Parameters.AddWithValue("@OFFICE", datos.OFFICE ?? "");
                        command.Parameters.AddWithValue("@ANTIVIRUS", datos.ANTIVIRUS ?? "");
                        command.Parameters.AddWithValue("@CrowdStrike", datos.CrowdStrike ?? "");
                        command.Parameters.AddWithValue("@DMS", datos.DMS ?? "");
                        command.Parameters.AddWithValue("@USUARIO", datos.USUARIO ?? "");
                        command.Parameters.AddWithValue("@OBSERVACIONES", datos.OBSERVACIONES ?? "");
                        command.Parameters.AddWithValue("@COSTO", datos.COSTO ?? "");
                        command.Parameters.AddWithValue("@PROVEEDOR", datos.PROVEEDOR ?? "");
                        command.Parameters.AddWithValue("@FechaCompra", datos.FechaCompra ?? "");
                        command.Parameters.AddWithValue("@NumFactura", datos.NumFactura ?? "");
                        command.Parameters.AddWithValue("@ARRENDAMIENTO", datos.ARRENDAMIENTO ?? "");
                        command.Parameters.AddWithValue("@ACTIVOF", datos.ACTIVOF ?? "");

                        command.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Artículo actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


















        [HttpPost]
        public ActionResult SubirPDF(int id)
        {
            var file = Request.Files["pdfFile"];
            if (file != null && file.ContentLength > 0)
            {
                byte[] pdfData;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    pdfData = binaryReader.ReadBytes(file.ContentLength);
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE InventarioF SET PDFContenido = @PDF WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PDF", pdfData);
                    cmd.Parameters.AddWithValue("@ID", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "No se subió ningún archivo PDF" });
        }

        [HttpGet]
        public ActionResult VerPDF(int id)
        {
            byte[] pdfData;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT PDFContenido FROM InventarioF WHERE ID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return Content("PDF no disponible");

                pdfData = (byte[])result;
            }

            return File(pdfData, "application/pdf");
        }


        [HttpPost]
        public ActionResult SubirImagen(int id)
        {
            var file = Request.Files["imgFile"];
            if (file != null && file.ContentLength > 0)
            {
                byte[] imgData;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    imgData = binaryReader.ReadBytes(file.ContentLength);
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE InventarioF SET ImagenContenido = @IMG WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IMG", imgData);
                    cmd.Parameters.AddWithValue("@ID", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "No se subió ninguna imagen" });
        }

        [HttpGet]
        public ActionResult VerImagen(int id)
        {
            byte[] imgData;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT ImagenContenido FROM InventarioF WHERE ID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return Content("Imagen no disponible");

                imgData = (byte[])result;
            }

            // Tipo de imagen genérico, puedes especificar si sabes el tipo real (image/png, image/jpeg, etc.)
            return File(imgData, "image/jpeg");
        }








        [HttpPost]
        public ActionResult SubirPDFFactura(int id)
        {
            var file = Request.Files["pdfFacturaFile"];
            if (file != null && file.ContentLength > 0)
            {
                byte[] pdfData;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    pdfData = binaryReader.ReadBytes(file.ContentLength);
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE InventarioF SET PDFactura = @PDF WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PDF", pdfData);
                    cmd.Parameters.AddWithValue("@ID", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "No se subió ningún archivo PDF" });
        }

        [HttpGet]
        public ActionResult VerPDFFactura(int id)
        {
            byte[] pdfData;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT PDFactura FROM InventarioF WHERE ID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return Content("PDF no disponible");

                pdfData = (byte[])result;
            }

            return File(pdfData, "application/pdf");
        }
























        [HttpGet]
        public ActionResult FiltrarPorSerieSucursal(string sucursal, string serie, string tipo)
        {
            string connectionString = _connectionString;
            List<Articulo> articulos = new List<Articulo>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT * FROM InventarioF 
                    WHERE UBICACION = @Sucursal AND TIPO = @Tipo OR (
                        ID LIKE '%' + @Serie + '%' OR
                        NOMENCLATURA LIKE '%' + @Serie + '%' OR
                        ESTADO LIKE '%' + @Serie + '%' OR
                        MARCA LIKE '%' + @Serie + '%' OR
                        SERIE LIKE '%' + @Serie + '%' OR
                        MODELO LIKE '%' + @Serie + '%' OR
                        RAM LIKE '%' + @Serie + '%' OR
                        DISCO_DURO LIKE '%' + @Serie + '%' OR
                        PROCESADOR LIKE '%' + @Serie + '%' OR
                        VELPROC LIKE '%' + @Serie + '%' OR
                        MARCA_IMPRE LIKE '%' + @Serie + '%' OR
                        NS_IMPRE LIKE '%' + @Serie + '%' OR
                        MDL_IMPRE LIKE '%' + @Serie + '%' OR
                        MOUSE LIKE '%' + @Serie + '%' OR
                        TECLADO LIKE '%' + @Serie + '%' OR
                        MONITOR1 LIKE '%' + @Serie + '%' OR
                        NS_MONITOR1 LIKE '%' + @Serie + '%' OR
                        MONITOR2 LIKE '%' + @Serie + '%' OR
                        NS_MONITOR2 LIKE '%' + @Serie + '%' OR
                        MAC_WIFI LIKE '%' + @Serie + '%' OR
                        MAC_ETHERNET LIKE '%' + @Serie + '%' OR
                        T_MARCA LIKE '%' + @Serie + '%' OR
                        T_SERIE LIKE '%' + @Serie + '%' OR
                        EXTENSION LIKE '%' + @Serie + '%' OR
                        IP LIKE '%' + @Serie + '%' OR
                        TipoIP LIKE '%' + @Serie + '%' OR
                        SOFTWARE LIKE '%' + @Serie + '%' OR
                        LICENCIA LIKE '%' + @Serie + '%' OR
                        OFFICE LIKE '%' + @Serie + '%' OR
                        ANTIVIRUS LIKE '%' + @Serie + '%' OR
                        CrowdStrike LIKE '%' + @Serie + '%' OR
                        DMS LIKE '%' + @Serie + '%' OR
                        CORREO LIKE '%' + @Serie + '%' OR
                        NOMBRE LIKE '%' + @Serie + '%' OR
                        USUARIO LIKE '%' + @Serie + '%' OR
                        DEPARTAMENTO LIKE '%' + @Serie + '%' OR
                        PUESTO LIKE '%' + @Serie + '%' OR
                        OBSERVACIONES LIKE '%' + @Serie + '%' OR
                        COSTO LIKE '%' + @Serie + '%' OR
                        PROVEEDOR LIKE '%' + @Serie + '%' OR
                        NumFactura LIKE '%' + @Serie + '%' OR
                        ARRENDAMIENTO LIKE '%' + @Serie + '%' OR
                        ACTIVOF LIKE '%' + @Serie + '%'

                    )";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Sucursal", sucursal);
                    command.Parameters.AddWithValue("@Serie", serie);
                    command.Parameters.AddWithValue("@Tipo", tipo);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Articulo articulo = new Articulo
                            {
                                ID = reader["ID"].ToString(),
                                FechaRegistro = reader["FechaRegistro"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaRegistro"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NOMENCLATURA = reader["NOMENCLATURA"].ToString(),
                                ESTADO = reader["ESTADO"].ToString(),
                                TIPO = reader["TIPO"].ToString(),
                                UBICACION = reader["UBICACION"].ToString(),
                                MARCA = reader["MARCA"].ToString(),
                                SERIE = reader["SERIE"].ToString(),
                                MODELO = reader["MODELO"].ToString(),
                                RAM = reader["RAM"].ToString(),
                                DISCO_DURO = reader["DISCO_DURO"].ToString(),
                                PROCESADOR = reader["PROCESADOR"].ToString(),
                                VELPROC = reader["VELPROC"].ToString(),
                                MARCA_IMPRE = reader["MARCA_IMPRE"].ToString(),
                                NS_IMPRE = reader["NS_IMPRE"].ToString(),
                                MDL_IMPRE = reader["MDL_IMPRE"].ToString(),
                                MOUSE = reader["MOUSE"].ToString(),
                                TECLADO = reader["TECLADO"].ToString(),
                                MONITOR1 = reader["MONITOR1"].ToString(),
                                NS_MONITOR1 = reader["NS_MONITOR1"].ToString(),
                                MONITOR2 = reader["MONITOR2"].ToString(),
                                NS_MONITOR2 = reader["NS_MONITOR2"].ToString(),
                                MAC_WIFI = reader["MAC_WIFI"].ToString(),
                                MAC_ETHERNET = reader["MAC_ETHERNET"].ToString(),
                                T_MARCA = reader["T_MARCA"].ToString(),
                                T_SERIE = reader["T_SERIE"].ToString(),
                                EXTENSION = reader["EXTENSION"].ToString(),
                                IP = reader["IP"].ToString(),
                                TipoIP = reader["TipoIP"].ToString(),
                                SOFTWARE = reader["SOFTWARE"].ToString(),
                                LICENCIA = reader["LICENCIA"].ToString(),
                                OFFICE = reader["OFFICE"].ToString(),
                                ANTIVIRUS = reader["ANTIVIRUS"].ToString(),
                                CrowdStrike = reader["CrowdStrike"].ToString(),
                                DMS = reader["DMS"].ToString(),
                                CORREO = reader["CORREO"].ToString(),
                                NOMBRE = reader["NOMBRE"].ToString(),
                                USUARIO = reader["USUARIO"].ToString(),
                                DEPARTAMENTO = reader["DEPARTAMENTO"].ToString(),
                                PUESTO = reader["PUESTO"].ToString(),
                                OBSERVACIONES = reader["OBSERVACIONES"].ToString(),
                                COSTO = reader["COSTO"].ToString(),
                                PROVEEDOR = reader["PROVEEDOR"].ToString(),
                                FechaCompra = reader["FechaCompra"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaCompra"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NumFactura = reader["NumFactura"].ToString(),
                                ARRENDAMIENTO = reader["ARRENDAMIENTO"].ToString(),
                                ACTIVOF = reader["ACTIVOF"].ToString(),
                                TienePDFactura = !Convert.IsDBNull(reader["PDFactura"]),
                                TienePDF = !Convert.IsDBNull(reader["PDFContenido"]),
                                TieneImagen = !Convert.IsDBNull(reader["ImagenContenido"])
                            };
                            articulos.Add(articulo);
                        }
                    }
                }
            }

            return Json(articulos, JsonRequestBehavior.AllowGet);
        }














        [HttpGet]
        public JsonResult FiltrarInventario(string agencia, string articulo, string id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var query = "SELECT * FROM InventarioF WHERE 1=1";

                if (!string.IsNullOrEmpty(agencia))
                    query += " AND UBICACION = @agencia";
                if (!string.IsNullOrEmpty(articulo))
                    query += " AND TIPO = @articulo";
                if (!string.IsNullOrEmpty(id))
                    query += " AND SERIE = @id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(agencia))
                        command.Parameters.AddWithValue("@agencia", agencia);
                    if (!string.IsNullOrEmpty(articulo))
                        command.Parameters.AddWithValue("@articulo", articulo);
                    if (!string.IsNullOrEmpty(id))
                        command.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        var resultados = new List<object>();

                        while (reader.Read())
                        {
                            resultados.Add(new
                            {
                                ID = reader["ID"],
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"]).ToString("yyyy-MM-dd"),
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
                                T_MARCA = reader["T_MARCA"]?.ToString(),
                                T_SERIE = reader["T_SERIE"]?.ToString(),
                                IP_TEL = reader["IP_TEL"]?.ToString(),
                                EXTENSION = reader["EXTENSION"]?.ToString(),
                                IP = reader["IP"]?.ToString(),
                                TipoIP = reader["TipoIP"]?.ToString(),
                                SOFTWARE = reader["SOFTWARE"]?.ToString(),
                                LICENCIA = reader["LICENCIA"]?.ToString(),
                                OFFICE = reader["OFFICE"]?.ToString(),
                                ANTIVIRUS = reader["ANTIVIRUS"]?.ToString(),
                                CrowdStrike = reader["CrowdStrike"]?.ToString(),
                                DMS = reader["DMS"]?.ToString(),
                                CORREO = reader["CORREO"]?.ToString(),
                                NOMBRE = reader["NOMBRE"]?.ToString(),
                                USUARIO = reader["USUARIO"]?.ToString(),
                                DEPARTAMENTO = reader["DEPARTAMENTO"]?.ToString(),
                                PUESTO = reader["PUESTO"]?.ToString(),
                                OBSERVACIONES = reader["OBSERVACIONES"]?.ToString(),
                                COSTO = reader["COSTO"]?.ToString(),
                                PROVEEDOR = reader["PROVEEDOR"]?.ToString(),
                                FechaCompra = reader["FechaCompra"] == DBNull.Value ? "" : Convert.ToDateTime(reader["FechaCompra"]).ToString("yyyy-MM-dd"),
                                NumFactura = reader["NumFactura"]?.ToString(),
                                ARRENDAMIENTO = reader["ARRENDAMIENTO"]?.ToString(),
                                ACTIVOF = reader["ACTIVOF"]?.ToString(),
                                TienePDF = reader["PDFContenido"] != DBNull.Value,
                                TienePDFFactura = reader["PDFactura"] != DBNull.Value,
                                TieneImagen = reader["ImagenContenido"] != DBNull.Value

                            });
                        }

                        return Json(resultados, JsonRequestBehavior.AllowGet);
                    }
                }
            }
        }













        [HttpPost]
        public ActionResult EliminarRegistro(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "DELETE FROM InventarioF WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);  // Asegúrate de que el parámetro coincida con el nombre
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "No se encontró el registro." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }

















        [HttpGet]
        public ActionResult ObtenerRegistro(int id)
        {
            string connectionString = _connectionString;
            Articulo articulo = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, FechaRegistro, NOMENCLATURA, ESTADO, TIPO, UBICACION, MARCA, SERIE, MODELO, RAM, DISCO_DURO, " +
                               "PROCESADOR, VELPROC, MARCA_IMPRE, NS_IMPRE, MDL_IMPRE, MOUSE, TECLADO, MONITOR1, NS_MONITOR1, " +
                               "MONITOR2, NS_MONITOR2, MAC_WIFI, MAC_ETHERNET, T_MARCA, T_SERIE, EXTENSION, IP, TipoIP, " +
                               "SOFTWARE, LICENCIA, OFFICE, ANTIVIRUS, CrowdStrike, DMS, CORREO, NOMBRE, USUARIO, DEPARTAMENTO, " +
                               "PUESTO, OBSERVACIONES, COSTO, PROVEEDOR, FechaCompra, NumFactura, ARRENDAMIENTO, ACTIVOF, PDFContenido, ImagenContenido, " +
                               "ACTIVOF, IP_TEL FROM InventarioF WHERE ID = @ID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            articulo = new Articulo
                            {
                                ID = reader["ID"].ToString(),
                                FechaRegistro = reader["FechaRegistro"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaRegistro"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NOMENCLATURA = reader["NOMENCLATURA"].ToString(),
                                ESTADO = reader["ESTADO"].ToString(),
                                TIPO = reader["TIPO"].ToString(),
                                UBICACION = reader["UBICACION"].ToString(),
                                MARCA = reader["MARCA"].ToString(),
                                SERIE = reader["SERIE"].ToString(),
                                MODELO = reader["MODELO"].ToString(),
                                RAM = reader["RAM"].ToString(),
                                DISCO_DURO = reader["DISCO_DURO"].ToString(),
                                PROCESADOR = reader["PROCESADOR"].ToString(),
                                VELPROC = reader["VELPROC"].ToString(),
                                MARCA_IMPRE = reader["MARCA_IMPRE"].ToString(),
                                NS_IMPRE = reader["NS_IMPRE"].ToString(),
                                MDL_IMPRE = reader["MDL_IMPRE"].ToString(),
                                MOUSE = reader["MOUSE"].ToString(),
                                TECLADO = reader["TECLADO"].ToString(),
                                MONITOR1 = reader["MONITOR1"].ToString(),
                                NS_MONITOR1 = reader["NS_MONITOR1"].ToString(),
                                MONITOR2 = reader["MONITOR2"].ToString(),
                                NS_MONITOR2 = reader["NS_MONITOR2"].ToString(),
                                MAC_WIFI = reader["MAC_WIFI"].ToString(),
                                MAC_ETHERNET = reader["MAC_ETHERNET"].ToString(),
                                T_MARCA = reader["T_MARCA"].ToString(),
                                T_SERIE = reader["T_SERIE"].ToString(),
                                EXTENSION = reader["EXTENSION"].ToString(),
                                IP = reader["IP"].ToString(),
                                TipoIP = reader["TipoIP"].ToString(),
                                SOFTWARE = reader["SOFTWARE"].ToString(),
                                LICENCIA = reader["LICENCIA"].ToString(),
                                OFFICE = reader["OFFICE"].ToString(),
                                ANTIVIRUS = reader["ANTIVIRUS"].ToString(),
                                CrowdStrike = reader["CrowdStrike"].ToString(),
                                DMS = reader["DMS"].ToString(),
                                CORREO = reader["CORREO"].ToString(),
                                NOMBRE = reader["NOMBRE"].ToString(),
                                USUARIO = reader["USUARIO"].ToString(),
                                DEPARTAMENTO = reader["DEPARTAMENTO"].ToString(),
                                PUESTO = reader["PUESTO"].ToString(),
                                OBSERVACIONES = reader["OBSERVACIONES"].ToString(),
                                COSTO = reader["COSTO"].ToString(),
                                PROVEEDOR = reader["PROVEEDOR"].ToString(),
                                FechaCompra = reader["FechaCompra"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["FechaCompra"]).ToString("dd/MM/yyyy")
                                    : string.Empty,
                                NumFactura = reader["NumFactura"].ToString(),
                                ARRENDAMIENTO = reader["ARRENDAMIENTO"].ToString(),
                                ACTIVOF = reader["ACTIVOF"].ToString(),
                                TienePDF = !Convert.IsDBNull(reader["PDFContenido"]),
                                TieneImagen = !Convert.IsDBNull(reader["ImagenContenido"]),
                                IP_TEL = !Convert.IsDBNull(reader["IP_TEL"]),

                            };
                        }
                    }
                }
            }

            if (articulo == null)
            {
                return HttpNotFound(); // Devuelve un 404 si no se encuentra el registro
            }

            return Json(articulo, JsonRequestBehavior.AllowGet); // Devuelve el artículo en formato JSON
        }





        [HttpGet]
        public ActionResult ExportarExcel(string agencia, string articulo, string id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var query = @"
                    SELECT ID, FechaRegistro, NOMENCLATURA, ESTADO, TIPO, UBICACION, MARCA, SERIE, MODELO, RAM, DISCO_DURO, 
                           PROCESADOR, VELPROC, MARCA_IMPRE, NS_IMPRE, MDL_IMPRE, MOUSE, TECLADO, MONITOR1, NS_MONITOR1, 
                           MONITOR2, NS_MONITOR2, MAC_WIFI, MAC_ETHERNET, T_MARCA, T_SERIE, EXTENSION, IP, TipoIP, SOFTWARE, 
                           LICENCIA, OFFICE, ANTIVIRUS, CrowdStrike, DMS, CORREO, NOMBRE, USUARIO, DEPARTAMENTO, PUESTO, 
                           OBSERVACIONES, COSTO, PROVEEDOR, FechaCompra, NumFactura, ARRENDAMIENTO, ACTIVOF
                    FROM InventarioF
                    WHERE 1 = 1";

                if (!string.IsNullOrEmpty(agencia))
                    query += " AND UBICACION = @agencia";
                if (!string.IsNullOrEmpty(articulo))
                    query += " AND TIPO = @articulo";
                if (!string.IsNullOrEmpty(id))
                    query += " AND ID = @id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(agencia))
                        command.Parameters.AddWithValue("@agencia", agencia);
                    if (!string.IsNullOrEmpty(articulo))
                        command.Parameters.AddWithValue("@articulo", articulo);
                    if (!string.IsNullOrEmpty(id))
                        command.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Inventario");

                            string[] headers = {
                                "ID", "INGRESO", "NOMENCLATURA", "ESTADO", "TIPO", "UBICACION", "MARCA", "SERIE", "MODELO", "RAM",
                                "ALMACENAMIENTO", "PROCESADOR", "VEL.PROCESADOR", "MARCA IMPRE", "NS IMPRE", "MDL IMPRE", "MOUSE", "TECLADO",
                                "MONITOR1", "NS MONITOR1", "MONITOR2", "NS MONITOR2", "MAC WIFI", "MAC ETHERNET", "TEL MARCA", "TEL SERIE",
                                "EXTENSION", "IP", "Tipo IP", "SOFTWARE", "LICENCIA", "OFFICE", "ANTIVIRUS", "CrowdStrike", "DMS", "CORREO",
                                "NOMBRE", "USUARIO", "DEPARTAMENTO", "PUESTO", "OBSERVACIONES", "COSTO", "PROVEEDOR", "FECHA COMPRA", "ID FACTURA",
                                "ARRENDAMIENTO", "ACTIVO FIJO"
                            };

                            for (int i = 0; i < headers.Length; i++)
                            {
                                worksheet.Cells[1, i + 1].Value = headers[i];
                            }

                            int row = 2;
                            while (reader.Read())
                            {
                                worksheet.Cells[row, 1].Value = reader["ID"]?.ToString();
                                worksheet.Cells[row, 2].Value = reader["FechaRegistro"] == DBNull.Value ? "" : Convert.ToDateTime(reader["FechaRegistro"]).ToString("yyyy-MM-dd");
                                worksheet.Cells[row, 3].Value = reader["NOMENCLATURA"]?.ToString();
                                worksheet.Cells[row, 4].Value = reader["ESTADO"]?.ToString();
                                worksheet.Cells[row, 5].Value = reader["TIPO"]?.ToString();
                                worksheet.Cells[row, 6].Value = reader["UBICACION"]?.ToString();
                                worksheet.Cells[row, 7].Value = reader["MARCA"]?.ToString();
                                worksheet.Cells[row, 8].Value = reader["SERIE"]?.ToString();
                                worksheet.Cells[row, 9].Value = reader["MODELO"]?.ToString();
                                worksheet.Cells[row, 10].Value = reader["RAM"]?.ToString();
                                worksheet.Cells[row, 11].Value = reader["DISCO_DURO"]?.ToString();
                                worksheet.Cells[row, 12].Value = reader["PROCESADOR"]?.ToString();
                                worksheet.Cells[row, 13].Value = reader["VELPROC"]?.ToString();
                                worksheet.Cells[row, 14].Value = reader["MARCA_IMPRE"]?.ToString();
                                worksheet.Cells[row, 15].Value = reader["NS_IMPRE"]?.ToString();
                                worksheet.Cells[row, 16].Value = reader["MDL_IMPRE"]?.ToString();
                                worksheet.Cells[row, 17].Value = reader["MOUSE"]?.ToString();
                                worksheet.Cells[row, 18].Value = reader["TECLADO"]?.ToString();
                                worksheet.Cells[row, 19].Value = reader["MONITOR1"]?.ToString();
                                worksheet.Cells[row, 20].Value = reader["NS_MONITOR1"]?.ToString();
                                worksheet.Cells[row, 21].Value = reader["MONITOR2"]?.ToString();
                                worksheet.Cells[row, 22].Value = reader["NS_MONITOR2"]?.ToString();
                                worksheet.Cells[row, 23].Value = reader["MAC_WIFI"]?.ToString();
                                worksheet.Cells[row, 24].Value = reader["MAC_ETHERNET"]?.ToString();
                                worksheet.Cells[row, 25].Value = reader["T_MARCA"]?.ToString();
                                worksheet.Cells[row, 26].Value = reader["T_SERIE"]?.ToString();
                                worksheet.Cells[row, 27].Value = reader["EXTENSION"]?.ToString();
                                worksheet.Cells[row, 28].Value = reader["IP"]?.ToString();
                                worksheet.Cells[row, 29].Value = reader["TipoIP"]?.ToString();
                                worksheet.Cells[row, 30].Value = reader["SOFTWARE"]?.ToString();
                                worksheet.Cells[row, 31].Value = reader["LICENCIA"]?.ToString();
                                worksheet.Cells[row, 32].Value = reader["OFFICE"]?.ToString();
                                worksheet.Cells[row, 33].Value = reader["ANTIVIRUS"]?.ToString();
                                worksheet.Cells[row, 34].Value = reader["CrowdStrike"]?.ToString();
                                worksheet.Cells[row, 35].Value = reader["DMS"]?.ToString();
                                worksheet.Cells[row, 36].Value = reader["CORREO"]?.ToString();
                                worksheet.Cells[row, 37].Value = reader["NOMBRE"]?.ToString();
                                worksheet.Cells[row, 38].Value = reader["USUARIO"]?.ToString();
                                worksheet.Cells[row, 39].Value = reader["DEPARTAMENTO"]?.ToString();
                                worksheet.Cells[row, 40].Value = reader["PUESTO"]?.ToString();
                                worksheet.Cells[row, 41].Value = reader["OBSERVACIONES"]?.ToString();
                                worksheet.Cells[row, 42].Value = reader["COSTO"]?.ToString();
                                worksheet.Cells[row, 43].Value = reader["PROVEEDOR"]?.ToString();
                                worksheet.Cells[row, 44].Value = reader["FechaCompra"] == DBNull.Value ? "" : Convert.ToDateTime(reader["FechaCompra"]).ToString("yyyy-MM-dd");
                                worksheet.Cells[row, 45].Value = reader["NumFactura"]?.ToString();
                                worksheet.Cells[row, 46].Value = reader["ARRENDAMIENTO"]?.ToString();
                                worksheet.Cells[row, 47].Value = reader["ACTIVOF"]?.ToString();

                                row++;
                            }

                            worksheet.Cells.AutoFitColumns();

                            var stream = new MemoryStream(package.GetAsByteArray());
                            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "InventarioExcel.xlsx");
                        }
                    }
                }
            }
        }









        [HttpGet]
        public JsonResult ObtenerCamposPorTipo(string tipoProducto)
        {
            var listaCampos = new List<object>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Obtener Id del tipo de artículo
                int tipoArticuloId = 0;
                using (SqlCommand cmd = new SqlCommand("SELECT Id FROM TiposArticulo WHERE Nombre = @Nombre", conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", tipoProducto);
                    var result = cmd.ExecuteScalar();

                    if (result == null)
                        return Json(new { success = false, message = "Tipo no encontrado" }, JsonRequestBehavior.AllowGet);

                    tipoArticuloId = (int)result;
                }

                // Obtener campos por tipo
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM CamposPorTipo WHERE TipoArticuloId = @TipoId ORDER BY Orden", conn))
                {
                    cmd.Parameters.AddWithValue("@TipoId", tipoArticuloId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int campoId = (int)reader["Id"];
                            var opciones = new List<object>();

                            // Obtener propiedades básicas del campo
                            string nombreCampo = reader["NombreCampo"].ToString();
                            string etiqueta = reader["Etiqueta"].ToString();
                            string tipoControl = reader["TipoControl"].ToString();
                            string tipoDato = reader["TipoDato"] != DBNull.Value ? reader["TipoDato"].ToString() : null;
                            bool obligatorio = (bool)reader["Obligatorio"];
                            bool readOnly = (bool)reader["ReadOnly"];
                            string valorDefault = reader["ValorDefault"] != DBNull.Value ? reader["ValorDefault"].ToString() : null;
                            string tablaMatriz = reader["TablaMatriz"] != DBNull.Value ? reader["TablaMatriz"].ToString() : null;

                            // Si el control es de tipo select, obtener las opciones
                            if (tipoControl == "select")
                            {
                                using (SqlCommand cmdOpc = new SqlCommand("SELECT Valor, Texto FROM OpcionesSelect WHERE CampoId = @CampoId ORDER BY Orden", conn))
                                {
                                    cmdOpc.Parameters.AddWithValue("@CampoId", campoId);
                                    using (SqlDataReader optReader = cmdOpc.ExecuteReader())
                                    {
                                        while (optReader.Read())
                                        {
                                            opciones.Add(new
                                            {
                                                Valor = optReader["Valor"].ToString(),
                                                Texto = optReader["Texto"].ToString()
                                            });
                                        }
                                    }
                                }
                            }

                            // Agregar el campo a la lista
                            listaCampos.Add(new
                            {
                                NombreCampo = nombreCampo,
                                Etiqueta = etiqueta,
                                TipoControl = tipoControl,
                                TipoDato = tipoDato,
                                Obligatorio = obligatorio,
                                ReadOnly = readOnly,
                                ValorDefault = valorDefault,
                                TablaMatriz = tablaMatriz,
                                Opciones = opciones.Count > 0 ? opciones : null
                            });
                        }
                    }
                }
            }

            return Json(new { success = true, campos = listaCampos }, JsonRequestBehavior.AllowGet);
        }















        public List<Articulo> ObtenerCamposConTablaMatriz()
        {
            var campos = new List<Articulo>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT NombreCampo, TablaMatriz, Obligatorio, ReadOnly, TipoDato FROM CamposPorTipo WHERE Tipo = 1", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        campos.Add(new Articulo
                        {
                            NombreCampo = reader["NombreCampo"].ToString(),
                            TablaMatriz = reader["TablaMatriz"].ToString(),
                            Obligatorio = Convert.ToBoolean(reader["Obligatorio"]),
                            ReadOnly = Convert.ToBoolean(reader["ReadOnly"]),
                            TipoDato = reader["TipoDato"].ToString()
                        });
                    }
                }
            }

            return campos;
        }




        [HttpPost]
        public ActionResult InsertarInventario(FormCollection form)
        {
            string tipoArticuloNombre = form["tipo"];
            int tipoArticuloId = 0;

            var campos = new List<Articulo>();
            string ubicacionValor = form["ubicacion"];

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // 1. Obtener el ID desde la tabla TiposArticulo
                var cmdTipo = new SqlCommand("SELECT Id FROM TiposArticulo WHERE Nombre = @nombre", conn);
                cmdTipo.Parameters.AddWithValue("@nombre", tipoArticuloNombre);
                var result = cmdTipo.ExecuteScalar();

                if (result == null)
                {
                    return new HttpStatusCodeResult(400, "Tipo de artículo no válido");
                }

                tipoArticuloId = Convert.ToInt32(result);

                // 2. Obtener los campos relacionados a ese TipoArticuloId
                var cmdCampos = new SqlCommand("SELECT NombreCampo, TablaMatriz FROM CamposPorTipo WHERE TipoArticuloId = @tipoId", conn);
                cmdCampos.Parameters.AddWithValue("@tipoId", tipoArticuloId);

                using (var reader = cmdCampos.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        campos.Add(new Articulo
                        {
                            NombreCampo = reader["NombreCampo"].ToString(),
                            TablaMatriz = reader["TablaMatriz"].ToString()
                        });
                    }
                }

                // 3. Preparar columnas y valores dinámicos para INSERT
                var columnas = new List<string>();
                var valores = new List<string>();
                var parametros = new List<SqlParameter>();

                string valorNomenclatura = form["NOMENCLATURA"];
                string valorSerie = form["SERIE"];

                // Validar NOMENCLATURA duplicada
                if (!string.IsNullOrEmpty(valorNomenclatura))
                {
                    var checkNomenclatura = new SqlCommand("SELECT COUNT(*) FROM InventarioF WHERE NOMENCLATURA = @nomenclatura", conn);
                    checkNomenclatura.Parameters.AddWithValue("@nomenclatura", valorNomenclatura);
                    int countNomenclatura = (int)checkNomenclatura.ExecuteScalar();
                    if (countNomenclatura > 0)
                    {
                        return new HttpStatusCodeResult(400, "La NOMENCLATURA ya está registrada.");
                    }
                }

                // Validar SERIE duplicada
                if (!string.IsNullOrEmpty(valorSerie))
                {
                    var checkSerie = new SqlCommand("SELECT COUNT(*) FROM InventarioF WHERE SERIE = @serie", conn);
                    checkSerie.Parameters.AddWithValue("@serie", valorSerie);
                    int countSerie = (int)checkSerie.ExecuteScalar();
                    if (countSerie > 0)
                    {
                        return new HttpStatusCodeResult(400, "La SERIE ya está registrada.");
                    }
                }

                foreach (var campo in campos)
                {
                    string valorFormulario = form[campo.NombreCampo];
                    if (!string.IsNullOrEmpty(valorFormulario))
                    {
                        columnas.Add(campo.TablaMatriz);
                        valores.Add($"@{campo.TablaMatriz}");
                        parametros.Add(new SqlParameter($"@{campo.TablaMatriz}", valorFormulario));
                    }
                }

                // ➕ Agregar columna fija "Ubicacion"
                if (!string.IsNullOrEmpty(ubicacionValor))
                {
                    columnas.Add("Ubicacion");
                    valores.Add("@Ubicacion");
                    parametros.Add(new SqlParameter("@Ubicacion", ubicacionValor));
                }

                // 4. Armar el SQL de inserción
                if (columnas.Count == 0)
                {
                    return new HttpStatusCodeResult(400, "No se proporcionaron datos para insertar.");
                }

                string sqlInsert = $"INSERT INTO InventarioF ({string.Join(",", columnas)}) VALUES ({string.Join(",", valores)})";

                var cmdInsert = new SqlCommand(sqlInsert, conn);
                cmdInsert.Parameters.AddRange(parametros.ToArray());

                cmdInsert.ExecuteNonQuery();
            }

            return Json(new { mensaje = "Artículo insertado correctamente" });
        }





        [HttpPost]
        public ActionResult ActualizarInventario(int id)
        {
            try
            {
                // Validación inicial
                if (Request.Form == null || Request.Form.Count == 0)
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "No se recibieron datos para actualizar."
                    }, JsonRequestBehavior.AllowGet);
                }

                var form = Request.Form;
                var nuevosDatos = new Dictionary<string, string>();

                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // 1. Verificar existencia del registro
                    var cmdVerificar = new SqlCommand("SELECT COUNT(*) FROM InventarioF WHERE ID = @id", conn);
                    cmdVerificar.Parameters.AddWithValue("@id", id);
                    int existe = (int)cmdVerificar.ExecuteScalar();

                    if (existe == 0)
                    {
                        return Json(new
                        {
                            success = false,
                            mensaje = "Registro no encontrado."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    // 2. Obtener tipo de artículo
                    var cmdTipo = new SqlCommand("SELECT TIPO FROM InventarioF WHERE ID = @id", conn);
                    cmdTipo.Parameters.AddWithValue("@id", id);
                    string tipoArticulo = cmdTipo.ExecuteScalar()?.ToString();

                    if (string.IsNullOrEmpty(tipoArticulo))
                    {
                        return Json(new
                        {
                            success = false,
                            mensaje = "No se pudo determinar el tipo de artículo."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    // 3. Obtener ID del tipo de artículo
                    int tipoArticuloId = 0;
                    var cmdTipoId = new SqlCommand("SELECT Id FROM TiposArticulo WHERE Nombre = @tipo", conn);
                    cmdTipoId.Parameters.AddWithValue("@tipo", tipoArticulo);
                    var result = cmdTipoId.ExecuteScalar();

                    if (result != null)
                    {
                        tipoArticuloId = Convert.ToInt32(result);
                    }

                    // 4. Obtener configuración de campos permitidos
                    var cmdCampos = new SqlCommand(
                        "SELECT NombreCampo, TablaMatriz FROM CamposPorTipo WHERE TipoArticuloId = @tipoId", conn);
                    cmdCampos.Parameters.AddWithValue("@tipoId", tipoArticuloId);

                    var parametros = new List<SqlParameter>();
                    var sets = new List<string>();
                    var camposPermitidos = new List<string>();

                    using (var reader = cmdCampos.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombreCampo = reader["NombreCampo"].ToString();
                            string columnaBD = reader["TablaMatriz"].ToString();
                            camposPermitidos.Add(nombreCampo);

                            if (form[nombreCampo] != null)
                            {
                                string valor = form[nombreCampo];
                                sets.Add($"{columnaBD} = @{columnaBD}");
                                parametros.Add(new SqlParameter($"@{columnaBD}", valor ?? (object)DBNull.Value));
                                nuevosDatos[nombreCampo] = valor;
                            }
                        }
                    }

                    // 5. Validar campos no permitidos
                    foreach (string key in form.AllKeys)
                    {
                        if (!camposPermitidos.Contains(key)
                            && key != "ID"
                            && key != "ubicacion"
                            && key != "__RequestVerificationToken")
                        {
                            return Json(new
                            {
                                success = false,
                                mensaje = $"Campo no permitido para este tipo de artículo: {key}"
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    // 6. Procesar campo especial: UBICACION
                    if (form["ubicacion"] != null)
                    {
                        sets.Add("UBICACION = @Ubicacion");
                        parametros.Add(new SqlParameter("@Ubicacion", form["ubicacion"]));
                        nuevosDatos["ubicacion"] = form["ubicacion"];
                    }

                    if (sets.Count == 0)
                    {
                        return Json(new
                        {
                            success = false,
                            mensaje = "No hay campos válidos para actualizar."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    // 7. Ejecutar el UPDATE
                    string sql = $"UPDATE InventarioF SET {string.Join(", ", sets)} WHERE ID = @id";
                    var cmdUpdate = new SqlCommand(sql, conn);
                    cmdUpdate.Parameters.AddWithValue("@id", id);
                    cmdUpdate.Parameters.AddRange(parametros.ToArray());

                    int filasAfectadas = cmdUpdate.ExecuteNonQuery();

                    return Json(new
                    {
                        success = filasAfectadas > 0,
                        mensaje = filasAfectadas > 0
                            ? "Registro actualizado correctamente."
                            : "No se modificó ningún campo.",
                        nuevosDatos = nuevosDatos
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (SqlException sqlEx)
            {
                string mensajeSql = sqlEx.Message;

                if (mensajeSql.ToLower().Contains("duplicate") || mensajeSql.ToLower().Contains("unique"))
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "La NOMENCLATURA o SERIE ya están registradas. Por favor revisa los datos."
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    success = false,
                    mensaje = "Error de base de datos al actualizar el registro."
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = "Error inesperado al actualizar: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }








        [HttpGet]
        public ActionResult ObtenerArticulo(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand("SELECT * FROM InventarioF WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var articulo = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string nombreCampo = reader.GetName(i);
                            object valor = reader.GetValue(i);

                            // Si es DateTime, devolver solo la fecha sin hora
                            if (valor is DateTime fecha)
                            {
                                articulo[nombreCampo] = fecha.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                articulo[nombreCampo] = valor;
                            }
                        }
                        return Json(articulo, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            return HttpNotFound();
        }












        [HttpGet]
        public ActionResult FiltrarInventarioVista(string TIPO, string UBICACION, string DATO)
        {
            try
            {
                // 1. Validación de parámetros
                if (string.IsNullOrEmpty(TIPO))
                    return Json(new { error = "El parámetro TIPO es requerido." }, JsonRequestBehavior.AllowGet);

                if (!VistaExiste(TIPO))
                    return Json(new { error = $"La vista '{TIPO}' no existe." }, JsonRequestBehavior.AllowGet);

                // 2. Buscar datos de la vista
                var resultados = BuscarEnVista(TIPO, UBICACION, DATO);

                // 3. Normalizar nombres de columnas primero
                NormalizarNombresColumnas(resultados);

                // 4. Procesar información de adjuntos si hay resultados
                if (resultados.Rows.Count > 0 && resultados.Columns.Contains("ID"))
                {
                    ProcesarAdjuntos(resultados);
                }

                // 5. Preparar respuesta JSON
                var response = PrepararRespuesta(resultados);

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = $"Error: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }

        private void NormalizarNombresColumnas(DataTable tabla)
        {
            // Normalizar columna de ESTADO
            if (tabla.Columns.Contains("Estado") && !tabla.Columns.Contains("ESTADO"))
            {
                tabla.Columns["Estado"].ColumnName = "ESTADO";
            }

            // Normalizar otras columnas comunes
            var columnasNormalizar = new Dictionary<string, string>
    {
        { "ActivoF", "ACTIVOF" },
        { "activof", "ACTIVOF" },
        { "Serial", "SERIAL" },
        { "Marca", "MARCA" }
    };

            foreach (var columna in columnasNormalizar)
            {
                if (tabla.Columns.Contains(columna.Key) && !tabla.Columns.Contains(columna.Value))
                {
                    tabla.Columns[columna.Key].ColumnName = columna.Value;
                }
            }
        }

        private void ProcesarAdjuntos(DataTable tabla)
        {
            // Obtener IDs únicos
            var ids = tabla.AsEnumerable()
                .Where(row => row["ID"] != DBNull.Value)
                .Select(row => Convert.ToInt32(row["ID"]))
                .Distinct()
                .ToList();

            if (!ids.Any()) return;

            // Consultar información de adjuntos
            var adjuntosInfo = new Dictionary<int, (bool TienePDF, bool TienePDFactura, bool TieneImagen)>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"
            SELECT ID,
                CAST(CASE WHEN PDFContenido IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS TienePDF,
                CAST(CASE WHEN PDFactura IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS TienePDFactura,
                CAST(CASE WHEN ImagenContenido IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS TieneImagen
            FROM InventarioF
            WHERE ID IN (" + string.Join(",", ids) + ")";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        adjuntosInfo[id] = (
                            reader.GetBoolean(1),
                            reader.GetBoolean(2),
                            reader.GetBoolean(3)
                        );
                    }
                }
            }

            // Asegurar que las columnas existen
            AsegurarColumnas(tabla, new[] { "TienePDF", "TienePDFactura", "TieneImagen" });

            // Asignar valores a cada fila
            foreach (DataRow row in tabla.Rows)
            {
                int id = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0;
                if (adjuntosInfo.TryGetValue(id, out var adjuntos))
                {
                    row["TienePDF"] = adjuntos.TienePDF;
                    row["TienePDFactura"] = adjuntos.TienePDFactura;
                    row["TieneImagen"] = adjuntos.TieneImagen;
                }
                else
                {
                    row["TienePDF"] = false;
                    row["TienePDFactura"] = false;
                    row["TieneImagen"] = false;
                }
            }
        }

        private void AsegurarColumnas(DataTable tabla, string[] columnas)
        {
            foreach (var columna in columnas)
            {
                if (!tabla.Columns.Contains(columna))
                {
                    // Usar tipo adecuado según la columna
                    Type tipo = columna.StartsWith("Tiene") ? typeof(bool) : typeof(string);
                    tabla.Columns.Add(columna, tipo);
                }
            }
        }

        private object PrepararRespuesta(DataTable resultados)
        {
            // Convertir DataTable a lista de diccionarios
            var data = resultados.AsEnumerable().Select(row =>
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in resultados.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                return dict;
            }).ToList();

            // Obtener nombres de columnas
            var headers = resultados.Columns.Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .ToList();

            return new
            {
                success = true,
                headers = headers,
                data = data
            };
        }

        private bool VistaExiste(string nombreVista)
        {
            string query = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.VIEWS WHERE TABLE_NAME = @NombreVista";
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@NombreVista", nombreVista);
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        private DataTable BuscarEnVista(string vista, string ubicacion, string dato)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                // Obtener estructura de la vista
                var dtSchema = new DataTable();
                new SqlDataAdapter($"SELECT TOP 0 * FROM {vista}", connection).Fill(dtSchema);
                var columnNames = dtSchema.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

                // Construir consulta dinámica con parámetros
                var conditions = new List<string>();
                var parameters = new List<SqlParameter>();

                // Filtrar por UBICACIÓN si existe la columna
                if (!string.IsNullOrEmpty(ubicacion) && columnNames.Any(c => c.Equals("UBICACION", StringComparison.OrdinalIgnoreCase)))
                {
                    conditions.Add("UBICACION = @Ubicacion");
                    parameters.Add(new SqlParameter("@Ubicacion", ubicacion));
                }

                // Filtrar por DATO en todas las columnas de texto
                if (!string.IsNullOrEmpty(dato))
                {
                    var columnasTexto = columnNames
                        .Where(c => !new[] { "ID", "FECHA", "FECHACREACION" }
                            .Contains(c.ToUpper()));

                    var likeConditions = columnasTexto
                        .Select(col => $"{col} LIKE @Dato");

                    conditions.Add($"({string.Join(" OR ", likeConditions)})");
                    parameters.Add(new SqlParameter("@Dato", $"%{dato}%"));
                }

                // Construir consulta final
                string query = $"SELECT * FROM {vista}";
                if (conditions.Any())
                {
                    query += $" WHERE {string.Join(" AND ", conditions)}";
                }

                // Ejecutar consulta con parámetros
                var command = new SqlCommand(query, connection);
                command.Parameters.AddRange(parameters.ToArray());

                var dtResult = new DataTable();
                new SqlDataAdapter(command).Fill(dtResult);
                return dtResult;
            }
        }








        [HttpPost]
public JsonResult BuscarInventario(string agencia, string articulo, string dato)
{
    List<string> encabezados = new List<string>();
    List<List<object>> registros = new List<List<object>>(); // Cambiado a List<object> para incluir objetos complejos
    string connectionString = _connectionString;

    if (string.IsNullOrEmpty(agencia))
    {
        return Json(new { success = false, message = "Debe seleccionar una sucursal." }, JsonRequestBehavior.AllowGet);
    }

    string vistaBase = "InventarioView";
    string vistaDestino = string.IsNullOrEmpty(articulo) ? vistaBase : articulo;

    string query = $"SELECT * FROM {vistaBase} WHERE UBICACION = @Agencia";

    if (!string.IsNullOrEmpty(articulo) && !string.IsNullOrEmpty(dato))
    {
        List<string> columnas = ObtenerNombresColumnas(vistaDestino);
        string condiciones = string.Join(" OR ", columnas.Select(col => $"{col} LIKE @Dato"));
        query = $"SELECT * FROM {vistaDestino} WHERE UBICACION = @Agencia AND ({condiciones})";
    }
    else if (!string.IsNullOrEmpty(dato) && string.IsNullOrEmpty(articulo))
    {
        List<string> columnas = ObtenerNombresColumnas(vistaBase);
        string condiciones = string.Join(" OR ", columnas.Select(col => $"{col} LIKE @Dato"));
        query = $"SELECT * FROM {vistaBase} WHERE UBICACION = @Agencia AND ({condiciones})";
    }
    else if (!string.IsNullOrEmpty(articulo) && string.IsNullOrEmpty(dato))
    {
        query = $"SELECT * FROM {vistaDestino} WHERE UBICACION = @Agencia";
    }

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Agencia", agencia);
        if (!string.IsNullOrEmpty(dato))
            cmd.Parameters.AddWithValue("@Dato", "%" + dato + "%");

        conn.Open();
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            for (int i = 0; i < reader.FieldCount; i++)
                encabezados.Add(reader.GetName(i));

            while (reader.Read())
            {
                List<object> fila = new List<object>();
                string idRegistro = "";
                
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var valor = reader[i];
                    if (valor is DateTime fecha)
                        fila.Add(fecha.ToString("dd/MM/yyyy"));
                    else
                        fila.Add(valor?.ToString() ?? "");

                    // Obtener el ID del registro para la validación
                    if (encabezados[i].Equals("ID", StringComparison.OrdinalIgnoreCase))
                    {
                        idRegistro = valor?.ToString();
                    }
                }

                // Validar si existen archivos en InventarioF
                bool tienePDFFactura = false;
                bool tienePDFContenido = false;
                bool tieneImagen = false;

                if (!string.IsNullOrEmpty(idRegistro))
                {
                    using (SqlConnection conn2 = new SqlConnection(connectionString))
                    {
                        string queryValidacion = "SELECT PDFactura, PDFContenido, ImagenContenido FROM InventarioF WHERE ID = @ID";
                        SqlCommand cmdValidacion = new SqlCommand(queryValidacion, conn2);
                        cmdValidacion.Parameters.AddWithValue("@ID", idRegistro);
                        conn2.Open();
                        using (SqlDataReader readerValidacion = cmdValidacion.ExecuteReader())
                        {
                            if (readerValidacion.Read())
                            {
                                tienePDFFactura = !readerValidacion.IsDBNull(0);
                                tienePDFContenido = !readerValidacion.IsDBNull(1);
                                tieneImagen = !readerValidacion.IsDBNull(2);
                            }
                        }
                    }
                }

                // Agregar objetos de validación al final del registro
                fila.Add(new {
                    tienePDFFactura,
                    tienePDFContenido,
                    tieneImagen,
                    idRegistro
                });

                registros.Add(fila);
            }
        }
    }

    // 🔄 Si solo se seleccionó sucursal + dato y hubo un resultado, buscar por TIPO
    if (!string.IsNullOrEmpty(dato) && string.IsNullOrEmpty(articulo) && registros.Count > 0)
    {
        string tipoDetectado = "";
        int idxTipo = encabezados.FindIndex(e => e.Equals("TIPO", StringComparison.OrdinalIgnoreCase));
        if (idxTipo >= 0)
            tipoDetectado = registros[0][idxTipo].ToString();

        if (!string.IsNullOrEmpty(tipoDetectado))
        {
            string vistaTipo = tipoDetectado;
            encabezados.Clear();
            registros.Clear();

            List<string> columnas = ObtenerNombresColumnas(vistaTipo);
            string condiciones = string.Join(" OR ", columnas.Select(col => $"{col} LIKE @Dato"));

            string nuevaConsulta = $"SELECT * FROM {vistaTipo} WHERE UBICACION = @Agencia AND ({condiciones})";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd2 = new SqlCommand(nuevaConsulta, conn))
            {
                cmd2.Parameters.AddWithValue("@Agencia", agencia);
                cmd2.Parameters.AddWithValue("@Dato", "%" + dato + "%");
                conn.Open();
                using (SqlDataReader reader = cmd2.ExecuteReader())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                        encabezados.Add(reader.GetName(i));

                    while (reader.Read())
                    {
                        List<object> fila = new List<object>();
                        string idRegistro = "";
                        
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var valor = reader[i];
                            if (valor is DateTime fecha)
                                fila.Add(fecha.ToString("dd/MM/yyyy"));
                            else
                                fila.Add(valor?.ToString() ?? "");

                            // Obtener el ID del registro para la validación
                            if (encabezados[i].Equals("ID", StringComparison.OrdinalIgnoreCase))
                            {
                                idRegistro = valor?.ToString();
                            }
                        }

                        // Validar si existen archivos en InventarioF
                        bool tienePDFFactura = false;
                        bool tienePDFContenido = false;
                        bool tieneImagen = false;

                        if (!string.IsNullOrEmpty(idRegistro))
                        {
                            using (SqlConnection conn2 = new SqlConnection(connectionString))
                            {
                                string queryValidacion = "SELECT PDFactura, PDFContenido, ImagenContenido FROM InventarioF WHERE ID = @ID";
                                SqlCommand cmdValidacion = new SqlCommand(queryValidacion, conn2);
                                cmdValidacion.Parameters.AddWithValue("@ID", idRegistro);
                                conn2.Open();
                                using (SqlDataReader readerValidacion = cmdValidacion.ExecuteReader())
                                {
                                    if (readerValidacion.Read())
                                    {
                                        tienePDFFactura = !readerValidacion.IsDBNull(0);
                                        tienePDFContenido = !readerValidacion.IsDBNull(1);
                                        tieneImagen = !readerValidacion.IsDBNull(2);
                                    }
                                }
                            }
                        }

                        // Agregar objetos de validación al final del registro
                        fila.Add(new {
                            tienePDFFactura,
                            tienePDFContenido,
                            tieneImagen,
                            idRegistro
                        });

                        registros.Add(fila);
                    }
                }
            }
        }
    }

    return Json(new { success = registros.Count > 0, encabezados, registros }, JsonRequestBehavior.AllowGet);
}

        private List<string> ObtenerNombresColumnas(string vista)
        {
            var columnas = new List<string>();
            string sql = $"SELECT TOP 1 * FROM {vista}";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                        columnas.Add(reader.GetName(i));
                }
            }
            return columnas;
        }










    }
}


























