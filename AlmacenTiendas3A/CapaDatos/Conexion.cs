using System.Configuration;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Entrega la cadena de conexión a BD_Tiendas3A. La cadena está solo en Web.config
    /// (clave "Tiendas3A"), así se cambia de servidor sin tocar el código.
    /// </summary>
    public static class Conexion
    {
        public static string Cadena
        {
            get { return ConfigurationManager.ConnectionStrings["Tiendas3A"].ConnectionString; }
        }
    }
}
