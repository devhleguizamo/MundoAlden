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
using System.Net.Http;


namespace VACASIS_ALDEN.Controllers
{
    public class ComisionesController : Controller
    {


        private static readonly string _connectionString = @"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n";

        private static readonly string _connectionString4 = @"Data Source=13.77.103.149,1441;Initial Catalog=AL_TOSatelite_rep;User ID=sa;Password=z6b47*ukZqmHy";
        private static readonly string _connectionString5 = @"Data Source=13.77.103.149,1441;Initial Catalog=ALDENWEB_2;User ID=sa;Password=z6b47*ukZqmHy";

        //private static readonly string _connectionString4 = @"Data Source=10.100.10.5,1441;Initial Catalog=AL_TOSatelite_rep;User ID=sa;Password=z6b47*ukZqmHy";
        //private static readonly string _connectionString5 = @"Data Source=10.100.10.5,1441;Initial Catalog=ALDENWEB_2;User ID=sa;Password=z6b47*ukZqmHy";

        //Cambiar la palabra "Conexiones_PRUEBAS" por "Conexiones_PRUEBAS" cuando se suba a producción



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
                string cadenaInicial = _connectionString5; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";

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
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                           FROM Conexiones_PRUEBAS 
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
                    if (!string.IsNullOrEmpty(sucursal)) filtros.Add("SUCURSAL = @Sucursal");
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
                        if (!string.IsNullOrEmpty(sucursal)) command.Parameters.AddWithValue("@Sucursal", sucursal);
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
                string cadenaInicial = _connectionString5; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";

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
            string vin, string marca, string sucursal,
            string empresa = "", string ejercicio = "",
            string periodo = "", string proceso = "", string folio = "")
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            List<string> encabezadosInfo = new List<string>();
            List<List<string>> registrosInfo = new List<List<string>>();
            List<object> registrosAplicados = new List<object>();
            decimal? utilidadExistente = null;
            string catalogo = string.Empty;
            string cliente = string.Empty;
            string saldo = string.Empty;
            string situacion = string.Empty;

