using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Acceso a datos de la tabla Usuario con ADO.NET (escenario conectado:
    /// SqlConnection, SqlCommand y SqlDataReader) y el procedimiento sp_Login.
    /// </summary>
    public class UsuarioDAO
    {
        /// <summary>
        /// Valida el usuario y la contraseña. Devuelve el usuario si existe o null si no.
        /// </summary>
        public Usuario Validar(string nomUsuario, string password)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_Login", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nomUsuario", nomUsuario);
                cmd.Parameters.AddWithValue("@password", password);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Usuario
                        {
                            IdUsuario = (int)dr["idUsuario"],
                            NomUsuario = dr["nomUsuario"].ToString(),
                            Rol = dr["rol"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Cambia la contraseña con sp_CambiarClave. Si la actual no coincide, el
        /// procedimiento lanza un error (RAISERROR) que llega como SqlException.
        /// </summary>
        public void CambiarClave(int idUsuario, string claveActual, string claveNueva)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_CambiarClave", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@claveActual", claveActual);
                cmd.Parameters.AddWithValue("@claveNueva", claveNueva);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
