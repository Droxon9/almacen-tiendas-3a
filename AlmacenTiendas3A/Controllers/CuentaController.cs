using System;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;
using AlmacenTiendas3A.Models;
using AlmacenTiendas3A.Seguridad;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Inicio y cierre de sesión.
    /// </summary>
    public class CuentaController : Controller
    {
        private readonly UsuarioNegocio negocio = new UsuarioNegocio();

        // GET: /Cuenta/Login  (muestra el formulario vacío)
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (Sesion.Autenticado)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Cuenta/Login  (recibe los datos, valida y abre la sesión)
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel modelo, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(modelo);
            }

            Usuario usuario;
            try
            {
                usuario = negocio.Validar(modelo.NomUsuario, modelo.Password);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No se pudo conectar con la base de datos. Intente nuevamente.");
                ViewBag.ReturnUrl = returnUrl;
                return View(modelo);
            }

            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                ViewBag.ReturnUrl = returnUrl;
                return View(modelo);
            }

            Sesion.Iniciar(usuario);

            // Solo se vuelve a direcciones del propio sitio (evita redirecciones a otros dominios).
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // POST: /Cuenta/Salir  (cierra la sesión; es POST para que otro sitio no pueda cerrarla)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            Sesion.Cerrar();
            return RedirectToAction("Login");
        }

        // GET: /Cuenta/CambiarClave  (utilitario: formulario vacío)
        [HttpGet]
        public ActionResult CambiarClave()
        {
            return View(new CambiarClaveViewModel());
        }

        // POST: /Cuenta/CambiarClave
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarClave(CambiarClaveViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string error = negocio.CambiarClave(Sesion.Actual.IdUsuario, modelo.ClaveActual, modelo.ClaveNueva);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Contraseña actualizada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Cuenta/AccesoDenegado  (usuario con sesión pero sin el rol necesario)
        [HttpGet]
        public ActionResult AccesoDenegado()
        {
            return View();
        }
    }
}
