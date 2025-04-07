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
                string query = "SELECT ID, NOMENCLATURA, E_Estado, E_Tipo, Agencia, E_Marca, E_Serie, E_Modelo, E_Memoria, E_EDD, E_Proc, E_VelProc, " +
                               "E_Impresora, E_SN_Impresora, E_Modelo_Impresora, E_Monitor, E_Mouse, E_Teclado, T_Extencion, T_Marca, E_IP, E_TIPO_IP, " +
                               "SW_SO, SW_Office, SW_AntiV, SW_DMS, U_Correo, U_Nombre, U_Usuario, Departamento, Puesto, Observaciones, Proveedor, " +
                               "FechaCompra, NumFactura, Costo, NombreArchivo, ArchivoPDF, FechaSubida, Extension, ARREND, Num_Int " +
                               "FROM Inventario WHERE Agencia = @Sucursal AND E_Tipo = @Tipo";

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
                                NOMENCLATURA = reader["NOMENCLATURA"].ToString(),
                                E_Estado = reader["E_Estado"].ToString(),
                                E_Tipo = reader["E_Tipo"].ToString(),
                                Agencia = reader["Agencia"].ToString(),
                                E_Marca = reader["E_Marca"].ToString(),
                                E_Serie = reader["E_Serie"].ToString(),
                                E_Modelo = reader["E_Modelo"].ToString(),
                                E_Memoria = reader["E_Memoria"].ToString(),
                                E_EDD = reader["E_EDD"].ToString(),
                                E_Proc = reader["E_Proc"].ToString(),
                                E_VelProc = reader["E_VelProc"].ToString(),
                                E_Impresora = reader["E_Impresora"].ToString(),
                                E_SN_Impresora = reader["E_SN_Impresora"].ToString(),
                                E_Modelo_Impresora = reader["E_Modelo_Impresora"].ToString(),
                                E_Monitor = reader["E_Monitor"].ToString(),
                                E_Mouse = reader["E_Mouse"].ToString(),
                                E_Teclado = reader["E_Teclado"].ToString(),
                                T_Extencion = reader["T_Extencion"].ToString(),
                                T_Marca = reader["T_Marca"].ToString(),
                                E_IP = reader["E_IP"].ToString(),
                                E_TIPO_IP = reader["E_TIPO_IP"].ToString(),
                                SW_SO = reader["SW_SO"].ToString(),
                                SW_Office = reader["SW_Office"].ToString(),
                                SW_AntiV = reader["SW_AntiV"].ToString(),
                                SW_DMS = reader["SW_DMS"].ToString(),
                                U_Correo = reader["U_Correo"].ToString(),
                                U_Nombre = reader["U_Nombre"].ToString(),
                                U_Usuario = reader["U_Usuario"].ToString(),
                                Departamento = reader["Departamento"].ToString(),
                                Puesto = reader["Puesto"].ToString(),
                                Observaciones = reader["Observaciones"].ToString(),
                                Proveedor = reader["Proveedor"].ToString(),
                                FechaCompra = reader["FechaCompra"].ToString(),
                                NumFactura = reader["NumFactura"].ToString(),
                                Costo = reader["Costo"].ToString(),
                                NombreArchivo = reader["NombreArchivo"].ToString(),
                                ArchivoPDF = reader["ArchivoPDF"].ToString(),
                                FechaSubida = reader["FechaSubida"].ToString(),
                                Extension = reader["Extension"].ToString(),
                                ARREND = reader["ARREND"].ToString(),
                                Num_Int = reader["Num_Int"].ToString()
                            };
                            articulos.Add(articulo);
                        }
                    }
                }
            }

            return Json(articulos, JsonRequestBehavior.AllowGet);
        }








        // Método para ingresar un nuevo registro
        [HttpPost]
        public ActionResult IngresarArticulo(string producto, string serial, string descripcion)
        {
            string connectionString = _connectionString;
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO Articulos (Producto, Serial, Descripcion, Fecha) VALUES (@Producto, @Serial, @Descripcion, GETDATE())";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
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
                return Json(new { message = "Registro ingresado exitosamente." });
            }
            else
            {
                return Json(new { message = "Error al ingresar el registro." });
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




    }
}
