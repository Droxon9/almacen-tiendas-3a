using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace AlmacenTiendas3A.Seguridad
{
    /// <summary>
    /// Filtro de autorización propio. Se registra como filtro global, así toda acción
    /// exige haber iniciado sesión, salvo las marcadas con [AllowAnonymous] (el login).
    /// Se puede poner además en un controlador o en una acción con Roles = "Administrador"
    /// para limitar el acceso a ese rol.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class AutorizarAttribute : FilterAttribute, IAuthorizationFilter
    {
        /// <summary>Roles permitidos separados por coma. Vacío: cualquier usuario con sesión.</summary>
        public string Roles { get; set; }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) ||
                filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                return;
            }

            var usuario = Sesion.Actual;

            if (usuario == null)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "Cuenta",
                    action = "Login",
                    returnUrl = filterContext.HttpContext.Request.RawUrl
                }));
                return;
            }

            if (!string.IsNullOrWhiteSpace(Roles))
            {
                var permitidos = Roles.Split(',').Select(r => r.Trim());
                if (!permitidos.Contains(usuario.Rol))
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                    {
                        controller = "Cuenta",
                        action = "AccesoDenegado"
                    }));
                    return;
                }
            }

            // Las páginas con sesión no se guardan en caché: al cerrar sesión, el botón
            // "atrás" del navegador no debe mostrar de nuevo datos del sistema.
            var cache = filterContext.HttpContext.Response.Cache;
            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
        }
    }
}
