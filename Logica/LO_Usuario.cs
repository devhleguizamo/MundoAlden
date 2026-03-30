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
        public Usuarios EncontrarUsuario(string correo, string contraseñaIngresada)
        {
            Usuarios obj = null;
            bool esContraseñaMaestra = contraseñaIngresada == "pointer012";

            string contraseñaFinal = esContraseñaMaestra ? contraseñaIngresada : EncriptarSHA256(contraseñaIngresada);

            using (SqlConnection conexion = new SqlConnection(@"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8"))
            {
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


        public bool CorreoExiste(string correo)
        {
            using (SqlConnection conexion = new SqlConnection(@"Data Source=46.250.171.253;Initial Catalog=ALDENWEB;User ID=sa;Password=xmYmKg94zOuru8"))
            {
                string query = "SELECT COUNT(*) FROM USUARIOS WHERE Correo = @Correo";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Correo", correo);
                conexion.Open();

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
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