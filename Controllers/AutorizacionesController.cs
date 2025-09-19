using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.IO;

namespace VACASIS_ALDEN.Controllers
{
    public class AutorizacionesController : Controller
    {



        private static readonly string _connectionString = @"Data Source=10.100.10.5,1441;Initial Catalog=AL_Servi_rep;User ID=sa;Password=z6b47*ukZqmHy";

        private static readonly string _connectionStringUPDATE = @"Data Source=10.100.10.4,1429;Initial Catalog=AL_Servi;User ID=sa_read;Password=YkNDVp3*v4FNZ";


        // GET: Autorizaciones
        public ActionResult Autorizaciones()
        {
            return View();
        }



        // 🚀 Obtener registros desde la BD (con debug)
        [HttpGet]
        public JsonResult ObtenerRegistros()
        {
            var lista = new List<Dictionary<string, object>>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM [dbo].[PagosProveedoresAutorizacion]";
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var registro = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            object value = reader[i];

                            // 🚀 Debug: Log de cada columna
                            System.Diagnostics.Debug.WriteLine($"Columna: {columnName}, Valor: {value}, Tipo: {value?.GetType()?.Name ?? "NULL"}");

                            registro[columnName] = value;
                        }
                        lista.Add(registro);

                        // Solo debuggear el primer registro
                        if (lista.Count == 1)
                        {
                            System.Diagnostics.Debug.WriteLine("=== PRIMER REGISTRO ===");
                            foreach (var kvp in registro)
                            {
                                System.Diagnostics.Debug.WriteLine($"  {kvp.Key}: {kvp.Value}");
                            }
                            System.Diagnostics.Debug.WriteLine("=====================");
                        }
                    }
                }
            }

            // 🚀 Debug: Verificar qué se está enviando
            System.Diagnostics.Debug.WriteLine($"Total registros: {lista.Count}");
            if (lista.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"Columnas disponibles: {string.Join(", ", lista[0].Keys)}");
            }

            return Json(lista, JsonRequestBehavior.AllowGet);
        }











        // 🚀 Autorizar registros seleccionados
        [HttpPost]
        public JsonResult AutorizarRegistros()
        {
            try
            {
                // 1️⃣ Leer JSON crudo del request
                string body;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    body = reader.ReadToEnd();
                }

                // 2️⃣ Deserializar la lista de IDs
                var ids = JsonConvert.DeserializeObject<List<int>>(body);

                if (ids == null || ids.Count == 0)
                    return Json(new { success = false, message = "No se recibieron registros." });

                // 3️⃣ Actualizar registros en la tabla cxp
                using (var connection = new SqlConnection(_connectionStringUPDATE))
                {
                    connection.Open();

                    foreach (var id in ids)
                    {
                        string update = @"
                    UPDATE cxp
                    SET Situacion = 'AutorizaGteGral',
                        SituacionFecha = GETDATE()
                    WHERE id = @Id";

                        using (var cmd = new SqlCommand(update, connection))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }










    }
}