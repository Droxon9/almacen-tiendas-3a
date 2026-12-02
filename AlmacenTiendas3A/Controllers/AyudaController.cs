using System.Web.Mvc;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Página de ayuda con la guía de uso del sistema.
    /// </summary>
    public class AyudaController : Controller
    {
        // GET: /Ayuda
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
    }
}
