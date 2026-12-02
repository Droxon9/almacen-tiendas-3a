using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Entrega a la pantalla principal los indicadores del almacén.
    /// </summary>
    public class ResumenNegocio
    {
        private readonly ResumenDAO datos = new ResumenDAO();

        public ResumenInicio Obtener()
        {
            return datos.Obtener();
        }
    }
}
