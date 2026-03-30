using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Windows.Media.Media3D;
using VACASIS_ALDEN.Logica;
using VACASIS_ALDEN.Models;


namespace VACASIS_ALDEN.Controllers
{
    public class ComisionesController : Controller
    {

        //ESTA IP DEJA DE FUNCIONAR
        //private static readonly string _connectionString = @"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8";

        //ESTA IP DEJA DE FUNCIONAR
        //private static readonly string _connectionString = @"Data Source=192.168.101.52;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8";

        //IP PARA SUBIR A PRODUCCIÓN
        private static readonly string _connectionString = @"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8;MultipleActiveResultSets=True";
        private static readonly string _connectionString4 = @"Data Source=13.77.103.149,1441;Initial Catalog=AL_TOSatelite_rep;User ID=sa;Password=z6b47*ukZqmHy";


        //IP PARA PRUEBAS LOCALES
        //private static readonly string _connectionString4 = @"Data Source=10.100.10.5,1441;Initial Catalog=AL_TOSatelite_rep;User ID=sa;Password=z6b47*ukZqmHy";
        //private static readonly string _connectionString = @"Data Source=192.168.101.52;Initial Catalog=ALDENWEB;User ID=sa;Password=z6b47*ukZqmHy";

        



        // GET: Comisiones
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Comisionista(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }
        public ActionResult Comisionista_dtll(string nombre, string marca, string sucursal, string correo, string movimiento, string vendedor)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;
            ViewBag.Movimiento = movimiento; // ✅ Nuevo parámetro
            ViewBag.Vendedor = vendedor;

            return View();
        }



        public ActionResult Vendedor(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }
        public ActionResult Vendedor_dtll(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }


        public ActionResult Autorizador(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }
        public ActionResult Autorizador_dtll(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }



        public ActionResult Nominas(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

            return View();
        }
        public ActionResult Nominas_dtll()
        {
            return View();
        }












        //[HttpGet]
        //public JsonResult ObtenerFiltros(string marca, string sucursal)
        //{
        //    try
        //    {
        //        string connectionString = ObtenerCadenaConexion(marca, sucursal);

        //        List<string> sucursales = new List<string>();
        //        List<string> vendedores = new List<string>();
        //        List<string> estatus = new List<string>();

        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            string query = @"
        //                SELECT DISTINCT c.Sucursal,c.Vendedor, 
        //                --'Estatus'=case when f.ESTATUS='PENDIENTE' THEN 'ENVIADA' when f.ESTATUS IS NULL THEN 'PENDIENTE' ELSE 'PENDIENTE' END
        //                isnull(f.Estatus, 'PENDIENTE') AS Estatus 
        //                FROM [dbo].[Comisiones] c
        //                left join FlujoComisiones f on c.VIN = f.VIN";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {

        //                    if (reader["Vendedor"] != DBNull.Value)
        //                        vendedores.Add(reader["Vendedor"].ToString());

        //                }
        //            }
        //        }

