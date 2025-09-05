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
        private static readonly string _connectionString4 = @"Data Source=13.77.103.149,1441;Initial Catalog=AL_TOSatelite_rep;User ID=sa;Password=z6b47*ukZqmHy";
        private static readonly string _connectionString5 = @"Data Source=13.77.103.149,1441;Initial Catalog=ALDENWEB_2;User ID=sa;Password=z6b47*ukZqmHy";

        private static readonly string _connectionString2_Prueba = @"Data Source=20.122.118.113,1433;User ID=sa_web;Password=fV5YtXnEi*hP;Initial Catalog=ALDENWEB;MultipleActiveResultSets=True;TrustServerCertificate=True;";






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
        public ActionResult Comisionista_dtll(string nombre, string marca, string sucursal, string correo)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Marca = marca;
            ViewBag.Sucursal = sucursal;
            ViewBag.Correo = correo;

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









        [HttpPost]
        public ActionResult ObtenerVistaDinamica(string marca, string sucursal)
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

                // 2️ Usamos la nueva cadena de conexión para toda la lógica que ya tenías
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    string nombreVista = "[dbo].[Comisiones2]";
                    string query = $"SELECT * FROM {nombreVista} ORDER BY PERIODO DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int vinIndex = -1;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                            if (reader.GetName(i).ToUpper() == "VIN")
                                vinIndex = i;
                        }

                        List<string> vins = new List<string>();
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());

                            registros.Add(fila);

                            if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
                                vins.Add(fila[vinIndex]);
                        }

                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close();
                            string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
                            string estadoQuery = $"SELECT VIN, Estatus FROM FlujoComisiones WHERE VIN IN ({vinsList})";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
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
                                        case "PENDIENTE":
                                            estadoMostrar = "ENVIADA";
                                            break;
                                        case "RECHAZO":
                                            estadoMostrar = "REVALIDAR";
                                            break;
                                        case "ACEPTO":
                                            estadoMostrar = "EN VALIDACION";
                                            break;
                                        case "PEND-AUTORIZAR":
                                            estadoMostrar = "EN VALIDACION";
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

                // Agregar la columna Estatus
                encabezados.Add("Estatus");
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









        [HttpPost]
        public ActionResult ObtenerVistaAutorizador()
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString4))
                {
                    // 1. Obtener datos de la vista Comisiones2
                    string nombreVista = "[dbo].[Comisiones2]";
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

                        // 2. Consultar estados en FlujoComisiones
                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close();

                            string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
                            string estadoQuery = $@"
                        SELECT VIN, ESTATUS, ESTATUS_AUT 
                        FROM FlujoComisiones 
                        WHERE VIN IN ({vinsList})";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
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
        public ActionResult ObtenerVistaDetalle(string vin, string marca, string sucursal)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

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

                string catalogo = string.Empty;
                string cliente = string.Empty;

                // 1️⃣ Primero obtenemos la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5; // Tu cadena inicial para obtener la dinámica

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

                // 2️⃣ Con la cadena obtenida abrimos la conexión real
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    connection.Open();

                    // ================== Consulta de detalle ==================
                    string nombreVista = "[dbo].[ComisionesDetalle]";
                    string queryDetalle = $"SELECT * FROM {nombreVista} WHERE VIN = @Vin";

                    using (SqlCommand command = new SqlCommand(queryDetalle, connection))
                    {
                        command.Parameters.AddWithValue("@Vin", vin);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                                encabezados.Add(reader.GetName(i));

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

                    // ================== Consulta de encabezado ==================
                    string queryEncabezado = @"SELECT TOP 1 Catalogo, Cliente 
                                       FROM [dbo].[DatosEncabezado] 
                                       WHERE Servicioserie = @Vin";

                    using (SqlCommand cmdEncabezado = new SqlCommand(queryEncabezado, connection))
                    {
                        cmdEncabezado.Parameters.AddWithValue("@Vin", vin);

                        using (SqlDataReader readerEnc = cmdEncabezado.ExecuteReader())
                        {
                            if (readerEnc.Read())
                            {
                                catalogo = readerEnc["Catalogo"]?.ToString() ?? "";
                                cliente = readerEnc["Cliente"]?.ToString() ?? "";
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
                    catalogo = catalogo,
                    cliente = cliente
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");

                return Json(new
                {
                    success = false,
                    message = $"Error al cargar los datos: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }








        [HttpPost]
        public ActionResult EnviarComision(string Comisionista, string VIN, int Comision, DateTime Fecha, string Marca, string Sucursal, int Importe, int Porcentaje)
        {
            try
            {
                // 1️⃣ Obtener la cadena de conexión dinámica según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5;

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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

                // 2️ Usar la cadena obtenida para trabajar sobre FlujoComisiones
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 2.1 Verificar si el VIN existe en la tabla con estatus PENDIENTE o ACEPTO
                    string checkStatusQuery = @"
                        SELECT ESTATUS 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                        AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@VIN", VIN);
                        var status = checkCmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(status))
                        {
                            return Json(new
                            {
                                success = false,
                                message = "Ya existe una comisión en revisión o aprobada para este VIN"
                            });
                        }
                    }

                    // 2.2 Verificar si existe un registro RECHAZADO para este VIN
                    string checkRechazadoQuery = @"
                        SELECT COUNT(1) 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                        AND ESTATUS IN ('RECHAZO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn))
                    {
                        checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
                        bool existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;

                        if (existeRechazado)
                        {
                            // 3️⃣ Si existe RECHAZO → UPDATE
                            string updateQuery = @"
                                UPDATE FlujoComisiones 
                                SET COMISION = @Comision,
                                    IMPORTE = @Importe,
                                    PORCENTAJE = @Porcentaje,
                                    FECHA_COMI = @Fecha, 
                                    ESTATUS = 'PENDIENTE',
                                    COMISIONISTA = @Comisionista
                                WHERE VIN = @VIN 
                                AND ESTATUS = 'RECHAZO'";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Comision", Comision);
                                cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // 4️⃣ Si no está en PENDIENTE/ACEPTO/RECHAZO → INSERT
                            string insertQuery = @"
                                INSERT INTO FlujoComisiones 
                                (COMISIONISTA, IMPORTE, PORCENTAJE, VIN, COMISION, FECHA_COMI, ESTATUS)
                                VALUES (@Comisionista, @Importe, @Porcentaje, @VIN, @Comision, @Fecha, 'PENDIENTE')";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Comision", Comision);
                                cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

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
        public ActionResult ObtenerVistaVendedor(string nombre, string marca, string sucursal)
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();

            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5; // cadena inicial para consultar ConfiguracionConexiones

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
                            throw new Exception("No se encontró cadena de conexión para la marca/sucursal indicada.");
                        }
                    }
                }

                // 2️⃣ Usar la cadena de conexión obtenida
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    string nombreVista = "[dbo].[Comisiones2]";

                    string query = $@"
                SELECT TOP 30 c.*, 
                       ISNULL(f.ESTATUS, '') AS ESTATUS
                FROM {nombreVista} c
                LEFT JOIN FlujoComisiones f 
                    ON c.VIN COLLATE Latin1_General_CI_AS = f.VIN COLLATE Latin1_General_CI_AS
                WHERE c.Vendedor = @Nombre";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Nombre", nombre);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Obtener nombres de columnas (incluye ESTATUS)
                        for (int i = 0; i < reader.FieldCount; i++)
                            encabezados.Add(reader.GetName(i));

                        // Obtener datos de filas
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());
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
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");

                return Json(new
                {
                    success = false,
                    message = "Error al cargar los datos de la vista"
                }, JsonRequestBehavior.AllowGet);
            }
        }










        [HttpGet]
        public JsonResult ComisionPorVIN(string vin, string marca, string sucursal)
        {
            decimal? comision = null;
            string estatus = null;
            string estatusAut = null;

            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5; // cadena general para consultar la tabla Conexiones

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones  WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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
                             WHERE VIN = @vin";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);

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
        public JsonResult ActualizarComision(string vin, DateTime fecha, string estatus, string marca, string sucursal)
        {
            try
            {
                // 1️⃣ Obtener la cadena de conexión según marca y sucursal
                string conexionString = "";
                string cadenaInicial = _connectionString5; // cadena inicial para consultar ConfiguracionConexiones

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

                    // Obtener el nombre del vendedor desde Comisiones2
                    string vendedor = null;
                    string consultaVendedor = "SELECT Vendedor FROM Comisiones2 WHERE VIN = @vin";
                    using (var cmd = new SqlCommand(consultaVendedor, conexion))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);
                        var resultado = cmd.ExecuteScalar();
                        vendedor = resultado != null ? resultado.ToString() : null;
                    }

                    if (string.IsNullOrEmpty(vendedor))
                    {
                        return Json(new { success = false, message = "Vendedor no encontrado para el VIN proporcionado." });
                    }

                    // Actualizar FlujoComisiones
                    string updateQuery = @"
                    UPDATE FlujoComisiones SET VENDEDOR = @vendedor, ESTATUS = @estatus, 
                            FECHA_VEND = @fecha WHERE VIN = @vin";

                    using (var cmd = new SqlCommand(updateQuery, conexion))
                    {
                        cmd.Parameters.AddWithValue("@vendedor", vendedor);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@vin", vin);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                            return Json(new { success = true, message = "Actualización realizada con éxito." });
                        else
                            return Json(new { success = false, message = "No se encontró el VIN en FlujoComisiones para actualizar." });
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
                                        string marca, string sucursal)
        {
            try
            {
                // ================== 1. Obtener la cadena dinámica ==================
                string conexion = "";
                string cadenaInicial = _connectionString5; // cadena maestra de configuración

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

                    // 2.1. Obtener el nombre del vendedor desde la vista Comisiones2
                    string vendedor = null;
                    var consultaVendedor = "SELECT Vendedor FROM Comisiones2 WHERE VIN = @vin";
                    using (var cmd = new SqlCommand(consultaVendedor, conn))
                    {
                        cmd.Parameters.AddWithValue("@vin", vin);
                        var resultado = cmd.ExecuteScalar();
                        vendedor = resultado != null ? resultado.ToString() : null;
                    }

                    if (string.IsNullOrEmpty(vendedor))
                    {
                        return Json(new { success = false, message = "Vendedor no encontrado para el VIN proporcionado." });
                    }

                    // 2.2. Actualizar la tabla FlujoComisiones
                    var updateQuery = @"UPDATE FlujoComisiones 
                                SET VENDEDOR = @vendedor, 
                                    ESTATUS = @estatus, 
                                    FECHA_VEND = @fecha, 
                                    AUTORIZADOR = @autorizador, 
                                    ESTATUS_AUT = @estatusAut,
                                    FECHA_AUT = @fechaAut
                                WHERE VIN = @vin";

                    using (var cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@vendedor", vendedor);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.Parameters.AddWithValue("@autorizador", autorizador);
                        cmd.Parameters.AddWithValue("@estatusAut", estatusAut);
                        cmd.Parameters.AddWithValue("@fechaAut", fechaAut);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return Json(new { success = true, message = "Actualización realizada con éxito." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No se encontró el VIN en FlujoComisiones para actualizar." });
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
        public ActionResult ObtenerVistaDinamicaAutorizador(string marca, string sucursal)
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

                // 2️⃣ Usamos la nueva cadena de conexión para toda la lógica que ya tenías
                using (SqlConnection connection = new SqlConnection(conexion))
                {
                    string nombreVista = "[dbo].[Comisiones2]";
                    string query = $"SELECT TOP 30 * FROM {nombreVista}";

                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int vinIndex = -1;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            encabezados.Add(reader.GetName(i));
                            if (reader.GetName(i).ToUpper() == "VIN")
                                vinIndex = i;
                        }

                        List<string> vins = new List<string>();
                        while (reader.Read())
                        {
                            List<string> fila = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                fila.Add(reader.IsDBNull(i) ? string.Empty : reader[i].ToString());

                            registros.Add(fila);

                            if (vinIndex != -1 && !string.IsNullOrEmpty(fila[vinIndex]))
                                vins.Add(fila[vinIndex]);
                        }

                        if (vins.Any() && vinIndex != -1)
                        {
                            reader.Close();
                            string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
                            string estadoQuery = $"SELECT VIN, ESTATUS_AUT FROM FlujoComisiones WHERE VIN IN ({vinsList})";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
                            using (SqlDataReader estadoReader = estadoCommand.ExecuteReader())
                            {
                                while (estadoReader.Read())
                                {
                                    string vin = estadoReader["VIN"].ToString();
                                    string estatus = estadoReader.IsDBNull(1) ? "" : estadoReader["ESTATUS_AUT"].ToString();

                                    // Mapear el estatus según las reglas
                                    string estadoMostrar = "";
                                    switch (estatus.ToUpper())
                                    {
                                        case "AUTORIZADA":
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

                // Agregar la columna Estatus
                encabezados.Add("Estatus");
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










        [HttpPost]
        public ActionResult ObtenerVistaDinamicaNomina()
        {
            List<string> encabezados = new List<string>();
            List<List<string>> registros = new List<List<string>>();
            Dictionary<string, string> estadosVin = new Dictionary<string, string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString4))
                {
                    // 1. Primero obtenemos los datos de la vista Comisiones2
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

                            string vinsList = string.Join(",", vins.Select(v => $"'{v.Replace("'", "''")}'"));
                            string estadoQuery = $"SELECT VIN, Estatus FROM FlujoComisiones WHERE VIN IN ({vinsList}) AND ESTATUS_AUT = 'AUTORIZADA'";

                            SqlCommand estadoCommand = new SqlCommand(estadoQuery, connection);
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
                int vinColumnIndex = encabezados.IndexOf("VIN"); // Asumiendo que la columna se llama exactamente "VIN"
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
















        private string ObtenerCadenaConexion(string marca, string sucursal)
        {
            string cadenaConexion = "";
            string cadenaInicial = _connectionString5; // Tu conexión base para leer la tabla Conexiones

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
                    var query = @"SELECT Vendedor FROM [dbo].[Comisiones2] WHERE VIN = @VIN";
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






        [HttpPost]
        public ActionResult GuardarDistribucion(string Comisionista, string VIN, decimal Comision, DateTime Fecha,
                                            string Marca, string Sucursal, decimal Importe, decimal Porcentaje)
        {
            try
            {
                // 1️⃣ Obtener la cadena de conexión dinámica según marca y sucursal
                string conexion = "";
                string cadenaInicial = _connectionString5; // cadena principal donde está la tabla Conexiones

                using (SqlConnection connInicial = new SqlConnection(cadenaInicial))
                {
                    connInicial.Open();
                    string queryCadena = @"SELECT CADENA FROM Conexiones WHERE MARCA = @Marca AND SUCURSAL = @Sucursal";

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

                // 2️⃣ Usar la cadena obtenida para trabajar sobre FlujoComisiones
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    // 2.1 Verificar si existe registro PENDIENTE / ACEPTO / PEND-AUTORIZAR
                    string checkStatusQuery = @"
                        SELECT ESTATUS 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                        AND ESTATUS IN ('PENDIENTE', 'ACEPTO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@VIN", VIN);
                        var status = checkCmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(status))
                        {
                            return Json(new
                            {
                                success = false,
                                message = $"Ya existe una comisión en revisión o aprobada para el VIN {VIN}"
                            });
                        }
                    }

                    // 2.2 Verificar si existe un registro RECHAZO
                    string checkRechazadoQuery = @"
                        SELECT COUNT(1) 
                        FROM FlujoComisiones 
                        WHERE VIN = @VIN 
                        AND ESTATUS IN ('RECHAZO', 'PEND-AUTORIZAR')";

                    using (SqlCommand checkRechazoCmd = new SqlCommand(checkRechazadoQuery, conn))
                    {
                        checkRechazoCmd.Parameters.AddWithValue("@VIN", VIN);
                        bool existeRechazado = (int)checkRechazoCmd.ExecuteScalar() > 0;

                        if (existeRechazado)
                        {
                            // 3️⃣ Si existe RECHAZO → UPDATE
                            string updateQuery = @"
                                UPDATE FlujoComisiones 
                                SET COMISION = @Comision,
                                    IMPORTE = @Importe,
                                    PORCENTAJE = @Porcentaje,
                                    FECHA_COMI = @Fecha, 
                                    ESTATUS = 'PENDIENTE',
                                    COMISIONISTA = @Comisionista
                                WHERE VIN = @VIN 
                                AND ESTATUS = 'RECHAZO'";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Comision", Comision);
                                cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // 4️⃣ Si no está en PENDIENTE/ACEPTO/RECHAZO → INSERT
                            string insertQuery = @"
                        INSERT INTO FlujoComisiones 
                        (COMISIONISTA, IMPORTE, PORCENTAJE, VIN, COMISION, FECHA_COMI, ESTATUS)
                        VALUES (@Comisionista, @Importe, @Porcentaje, @VIN, @Comision, @Fecha, 'PENDIENTE')";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Comisionista", Comisionista);
                                cmd.Parameters.AddWithValue("@Importe", Importe);
                                cmd.Parameters.AddWithValue("@Porcentaje", Porcentaje);
                                cmd.Parameters.AddWithValue("@VIN", VIN);
                                cmd.Parameters.AddWithValue("@Comision", Comision);
                                cmd.Parameters.AddWithValue("@Fecha", Fecha.Date);

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    return Json(new { success = true, message = "Comisión guardada correctamente." });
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








    }
}
