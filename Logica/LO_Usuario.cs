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
        public Usuarios EncontrarUsuario(string NumEmpleado, string Contraseña, string Id_Empresa)
        {
            Usuarios obj = null; // Inicializar como null

            using (SqlConnection conexion = new SqlConnection(@"Data Source=189.203.198.23;Initial Catalog=ALDENWEB;User ID=sa;Password=@ld3n"


                ))
            {
                // Encriptar la contraseña
                string contraseñaEncriptada = EncriptarSHA256(Contraseña);

                // Imprimir la contraseña encriptada en la respuesta HTTP
                HttpContext.Current.Response.Write("Contraseña Encriptada: " + contraseñaEncriptada + "<br/>");

                string query = "SELECT Correo, Contraseña, IdRol, Id_Empresa, NumEmpleado, Sucursal, Estatus, Accs_Inv, Accs_Asis, Accs_Reser, Accs_ReAdm, Accs_ReCom, Accs_ReGes, Accs_ReTI FROM USUARIOS WHERE Correo = @Correo AND Contraseña = @Contraseña";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Correo", NumEmpleado);
                cmd.Parameters.AddWithValue("@Contraseña", contraseñaEncriptada);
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
                // Guardar el usuario en la sesión actual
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