        //        return Json(new
        //        {
        //            vendedores = vendedores.Distinct().OrderBy(x => x).ToList(),
        //            estatus = estatus.Distinct().OrderBy(x => x).ToList()
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}



        [HttpGet]
        public JsonResult ObtenerFiltros(string marca, string sucursal)
        {
            try
            {
                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                List<string> sucursales = new List<string>();
                List<string> vendedores = new List<string>();
                List<string> estatus = new List<string>();

                // 2️⃣ Usamos la cadena de conexión dinámica obtenida
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    string query = @"
                SELECT DISTINCT c.Sucursal, c.Vendedor, 
                isnull(f.Estatus, 'PENDIENTE') AS Estatus 
                FROM [dbo].[Comisiones] c
                left join FlujoComisiones f on c.VIN = f.VIN";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["Vendedor"] != DBNull.Value)
                                vendedores.Add(reader["Vendedor"].ToString());

                            if (reader["Estatus"] != DBNull.Value)
                                estatus.Add(reader["Estatus"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    vendedores = vendedores.Distinct().OrderBy(x => x).ToList(),
                    estatus = estatus.Distinct().OrderBy(x => x).ToList()
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }











        [HttpPost]
        public ActionResult ObtenerVistaDinamica(
            string marca,
            string sucursal,
            string vendedor = "",
            string ejercicio = "",
            string periodo = "",
            string vin = "",
            string estatus = ""
)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                // 1️⃣ Obtener la cadena de conexión dinámica
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                           FROM Conexiones 
                           WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                // 2️⃣ Usar la nueva cadena para consultar
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();
                    string nombreVista = "[dbo].[Comisiones]";

                    // Construcción dinámica de WHERE (AGREGADO: incluir sucursal)
                    List<string> filtros = new List<string>();
                    //if (!string.IsNullOrEmpty(sucursal)) filtros.Add("SUCURSAL = @Sucursal");
                    if (!string.IsNullOrEmpty(vendedor)) filtros.Add("VENDEDOR = @Vendedor");
                    if (!string.IsNullOrEmpty(ejercicio)) filtros.Add("EJERCICIO = @Ejercicio");
                    if (!string.IsNullOrEmpty(periodo)) filtros.Add("PERIODO = @Periodo");
                    if (!string.IsNullOrEmpty(vin)) filtros.Add("VIN LIKE @VIN");

                    string whereClause = filtros.Any() ? "WHERE " + string.Join(" AND ", filtros) : "";

                    string query = $@"
                        SELECT * 
                        FROM {nombreVista} 
                        {whereClause}
                        ORDER BY PERIODO DESC, VIN ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        //if (!string.IsNullOrEmpty(sucursal)) command.Parameters.AddWithValue("@Sucursal", sucursal);
                        if (!string.IsNullOrEmpty(vendedor)) command.Parameters.AddWithValue("@Vendedor", vendedor);
                        if (!string.IsNullOrEmpty(ejercicio)) command.Parameters.AddWithValue("@Ejercicio", ejercicio);
                        if (!string.IsNullOrEmpty(periodo)) command.Parameters.AddWithValue("@Periodo", periodo);
                        if (!string.IsNullOrEmpty(vin)) command.Parameters.AddWithValue("@VIN", "%" + vin + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int vinIndex = -1;
                            int folioIndex = -1;
                            int vendedorIndex = -1;

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                encabezados.Add(reader.GetName(i));
                                if (reader.GetName(i).ToUpper() == "VIN")
                                    vinIndex = i;
                                if (reader.GetName(i).ToUpper() == "FOLIO")
                                    folioIndex = i;
                                if (reader.GetName(i).ToUpper() == "VENDEDOR")
                                    vendedorIndex = i;
                            }

                            if (vinIndex == -1 || folioIndex == -1)
                                throw new Exception("La vista Comisiones debe contener las columnas VIN y Folio.");

                            if (vendedorIndex == -1)
                                throw new Exception("La vista Comisiones debe contener la columna VENDEDOR.");

                            List<string> vins = new List<string>();
                            List<List<string>> registrosTemporales = new List<List<string>>();

                            while (reader.Read())
                            {
                                List<string> fila = new List<string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());

                                registrosTemporales.Add(fila);

                                if (!string.IsNullOrEmpty(fila[vinIndex]))
                                    vins.Add(fila[vinIndex]);
                            }

                            // Buscar estatus desde FlujoComisiones usando VIN + Folio + Vendedor
                            if (vins.Any())
                            {
                                reader.Close();
                                string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));

                                string estadoQuery = $"SELECT VIN, Folio, Vendedor, Estatus FROM FlujoComisiones WHERE VIN IN ({vinsList})";

                                using (SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection))
                                using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
                                {
                                    while (estadoReader.Read())
                                    {
                                        string vinVal = estadoReader["VIN"].ToString();
                                        string folioVal = estadoReader["Folio"].ToString();
                                        string vendedorVal = estadoReader["Vendedor"].ToString();
                                        string estatusVal = estadoReader.IsDBNull(3) ? "" : estadoReader["Estatus"].ToString();

                                        string estadoMostrar = "";
                                        switch (estatusVal.ToUpper())
                                        {
                                            case "PENDIENTE": estadoMostrar = "ENVIADA"; break;
                                            case "RECHAZO": estadoMostrar = "REVALIDAR"; break;
                                            case "ACEPTO":
                                            case "PEND-AUTORIZAR": estadoMostrar = "EN VALIDACION"; break;
                                            default: estadoMostrar = "PENDIENTE"; break;
                                        }

                                        string clave = vinVal + "|" + folioVal + "|" + vendedorVal;
                                        estadosVin[clave] = estadoMostrar;
                                    }
                                }
                            }

                            // 3️⃣ Aplicar filtro de estatus y agregar columna "Estatus"
                            encabezados.Add("Estatus");

                            foreach (var registro in registrosTemporales)
                            {
                                string vinVal = registro[vinIndex];
                                string folioVal = registro[folioIndex];
                                string vendedorVal = registro[vendedorIndex];

                                string claveRegistro = vinVal + "|" + folioVal + "|" + vendedorVal;

                                string estado = estadosVin.ContainsKey(claveRegistro) ? estadosVin[claveRegistro] : "PENDIENTE";

                                // ✅ FILTRO DE ESTATUS
                                if (!string.IsNullOrEmpty(estatus) &&
                                    estatus.ToUpper() != "TODOS" &&
                                    estatus.ToUpper() != "")
                                {
                                    string estatusFiltro = estatus.ToUpper();
                                    string estadoComparar = estado.ToUpper();

                                    switch (estatusFiltro)
                                    {
                                        case "PENDIENTE":
                                            if (estadoComparar != "ENVIADA") continue;
                                            break;
                                        case "RECHAZO":
                                            if (estadoComparar != "REVALIDAR") continue;
                                            break;
                                        case "PEND-AUTORIZAR":
                                            if (estadoComparar != "EN VALIDACION") continue;
                                            break;
                                        case "DEFAULT":
                                            if (estadoComparar != "PENDIENTE") continue;
                                            break;
                                        default:
                                            if (estadoComparar != estatusFiltro) continue;
                                            break;
                                    }
                                }

                                // Si pasa el filtro, agregar estatus al registro
                                registro.Add(estado);
                                registros.Add(registro);
                            }
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    encabezados,
                    registros,
                    totalRegistros = registros.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }











        //[HttpPost]
        //public ActionResult ObtenerVistaAutorizador()
        //{
        //    List<string> encabezados = new List<string>();
        //    List<List<string>> registros = new List<List<string>>();
        //    Dictionary<string, string> estadosVin = new Dictionary<string, string>();

        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(_connectionString4))
        //        {
        //            // 1. Obtener datos de la vista Comisiones
        //            string nombreVista = "[dbo].[Comisiones]";
        //            string query = $"SELECT TOP 30 * FROM {nombreVista}";

        //            SqlCommand command = new SqlCommand(query, connection);
        //            connection.Open();

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                // Obtener índice de la columna VIN
        //                int vinIndex = -1;
        //                for (int i = 0; i < reader.FieldCount; i++)
        //                {
        //                    encabezados.Add(reader.GetName(i));
        //                    if (reader.GetName(i).ToUpper() == "VIN")
        //                    {
        //                        vinIndex = i;
        //                    }
        //                }

        //                // Obtener registros y recolectar VINs
        //                List<string> vins = new List<string>();
        //                while (reader.Read())
        //                {
        //                    List<string> fila = new List<string>();
        //                    for (int i = 0; i < reader.FieldCount; i++)
        //                    {
        //                        fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
        //                    }
        //                    registros.Add(fila);

        //                    if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
        //                    {
        //                        vins.Add(fila[vinIndex]);
        //                    }
        //                }

        //                // 2. Consultar estados en FlujoComisiones
        //                if (vins.Any() && vinIndex != -1)
        //                {
        //                    reader.Close();

        //                    string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
        //                    string estadoQuery = $@"
        //                        SELECT VIN, ESTATUS, ESTATUS_AUT 
        //                        FROM FlujoComisiones 
        //                        WHERE VIN IN ({vinsList})";

        //                    SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
        //                    using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
        //                    {
        //                        while (estadoReader.Read())
        //                        {
        //                            string vin = estadoReader["VIN"].ToString();
        //                            string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["ESTATUS"].ToString();
        //                            string estatusAut = estadoReader.IsDBNull(2) ? "" : estadoReader["ESTATUS_AUT"].ToString();

        //                            estadosVin[vin] = DeterminarEstado(estatus, estatusAut);
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        // Agregar el encabezado de Estatus
        //        encabezados.Add("Estatus");

        //        // Agregar el estado a cada registro
        //        int vinColumnIndex = encabezados.IndexOf("VIN");
        //        if (vinColumnIndex != -1)
        //        {
        //            foreach (var registro in registros)
        //            {
        //                string vin = registro[vinColumnIndex];
        //                registro.Add(estadosVin.ContainsKey(vin) ? estadosVin[vin] : "EN PROCESO");
        //            }
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            encabezados = encabezados,
        //            registros = registros,
        //            totalRegistros = registros.Count
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Error al cargar los datos de la vista"
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}







        [HttpPost]
        public ActionResult ObtenerVistaAutorizador(string marca, string sucursal)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                // 2️⃣ Usamos la cadena de conexión dinámica obtenida
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    // 1. Obtener datos de la vista Comisiones
                    string nombreVista = "[dbo].[Comisiones]";
                    string query = $"SELECT * FROM {nombreVista}";

                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Obtener índice de la columna VIN
                        int vinIndex = -1;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                            if (reader.GetName(i).ToUpper() == "VIN")
                            {
                                vinIndex = i;
                            }
                        }

                        // Obtener registros y recolectar VINs
                        List<string> vins = new List<string>();
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
                            }
                            registros.Add(fila);

                            if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
                            {
                                vins.Add(fila[vinIndex]);
                            }
                        }

                        // 2. Consultar estados en FlujoComisiones
                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close();

                            // Usar parámetros para evitar SQL injection
                            string estadoQuery = @"
                        SELECT VIN, ESTATUS, ESTATUS_AUT 
                        FROM FlujoComisiones 
                        WHERE VIN IN (SELECT value FROM STRING_SPLIT(@VinsList, ','))";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
                            estadoCommand.Parameters.AddWithValue("@VinsList", string.Join(",", vins));

                            using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
                            {
                                while (estadoReader.Read())
                                {
                                    string vin = estadoReader["VIN"].ToString();
                                    string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["ESTATUS"].ToString();
                                    string estatusAut = estadoReader.IsDBNull(2) ? "" : estadoReader["ESTATUS_AUT"].ToString();

                                    estadosVin[vin] = DeterminarEstado(estatus, estatusAut);
                                }
                            }
                        }
                    }
                }

                // Agregar el encabezado de Estatus
                encabezados.Add("Estatus");

                // Agregar el estado a cada registro
                int vinColumnIndex = encabezados.IndexOf("VIN");
                if (vinColumnIndex != -1)
                {
                    foreach (var registro in registros)
                    {
                        string vin = registro[vinColumnIndex];
                        registro.Add(estadosVin.ContainsKey(vin) ? estadosVin[vin] : "EN PROCESO");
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
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista"
                }, JsonRequestBehavior.AllowGet);
            }
        }


        // Función auxiliar con todas las reglas requeridas
        private string DeterminarEstado(string estatus, string estatusAut)
        {
            estatus = estatus?.Trim().ToUpper() ?? "";
            estatusAut = estatusAut?.Trim().ToUpper() ?? "";

            // 1. Si está ACEPTO y sin autorización (estatusAut vacío o NULL)
            if (estatus == "PEND-AUTORIZAR" && string.IsNullOrEmpty(estatusAut))
            {
                return "PENDIENTE";
            }
            // 2. Si está RECHAZO y RECHAZADA → EN REVISION (nuevo requerimiento)
            else if (estatus == "RECHAZO" && estatusAut == "RECHAZADO")
            {
                return "EN REVISION";
            }
            // 3. Si está ACEPTO y AUTORIZADA
            else if (estatus == "ACEPTO" && estatusAut == "AUTORIZADA")
            {
                return "AUTORIZADA";
            }
            // 4. Si está ACEPTO y AUTORIZADA
            else if (estatus == "PEND-AUTORIZAR" && estatusAut == "RECHAZADO")
            {
                return "PENDIENTE";
            }
            // 5. Cualquier otro caso con registro en FlujoComisiones
            else
            {
                return "EN PROCESO";
            }
        }




        [HttpPost]
        public ActionResult ObtenerVistaDetalle(
            string vin,
            string marca,
            string sucursal,
            string empresa = "",
            string ejercicio = "",
            string periodo = "",
            string proceso = "",
            string folio = "",
            string movimiento = "",
            string vendedor = "",
            bool ajuste = false // 👈 NUEVO: indica si estamos en modo Ajuste
)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

            List<string> encabezadosInfo = new List<string>();
            List<List<string>> registrosInfo = new List<List<string>>();

            List<object> registrosAplicados = new List<object>();
            List<object> conceptosNomina = new List<object>(); // conceptos para selects

            decimal? utilidadExistente = null;
            decimal? porcentajeExistente = null;
            decimal? importeExistente = null;
            decimal? comisionExistente = null;

            string catalogo = string.Empty;
            string cliente = string.Empty;
            string saldo = string.Empty;
            string situacion = string.Empty;

            try
            {
                if (string.IsNullOrEmpty(vin))
                {
                    return Json(new
                    {
                        success = false,
                        message = "El parámetro VIN es requerido"
                    }, JsonRequestBehavior.AllowGet);
                }

                vin = vin.Trim();

                string conexion = "";
                string cadenaInicial = _connectionString;

                // 1) Obtener cadena de conexión dinámica según marca/sucursal
                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            conexion = result.ToString();
                        }
                        else
                        {
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                        }
                    }
                }

                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();

                    /* =========================================================
                       2) CONCEPTOS NÓMINA (dinámico según ajuste/comisión)
                       ========================================================= */

                    // Antes siempre era 'Comision%'. Ahora se decide según el flag "ajuste".
                    string queryConceptos = ajuste
                        ? @"SELECT * FROM ConceptosNomina WHERE Concepto LIKE 'Ajuste%'"
                        : @"SELECT * FROM ConceptosNomina WHERE Concepto LIKE 'Comision%'";

                    using (SqlCommand cmdConceptos = new SqlCommand(queryConceptos, connection))
                    {
                        cmdConceptos.CommandTimeout = 60;
                        using (SqlDataReader readerConceptos = cmdConceptos.ExecuteReader())
                        {
                            while (readerConceptos.Read())
                            {
                                conceptosNomina.Add(new
                                {
                                    // Campo visible en el select del front
                                    Concepto = readerConceptos["Concepto"]?.ToString() ?? ""

                                });
                            }
                        }
                    }

                    /* =========================================================
                       3) COMISIÓN EXISTENTE (FlujoComisiones)
                       ========================================================= */

                    string queryComisionExistente = @"
                        SELECT Utilidad, Porcentaje, Importe, Comision, ConceptoPorcentaje, ConceptoImporte
                        FROM FlujoComisiones 
                        WHERE VIN = @Vin 
                        AND Vendedor = @Vendedor
                        AND PROCESO = 'ABIERTO'";

                    if (!string.IsNullOrEmpty(folio))
                        queryComisionExistente += " AND FOLIO = @Folio";

                    if (!string.IsNullOrEmpty(movimiento))
                        queryComisionExistente += " AND MOVIMIENTO = @Movimiento";

                    using (SqlCommand cmdComision = new SqlCommand(queryComisionExistente, connection))
                    {
                        cmdComision.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                        cmdComision.Parameters.Add("@Vendedor", SqlDbType.NVarChar, 100).Value = vendedor ?? "";

                        if (!string.IsNullOrEmpty(folio))
                            cmdComision.Parameters.Add("@Folio", SqlDbType.NVarChar, 100).Value = folio;

                        if (!string.IsNullOrEmpty(movimiento))
                            cmdComision.Parameters.Add("@Movimiento", SqlDbType.NVarChar, 100).Value = movimiento;

                        using (SqlDataReader readerComision = cmdComision.ExecuteReader())
                        {
                            if (readerComision.Read())
                            {
                                if (readerComision["Utilidad"] != DBNull.Value)
                                    utilidadExistente = Convert.ToDecimal(readerComision["Utilidad"]);

                                if (readerComision["Porcentaje"] != DBNull.Value)
                                    porcentajeExistente = Convert.ToDecimal(readerComision["Porcentaje"]);

                                if (readerComision["Importe"] != DBNull.Value)
                                    importeExistente = Convert.ToDecimal(readerComision["Importe"]);

                                if (readerComision["Comision"] != DBNull.Value)
                                    comisionExistente = Convert.ToDecimal(readerComision["Comision"]);
                            }
                        }
                    }

                    /* =========================================================
                       4) REGISTROS APLICADOS (AdicionalesAplicados)
                       ========================================================= */

                    string queryAplicados = @"
                        SELECT VIN, FOLIO, RENGLON
                        FROM [dbo].[AdicionalesAplicados]
                        WHERE VIN = @Vin";

                    using (SqlCommand cmdAplicados = new SqlCommand(queryAplicados, connection))
                    {
                        cmdAplicados.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                        cmdAplicados.CommandTimeout = 60;

                        using (SqlDataReader readerAplicados = cmdAplicados.ExecuteReader())
                        {
                            while (readerAplicados.Read())
                            {
                                registrosAplicados.Add(new
                                {
                                    VIN = readerAplicados["VIN"]?.ToString() ?? "",
                                    FOLIO = readerAplicados["FOLIO"]?.ToString() ?? "",
                                    RENGLON = readerAplicados["RENGLON"]?.ToString() ?? ""
                                });
                            }
                        }
                    }

                    /* =========================================================
                       5) DETALLE PRINCIPAL (ComisionesDetalle)
                       ========================================================= */

                    if (movimiento == "FEL Usados" || movimiento == "FEL Unidad")
                    {
                        string queryDetalle = @"
                        SELECT *
                        FROM [dbo].[ComisionesDetalleUnidad]
                        WHERE VIN = @Vin" ;

                        using (SqlCommand cmdDet = new SqlCommand(queryDetalle, connection))
                        {
                            cmdDet.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdDet.CommandTimeout = 60;

                            using (DataTable dt = new DataTable())
                            using (SqlDataAdapter da = new SqlDataAdapter(cmdDet))
                            {
                                da.Fill(dt);

                                foreach (DataColumn col in dt.Columns)
                                    encabezados.Add(col.ColumnName);

                                foreach (DataRow row in dt.Rows)
                                {
                                    List<string> fila = new List<string>();
                                    foreach (var item in row.ItemArray)
                                    {
                                        fila.Add(item == null || item == DBNull.Value
                                            ? string.Empty
                                            : item.ToString());
                                    }
                                    registros.Add(fila);
                                }
                            }
                        }

                        /* =========================================================
                           6) DETALLE INFORMATIVO (ComisionesDetalleInformativo)
                           ========================================================= */

                        string queryInfo = @"
                        SELECT *
                        FROM [dbo].[ComisionesDetalleInformativoUnidad]
                        WHERE VIN = @Vin";

                        using (SqlCommand cmdInfo = new SqlCommand(queryInfo, connection))
                        {
                            cmdInfo.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdInfo.CommandTimeout = 60;

                            using (DataTable dtInfo = new DataTable())
                            using (SqlDataAdapter daInfo = new SqlDataAdapter(cmdInfo))
                            {
                                daInfo.Fill(dtInfo);

                                foreach (DataColumn col in dtInfo.Columns)
                                    encabezadosInfo.Add(col.ColumnName);

                                foreach (DataRow row in dtInfo.Rows)
                                {
                                    List<string> fila = new List<string>();
                                    foreach (var item in row.ItemArray)
                                    {
                                        fila.Add(item == null || item == DBNull.Value
                                            ? string.Empty
                                            : item.ToString());
                                    }
                                    registrosInfo.Add(fila);
                                }
                            }
                        }

                        /* =========================================================
                           7) ENCABEZADO GENERAL (DatosEncabezado)
                           ========================================================= */

                        string queryEncabezado = @"
                        SELECT TOP 1 Catalogo, Cliente, Saldo, Situacion 
                        FROM [dbo].[DatosEncabezadoUnidad] 
                        WHERE Servicioserie = @Vin";

                        using (SqlCommand cmdEncabezado = new SqlCommand(queryEncabezado, connection))
                        {
                            cmdEncabezado.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;

                            using (SqlDataReader readerEnc = cmdEncabezado.ExecuteReader())
                            {
                                if (readerEnc.Read())
                                {
                                    catalogo = readerEnc["Catalogo"]?.ToString() ?? "";
                                    cliente = readerEnc["Cliente"]?.ToString() ?? "";
                                    saldo = readerEnc["Saldo"]?.ToString() ?? "";
                                    situacion = readerEnc["Situacion"]?.ToString() ?? "";
                                }
                            }
                        }
                    }
                    else
                    {
                        string queryDetalle = @"
                        SELECT *
                        FROM [dbo].[ComisionesDetalleOtros]
                        WHERE VIN = @Vin and Movimiento=@Movimiento and Folio=@Folio";

                        using (SqlCommand cmdDet = new SqlCommand(queryDetalle, connection))
                        {
                            cmdDet.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdDet.Parameters.Add("@Movimiento", SqlDbType.NVarChar, 100).Value = movimiento;
                            cmdDet.Parameters.Add("@Folio", SqlDbType.NVarChar, 100).Value = folio;
                            cmdDet.CommandTimeout = 60;

                            using (DataTable dt = new DataTable())
                            using (SqlDataAdapter da = new SqlDataAdapter(cmdDet))
                            {
                                da.Fill(dt);

                                foreach (DataColumn col in dt.Columns)
                                    encabezados.Add(col.ColumnName);

                                foreach (DataRow row in dt.Rows)
                                {
                                    List<string> fila = new List<string>();
                                    foreach (var item in row.ItemArray)
                                    {
                                        fila.Add(item == null || item == DBNull.Value
                                            ? string.Empty
                                            : item.ToString());
                                    }
                                    registros.Add(fila);
                                }
                            }
                        }

                        /* =========================================================
                           6) DETALLE INFORMATIVO (ComisionesDetalleInformativo)
                           ========================================================= */

                        string queryInfo = @"
                        SELECT *
                        FROM [dbo].[ComisionesDetalleInformativoOtros]
                        WHERE VIN = @Vin and Movimiento=@Movimiento and Folio=@Folio";

                        using (SqlCommand cmdInfo = new SqlCommand(queryInfo, connection))
                        {
                            cmdInfo.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdInfo.Parameters.Add("@Movimiento", SqlDbType.NVarChar, 100).Value = movimiento;
                            cmdInfo.Parameters.Add("@Folio", SqlDbType.NVarChar, 100).Value = folio;
                            cmdInfo.CommandTimeout = 60;

                            using (DataTable dtInfo = new DataTable())
                            using (SqlDataAdapter daInfo = new SqlDataAdapter(cmdInfo))
                            {
                                daInfo.Fill(dtInfo);

                                foreach (DataColumn col in dtInfo.Columns)
                                    encabezadosInfo.Add(col.ColumnName);

                                foreach (DataRow row in dtInfo.Rows)
                                {
                                    List<string> fila = new List<string>();
                                    foreach (var item in row.ItemArray)
                                    {
                                        fila.Add(item == null || item == DBNull.Value
                                            ? string.Empty
                                            : item.ToString());
                                    }
                                    registrosInfo.Add(fila);
                                }
                            }
                        }

                        /* =========================================================
                           7) ENCABEZADO GENERAL (DatosEncabezado)
                           ========================================================= */

                        string queryEncabezado = @"
                        SELECT TOP 1 Catalogo, Cliente, Saldo, Situacion 
                        FROM [dbo].[DatosEncabezadoOtros] 
                        WHERE Servicioserie = @Vin and Mov=@Movimiento and MovID=@Folio";

                        using (SqlCommand cmdEncabezado = new SqlCommand(queryEncabezado, connection))
                        {
                            cmdEncabezado.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdEncabezado.Parameters.Add("@Movimiento", SqlDbType.NVarChar, 100).Value = movimiento;
                            cmdEncabezado.Parameters.Add("@Folio", SqlDbType.NVarChar, 100).Value = folio;

                            using (SqlDataReader readerEnc = cmdEncabezado.ExecuteReader())
                            {
                                if (readerEnc.Read())
                                {
                                    catalogo = readerEnc["Catalogo"]?.ToString() ?? "";
                                    cliente = readerEnc["Cliente"]?.ToString() ?? "";
                                    saldo = readerEnc["Saldo"]?.ToString() ?? "";
                                    situacion = readerEnc["Situacion"]?.ToString() ?? "";
                                }
                            }
                        }
                    }

                    
                } // using (connection)

                /* =========================================================
                   8) RESPUESTA JSON
                   ========================================================= */

                return Json(new
                {
                    success = true,

                    // Tabla detalle
                    encabezados = encabezados,
                    registros = registros,
                    totalRegistros = registros.Count,

                    // Tabla informativa
                    encabezadosInfo = encabezadosInfo,
                    registrosInfo = registrosInfo,
                    totalRegistrosInfo = registrosInfo.Count,

                    // Ya aplicados
                    registrosAplicados = registrosAplicados,

                    // Para selects en el front
                    conceptosNomina = conceptosNomina,

                    // Datos de encabezado
                    catalogo = catalogo,
                    cliente = cliente,
                    saldo = saldo,
                    situacion = situacion,

                    // Datos ya existentes (si había algo capturado)
                    utilidadExistente = utilidadExistente,
                    porcentajeExistente = porcentajeExistente,
                    importeExistente = importeExistente,
                    comisionExistente = comisionExistente,
                    tieneComisionCalculada = (porcentajeExistente.HasValue || importeExistente.HasValue)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex}");

                return Json(new
                {
                    success = false,
                    message = $"Error al cargar los datos: {ex.Message}",

                    // aseguramos que el front no truene
                    conceptosNomina = new List<object>(),
                    utilidadExistente = (decimal?)null,
                    porcentajeExistente = (decimal?)null,
                    importeExistente = (decimal?)null,
                    comisionExistente = (decimal?)null
                }, JsonRequestBehavior.AllowGet);
            }
        }





        public class RegistroSeleccionado
        {
            public string Movimiento { get; set; }
            public string Folio { get; set; }
            public string Concepto { get; set; }
            public string Origen { get; set; }
            public string Fecha { get; set; }
            public string Gasto { get; set; }
            public string Precio { get; set; }
            public string Costo { get; set; }
            public string Renglon { get; set; }
        }





        [HttpPost]
        public async Task<ActionResult> EnviarComision()
        {
            // 1. Leer body crudo
            string bodyContent = "";
            using (var reader = new System.IO.StreamReader(Request.InputStream))
            {
                Request.InputStream.Position = 0;
                bodyContent = reader.ReadToEnd();
            }

            if (string.IsNullOrEmpty(bodyContent))
            {
                return Json(new { success = false, message = "No se recibieron datos" });
            }

            // 2. Deserializar a dinámico
            dynamic datos = Newtonsoft.Json.JsonConvert.DeserializeObject(bodyContent);

            // 3. Extraer todo con fallback seguro
            string Comisionista = datos.Comisionista?.ToString() ?? "";
            string VIN = datos.VIN?.ToString() ?? "";
            string Marca = datos.Marca?.ToString() ?? "";
            string Sucursal = datos.Sucursal?.ToString() ?? "";
            string Vendedor = datos.Vendedor?.ToString() ?? "";
            string movimiento = datos.Movimiento?.ToString() ?? "";
            string folio = datos.Folio?.ToString() ?? "";
            string concepto = datos.Concepto?.ToString() ?? "";
            string utilidadRaw = datos.utilidad?.ToString() ?? datos.Utilidad?.ToString() ?? "";
            string registrosSeleccionadosRaw = datos.RegistrosSeleccionados?.ToString() ?? "";
            bool esAjusteComision = false;
            if (datos.EsAjusteComision != null)
                bool.TryParse(datos.EsAjusteComision.ToString(), out esAjusteComision);

            // numéricos
            decimal Comision = 0;
            decimal.TryParse(datos.Comision?.ToString() ?? "0", out Comision);

            decimal Importe = 0;
            decimal.TryParse(datos.Importe?.ToString() ?? "0", out Importe);

            decimal Porcentaje = 0;
            decimal.TryParse(datos.Porcentaje?.ToString() ?? "0", out Porcentaje);

            DateTime Fecha;
            if (!DateTime.TryParse(datos.Fecha?.ToString(), out Fecha))
                Fecha = DateTime.Now;

            // conceptos seleccionados en el front
            string ConceptoPorcentaje = datos.ConceptoPorcentaje?.ToString() ?? "";
            string ConceptoImporte = datos.ConceptoImporte?.ToString() ?? "";

            // 4. Validaciones básicas
            if (string.IsNullOrWhiteSpace(VIN))
                return Json(new { success = false, message = "VIN es requerido" });

            if (string.IsNullOrWhiteSpace(Marca) || string.IsNullOrWhiteSpace(Sucursal))
                return Json(new { success = false, message = "Marca y Sucursal son requeridas" });

            // Reglas tipo "Compartir": si capturó % y/o $, tiene que capturar su concepto
            if (Porcentaje > 0 && string.IsNullOrWhiteSpace(ConceptoPorcentaje))
            {
                return Json(new
                {
                    success = false,
                    message = "El concepto de Porcentaje es obligatorio cuando el porcentaje es mayor a cero."
                });
            }

            if (Importe > 0 && string.IsNullOrWhiteSpace(ConceptoImporte))
            {
                return Json(new
                {
                    success = false,
                    message = "El concepto de Importe es obligatorio cuando el importe es mayor a cero."
                });
            }

            // 5. Convertir utilidad a decimal seguro (viene con posibles $ y comas)
            decimal utilidadDecimal = 0;
            if (!string.IsNullOrEmpty(utilidadRaw))
            {
                string utilidadLimpia = utilidadRaw
                    .Replace("$", "")
                    .Replace(",", "")
                    .Trim();

                decimal.TryParse(utilidadLimpia, out utilidadDecimal);
            }

            try
            {
                // 6. Resolver cadena dinámica (Marca + Sucursal)
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"
                SELECT CADENA 
                FROM Conexiones 
                WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", Marca);
                        cmd.Parameters.AddWithValue("@Sucursal", Sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            conexion = result.ToString().Trim();
                        }
                        else
                        {
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                        }
                    }
                }

                bool esInsert = false;

                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 7. Bloqueo preventivo: ¿ya hay comisión viva?
                    string checkStatusQuery = @"
                SELECT ESTATUS 
                FROM FlujoComisiones 
                WHERE VIN = @VIN 
                  AND FOLIO = @Folio
                  AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR') 
                  AND PROCESO = 'ABIERTO' 
                  AND VENDEDOR = @Vendedor";

                    using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@VIN", VIN ?? "");
                        checkCmd.Parameters.AddWithValue("@Folio", folio ?? "");
                        checkCmd.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");

                        var status = checkCmd.ExecuteScalar()?.ToString();
                        if (!string.IsNullOrEmpty(status))
                        {
                            return Json(new
                            {
                                success = false,
                                message = "Ya existe una comisión en revisión o aprobada para este VIN y Folio"
                            });
                        }
                    }

                    // 8. ¿Existe RECHAZO previo? Si sí → UPDATE, si no → INSERT
                    string checkRechazadoQuery = @"
                SELECT COUNT(1) 
                FROM FlujoComisiones 
                WHERE VIN = @VIN 
                  AND FOLIO = @Folio
                  AND ESTATUS = 'RECHAZO'";

                    bool existeRechazado = false;
                    using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn))
                    {
                        checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
                        checkRechazoCmd.Parameters.AddWithValue("@Folio", folio ?? "");
                        existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;
                    }

                    if (existeRechazado)
                    {
                        // 8a. UPDATE FlujoComisiones
                        string updateQuery = @"
                    UPDATE FlujoComisiones 
                    SET COMISION = @Comision,
                        IMPORTE = @Importe,
                        PORCENTAJE = @Porcentaje,
                        ConceptoPorcentaje = @ConceptoPorcentaje,
                        ConceptoImporte = @ConceptoImporte,
                        UTILIDAD = @Utilidad,
                        FECHA_COMI = @Fecha, 
                        ESTATUS = 'PENDIENTE',
                        COMISIONISTA = @Comisionista,
                        VENDEDOR = @Vendedor,
                        MOVIMIENTO = @Movimiento,
                        CONCEPTO = @Concepto
                    WHERE VIN = @VIN 
                      AND FOLIO = @Folio
                      AND ESTATUS = 'RECHAZO'";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Comisionista", Comisionista ?? "");
                            cmd.Parameters.AddWithValue("@Importe", Importe);
                            cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                            cmd.Parameters.AddWithValue("@ConceptoPorcentaje", ConceptoPorcentaje ?? "");
                            cmd.Parameters.AddWithValue("@ConceptoImporte", ConceptoImporte ?? "");
                            cmd.Parameters.AddWithValue("@VIN", VIN);
                            cmd.Parameters.AddWithValue("@Utilidad", utilidadDecimal);
                            cmd.Parameters.AddWithValue("@Comision", Comision);
                            cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                            cmd.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");
                            cmd.Parameters.AddWithValue("@Movimiento", movimiento ?? "");
                            cmd.Parameters.AddWithValue("@Folio", folio ?? "");
                            cmd.Parameters.AddWithValue("@Concepto", concepto ?? "");

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // 8b. INSERT FlujoComisiones
                        string insertQuery = @"
                            INSERT INTO FlujoComisiones 
                                (PROCESO, COMISIONISTA, IMPORTE, PORCENTAJE, VIN, UTILIDAD,
                                MOVIMIENTO, FOLIO, CONCEPTO, COMISION, FECHA_COMI, VENDEDOR, ESTATUS,
                                ConceptoPorcentaje, ConceptoImporte)
                            VALUES 
                            (@Proceso, @Comisionista, @Importe, @Porcentaje, @VIN, @Utilidad,
                             @Movimiento, @Folio, @Concepto, @Comision, @Fecha, @Vendedor, 'PENDIENTE',
                             @ConceptoPorcentaje, @ConceptoImporte)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Proceso", "ABIERTO");
                            cmd.Parameters.AddWithValue("@Comisionista", Comisionista ?? "");
                            cmd.Parameters.AddWithValue("@Importe", Importe);
                            cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                            cmd.Parameters.AddWithValue("@VIN", VIN);
                            cmd.Parameters.AddWithValue("@Utilidad", utilidadDecimal);
                            cmd.Parameters.AddWithValue("@Movimiento", movimiento ?? "");
                            cmd.Parameters.AddWithValue("@Folio", folio ?? "");
                            cmd.Parameters.AddWithValue("@Concepto", concepto ?? "");
                            cmd.Parameters.AddWithValue("@Comision", Comision);
                            cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                            cmd.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");
                            cmd.Parameters.AddWithValue("@ConceptoPorcentaje", ConceptoPorcentaje ?? "");
                            cmd.Parameters.AddWithValue("@ConceptoImporte", ConceptoImporte ?? "");

                            cmd.ExecuteNonQuery();
                            esInsert = true;
                        }

                        // 8c. Registro en ComisionesAjuste sólo si es ajuste
                        if (esAjusteComision)
                        {
                            string insertAjusteQuery = @"
                        INSERT INTO ComisionesAjuste 
                        (Empresa, Sucursal, Ejercicio, Periodo, VIN, Proceso, Movimiento, Folio, Vendedor, Concepto)
                        VALUES (@Empresa, @Sucursal, @Ejercicio, @Periodo, @VIN, @Proceso, @Movimiento, @Folio, @Vendedor, @Concepto)";

                            using (SqlCommand cmdAjuste = new SqlCommand(insertAjusteQuery, conn))
                            {
                                cmdAjuste.Parameters.AddWithValue("@Empresa", Marca ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Sucursal", Sucursal ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Ejercicio", Fecha.Year);
                                cmdAjuste.Parameters.AddWithValue("@Periodo", Fecha.Month);
                                cmdAjuste.Parameters.AddWithValue("@VIN", VIN ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Proceso", "ABIERTO");
                                cmdAjuste.Parameters.AddWithValue("@Movimiento", movimiento ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Folio", folio ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");
                                cmdAjuste.Parameters.AddWithValue("@Concepto", concepto ?? "");

                                cmdAjuste.ExecuteNonQuery();
                            }
                        }
                    }

                    // 9. Guardar adicionales aplicados si vienen (esto ya lo tenías)
                    if (!string.IsNullOrEmpty(registrosSeleccionadosRaw))
                    {
                        var registros = Newtonsoft.Json.JsonConvert.DeserializeObject<List<RegistroSeleccionado>>(registrosSeleccionadosRaw);

                        foreach (var reg in registros)
                        {
                            string insertAdicional = @"
                        INSERT INTO AdicionalesAplicados
                        (VIN, VENDEDOR, COMISIONISTA, MOVIMIENTO, FOLIO, CONCEPTO, ORIGEN, FECHA, GASTO, PRECIO, COSTO, RENGLON)
                        VALUES (@VIN, @Vendedor, @Comisionista, @Movimiento, @Folio, @Concepto, @Origen, @Fecha, @Gasto, @Precio, @Costo, @Renglon)";

                            using (SqlCommand cmd = new SqlCommand(insertAdicional, conn))
                            {
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista ?? "");
                                cmd.Parameters.AddWithValue("@Movimiento", reg.Movimiento ?? "");
                                cmd.Parameters.AddWithValue("@Folio", reg.Folio ?? "");
                                cmd.Parameters.AddWithValue("@Concepto", reg.Concepto ?? "");
                                cmd.Parameters.AddWithValue("@Origen", reg.Origen ?? "");
                                cmd.Parameters.AddWithValue("@Fecha", reg.Fecha ?? "");
                                cmd.Parameters.AddWithValue("@Gasto", reg.Gasto ?? "");
                                cmd.Parameters.AddWithValue("@Precio", reg.Precio ?? "");
                                cmd.Parameters.AddWithValue("@Costo", reg.Costo ?? "");
                                cmd.Parameters.AddWithValue("@Renglon", reg.Renglon ?? "");

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // 10. (Opcional) notificación si es alta nueva
                    if (esInsert)
                    {
                        System.Diagnostics.Debug.WriteLine("=== Envío de notificación / WhatsApp ===");
                        System.Diagnostics.Debug.WriteLine($"VIN: {VIN} - Vendedor: {Vendedor}");
                        System.Diagnostics.Debug.WriteLine($"Importe: {Importe} / %: {Porcentaje}");
                        System.Diagnostics.Debug.WriteLine($"Conceptos: {ConceptoImporte} / {ConceptoPorcentaje}");
                    }

                    return Json(new
                    {
                        success = true,
                        message = "Comisión registrada exitosamente con conceptos de nómina."
                    });
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"❌ ERROR SQL: {sqlEx.Message} ({sqlEx.Number})");
                return Json(new { success = false, message = $"Error en base de datos: {sqlEx.Message}" });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ ERROR GENERAL: {ex.Message}");
                return Json(new { success = false, message = $"Error al guardar: {ex.Message}" });
            }
        }







        [HttpPost]
        public ActionResult ObtenerVistaVendedor(string nombre, string marca, string sucursal, string ejercicio = "", string periodo = "", string vin = "", string estatus = "")
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString().Trim();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                // 2️⃣ Usar la cadena de conexión obtenida
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();
                    string nombreVista = "[dbo].[Comisiones]";

                    // Construir filtros dinámicos
                    List<string> filtros = new List<string> { "c.Vendedor = @Nombre" };

                    if (!string.IsNullOrEmpty(ejercicio)) filtros.Add("c.Ejercicio = @Ejercicio");
                    if (!string.IsNullOrEmpty(periodo)) filtros.Add("c.Periodo = @Periodo");
                    if (!string.IsNullOrEmpty(vin)) filtros.Add("c.VIN LIKE @VIN");
                    if (!string.IsNullOrEmpty(estatus) && estatus.ToLower() != "todos") filtros.Add("f.Estatus = @Estatus");

                    string whereClause = filtros.Any() ? "WHERE " + string.Join(" AND ", filtros) : "";

                    string query = $@"
                SELECT c.*, ISNULL(f.ESTATUS, '') AS ESTATUS
                FROM {nombreVista} c
                LEFT JOIN FlujoComisiones f ON c.VIN = f.VIN AND ISNULL(c.Folio,'') = ISNULL(f.Folio,'')
                {whereClause}
                ORDER BY c.Periodo DESC, c.VIN ASC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Nombre", nombre);
                    if (!string.IsNullOrEmpty(ejercicio)) command.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    if (!string.IsNullOrEmpty(periodo)) command.Parameters.AddWithValue("@Periodo", periodo);
                    if (!string.IsNullOrEmpty(vin)) command.Parameters.AddWithValue("@VIN", "%" + vin + "%");
                    if (!string.IsNullOrEmpty(estatus) && estatus.ToLower() != "todos") command.Parameters.AddWithValue("@Estatus", estatus);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                            encabezados.Add(reader.GetName(i));

                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string valor = reader.IsDBNull(i) ? string.Empty : reader[i].ToString();
                                // Normalizar estatus: mayúsculas, sin acentos, sin espacios extras
                                if (encabezados[i].ToUpper() == "ESTATUS")
                                    valor = RemoveAccents(valor).ToUpper().Trim();

                                fila.Add(valor);
                            }
                            registros.Add(fila);
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    encabezados,
                    registros,
                    totalRegistros = registros.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // Función para quitar acentos
        public static string RemoveAccents(string text)
        {
            return string.IsNullOrEmpty(text)
                ? text
                : new string(text
                    .Normalize(System.Text.NormalizationForm.FormD)
                    .Where(ch => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    .ToArray());
        }










        [HttpGet]
        public JsonResult ComisionPorVIN(string vin, string folio, string marca, string sucursal)
        {
            decimal? comision = null;
            string estatus = null;
            string estatusAut = null;

            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString; // cadena general para consultar la tabla Conexiones

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones  
                                   WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            conexion = result.ToString().Trim();
                        }
                        else
                        {
                            return Json(new
                            {
                                encontrado = false,
                                message = "No se encontró cadena de conexión para la marca/sucursal indicada."
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }

                // 2️⃣ Usar la cadena obtenida para consultar FlujoComisiones
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    string query = @"SELECT COMISION, ESTATUS, ESTATUS_AUT 
                             FROM FlujoComisiones 
                             WHERE VIN = @vin AND FOLIO = @folio";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@folio", folio);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                comision = reader["COMISION"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["COMISION"]) : null;
                                estatus = reader["ESTATUS"] != DBNull.Value ? reader["ESTATUS"].ToString() : null;
                                estatusAut = reader["ESTATUS_AUT"] != DBNull.Value ? reader["ESTATUS_AUT"].ToString() : null;
                            }
                        }
                    }
                }

                // 3️⃣ Retorno JSON
                return Json(new
                {
                    encontrado = comision.HasValue,
                    comision = comision.HasValue ? $"${comision.Value.ToString("F2")}" : "",
                    estatus = estatus,
                    estatusAut = estatusAut
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    encontrado = false,
                    message = "Error al consultar la comisión: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }








        [HttpPost]
        public JsonResult ActualizarComision(
    string vin,
    string folio,
    DateTime fecha,
    string estatus,
    string marca,
    string sucursal,
    List<string> foliosInformativos // 🔹 nuevos folios marcados desde frontend
)
        {
            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexionString = "";
                string cadenaInicial = _connectionString; // cadena inicial para consultar ConfiguracionConexiones

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones 
                                   WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            conexionString = result.ToString().Trim();
                        }
                        else
                        {
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                        }
                    }
                }

                // 2️⃣ Con la nueva cadena de conexión, abrir la conexión principal
                using (var conexion = new SqlConnection(conexionString))
                {
                    conexion.Open();

                    // Obtener el nombre del vendedor desde Comisiones
                    string vendedor = null;
                    string consultaVendedor = "SELECT Vendedor FROM Comisiones WHERE VIN = @vin AND Folio = @folio";
                    using (var cmd = new SqlCommand(consultaVendedor, conexion))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@folio", folio);

                        var resultado = cmd.ExecuteScalar();
                        vendedor = resultado != null ? resultado.ToString() : null;
                    }

                    if (string.IsNullOrEmpty(vendedor))
                    {
                        return Json(new { success = false, message = "Vendedor no encontrado para el VIN y Folio proporcionados." });
                    }

                    // 3️⃣ Actualizar FlujoComisiones
                    string updateQuery = @"
                UPDATE FlujoComisiones 
                SET VENDEDOR = @vendedor, 
                    ESTATUS = @estatus, 
                    FECHA_VEND = @fecha 
                WHERE VIN = @vin AND Folio = @folio AND PROCESO = 'ABIERTO'";

                    using (var cmd = new SqlCommand(updateQuery, conexion))
                    {
                        cmd.Parameters.AddWithValue("@vendedor", vendedor);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@folio", folio);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            // 4️⃣ Eliminar folios seleccionados en ConceptosInformativos
                            if (foliosInformativos != null && foliosInformativos.Any())
                            {
                                string deleteQuery = @"DELETE FROM AdicionalesAplicados 
                                               WHERE Folio IN (" +
                                                       string.Join(",", foliosInformativos.Select((f, i) => "@folio" + i)) + ")";

                                using (var cmdDelete = new SqlCommand(deleteQuery, conexion))
                                {
                                    for (int i = 0; i < foliosInformativos.Count; i++)
                                    {
                                        cmdDelete.Parameters.AddWithValue("@folio" + i, foliosInformativos[i]);
                                    }
                                    cmdDelete.ExecuteNonQuery();
                                }
                            }

                            return Json(new { success = true, message = "Actualización realizada con éxito." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró el registro en FlujoComisiones para actualizar." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error en la actualización: " + ex.Message });
            }
        }






        [HttpPost]
        public JsonResult ActualizarComision2(string vin, DateTime fecha, string estatus,
                        string autorizador, string estatusAut, DateTime fechaAut,
                        string marca, string sucursal, string folio,
                        List<string> foliosInformativos) // 🔹 Nuevo parámetro
        {
            try
            {
                // ================== 1. Obtener la cadena dinámica ==================
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            conexion = result.ToString().Trim();
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró cadena de conexión para la marca/sucursal indicada." });
                        }
                    }
                }

                // ================== 2. Conectarse con la cadena dinámica ==================
                using (var conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 2.1. Obtener el nombre del vendedor desde la vista Comisiones
                    string vendedor = null;
                    var consultaVendedor = "SELECT Vendedor FROM Comisiones WHERE VIN = @vin AND FOLIO = @folio";
                    using (var cmd = new SqlCommand(consultaVendedor, conn))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@folio", folio);
                        var resultado = cmd.ExecuteScalar();
                        vendedor = resultado != null ? resultado.ToString() : null;
                    }

                    if (string.IsNullOrEmpty(vendedor))
                    {
                        return Json(new { success = false, message = "Vendedor no encontrado para el VIN y FOLIO proporcionados." });
                    }

                    // 2.2. Actualizar la tabla FlujoComisiones
                    var updateQuery = @"UPDATE FlujoComisiones 
                SET VENDEDOR = @vendedor, 
                    ESTATUS = @estatus, 
                    FECHA_VEND = @fecha, 
                    AUTORIZADOR = @autorizador, 
                    ESTATUS_AUT = @estatusAut,
                    FECHA_AUT = @fechaAut
                WHERE VIN = @vin AND FOLIO = @folio";

                    using (var cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@vendedor", vendedor);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@folio", folio);
                        cmd.Parameters.AddWithValue("@autorizador", autorizador);
                        cmd.Parameters.AddWithValue("@estatusAut", estatusAut);
                        cmd.Parameters.AddWithValue("@fechaAut", fechaAut);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // 🔹 2.3. Eliminar folios de ConceptosInformativos si hay alguno marcado
                        if (foliosInformativos != null && foliosInformativos.Count > 0)
                        {
                            var deleteQuery = $"DELETE FROM AdicionalesAplicados WHERE Folio IN ({string.Join(",", foliosInformativos.Select((f, i) => $"@folio{i}"))})";
                            using (var deleteCmd = new SqlCommand(deleteQuery, conn))
                            {
                                for (int i = 0; i < foliosInformativos.Count; i++)
                                {
                                    deleteCmd.Parameters.AddWithValue($"@folio{i}", foliosInformativos[i]);
                                }
                                deleteCmd.ExecuteNonQuery();
                            }
                        }

                        if (filasAfectadas > 0)
                        {
                            return Json(new { success = true, message = "Actualización realizada con éxito." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró el VIN y FOLIO en FlujoComisiones para actualizar." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error en la actualización: " + ex.Message });
            }
        }



        [HttpPost]
        public ActionResult ObtenerVistaDinamicaAutorizador(string marca, string sucursal, string vendedor = "", string ejercicio = "", string periodo = "", string vin = "", string estatus = "")
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                // 2️⃣ Construir query dinámico con filtros
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();
                    string nombreVista = "[dbo].[Comisiones]";

                    // Query base con JOIN y lógica de estatus corregida
                    string query = $@"
                SELECT c.*, 
                       CASE 
                           WHEN f.ESTATUS = 'PEND-AUTORIZAR' AND (f.Estatus_Aut IS NULL OR f.Estatus_Aut = 'RECHAZADO')
                                THEN 'PENDIENTE'
                           WHEN f.ESTATUS = 'RECHAZO' AND f.Estatus_Aut = 'RECHAZADO' 
                                THEN 'EN REVISION'
                           WHEN f.ESTATUS = 'ACEPTO' AND f.Estatus_Aut = 'AUTORIZADA' 
                                THEN 'AUTORIZADA'
                           WHEN f.ESTATUS IS NULL 
                                THEN 'SIN COMISION'
                           ELSE 'SIN COMISION'
                       END AS Estatus
                FROM {nombreVista} c
                LEFT JOIN FlujoComisiones f 
                       ON c.VIN = f.VIN 
                      AND ISNULL(c.Folio,'') = ISNULL(f.Folio,'')";

                    // 3️⃣ Construir WHERE dinámico según filtros aplicados (AGREGADO: sucursal)
                    List<string> condiciones = new List<string>();
                    SqlCommand command = new SqlCommand();

                    if (!string.IsNullOrEmpty(sucursal))
                    {
                        condiciones.Add("c.SUCURSAL = @Sucursal");
                        command.Parameters.AddWithValue("@Sucursal", sucursal);
                    }

                    if (!string.IsNullOrEmpty(vendedor))
                    {
                        condiciones.Add("c.VENDEDOR = @Vendedor");
                        command.Parameters.AddWithValue("@Vendedor", vendedor);
                    }

                    if (!string.IsNullOrEmpty(ejercicio))
                    {
                        condiciones.Add("c.EJERCICIO = @Ejercicio");
                        command.Parameters.AddWithValue("@Ejercicio", ejercicio);
                    }

                    if (!string.IsNullOrEmpty(periodo))
                    {
                        condiciones.Add("c.PERIODO = @Periodo");
                        command.Parameters.AddWithValue("@Periodo", periodo);
                    }

                    if (!string.IsNullOrEmpty(vin))
                    {
                        condiciones.Add("c.VIN LIKE @Vin");
                        command.Parameters.AddWithValue("@Vin", "%" + vin + "%");
                    }

                    // 🔥 Filtro por ESTATUS con lógica actualizada
                    if (!string.IsNullOrEmpty(estatus))
                    {
                        string condicionEstatus = "";
                        switch (estatus.ToLower())
                        {
                            case "pend-autorizar":
                            case "pendiente":
                                condicionEstatus = "(f.ESTATUS = 'PEND-AUTORIZAR' AND (f.Estatus_Aut IS NULL OR f.Estatus_Aut = 'RECHAZADO'))";
                                break;
                            case "en-revision":
                                condicionEstatus = "(f.ESTATUS = 'RECHAZO' AND f.Estatus_Aut = 'RECHAZADO')";
                                break;
                            case "autorizada":
                                condicionEstatus = "(f.ESTATUS = 'ACEPTO' AND f.Estatus_Aut = 'AUTORIZADA')";
                                break;
                            case "sin-comision":
                                condicionEstatus = "(f.ESTATUS IS NULL)";
                                break;
                            case "rechazada":
                                condicionEstatus = "(f.ESTATUS = 'RECHAZADA')";
                                break;
                            default:
                                condicionEstatus = $"(f.ESTATUS = '{estatus}')";
                                break;
                        }
                        condiciones.Add(condicionEstatus);
                    }

                    // 4️⃣ Agregar WHERE si hay condiciones
                    if (condiciones.Count > 0)
                    {
                        query += " WHERE " + string.Join(" AND ", condiciones);
                    }

                    // 5️⃣ Agregar ORDER BY
                    query += " ORDER BY c.PERIODO DESC";

                    // 6️⃣ Ejecutar query
                    command.CommandText = query;
                    command.Connection = connection;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Obtener encabezados
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                        }

                        // Leer registros
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
                            }
                            registros.Add(fila);
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    encabezados,
                    registros,
                    totalRegistros = registros.Count,
                    filtrosAplicados = new { vendedor, ejercicio, periodo, vin, estatus }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }



        //[HttpPost]
        //public ActionResult ObtenerVistaDinamicaNomina()
        //{
        //    List<string> encabezados = new List<string>();
        //    List<List<string>> registros = new List<List<string>>();
        //    Dictionary<string, string> estadosVin = new Dictionary<string, string>();

        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(_connectionString4))
        //        {
        //            // 1. Primero obtenemos los datos de la vista Comisiones
        //            string nombreVista = "[dbo].[ComisionesNomina]";
        //            string query = $"SELECT TOP 30 * FROM {nombreVista}";

        //            SqlCommand command = new SqlCommand(query, connection);
        //            connection.Open();

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                // Obtener índice de la columna VIN
        //                int vinIndex = -1;
        //                for (int i = 0; i < reader.FieldCount; i++)
        //                {
        //                    encabezados.Add(reader.GetName(i));
        //                    if (reader.GetName(i).ToUpper() == "VIN")
        //                    {
        //                        vinIndex = i;
        //                    }
        //                }

        //                // Obtener registros y recolectar VINs
        //                List<string> vins = new List<string>();
        //                while (reader.Read())
        //                {
        //                    List<string> fila = new List<string>();
        //                    for (int i = 0; i < reader.FieldCount; i++)
        //                    {
        //                        fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
        //                    }
        //                    registros.Add(fila);

        //                    if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
        //                    {
        //                        vins.Add(fila[vinIndex]);
        //                    }
        //                }

        //                // 2. Consultar estados de los VINs en FlujoComisiones
        //                if (vins.Any() && vinIndex != -1)
        //                {
        //                    reader.Close(); // Cerrar el primer reader antes de ejecutar la segunda consulta

        //                    string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
        //                    string estadoQuery = $"SELECT VIN, Estatus FROM FlujoComisiones WHERE VIN IN ({vinsList}) AND ESTATUS_AUT = 'AUTORIZADA'";

        //                    SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
        //                    using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
        //                    {
        //                        while (estadoReader.Read())
        //                        {
        //                            string vin = estadoReader["VIN"].ToString();
        //                            string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["Estatus"].ToString();

        //                            // Mapear el estatus según las reglas
        //                            string estadoMostrar = "";
        //                            switch (estatus.ToUpper())
        //                            {

        //                                case "ACEPTO":
        //                                    estadoMostrar = "AUTORIZADA";
        //                                    break;
        //                                default:
        //                                    estadoMostrar = "PENDIENTE";
        //                                    break;
        //                            }

        //                            estadosVin[vin] = estadoMostrar;
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        // Agregar el encabezado de Estatus
        //        encabezados.Add("Estatus");

        //        // Agregar el estado a cada registro
        //        int vinColumnIndex = encabezados.IndexOf("VIN"); // Asumiendo que la columna se llama exactamente "VIN"
        //        if (vinColumnIndex != -1)
        //        {
        //            foreach (var registro in registros)
        //            {
        //                string vin = registro[vinColumnIndex];
        //                string estado = estadosVin.ContainsKey(vin) ? estadosVin[vin] : "PENDIENTE";
        //                registro.Add(estado);
        //            }
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            encabezados = encabezados,
        //            registros = registros,
        //            totalRegistros = registros.Count
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Error al cargar los datos de la vista"
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}


        [HttpPost]
        public ActionResult ObtenerVistaDinamicaNomina(string marca, string sucursal, string concepto = "", string ejercicio = "", string periodo = "", string vin = "", bool cargaInicial = false)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                // 2️⃣ Usamos la cadena de conexión dinámica obtenida
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    // Construir la consulta con filtros dinámicos
                    string query = "SELECT * FROM [dbo].[ComisionesNomina] WHERE 1=1";

                    List<SqlParameter> parametros = new List<SqlParameter>();

                    // 🔥 CONDICIONES PARA CARGA INICIAL
                    // Siempre filtrar por registros que tengan concepto no vacío
                    query += " AND [C/CONCEPTO] IS NOT NULL AND [C/CONCEPTO] != ''";

                    // Aplicar filtro de CONCEPTO (solo cuando el usuario lo selecciona)
                    if (!string.IsNullOrEmpty(concepto))
                    {
                        query += " AND [C/CONCEPTO] = @Concepto";
                        parametros.Add(new SqlParameter("@Concepto", concepto));
                    }

                    // Aplicar filtro de EJERCICIO (año)
                    if (!string.IsNullOrEmpty(ejercicio))
                    {
                        query += " AND EJERCICIO = @Ejercicio";
                        parametros.Add(new SqlParameter("@Ejercicio", ejercicio));
                    }

                    // Aplicar filtro de PERIODO (mes)
                    if (!string.IsNullOrEmpty(periodo))
                    {
                        query += " AND PERIODO = @Periodo";
                        parametros.Add(new SqlParameter("@Periodo", periodo));
                    }

                    // Aplicar filtro de VIN
                    if (!string.IsNullOrEmpty(vin))
                    {
                        query += " AND VIN LIKE @Vin";
                        parametros.Add(new SqlParameter("@Vin", "%" + vin + "%"));
                    }

                    SqlCommand command = new SqlCommand(query, connection);

                    // Agregar los parámetros al comando
                    foreach (var param in parametros)
                    {
                        command.Parameters.Add(param);
                    }

                    connection.Open();

                    // Log para debugging
                    System.Diagnostics.Debug.WriteLine($"Query ejecutada: {query}");
                    System.Diagnostics.Debug.WriteLine($"Parámetros: Concepto={concepto}, Ejercicio={ejercicio}, Periodo={periodo}, VIN={vin}");

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Obtener encabezados
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                        }

                        // Obtener registros y recolectar VINs
                        List<string> vins = new List<string>();
                        int vinIndex = encabezados.IndexOf("VIN");

                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
                            }
                            registros.Add(fila);

                            if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
                            {
                                vins.Add(fila[vinIndex]);
                            }
                        }

                        // 3️⃣ Consultar estados de los VINs en FlujoComisiones
                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close();

                            string estadoQuery = @"
                        SELECT VIN, Estatus 
                        FROM FlujoComisiones 
                        WHERE VIN IN ({0}) 
                        AND ESTATUS_AUT = 'AUTORIZADA'";

                            // Crear parámetros individuales para cada VIN
                            var parameters = new List<string>();
                            var commandParams = new SqlCommand();

                            for (int i = 0; i < vins.Count; i++)
                            {
                                string paramName = $"@Vin{i}";
                                parameters.Add(paramName);
                                commandParams.Parameters.AddWithValue(paramName, vins[i]);
                            }

                            string inClause = string.Join(",", parameters);
                            estadoQuery = string.Format(estadoQuery, inClause);

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);

                            // Copiar parámetros al comando
                            foreach (SqlParameter param in commandParams.Parameters)
                            {
                                estadoCommand.Parameters.AddWithValue(param.ParameterName, param.Value);
                            }

                            using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
                            {
                                while (estadoReader.Read())
                                {
                                    string vinValue = estadoReader["VIN"].ToString();
                                    string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["Estatus"].ToString();

                                    string estadoMostrar = estatus.ToUpper() == "ACEPTO" ? "AUTORIZADA" : "PENDIENTE";
                                    estadosVin[vinValue] = estadoMostrar;
                                }
                            }
                        }
                    }
                }

                // Agregar el encabezado de Estatus
                encabezados.Add("Estatus");

                // Agregar el estado a cada registro y FILTRAR SOLO AUTORIZADAS
                int vinColumnIndex = encabezados.IndexOf("VIN");
                List<List<string>> registrosFiltrados = new List<List<string>>();

                if (vinColumnIndex != -1)
                {
                    foreach (var registro in registros)
                    {
                        string vinValue = registro[vinColumnIndex];
                        string estado = estadosVin.ContainsKey(vinValue) ? estadosVin[vinValue] : "PENDIENTE";

                        // Agregar el estado al registro
                        List<string> registroConEstado = new List<string>(registro);
                        registroConEstado.Add(estado);

                        // 🔥 FILTRAR: Solo agregar si está AUTORIZADA
                        if (estado == "AUTORIZADA")
                        {
                            registrosFiltrados.Add(registroConEstado);
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    encabezados = encabezados,
                    registros = registrosFiltrados, // Devolver solo los registros autorizados
                    totalRegistros = registrosFiltrados.Count,
                    filtrosAplicados = new
                    {
                        concepto = concepto,
                        ejercicio = ejercicio,
                        periodo = periodo,
                        vin = vin,
                        soloAutorizadas = true // Indicador de que se filtró por autorizadas
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error completo: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"Error al cargar los datos: {ex.Message}",
                    stackTrace = ex.StackTrace
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult AccesoComisiones(string correo)
        {
            try
            {
                using (var conexion = new SqlConnection(_connectionString))
                {
                    conexion.Open();
                    var query = @"SELECT Accs_Comisionista, Accs_Vendedor, Accs_Autorizador, Accs_Nominas 
                          FROM USUARIOS 
                          WHERE Correo = @Correo";

                    var comando = new SqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@Correo", correo);

                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            var accesos = new
                            {
                                AccesoComi = lector["Accs_Comisionista"].ToString(),
                                AccesoVen = lector["Accs_Vendedor"].ToString(),
                                AccesoAut = lector["Accs_Autorizador"].ToString(),
                                AccesoNomi = lector["Accs_Nominas"].ToString()
                            };

                            return Json(accesos, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { error = true, mensaje = "Usuario no encontrado" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        // = = = =   MODIFICACION CUANDO SE SUBA A RPODUCCION   = = = = = 
        //[HttpGet]
        //public JsonResult AccesoComisiones(string correo, string marca, string sucursal)
        //{
        //    try
        //    {
        //        // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
        //        string conexionDinamica = "";
        //        string cadenaInicial = _connectionString; // Tu cadena inicial para obtener la dinámica

        //        using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
        //        {
        //            connInicial.Open();
        //            string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

        //            using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
        //            {
        //                cmd.Parameters.AddWithValue("@Marca", marca);
        //                cmd.Parameters.AddWithValue("@Sucursal", sucursal);

        //                var result = cmd.ExecuteScalar();
        //                if (result != null)
        //                    conexionDinamica = result.ToString();
        //                else
        //                    return Json(new { error = true, mensaje = "No se encontró cadena de conexión para la marca/sucursal indicada." }, JsonRequestBehavior.AllowGet);
        //            }
        //        }

        //        // 2️⃣ Usamos la cadena de conexión dinámica obtenida
        //        using (var conexion = new SqlConnection(conexionDinamica))
        //        {
        //            conexion.Open();
        //            var query = @"SELECT Accs_Comisionista, Accs_Vendedor, Accs_Autorizador, Accs_Nominas 
        //          FROM USUARIOS 
        //          WHERE Correo = @Correo";

        //            var comando = new SqlCommand(query, conexion);
        //            comando.Parameters.AddWithValue("@Correo", correo);

        //            using (var lector = comando.ExecuteReader())
        //            {
        //                if (lector.Read())
        //                {
        //                    var accesos = new
        //                    {
        //                        AccesoComi = lector["Accs_Comisionista"].ToString(),
        //                        AccesoVen = lector["Accs_Vendedor"].ToString(),
        //                        AccesoAut = lector["Accs_Autorizador"].ToString(),
        //                        AccesoNomi = lector["Accs_Nominas"].ToString()
        //                    };

        //                    return Json(accesos, JsonRequestBehavior.AllowGet);
        //                }
        //                else
        //                {
        //                    return Json(new { error = true, mensaje = "Usuario no encontrado" }, JsonRequestBehavior.AllowGet);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { error = true, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}



























        private string ObtenerCadenaConexion(string marca, string sucursal)
        {
            string cadenaConexion = "";
            string cadenaInicial = _connectionString; // Tu conexión base para leer la tabla Conexiones

            using (SqlConnection conn = new SqlConnection(cadenaInicial))
            {
                conn.Open();
                string query = @"SELECT CADENA 
                         FROM Conexiones 
                         WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Marca", marca);
                    cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                        cadenaConexion = result.ToString();
                    else
                        throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                }
            }

            return cadenaConexion;
        }




        [HttpPost]
        public JsonResult ObtenerVendedorVIN(string vin, string marca, string sucursal)
        {
            try
            {
                string conexion = ObtenerCadenaConexion(marca, sucursal);

                using (var conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    var query = @"SELECT Vendedor FROM [dbo].[Comisiones] WHERE VIN = @VIN";
                    var comando = new SqlCommand(query, conn);
                    comando.Parameters.AddWithValue("@VIN", vin);

                    var vendedor = comando.ExecuteScalar()?.ToString();

                    if (!string.IsNullOrEmpty(vendedor))
                        return Json(new { success = true, vendedor = vendedor }, JsonRequestBehavior.AllowGet);
                    else
                        return Json(new { success = false, mensaje = "No se encontró vendedor para este VIN" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult ObtenerConceptosComisiones(string marca, string sucursal, string vin)
        {
            try
            {
                string conexion = ObtenerCadenaConexion(marca, sucursal);

                using (var conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    var query = @"SELECT DISTINCT Concepto 
                          FROM [dbo].[ConceptoXVin] 
                          WHERE VIN = @VIN
                          ORDER BY Concepto";

                    var comando = new SqlCommand(query, conn);
                    comando.Parameters.AddWithValue("@VIN", vin);

                    var conceptos = new List<object>();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            conceptos.Add(new
                            {
                                concepto = lector["Concepto"].ToString()
                            });
                        }
                    }

                    return Json(new { success = true, conceptos }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        public JsonResult ObtenerVendedores(string marca, string sucursal)
        {
            try
            {
                string conexion = ObtenerCadenaConexion(marca, sucursal);

                using (var conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    var query = @"SELECT Vendedor 
                          FROM [dbo].[Vendedores] 
                          ORDER BY Vendedor";

                    var comando = new SqlCommand(query, conn);

                    var vendedores = new List<object>();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            vendedores.Add(new
                            {
                                nombre = lector["Vendedor"].ToString()
                            });
                        }
                    }

                    return Json(new { success = true, vendedores }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }






        //[HttpPost]
        //public ActionResult GuardarDistribucion(string Comisionista, string VIN, decimal Comision, DateTime Fecha,
        //                                    string Marca, string Sucursal, decimal Importe, decimal Porcentaje)
        //{
        //    try
        //    {
        //        // 1️.- Obtener la cadena de conexión dinámica según marca y sucursal
        //        string conexion = "";
        //        string cadenaInicial = _connectionString; // cadena principal donde está la tabla Conexiones

        //        using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
        //        {
        //            connInicial.Open();
        //            string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

        //            using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
        //            {
        //                cmd.Parameters.AddWithValue("@Marca", Marca);
        //                cmd.Parameters.AddWithValue("@Sucursal", Sucursal);

        //                var result = cmd.ExecuteScalar();
        //                if (result != null)
        //                {
        //                    conexion = result.ToString().Trim();
        //                }
        //                else
        //                {
        //                    throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
        //                }
        //            }
        //        }

        //        // 2️.- Usar la cadena obtenida para trabajar sobre FlujoComisiones
        //        using (SqlConnection conn = new SqlConnection(conexion))
        //        {
        //            conn.Open();

        //            //// 2.1 Verificar si existe registro PENDIENTE / ACEPTO / PEND-AUTORIZAR
        //            //string checkStatusQuery = @"
        //            //    SELECT ESTATUS s
        //            //    FROM FlujoComisiones 
        //            //    WHERE VIN = @VIN 
        //            //    AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR')";
        //            //
        //            //using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn))
        //            //{
        //            //    checkCmd.Parameters.AddWithValue("@VIN", VIN);
        //            //    var status = checkCmd.ExecuteScalar()?.ToString();
        //            //
        //            //    if (!string.IsNullOrEmpty(status))
        //            //    {
        //            //        return Json(new
        //            //        {
        //            //            success = false,
        //            //            message = $"Ya existe una comisión en revisión o aprobada para el VIN {VIN}"
        //            //        });
        //            //    }
        //            //}

        //            // 2.2 Verificar si existe un registro RECHAZO
        //            string checkRechazadoQuery = @"
        //                SELECT COUNT(1) 
        //                FROM FlujoComisiones 
        //                WHERE VIN = @VIN 
        //                AND ESTATUS IN ('RECHAZO', 'PEND-AUTORIZAR')";

        //            using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn))
        //            {
        //                checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
        //                bool existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;

        //                if (existeRechazado)
        //                {
        //                    // 2.3 Si existe RECHAZO → UPDATE
        //                    string updateQuery = @"
        //                        UPDATE FlujoComisiones 
        //                        SET COMISION = @Comision,
        //                            IMPORTE = @Importe,
        //                            PORCENTAJE = @Porcentaje,
        //                            FECHA_COMI = @Fecha, 
        //                            ESTATUS = 'PENDIENTE',
        //                            COMISIONISTA = @Comisionista
        //                        WHERE VIN = @VIN 
        //                        AND ESTATUS = 'RECHAZO'";

        //                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
        //                        cmd.Parameters.AddWithValue("@Importe", Importe);
        //                        cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
        //                        cmd.Parameters.AddWithValue("@VIN", VIN);
        //                        cmd.Parameters.AddWithValue("@Comision", Comision);
        //                        cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

        //                        cmd.ExecuteNonQuery();
        //                    }
        //                }
        //                else
        //                {
        //                    // 2.4️ Si no está en PENDIENTE/ACEPTO/RECHAZO → INSERT
        //                    string insertQuery = @"
        //                INSERT INTO FlujoComisiones 
        //                (COMISIONISTA, IMPORTE, PORCENTAJE, VIN, COMISION, FECHA_COMI, ESTATUS)
        //                VALUES (@Comisionista, @Importe, @Porcentaje, @VIN, @Comision, @Fecha, 'PENDIENTE')";

        //                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
        //                        cmd.Parameters.AddWithValue("@Importe", Importe);
        //                        cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
        //                        cmd.Parameters.AddWithValue("@VIN", VIN);
        //                        cmd.Parameters.AddWithValue("@Comision", Comision);
        //                        cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

        //                        cmd.ExecuteNonQuery();
        //                    }
        //                }
        //            }

        //            return Json(new { success = true, message = "Comisión guardada correctamente." });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Error al guardar en base de datos: " + ex.Message
        //        });
        //    }
        //}



        [HttpPost]
        public ActionResult GuardarDistribucion(
    // Datos base
    string Comisionista,
    string Vendedor,
    string VIN,
    decimal utilidad,              // mapea a [UTILIDAD]
    decimal Comision,
    DateTime Fecha,
    string Marca,
    string Sucursal,
    decimal Importe,
    decimal Porcentaje,

    // Contexto
    string Empresa,
    string SucursalRegistro,
    string Ejercicio,
    string Periodo,
    string Proceso,
    string Movimiento,
    string Folio,
    string Concepto,
    string VendedorPrincipal,

    // Conceptos (presentes en tu tabla FlujoComisiones)
    string ConceptoPorcentaje,
    string ConceptoImporte
)
        {
            try
            {
                // 1) Obtener cadena de conexión por marca/sucursal
                string conexion = "";
                using (var connInicial = new SqlConnection(_connectionString))
                {
                    connInicial.Open();
                    const string queryCadena = @"
                SELECT CADENA 
                FROM Conexiones 
                WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (var cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", (object)Marca ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Sucursal", (object)Sucursal ?? DBNull.Value);

                        var result = cmd.ExecuteScalar();
                        if (result == null)
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                        conexion = result.ToString().Trim();
                    }
                }

                using (var conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    object DbNullIfEmpty(string s) =>
                        string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s;

                    // 2) Bloqueo por estados activos para ese VIN+Vendedor+Folio
                    const string checkStatusQuery = @"
                SELECT ESTATUS 
                FROM FlujoComisiones 
                WHERE VIN = @VIN 
                  AND VENDEDOR = @Vendedor 
                  AND FOLIO = @Folio
                  AND ESTATUS IN ('PENDIENTE','ACEPTO','PEND-AUTORIZAR')";
                    using (var checkCmd = new SqlCommand(checkStatusQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@VIN", DbNullIfEmpty(VIN));
                        checkCmd.Parameters.AddWithValue("@Vendedor", DbNullIfEmpty(Vendedor));
                        checkCmd.Parameters.AddWithValue("@Folio", DbNullIfEmpty(Folio));

                        var status = checkCmd.ExecuteScalar()?.ToString();
                        if (!string.IsNullOrEmpty(status))
                        {
                            return Json(new
                            {
                                success = false,
                                message = $"Ya existe una comisión en revisión o aprobada para el vendedor {Vendedor} con VIN {VIN}."
                            });
                        }
                    }

                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // 3) Si hay registro en RECHAZO o PEND-AUTORIZAR para mismo VIN+Vendedor+Folio => UPDATE a PENDIENTE
                            const string checkRechazadoQuery = @"
                        SELECT COUNT(1) 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                          AND VENDEDOR = @Vendedor
                          AND FOLIO = @Folio
                          AND ESTATUS IN ('RECHAZO','PEND-AUTORIZAR')";
                            bool existeRechazado;
                            using (var checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn, tx))
                            {
                                checkRechazoCmd.Parameters.AddWithValue("@VIN", DbNullIfEmpty(VIN));
                                checkRechazoCmd.Parameters.AddWithValue("@Vendedor", DbNullIfEmpty(Vendedor));
                                checkRechazoCmd.Parameters.AddWithValue("@Folio", DbNullIfEmpty(Folio));
                                existeRechazado = Convert.ToInt32(checkRechazoCmd.ExecuteScalar()) > 0;
                            }

                            if (existeRechazado)
                            {
                                const string updateQuery = @"
                            UPDATE FlujoComisiones 
                            SET COMISION = @Comision,
                                IMPORTE = @Importe,
                                PORCENTAJE = @Porcentaje,
                                FECHA_COMI = @Fecha,
                                UTILIDAD = @Utilidad,
                                CONCEPTO = @Concepto,
                                ConceptoPorcentaje = @ConceptoPorcentaje,
                                ConceptoImporte = @ConceptoImporte,
                                ESTATUS = 'PENDIENTE'
                            WHERE VIN = @VIN
                              AND VENDEDOR = @Vendedor
                              AND FOLIO = @Folio
                              AND ESTATUS IN ('RECHAZO','PEND-AUTORIZAR')";
                                using (var cmd = new SqlCommand(updateQuery, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@Comision", Comision);
                                    cmd.Parameters.AddWithValue("@Importe", Importe);
                                    cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                    cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                                    cmd.Parameters.AddWithValue("@Utilidad", utilidad);
                                    cmd.Parameters.AddWithValue("@Concepto", DbNullIfEmpty(Concepto));
                                    cmd.Parameters.AddWithValue("@ConceptoPorcentaje", DbNullIfEmpty(ConceptoPorcentaje));
                                    cmd.Parameters.AddWithValue("@ConceptoImporte", DbNullIfEmpty(ConceptoImporte));

                                    cmd.Parameters.AddWithValue("@VIN", DbNullIfEmpty(VIN));
                                    cmd.Parameters.AddWithValue("@Vendedor", DbNullIfEmpty(Vendedor));
                                    cmd.Parameters.AddWithValue("@Folio", DbNullIfEmpty(Folio));

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // 4) INSERT en FlujoComisiones con columnas existentes (incluye ConceptoPorcentaje/ConceptoImporte)
                                const string insertQuery = @"
                            INSERT INTO FlujoComisiones
                            (PROCESO, COMISIONISTA, IMPORTE, PORCENTAJE, VIN, UTILIDAD, MOVIMIENTO, FOLIO, CONCEPTO, COMISION, FECHA_COMI, VENDEDOR, ESTATUS, ConceptoPorcentaje, ConceptoImporte)
                            VALUES
                            (@Proceso, @Comisionista, @Importe, @Porcentaje, @VIN, @Utilidad, @Movimiento, @Folio, @Concepto, @Comision, @Fecha, @Vendedor, 'PENDIENTE', @ConceptoPorcentaje, @ConceptoImporte)";
                                using (var cmd = new SqlCommand(insertQuery, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@Proceso", DbNullIfEmpty(string.IsNullOrWhiteSpace(Proceso) ? "ABIERTO" : Proceso));
                                    cmd.Parameters.AddWithValue("@Comisionista", DbNullIfEmpty(Comisionista));
                                    cmd.Parameters.AddWithValue("@Importe", Importe);
                                    cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                    cmd.Parameters.AddWithValue("@VIN", DbNullIfEmpty(VIN));
                                    cmd.Parameters.AddWithValue("@Utilidad", utilidad);
                                    cmd.Parameters.AddWithValue("@Movimiento", DbNullIfEmpty(Movimiento));
                                    cmd.Parameters.AddWithValue("@Folio", DbNullIfEmpty(Folio));
                                    cmd.Parameters.AddWithValue("@Concepto", DbNullIfEmpty(Concepto));
                                    cmd.Parameters.AddWithValue("@Comision", Comision);
                                    cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                                    cmd.Parameters.AddWithValue("@Vendedor", DbNullIfEmpty(Vendedor));
                                    cmd.Parameters.AddWithValue("@ConceptoPorcentaje", DbNullIfEmpty(ConceptoPorcentaje));
                                    cmd.Parameters.AddWithValue("@ConceptoImporte", DbNullIfEmpty(ConceptoImporte));

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // 5) INSERT en ComisionesCompartida (solo columnas existentes)
                            const string insertCompartidaQuery = @"
                        INSERT INTO ComisionesCompartida
                        (Empresa, Sucursal, Ejercicio, Periodo, VIN, Proceso, Movimiento, Folio, Vendedor, Concepto)
                        VALUES
                        (@Empresa, @Sucursal, @Ejercicio, @Periodo, @VIN, @Proceso, @Movimiento, @Folio, @Vendedor, @Concepto)";
                            using (var cmdCompartida = new SqlCommand(insertCompartidaQuery, conn, tx))
                            {
                                cmdCompartida.Parameters.AddWithValue("@Empresa", DbNullIfEmpty(Empresa));
                                cmdCompartida.Parameters.AddWithValue("@Sucursal", DbNullIfEmpty(SucursalRegistro));
                                // Los tipos en tu tabla son INT para Ejercicio/Periodo
                                if (int.TryParse(Ejercicio, out var ej)) cmdCompartida.Parameters.AddWithValue("@Ejercicio", ej); else cmdCompartida.Parameters.AddWithValue("@Ejercicio", DBNull.Value);
                                if (int.TryParse(Periodo, out var pe)) cmdCompartida.Parameters.AddWithValue("@Periodo", pe); else cmdCompartida.Parameters.AddWithValue("@Periodo", DBNull.Value);

                                cmdCompartida.Parameters.AddWithValue("@VIN", DbNullIfEmpty(VIN));
                                cmdCompartida.Parameters.AddWithValue("@Proceso", DbNullIfEmpty(Proceso));
                                cmdCompartida.Parameters.AddWithValue("@Movimiento", DbNullIfEmpty(Movimiento));
                                cmdCompartida.Parameters.AddWithValue("@Folio", DbNullIfEmpty(Folio));
                                cmdCompartida.Parameters.AddWithValue("@Vendedor", DbNullIfEmpty(Vendedor));
                                cmdCompartida.Parameters.AddWithValue("@Concepto", DbNullIfEmpty(Concepto));

                                cmdCompartida.ExecuteNonQuery();
                            }

                            tx.Commit();
                            return Json(new { success = true, message = "Comisión guardada correctamente." });
                        }
                        catch (Exception exTx)
                        {
                            tx.Rollback();
                            return Json(new { success = false, message = "Error en la transacción: " + exTx.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al guardar en base de datos: " + ex.Message });
            }
        }







        [HttpPost]
        public JsonResult ValidarAjusteComision(string vin, string folio, string vendedor, string marca, string sucursal)
        {
            try
            {
                if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(folio) ||
                    string.IsNullOrEmpty(vendedor) || string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(sucursal))
                {
                    return Json(new { success = false, message = "Faltan parámetros obligatorios." });
                }

                // 🔹 1. Obtener cadena de conexión dinámica según Marca y Sucursal
                string conexion = "";
                using (SqlConnection connInicial = new SqlConnection(_connectionString))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones 
                                   WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString().Trim();
                        else
                            return Json(new { success = false, message = "No se encontró cadena de conexión para la marca/sucursal indicada." });
                    }
                }

                // 🔹 2. Usar cadena de conexión obtenida
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();
                    string query = @"
                        SELECT VIN, FOLIO, VENDEDOR, UTILIDAD
                        FROM FlujoComisiones
                        WHERE VIN = @VIN 
                          AND FOLIO = @FOLIO 
                          AND VENDEDOR = @VENDEDOR
                          AND PROCESO = 'CERRADO'";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@VIN", vin);
                        cmd.Parameters.AddWithValue("@FOLIO", folio);
                        cmd.Parameters.AddWithValue("@VENDEDOR", vendedor);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return Json(new
                                {
                                    success = true,
                                    vin = reader["VIN"].ToString(),
                                    folio = reader["FOLIO"].ToString(),
                                    vendedor = reader["VENDEDOR"].ToString(),
                                    utilidad = reader["UTILIDAD"] != DBNull.Value ? Convert.ToDecimal(reader["UTILIDAD"]) : 0
                                });
                            }
                            else
                            {
                                return Json(new { success = false, message = "Comisión en proceso" });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }



        [HttpGet]
        public JsonResult ObtenerFiltrosNominas(string marca, string sucursal)
        {
            try
            {
                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND Sucursal = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", marca);
                        cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                List<string> conceptosComision = new List<string>();

                // 2️⃣ Usamos la cadena de conexión dinámica obtenida para buscar en ConceptosNomina
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // Nueva consulta para obtener los conceptos de comisión
                    string query = @"SELECT * FROM [dbo].[ConceptosNomina] ORDER BY Concepto DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["Concepto"] != DBNull.Value)
                                conceptosComision.Add(reader["Concepto"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    conceptosComision = conceptosComision.Distinct().OrderBy(x => x).ToList()
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }





        [HttpPost]
        public JsonResult ObtenerDatosLayoutNomina()
        {
            try
            {
                var stream = Request.InputStream;
                stream.Position = 0;
                using (var reader = new StreamReader(stream))
                {
                    var jsonBody = reader.ReadToEnd();

                    System.Diagnostics.Debug.WriteLine("==========================================");
                    System.Diagnostics.Debug.WriteLine("📥 JSON RECIBIDO DESDE FRONTEND:");
                    System.Diagnostics.Debug.WriteLine(jsonBody);
                    System.Diagnostics.Debug.WriteLine("==========================================");

                    var datos = JsonConvert.DeserializeObject<dynamic>(jsonBody);

                    string marca = datos.marca;
                    string sucursal = datos.sucursal;
                    var registros = datos.registros;

                    if (registros == null || registros.Count == 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No se recibieron registros para procesar"
                        });
                    }

                    System.Diagnostics.Debug.WriteLine($"📊 Total registros recibidos: {registros.Count}");
                    System.Diagnostics.Debug.WriteLine($"🏢 Marca: {marca} | Sucursal: {sucursal}");

                    
                    // Buscar datos en ComisionesLayout
                    List<LayoutNominaDto> datosLayout = ObtenerDatosLayout(_connectionString, registros);

                    if (datosLayout.Count == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ NO SE ENCONTRARON DATOS EN ComisionesLayout");

                        return Json(new
                        {
                            success = false,
                            message = $"No se encontraron coincidencias en ComisionesLayout para los {registros.Count} registro(s) seleccionados. Verifica los criterios de búsqueda en los logs."
                        });
                    }

                    // 🔥 ADVERTENCIA SI NO SE ENCONTRARON TODOS
                    if (datosLayout.Count < registros.Count)
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ ADVERTENCIA: Se encontraron {datosLayout.Count} de {registros.Count} registros");
                    }

                    System.Diagnostics.Debug.WriteLine($"✅ SUCCESS: Se encontraron {datosLayout.Count} registros");

                    return Json(new
                    {
                        success = true,
                        datos = datosLayout,
                        totalRegistros = datosLayout.Count,
                        totalSeleccionados = (int)registros.Count
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 EXCEPCIÓN: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

                return Json(new
                {
                    success = false,
                    message = $"Error en el servidor: {ex.Message}"
                });
            }
        }


        // 🔥 MÉTODO CORREGIDO - SIN FILTRAR POR EJERCICIO/PERIODO
        private List<LayoutNominaDto> ObtenerDatosLayout(string conexion, dynamic registros)
        {
            List<LayoutNominaDto> resultado = new List<LayoutNominaDto>();

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                int registrosProcesados = 0;
                int registrosEncontrados = 0;
                int registrosNoEncontrados = 0;

                foreach (var registro in registros)
                {
                    registrosProcesados++;

                    string vin = registro.VIN?.ToString() ?? "";
                    string concepto = registro.Concepto?.ToString() ?? "";
                    decimal comisionBuscada = 0;

                    // 🔥 PARSEAR COMISIÓN CON LIMPIEZA
                    try
                    {
                        if (registro.Comision != null)
                        {
                            string comisionStr = registro.Comision.ToString()
                                .Replace("$", "")
                                .Replace(",", "")
                                .Replace("€", "")
                                .Trim();

                            if (!string.IsNullOrEmpty(comisionStr))
                            {
                                comisionBuscada = Convert.ToDecimal(comisionStr);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ Error parseando comisión: {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"   Valor original: '{registro.Comision}'");
                    }

                    if (string.IsNullOrEmpty(vin))
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ [{registrosProcesados}] Registro sin VIN");
                        continue;
                    }

                    System.Diagnostics.Debug.WriteLine($"");
                    System.Diagnostics.Debug.WriteLine($"🔍 [{registrosProcesados}] Buscando registro:");
                    System.Diagnostics.Debug.WriteLine($"   • VIN: {vin}");
                    System.Diagnostics.Debug.WriteLine($"   • Concepto: {concepto}");
                    System.Diagnostics.Debug.WriteLine($"   • Comisión: {comisionBuscada}");

                    // 🔥 QUERY SIN FILTRO DE EJERCICIO/PERIODO
                    string query = @"
                        SELECT TOP 1
                            Personal,
                            Comision,
                            FechaActual,
                            Unidad,
                            Referencia,
                            CentroCostos,
                            VIN,
                            Concepto
                        FROM [dbo].[ComisionesLayout]
                        WHERE VIN = @VIN
                          AND Concepto = @Concepto
                          AND ABS(Comision - @Comision) < 0.01
                        ORDER BY FechaActual DESC";

                    bool encontrado = false;
                    LayoutNominaDto layoutDto = null;

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@VIN", vin);
                        cmd.Parameters.AddWithValue("@Concepto", concepto);
                        cmd.Parameters.AddWithValue("@Comision", comisionBuscada);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                encontrado = true;
                                registrosEncontrados++;

                                layoutDto = new LayoutNominaDto
                                {
                                    Personal = reader["Personal"]?.ToString() ?? "",
                                    Comision = reader["Comision"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["Comision"])
                                        : comisionBuscada,
                                    FechaActual = reader["FechaActual"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["FechaActual"]).ToString("yyyy-MM-dd")
                                        : DateTime.Now.ToString("yyyy-MM-dd"),
                                    Unidad = reader["Unidad"] != DBNull.Value
                                        ? Convert.ToInt32(reader["Unidad"])
                                        : 1,
                                    Referencia = reader["Referencia"]?.ToString() ?? "PORTAL ALDEN WEB",
                                    CentroCostos = reader["CentroCostos"]?.ToString() ?? "AN",
                                    VIN = reader["VIN"]?.ToString() ?? vin
                                };

                                System.Diagnostics.Debug.WriteLine($"✅ [{registrosProcesados}] ENCONTRADO:");
                                System.Diagnostics.Debug.WriteLine($"   • Personal: {layoutDto.Personal}");
                                System.Diagnostics.Debug.WriteLine($"   • Comisión: {layoutDto.Comision}");
                                System.Diagnostics.Debug.WriteLine($"   • Fecha: {layoutDto.FechaActual}");
                            }
                        }
                    }

                    if (encontrado)
                    {
                        resultado.Add(layoutDto);
                    }
                    else
                    {
                        registrosNoEncontrados++;
                        System.Diagnostics.Debug.WriteLine($"❌ [{registrosProcesados}] NO ENCONTRADO en ComisionesLayout");
                        DiagnosticarRegistro(conn, vin, concepto, comisionBuscada);
                    }
                }

                System.Diagnostics.Debug.WriteLine($"");
                System.Diagnostics.Debug.WriteLine($"📊 ========== RESUMEN ==========");
                System.Diagnostics.Debug.WriteLine($"   • Registros procesados: {registrosProcesados}");
                System.Diagnostics.Debug.WriteLine($"   • Registros encontrados: {registrosEncontrados}");
                System.Diagnostics.Debug.WriteLine($"   • Registros no encontrados: {registrosNoEncontrados}");
                System.Diagnostics.Debug.WriteLine($"================================");
            }

            return resultado;
        }

        // 🔥 MÉTODO DE DIAGNÓSTICO SIMPLIFICADO
        private void DiagnosticarRegistro(SqlConnection conn, string vin, string concepto, decimal comision)
        {
            string queryDiag = @"
                SELECT TOP 5
                    VIN,
                    Concepto,
                    Comision,
                    FechaActual,
                    YEAR(FechaActual) as Anio,
                    MONTH(FechaActual) as Mes
                FROM [dbo].[ComisionesLayout]
                WHERE VIN = @VIN
                ORDER BY FechaActual DESC";

            using (SqlCommand cmdDiag = new SqlCommand(queryDiag, conn))
            {
                cmdDiag.Parameters.AddWithValue("@VIN", vin);

                using (SqlDataReader readerDiag = cmdDiag.ExecuteReader())
                {
                    if (readerDiag.HasRows)
                    {
                        System.Diagnostics.Debug.WriteLine($"   ℹ️ Registros encontrados para VIN {vin}:");

                        while (readerDiag.Read())
                        {
                            System.Diagnostics.Debug.WriteLine($"      - Concepto: {readerDiag["Concepto"]} | Comisión: {readerDiag["Comision"]} | Fecha: {readerDiag["FechaActual"]} (Año: {readerDiag["Anio"]}, Mes: {readerDiag["Mes"]})");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"   ℹ️ No existe NINGÚN registro con VIN: {vin} en ComisionesLayout");
                    }
                }
            }
        }



        // DTO para ComisionesLayout - SOLO las 7 columnas necesarias
        public class LayoutNominaDto
        {
            public string Personal { get; set; }
            public decimal Comision { get; set; }
            public string FechaActual { get; set; }
            public int Unidad { get; set; }
            public string Referencia { get; set; }
            public string CentroCostos { get; set; }
            public string VIN { get; set; }
        }






    }
}
