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

using VACASIS_ALDEN.Models;

namespace VACASIS_ALDEN.Controllers
{
    public class InventarioController : Controller
    {

        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";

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
                               "PDFContenido, ImagenContenido " +  // <-- AÑADIDO AQUÍ
                               "FROM InventarioF WHERE UBICACION = @Sucursal AND TIPO = @Tipo";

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
                                FechaRegistro = reader["FechaRegistro"].ToString(),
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
                                FechaCompra = reader["FechaCompra"].ToString(),
                                NumFactura = reader["NumFactura"].ToString(),
                                ARRENDAMIENTO = reader["ARRENDAMIENTO"].ToString(),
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









        [HttpPost]
        public ActionResult IngresarArticulo(Articulo datos)
        {
            try
            {
                string query = @"
        INSERT INTO InventarioF (
            FechaRegistro, NOMENCLATURA, ESTADO, TIPO, UBICACION,
            MARCA, SERIE, MODELO, RAM, DISCO_DURO,
            PROCESADOR, VELPROC, MARCA_IMPRE, NS_IMPRE, MOUSE, TECLADO, MONITOR1,
            NS_MONITOR1, MONITOR2, NS_MONITOR2, MAC_WIFI, MAC_ETHERNET, T_MARCA,
            T_SERIE, EXTENSION, IP, TipoIP, SOFTWARE, LICENCIA, OFFICE, ANTIVIRUS,
            CrowdStrike, DMS, CORREO, NOMBRE, USUARIO, DEPARTAMENTO, PUESTO,
            OBSERVACIONES, COSTO, PROVEEDOR, FechaCompra, NumFactura, ARRENDAMIENTO
        )
        VALUES (
            @FechaRegistro, @Nomenclatura, @Estado, @Tipo, @Ubicacion,
            @Marca, @Serie, @Modelo, @RAM, @DISCO_DURO,
            @PROCESADOR, @VELPROC, @MARCA_IMPRE, @NS_IMPRE, @MOUSE, @TECLADO, @MONITOR1,
            @NS_MONITOR1, @MONITOR2, @NS_MONITOR2, @MAC_WIFI, @MAC_ETHERNET, @T_MARCA,
            @T_SERIE, @EXTENSION, @IP, @TipoIP, @SOFTWARE, @LICENCIA, @OFFICE, @ANTIVIRUS,
            @CrowStrike, @DMS, @CORREO, @NOMBRE, @USUARIO, @DEPARTAMENTO, @PUESTO,
            @OBSERVACIONES, @COSTO, @PROVEEDOR, @FechaCompra, @NumFactura, @ARRENDAMIENTO
        )";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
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
                    cmd.Parameters.AddWithValue("@Arrendamiento", datos.ARRENDAMIENTO ?? "");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }








        // Método para modificar un registro
        [HttpPost]
        public ActionResult ModificarArticulo(int id, string producto, string serial, string descripcion)
        {
            string connectionString = _connectionString;
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE Articulos SET Producto = @Producto, Serial = @Serial, Descripcion = @Descripcion WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Producto", producto);
                    command.Parameters.AddWithValue("@Serial", serial);
                    command.Parameters.AddWithValue("@Descripcion", descripcion);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                    connection.Close();
                }
            }

            if (rowsAffected > 0)
            {
                return Json(new { message = "Registro modificado exitosamente." });
            }
            else
            {
                return Json(new { message = "Error al modificar el registro." });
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







    }
}