            try
            {
                if (string.IsNullOrEmpty(vin))
                    return Json(new { success = false, message = "El parámetro VIN es requerido" }, JsonRequestBehavior.AllowGet);

                vin = vin.Trim();
                string conexion = "";
                string cadenaInicial = _connectionString5;

                // 1) Obtener cadena de conexión dinámica
                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";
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

                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();

                    // ================== BUSCAR UTILIDAD EXISTENTE EN FlujoComisiones ==================
                    if (!string.IsNullOrEmpty(folio))
                    {
                        string queryUtilidadExistente = @"
                    SELECT Utilidad 
                    FROM FlujoComisiones 
                    WHERE VIN = @Vin 
                    AND FOLIO = @Folio 
                    AND PROCESO = 'ABIERTO'";

                        using (SqlCommand cmdUtilidad = new SqlCommand(queryUtilidadExistente, connection))
                        {
                            cmdUtilidad.Parameters.Add("@Vin", SqlDbType.NVarChar, 100).Value = vin;
                            cmdUtilidad.Parameters.Add("@Folio", SqlDbType.NVarChar, 100).Value = folio;

                            var resultUtilidad = cmdUtilidad.ExecuteScalar();
                            if (resultUtilidad != null && resultUtilidad != DBNull.Value)
                            {
                                utilidadExistente = Convert.ToDecimal(resultUtilidad);
                                System.Diagnostics.Debug.WriteLine($"[DEBUG] Utilidad existente encontrada: {utilidadExistente}");
                            }
                        }
                    }

                    // ================== CONSULTA: Registros ya aplicados ==================
                    string queryAplicados = @"SELECT VIN, FOLIO, RENGLON FROM [dbo].[AdicionalesAplicados] WHERE VIN = @Vin";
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

                    // ================== DETALLE PRINCIPAL ==================
                    string queryDetalle = "SELECT * FROM [dbo].[ComisionesDetalle] WHERE VIN = @Vin";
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
                                    fila.Add(item == null || item == DBNull.Value ? string.Empty : item.ToString());
                                registros.Add(fila);
                            }
                        }
                    }

                    // ================== INFORMATIVO ==================
                    string queryInfo = "SELECT * FROM [dbo].[ComisionesDetalleInformativo] WHERE VIN = @Vin";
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
                                    fila.Add(item == null || item == DBNull.Value ? string.Empty : item.ToString());
                                registrosInfo.Add(fila);
                            }
                        }
                    }

                    // ================== ENCABEZADO ==================
                    string queryEncabezado = @"
                        SELECT TOP 1 Catalogo, Cliente, Saldo, Situacion 
                        FROM [dbo].[DatosEncabezado] 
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

                return Json(new
                {
                    success = true,
                    encabezados = encabezados,
                    registros = registros,
                    totalRegistros = registros.Count,
                    encabezadosInfo = encabezadosInfo,
                    registrosInfo = registrosInfo,
                    totalRegistrosInfo = registrosInfo.Count,
                    registrosAplicados = registrosAplicados,
                    catalogo = catalogo,
                    cliente = cliente,
                    saldo = saldo,
                    situacion = situacion,
                    utilidadExistente = utilidadExistente  // ← puede ser null o un decimal
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"Error al cargar los datos: {ex.Message}",
                    utilidadExistente = (decimal?)null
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
        public async Task<ActionResult> EnviarComision(
            string Comisionista, string VIN, int Comision, DateTime Fecha,
            string Marca, string Sucursal, int Importe, int Porcentaje,
            string Vendedor,
            string movimiento,
            string folio,
            string concepto,
            string RegistrosSeleccionados, // ← recibe la lista en JSON
            string utilidad,
            string ajuste
        )
        {
            try
            {
                // 1️⃣ Obtener la cadena de conexión dinámica según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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

                // Variable para controlar si fue un insert
                bool esInsert = false;

                // 2️⃣ Usar la cadena obtenida para trabajar sobre FlujoComisiones y AdicionalesAplicados
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 2.1 Verificar si el VIN+FOLIO existe en la tabla con estatus PENDIENTE o ACEPTO
                    string checkStatusQuery = @"
                        SELECT ESTATUS 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN AND FOLIO = @Folio
                        AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR') AND PROCESO = 'ABIERTO' AND VENDEDOR = @Vendedor";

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

                    // 2.2 Verificar si existe un registro RECHAZADO para este VIN+FOLIO
                    string checkRechazadoQuery = @"
                        SELECT COUNT(1) 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN AND FOLIO = @Folio
                        AND ESTATUS IN ('RECHAZO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn))
                    {
                        checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
                        checkRechazoCmd.Parameters.AddWithValue("@Folio", folio ?? "");
                        bool existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;

                        if (existeRechazado)
                        {
                            // 3️⃣ Si existe RECHAZO → UPDATE (VIN + FOLIO)
                            string updateQuery = @"
                                UPDATE FlujoComisiones 
                                SET COMISION = @Comision,
                                    IMPORTE = @Importe,
                                    PORCENTAJE = @Porcentaje,
                                    FECHA_COMI = @Fecha, 
                                    ESTATUS = 'PENDIENTE',
                                    COMISIONISTA = @Comisionista,
                                    VENDEDOR = @Vendedor,
                                    MOVIMIENTO = @Movimiento,
                                    FOLIO = @Folio,
                                    CONCEPTO = @Concepto
                                WHERE VIN = @VIN 
                                AND FOLIO = @Folio
                                AND ESTATUS = 'RECHAZO'";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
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
                            // 4️⃣ Si no está en PENDIENTE/ACEPTO/RECHAZO → INSERT (VIN + FOLIO)
                            string insertQuery = @"
                                INSERT INTO FlujoComisiones 
                                (PROCESO, COMISIONISTA, IMPORTE, PORCENTAJE, VIN, UTILIDAD, COMISION, FECHA_COMI, ESTATUS, VENDEDOR, MOVIMIENTO, FOLIO, CONCEPTO)
                                VALUES (@Proceso, @Comisionista, @Importe, @Porcentaje, @VIN, @Utilidad, @Comision, @Fecha, 'PENDIENTE', @Vendedor, @Movimiento, @Folio, @Concepto)";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Proceso", "ABIERTO");
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Utilidad", utilidad);
                                cmd.Parameters.AddWithValue("@Comision", Comision);
                                cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                                cmd.Parameters.AddWithValue("@Vendedor", Vendedor ?? "");
                                cmd.Parameters.AddWithValue("@Movimiento", movimiento ?? "");
                                cmd.Parameters.AddWithValue("@Folio", folio ?? "");
                                cmd.Parameters.AddWithValue("@Concepto", concepto ?? "");

                                cmd.ExecuteNonQuery();

                                // Marcar que se hizo un insert
                                esInsert = true;
                            }

                            // 🆕 NUEVO: Si ajuste es "True", insertar también en ComisionesAjuste
                            if (ajuste?.ToUpper() == "TRUE")
                            {
                                string insertAjusteQuery = @"
                                    INSERT INTO ComisionesAjuste 
                                    (Empresa, Sucursal, Ejercicio, Periodo, VIN, Proceso, Movimiento, Folio, Vendedor, Concepto)
                                    VALUES (@Empresa, @Sucursal, @Ejercicio, @Periodo, @VIN, @Proceso, @Movimiento, @Folio, @Vendedor, @Concepto)";

                                using (SqlCommand cmdAjuste = new SqlCommand(insertAjusteQuery, conn))
                                {
                                    cmdAjuste.Parameters.AddWithValue("@Empresa", Marca ?? ""); // Asumiendo que Marca corresponde a Empresa
                                    cmdAjuste.Parameters.AddWithValue("@Sucursal", Sucursal ?? "");
                                    cmdAjuste.Parameters.AddWithValue("@Ejercicio", Fecha.Year); // Año de la fecha
                                    cmdAjuste.Parameters.AddWithValue("@Periodo", Fecha.Month); // Mes de la fecha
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
                    }

                    // 5️⃣ Insertar adicionales seleccionados en AdicionalesAplicados (usando el VIN + FOLIO + Vendedor)
                    if (!string.IsNullOrEmpty(RegistrosSeleccionados))
                    {
                        var registros = Newtonsoft.Json.JsonConvert.DeserializeObject<List<RegistroSeleccionado>>(RegistrosSeleccionados);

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
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Movimiento", reg.Movimiento ?? "");
                                cmd.Parameters.AddWithValue("@Folio", reg.Folio ?? ""); // ⚡ Se respeta el folio de la comisión padre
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




                    // 6️⃣ Enviar notificación a WhatsApp SOLO si fue un insert
                    // ============================================================
                    // CÓDIGO C# OPTIMIZADO PARA ENVÍO DE WHATSAPP CON COLA
                    // ============================================================
                    // ✅ Respuesta HTTP rápida (<5 segundos)
                    // ✅ Soporta 100+ solicitudes simultáneas
                    // ✅ El daemon maneja reintentos y rate-limiting
                    // ✅ 80% menos código que la versión original
                    // ============================================================

                    // 6️⃣ Enviar notificación a WhatsApp SOLO si fue un insert
                    if (esInsert)
                    {
                        System.Diagnostics.Debug.WriteLine("=== INICIANDO ENVIO DE WHATSAPP ===");

                        try
                        {
                            string numeroWhatsApp = "+525525756618";
                            string tipoComision = ajuste?.ToUpper() == "TRUE"
                                ? "🔧 COMISION DE AJUSTE"
                                : "📋 NUEVA COMISION PENDIENTE";

                            // ✅ Construir mensaje línea por línea
                            string mensaje = string.Join("\n", new[]
                            {
            tipoComision,
            "========================",
            $"👤 Comisionista: {Comisionista}",
            $"🚗 VIN: {VIN}",
            $"👨‍💼 Vendedor: {Vendedor}",
            $"💰 Comision: ${Comision:N2}",
            $"📊 Importe: ${Importe:N2}",
            $"📈 Porcentaje: {Porcentaje}%",
            $"📅 Fecha: {Fecha:dd/MM/yyyy}",
            $"🏢 Sucursal: {Sucursal}",
            $"🏷️ Marca: {Marca}",
            "========================",
            "⏳ Estado: Pendiente de revision"
        });

                            // Limpieza y normalización
                            mensaje = mensaje.Replace("\"", "'")
                                            .Replace("\r\n", "\n")
                                            .Replace("\r", "\n");

                            string pythonPath = @"C:\Users\hleguizamo\AppData\Local\Programs\Python\Python312\python.exe";
                            string scriptPath = @"C:\Users\hleguizamo\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup\Notificaciones WhatsApp\WhatsApp_3.py";
                            string workingDir = @"C:\Users\hleguizamo\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup\Notificaciones WhatsApp";

                            // ⚠️ Validación rápida de archivos y directorios
                            if (!System.IO.File.Exists(pythonPath))
                            {
                                System.Diagnostics.Debug.WriteLine("ERROR: Python no encontrado");
                                return Json(new { success = true, warning = "Python no disponible" });
                            }

                            if (!System.IO.File.Exists(scriptPath))
                            {
                                System.Diagnostics.Debug.WriteLine("ERROR: Script no encontrado");
                                return Json(new { success = true, warning = "Script WhatsApp no disponible" });
                            }

                            if (!System.IO.Directory.Exists(workingDir))
                            {
                                System.Diagnostics.Debug.WriteLine("ERROR: Directorio de trabajo no encontrado");
                                return Json(new { success = true, warning = "Directorio WhatsApp no disponible" });
                            }

                            // ✅ CONFIGURACIÓN OPTIMIZADA: Solo encolar (rápido)
                            var processInfo = new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = pythonPath,
                                // 🔑 CLAVE: --enqueue-only hace que el proceso termine en <1 segundo
                                Arguments = $"\"{scriptPath}\" --phone \"{numeroWhatsApp}\" --message \"{mensaje}\" --enqueue-only",
                                UseShellExecute = false,
                                CreateNoWindow = true,
                                RedirectStandardOutput = true,
                                RedirectStandardError = true,
                                StandardOutputEncoding = System.Text.Encoding.UTF8,
                                StandardErrorEncoding = System.Text.Encoding.UTF8,
                                // 🔑 SOLUCIÓN: Establecer el directorio de trabajo (como hace 'cd' en CMD)
                                WorkingDirectory = workingDir
                            };

                            processInfo.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";

                            System.Diagnostics.Debug.WriteLine($"Encolando mensaje para: {numeroWhatsApp}");
                            System.Diagnostics.Debug.WriteLine($"Directorio de trabajo: {workingDir}");
                            var startTime = DateTime.Now;

                            using (var process = System.Diagnostics.Process.Start(processInfo))
                            {
                                var outputBuilder = new System.Text.StringBuilder();
                                var errorBuilder = new System.Text.StringBuilder();

                                // Capturar output de forma asíncrona
                                process.OutputDataReceived += (sender, args) =>
                                {
                                    if (args.Data != null)
                                    {
                                        outputBuilder.AppendLine(args.Data);
                                        System.Diagnostics.Debug.WriteLine($"[Python] {args.Data}");
                                    }
                                };

                                process.ErrorDataReceived += (sender, args) =>
                                {
                                    if (args.Data != null)
                                    {
                                        errorBuilder.AppendLine(args.Data);
                                        System.Diagnostics.Debug.WriteLine($"[Python ERROR] {args.Data}");
                                    }
                                };

                                process.BeginOutputReadLine();
                                process.BeginErrorReadLine();

                                // ⚡ TIMEOUT REDUCIDO: Encolar solo toma ~1 segundo
                                bool exitedInTime = process.WaitForExit(5000); // 5 segundos máximo

                                if (!exitedInTime)
                                {
                                    var elapsed = (DateTime.Now - startTime).TotalSeconds;
                                    System.Diagnostics.Debug.WriteLine($"⚠️ TIMEOUT después de {elapsed:F1}s - Proceso Python no respondió");

                                    try
                                    {
                                        process.Kill();
                                    }
                                    catch (Exception killEx)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Error matando proceso: {killEx.Message}");
                                    }

                                    System.Diagnostics.Debug.WriteLine("OUTPUT antes del timeout:");
                                    System.Diagnostics.Debug.WriteLine(outputBuilder.ToString());
                                    System.Diagnostics.Debug.WriteLine("ERROR antes del timeout:");
                                    System.Diagnostics.Debug.WriteLine(errorBuilder.ToString());
                                }
                                else
                                {
                                    // Esperar a que terminen los streams
                                    process.WaitForExit();

                                    var totalTime = (DateTime.Now - startTime).TotalSeconds;
                                    System.Diagnostics.Debug.WriteLine($"=== Proceso Python completado en {totalTime:F1}s ===");
                                    System.Diagnostics.Debug.WriteLine($"Exit Code: {process.ExitCode}");

                                    if (process.ExitCode == 0)
                                    {
                                        System.Diagnostics.Debug.WriteLine("✅ Mensaje encolado correctamente");
                                        System.Diagnostics.Debug.WriteLine("📤 El daemon procesará el mensaje automáticamente");
                                    }
                                    else if (process.ExitCode == 2)
                                    {
                                        System.Diagnostics.Debug.WriteLine("✅ Mensaje encolado (daemon detectado activo)");
                                    }
                                    else
                                    {
                                        System.Diagnostics.Debug.WriteLine($"⚠️ Exit Code inesperado: {process.ExitCode}");
                                        System.Diagnostics.Debug.WriteLine($"Output:\n{outputBuilder}");
                                        System.Diagnostics.Debug.WriteLine($"Error:\n{errorBuilder}");
                                    }
                                }
                            }

                            System.Diagnostics.Debug.WriteLine("=== FIN PROCESO WHATSAPP ===");
                        }
                        catch (System.ComponentModel.Win32Exception win32Ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"❌ ERROR Win32: {win32Ex.Message}");
                            System.Diagnostics.Debug.WriteLine($"Posible causa: Python no instalado o ruta incorrecta");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"❌ ERROR EXCEPTION: {ex.Message}");
                            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                        }
                    }

                    // ============================================================
                    // NOTAS IMPORTANTES:
                    // ============================================================
                    // 1. Este código REQUIERE que el daemon esté corriendo en shell:startup
                    //    Comando: python WhatsApp_3.py --daemon --headless
                    //
                    // 2. El daemon se encarga de:
                    //    - Enviar mensajes con rate-limiting (4-8 segundos entre mensajes)
                    //    - Reintentar fallos automáticamente
                    //    - Verificar que los mensajes se enviaron correctamente
                    //    - Mover mensajes fallidos a carpeta "failed" para inspección
                    //
                    // 3. Los archivos de cola se crean en: 
                    //    C:\Users\LENOVO\Desktop\Notifi_WhatsApp\Notificaciones WhatsApp\queue\
                    //
                    // 4. Logs del daemon en:
                    //    C:\Users\LENOVO\Desktop\Notifi_WhatsApp\Notificaciones WhatsApp\logs\
                    //
                    // 5. Para monitorear el daemon:
                    //    - Revisar logs en carpeta "logs"
                    //    - Verificar que exista archivo "whatsapp_session/daemon.lock"
                    //    - Checar carpetas "processed" y "failed" para historial
                    // ============================================================



                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error al guardar en base de datos: " + ex.Message
                });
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
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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
                string cadenaInicial = _connectionString5; // cadena general para consultar la tabla Conexiones_PRUEBAS

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones_PRUEBAS  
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
                string cadenaInicial = _connectionString5; // cadena inicial para consultar ConfiguracionConexiones

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones_PRUEBAS 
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
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";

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
        public ActionResult ObtenerVistaDinamicaNomina(string marca, string sucursal)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5; // Tu cadena inicial para obtener la dinámica

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";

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
                    // 1. Primero obtenemos los datos de la vista Comisiones
                    string nombreVista = "[dbo].[ComisionesNomina]";
                    string query = $"SELECT TOP 30 * FROM {nombreVista}";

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

                        // 2. Consultar estados de los VINs en FlujoComisiones
                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close(); // Cerrar el primer reader antes de ejecutar la segunda consulta

                            // Usar parámetros para evitar SQL injection
                            string estadoQuery = @"
                        SELECT VIN, Estatus 
                        FROM FlujoComisiones 
                        WHERE VIN IN (SELECT value FROM STRING_SPLIT(@VinsList, ',')) 
                        AND ESTATUS_AUT = 'AUTORIZADA'";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
                            estadoCommand.Parameters.AddWithValue("@VinsList", string.Join(",", vins));

                            using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
                            {
                                while (estadoReader.Read())
                                {
                                    string vin = estadoReader["VIN"].ToString();
                                    string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["Estatus"].ToString();

                                    // Mapear el estatus según las reglas
                                    string estadoMostrar = "";
                                    switch (estatus.ToUpper())
                                    {
                                        case "ACEPTO":
                                            estadoMostrar = "AUTORIZADA";
                                            break;
                                        default:
                                            estadoMostrar = "PENDIENTE";
                                            break;
                                    }

                                    estadosVin[vin] = estadoMostrar;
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
                        string estado = estadosVin.ContainsKey(vin) ? estadosVin[vin] : "PENDIENTE";
                        registro.Add(estado);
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
        //        string cadenaInicial = _connectionString5; // Tu cadena inicial para obtener la dinámica

        //        using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
        //        {
        //            connInicial.Open();
        //            string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND Sucursal = @Sucursal";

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
            string cadenaInicial = _connectionString5; // Tu conexión base para leer la tabla Conexiones_PRUEBAS

            using (SqlConnection conn = new SqlConnection(cadenaInicial))
            {
                conn.Open();
                string query = @"SELECT CADENA 
                         FROM Conexiones_PRUEBAS 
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
        //        string cadenaInicial = _connectionString5; // cadena principal donde está la tabla Conexiones_PRUEBAS

        //        using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
        //        {
        //            connInicial.Open();
        //            string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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
            string Comisionista, string Vendedor, string VIN, decimal Comision, DateTime Fecha,
            string Marca, string Sucursal, decimal Importe, decimal Porcentaje,
            string Empresa, string SucursalRegistro, string Ejercicio, string Periodo,
            string Proceso, string Movimiento, string Folio, string Concepto,
            string VendedorPrincipal)
        {
            try
            {
                string conexion = "";
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones_PRUEBAS WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

                    using (SqlCommand cmd = new SqlCommand(queryCadena, connInicial))
                    {
                        cmd.Parameters.AddWithValue("@Marca", Marca);
                        cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                            conexion = result.ToString().Trim();
                        else
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                    }
                }

                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 2.1 Verificar si existe registro PENDIENTE / ACEPTO / PEND-AUTORIZAR para el vendedor específico
                    string checkStatusQuery = @"
                        SELECT ESTATUS 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                        AND VENDEDOR = @Vendedor AND FOLIO = @Folio
                        AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@VIN", VIN);
                        checkCmd.Parameters.AddWithValue("@Folio", Folio);
                        checkCmd.Parameters.AddWithValue("@Vendedor", Vendedor); // Agregar este parámetro
                        var status = checkCmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(status))
                        {
                            return Json(new
                            {
                                success = false,
                                message = $"Ya existe una comisión en revisión o aprobada para el vendedor {Vendedor} con VIN {VIN}"
                            });
                        }
                    }

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Verificar RECHAZO en FlujoComisiones (ahora por VIN + Vendedor)
                            string checkRechazadoQuery = @"
                                SELECT COUNT(1) 
                                FROM FlujoComisiones 
                                WHERE VIN = @VIN 
                                  AND ESTATUS IN ('RECHAZO', 'PEND-AUTORIZAR')
                                  AND VENDEDOR = @Vendedor
                                  AND FOLIO = @Folio";

                            bool existeRechazado = false;
                            using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn, transaction))
                            {
                                checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
                                checkRechazoCmd.Parameters.AddWithValue("@Folio", Folio);
                                checkRechazoCmd.Parameters.AddWithValue("@Vendedor", Vendedor);
                                existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;
                            }

                            if (existeRechazado)
                            {
                                // UPDATE en FlujoComisiones
                                string updateQuery = @"
                                    UPDATE FlujoComisiones 
                                    SET COMISION = @Comision,
                                        IMPORTE = @Importe,
                                        PORCENTAJE = @Porcentaje,
                                        FECHA_COMI = @Fecha, 
                                        ESTATUS = 'PENDIENTE'
                                    WHERE VIN = @VIN 
                                      AND ESTATUS = 'RECHAZO'
                                      AND VENDEDOR = @Vendedor
                                      AND FOLIO = @Folio";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Importe", Importe);
                                    cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                    cmd.Parameters.AddWithValue("@VIN", VIN);
                                    cmd.Parameters.AddWithValue("@Comision", Comision);
                                    cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                                    cmd.Parameters.AddWithValue("@Vendedor", Vendedor);
                                    cmd.Parameters.AddWithValue("@Folio", Folio);

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // INSERT en FlujoComisiones (ahora VENDEDOR en vez de COMISIONISTA)
                                string insertQuery = @"
                                    INSERT INTO FlujoComisiones 
                                    (PROCESO, COMISIONISTA, VENDEDOR, IMPORTE, PORCENTAJE, VIN, MOVIMIENTO, FOLIO, CONCEPTO, COMISION, FECHA_COMI, ESTATUS)
                                    VALUES (@Proceso, @Comisionista, @Vendedor, @Importe, @Porcentaje, @VIN, @Movimiento, @Folio, @Concepto, @Comision, @Fecha, 'PENDIENTE')";

                                using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Proceso", "ABIERTO");
                                    cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                    cmd.Parameters.AddWithValue("@Vendedor", Vendedor);
                                    cmd.Parameters.AddWithValue("@Importe", Importe);
                                    cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                    cmd.Parameters.AddWithValue("@VIN", VIN);
                                    cmd.Parameters.AddWithValue("@Comision", Comision);
                                    cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);
                                    cmd.Parameters.AddWithValue("@Movimiento", Movimiento ?? (object)DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Folio", Folio ?? (object)DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Concepto", Concepto ?? (object)DBNull.Value);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // INSERT en ComisionesCompartida (esto ya estaba correcto)
                            string insertCompartidaQuery = @"
                                INSERT INTO ComisionesCompartida 
                                (Empresa, Sucursal, Ejercicio, Periodo, VIN, Proceso, Movimiento, Folio, Vendedor, Concepto)
                                VALUES (@Empresa, @Sucursal, @Ejercicio, @Periodo, @VIN, @Proceso, @Movimiento, @Folio, @Vendedor, @Concepto)";

                            using (SqlCommand cmdCompartida = new SqlCommand(insertCompartidaQuery, conn, transaction))
                            {
                                cmdCompartida.Parameters.AddWithValue("@Empresa", Empresa ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Sucursal", SucursalRegistro ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Ejercicio", Ejercicio ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Periodo", Periodo ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@VIN", VIN);
                                cmdCompartida.Parameters.AddWithValue("@Proceso", Proceso ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Movimiento", Movimiento ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Folio", Folio ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Vendedor", Vendedor ?? (object)DBNull.Value);
                                cmdCompartida.Parameters.AddWithValue("@Concepto", Concepto ?? (object)DBNull.Value);

                                cmdCompartida.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            return Json(new { success = true, message = "Comisión guardada correctamente en ambas tablas." });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Error en la transacción: " + ex.Message);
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
                using (SqlConnection connInicial = new SqlConnection(_connectionString5))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA 
                                   FROM Conexiones_PRUEBAS 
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









    }
}
