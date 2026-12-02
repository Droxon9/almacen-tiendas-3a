using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;
using AlmacenTiendas3A.Models;
using AlmacenTiendas3A.Reportes;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Kardex por artículo y reporte de stock bajo, con exportación a Excel.
    /// Los filtros del Kardex viajan por la URL (GET), así el botón de Excel
    /// reutiliza los mismos parámetros.
    /// </summary>
    public class ReporteController : Controller
    {
        private readonly ReporteNegocio negocio = new ReporteNegocio();
        private readonly ArticuloNegocio articulos = new ArticuloNegocio();

        // GET: /Reporte/Kardex  o  /Reporte/Kardex?IdArticulo=1&FechaInicio=2026-11-01&FechaFin=2026-11-30
        [HttpGet]
        public ActionResult Kardex(KardexViewModel modelo)
        {
            bool consulta = Request.QueryString["IdArticulo"] != null;

            if (!consulta)
            {
                DateTime hoy = DateTime.Today;
                modelo.FechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
                modelo.FechaFin = hoy;
                ModelState.Clear();
            }
            else if (ModelState.IsValid && modelo.FechaFin.Value.Date < modelo.FechaInicio.Value.Date)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin no puede ser anterior a la de inicio");
            }

            CargarArticulos(modelo);

            if (consulta && ModelState.IsValid)
            {
                try
                {
                    modelo.Filas = negocio.Kardex(modelo.IdArticulo, modelo.FechaInicio.Value, modelo.FechaFin.Value);
                    modelo.NomArticulo = NombreArticulo(modelo);
                }
                catch (Exception)
                {
                    ViewBag.Error = "No se pudo consultar el Kardex. Intente nuevamente.";
                }
            }
            return View(modelo);
        }

        // GET: /Reporte/KardexExcel?IdArticulo=1&FechaInicio=...&FechaFin=...
        [HttpGet]
        public ActionResult KardexExcel(KardexViewModel modelo)
        {
            if (!ModelState.IsValid || modelo.FechaInicio == null || modelo.FechaFin == null ||
                modelo.FechaFin.Value.Date < modelo.FechaInicio.Value.Date)
            {
                TempData["Error"] = "Elija un artículo y un rango de fechas válido antes de exportar.";
                return RedirectToAction("Kardex");
            }

            try
            {
                List<FilaKardex> filas = negocio.Kardex(modelo.IdArticulo, modelo.FechaInicio.Value, modelo.FechaFin.Value);
                string nombre = NombreArticulo(modelo) ?? "artículo";
                byte[] archivo = ExcelReporte.Kardex(nombre, modelo.FechaInicio.Value, modelo.FechaFin.Value, filas);
                return File(archivo, ExcelReporte.TipoContenido, "Kardex_" + modelo.IdArticulo + "_" + DateTime.Today.ToString("yyyyMMdd") + ".xlsx");
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo generar el archivo de Excel. Intente nuevamente.";
                return RedirectToAction("Kardex");
            }
        }

        // GET: /Reporte/StockBajo
        [HttpGet]
        public ActionResult StockBajo()
        {
            List<FilaStockBajo> lista = new List<FilaStockBajo>();
            try
            {
                lista = negocio.StockBajo();
            }
            catch (Exception)
            {
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
            return View(lista);
        }

        // GET: /Reporte/StockBajoExcel
        [HttpGet]
        public ActionResult StockBajoExcel()
        {
            try
            {
                byte[] archivo = ExcelReporte.StockBajo(negocio.StockBajo());
                return File(archivo, ExcelReporte.TipoContenido, "StockBajo_" + DateTime.Today.ToString("yyyyMMdd") + ".xlsx");
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo generar el archivo de Excel. Intente nuevamente.";
                return RedirectToAction("StockBajo");
            }
        }

        private void CargarArticulos(KardexViewModel modelo)
        {
            try
            {
                modelo.Articulos = articulos.Consultar(null, null).Select(a => new SelectListItem
                {
                    Value = a.IdArticulo.ToString(),
                    Text = a.NomArticulo,
                    Selected = a.IdArticulo == modelo.IdArticulo
                }).ToList();
            }
            catch (Exception)
            {
                modelo.Articulos = new List<SelectListItem>();
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
        }

        private string NombreArticulo(KardexViewModel modelo)
        {
            Articulo a = articulos.Obtener(modelo.IdArticulo);
            return a == null ? null : a.NomArticulo;
        }
    }
}
