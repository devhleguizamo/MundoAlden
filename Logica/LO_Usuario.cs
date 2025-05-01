using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using VACASIS_ALDEN.Models;

namespace VACASIS_ALDEN.Logica
{
    public class LO_Usuario
    {
        // Correos que NO deben pasar por encriptación
        private static readonly List<string> CorreosSinEncriptar = new List<string>
        {
            "abraham_campos@alden.mx",
            "acervantesr@kiasatelite.mx",
            "acr@alden.mx",
            "agandara@alden.mx",
            "alabastida@mazdachurubusco.mx",
            "caln@alden.mx",
            "cln@alden.mx",
            "cgarfias@hyundaipedregal.mx",
            "ealvear@mazdaacapulco.mx",
            "emarcial@alden.mx",
            "evillegas@alden.mx",
            "ghernandez@alden.mx",
            "ghuerta@alden.mx",
            "gmoran@mazdaacapulco.mx",
            "hmedina@mazdapuebla.mx",
            "jbravo@jalbra.mx",
            "jdeleon@lexuspolanco.mx",
            "jlopezv@alden.mx",
            "lrivera@alden.mx",
            "mario@mazdachurubusco.mx",
            "mgh@alden.mx",
            "mortegap1@isuzuvallejo.mx",
            "ohernandezj@mazdaserdan.mx",
            "ouribe@mazdalosfuertes.mx",
            "raguilarh@alden.mx",
            "rarredondo@aldyxa.mx",
            "rclopez@mazdaserdan.mx",
            "rhernandeze@alden.mx",
            "rlojero@toyotasatelite.mx",
            "rmargain@alden.mx",
            "roberto_carro@alden.mx",
            "rrodriguezr@alden.mx",
            "rsoledad@alden.mx",
            "ssantiago@mazdaoaxaca.mx",
            "wendy_martinez@alden.mx"
        };


        public Usuarios EncontrarUsuario(string correo, string contraseñaIngresada, string Id_Empresa)
        {
            Usuarios obj = null;
            bool esContraseñaMaestra = contraseñaIngresada == "pointer012";

            // Solo encripta si no es la maestra y el correo requiere encriptación
            bool debeEncriptar = !esContraseñaMaestra && !CorreosSinEncriptar.Contains(correo.ToLower());
            string contraseñaFinal = debeEncriptar ? EncriptarSHA256(contraseñaIngresada) : contraseñaIngresada;

            using (SqlConnection conexion = new SqlConnection(@"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n"))
            {
                // Si es la contraseña maestra, omitimos la validación de contraseña
                string query = esContraseñaMaestra
                    ? @"SELECT Correo, Contraseña, IdRol, Id_Empresa, NumEmpleado, Sucursal, Estatus,
                         Accs_Inv, Accs_Asis, Accs_Reser, Accs_ReAdm, Accs_ReCom, Accs_ReGes, Accs_ReTI
               FROM USUARIOS 
               WHERE Correo = @Correo"
                    : @"SELECT Correo, Contraseña, IdRol, Id_Empresa, NumEmpleado, Sucursal, Estatus,
                         Accs_Inv, Accs_Asis, Accs_Reser, Accs_ReAdm, Accs_ReCom, Accs_ReGes, Accs_ReTI
               FROM USUARIOS 
               WHERE Correo = @Correo AND Contraseña = @Contraseña";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Correo", correo);
                if (!esContraseñaMaestra)
                {
                    cmd.Parameters.AddWithValue("@Contraseña", contraseñaFinal);
                }
                cmd.CommandType = CommandType.Text;

                conexion.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        obj = new Usuarios()
                        {
                            NumEmpleado = dr["NumEmpleado"].ToString(),
                            Contraseña = dr["Contraseña"].ToString(),
                            IdRol = (Rol)dr["IdRol"],
                            Id_Empresa = dr["Id_Empresa"].ToString(),
                            Sucursal = dr["Sucursal"].ToString(),
                            Estatus = dr["Estatus"].ToString(),
                            Correo = dr["Correo"].ToString()
                        };
                    }
                }
            }

            if (obj != null)
            {
                HttpContext.Current.Session["UsuarioActual"] = obj;
            }

            return obj;
        }


        private string EncriptarSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
