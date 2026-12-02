using System.Data.SqlClient;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Convierte los errores de SQL Server en mensajes para el usuario.
    /// Números: 2627 y 2601 = valor duplicado (UNIQUE); 547 = clave foránea o CHECK;
    /// 50000 = error lanzado con RAISERROR dentro de un procedimiento (el texto ya
    /// está escrito para el usuario).
    /// </summary>
    public static class MensajesSql
    {
        public static string Traducir(SqlException ex, string mensajeDuplicado)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    return mensajeDuplicado;
                case 547:
                    return "Los datos no cumplen las restricciones de la base de datos. Revíselos e intente de nuevo.";
                case 50000:
                    return ex.Message;
                default:
                    return "No se pudo completar la operación. Intente nuevamente.";
            }
        }

        public const string ErrorGeneral = "No se pudo completar la operación. Intente nuevamente.";
    }
}
