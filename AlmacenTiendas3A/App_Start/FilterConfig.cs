using System.Web.Mvc;
using AlmacenTiendas3A.Seguridad;

namespace AlmacenTiendas3A
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // Toda la aplicación exige sesión iniciada, salvo las acciones con [AllowAnonymous].
            filters.Add(new AutorizarAttribute());
        }
    }
}
