using System;
using System.Data.SqlClient;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reglas de negocio de los usuarios. La capa de presentación solo habla con esta
    /// clase; esta clase es la única que llama a la capa de datos.
    /// </summary>
    public class UsuarioNegocio
    {
        private readonly UsuarioDAO datos = new UsuarioDAO();

        /// <summary>
        /// Valida el acceso. Devuelve null si faltan datos o si las credenciales no coinciden.
        /// </summary>
        public Usuario Validar(string nomUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nomUsuario) || string.IsNullOrEmpty(password))
            {
                return null;
            }
            return datos.Validar(nomUsuario.Trim(), password);
        }

        /// <summary>
        /// Cambia la contraseña. Devuelve null si se cambió, o el mensaje para el usuario si no.
        /// </summary>
        public string CambiarClave(int idUsuario, string claveActual, string claveNueva)
        {
            if (string.IsNullOrEmpty(claveActual) || string.IsNullOrEmpty(claveNueva))
            {
                return "Complete la contraseña actual y la nueva.";
            }
            if (claveNueva.Length < 6 || claveNueva.Length > 50)
            {
                return "La contraseña nueva debe tener entre 6 y 50 caracteres.";
            }
            if (claveNueva == claveActual)
            {
                return "La contraseña nueva debe ser distinta de la actual.";
            }

            try
            {
                datos.CambiarClave(idUsuario, claveActual, claveNueva);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, MensajesSql.ErrorGeneral);
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }
    }
}
