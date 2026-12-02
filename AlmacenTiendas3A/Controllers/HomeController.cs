using System;
using System.Linq;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Pantalla principal con los indicadores del almacén.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ResumenNegocio negocio = new ResumenNegocio();

        // GET: /Home/Index
        public ActionResult Index()
        {
            ResumenInicio resumen;
            try
            {
                resumen = negocio.Obtener();
            }
            catch (Exception)
            {
                resumen = new ResumenInicio();
                ViewBag.Aviso = "No se pudieron cargar los indicadores. Verifique la conexión con la base de datos.";
            }
            return View(resumen);
        }

        // GET: /Home/DatosDashboard  (JSON que consume el dashboard con AJAX)
        [HttpGet]
        public ActionResult DatosDashboard()
        {
            try
            {
                var filas = new ReporteNegocio().ResumenPorArticulo();
                return Json(new
                {
                    articulos = filas.Select(f => f.NomArticulo),
                    stockActual = filas.Select(f => f.StockActual),
                    stockMinimo = filas.Select(f => f.StockMinimo),
                    stockMaximo = filas.Select(f => f.StockMaximo),
                    totalEntradas = filas.Select(f => f.TotalEntradas),
                    totalSalidas = filas.Select(f => f.TotalSalidas),
                    valorTotal = filas.Sum(f => f.ValorStock),
                    unidadesTotal = filas.Sum(f => f.StockActual)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                Response.StatusCode = 500;
                return Json(new { error = "No se pudieron cargar los datos del dashboard." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
