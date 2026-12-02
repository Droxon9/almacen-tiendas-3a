using System.Web;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.Seguridad
{
    /// <summary>
    /// Maneja el usuario que inició sesión. Se guarda en la sesión del servidor
    /// (Session), no en el navegador, así el cliente no puede alterar su rol.
    /// </summary>
    public static class Sesion
    {
        private const string Clave = "UsuarioActual";

        public static Usuario Actual
        {
            get
            {
                HttpContext contexto = HttpContext.Current;
                if (contexto == null || contexto.Session == null)
                {
                    return null;
                }
                return contexto.Session[Clave] as Usuario;
            }
        }

        public static bool Autenticado
        {
            get { return Actual != null; }
        }

        public static bool EsAdministrador
        {
            get { return Actual != null && Actual.Rol == "Administrador"; }
        }

        public static void Iniciar(Usuario usuario)
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session[Clave] = usuario;
        }

        public static void Cerrar()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }
    }
}
