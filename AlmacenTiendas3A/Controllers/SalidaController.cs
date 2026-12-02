using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;
using AlmacenTiendas3A.Models;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Registro de salidas de mercadería. Cabecera y detalle se guardan en una sola
    /// transacción: si un artículo no tiene stock suficiente, no se guarda nada.
    /// </summary>
    public class SalidaController : Controller
    {
        private readonly MovimientoNegocio negocio = new MovimientoNegocio();
        private readonly ArticuloNegocio articulos = new ArticuloNegocio();

        // GET: /Salida/Registrar
        [HttpGet]
        public ActionResult Registrar()
        {
            SalidaViewModel modelo = new SalidaViewModel();
            modelo.Items.Add(new ItemMovimientoViewModel());
            Cargar(modelo);
            return View(modelo);
        }

        // POST: /Salida/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(SalidaViewModel modelo)
        {
            if (modelo.Items == null)
            {
                modelo.Items = new List<ItemMovimientoViewModel>();
            }
            if (modelo.Items.Count == 0)
            {
                ModelState.AddModelError("", "Agregue al menos un artículo.");
            }

            if (ModelState.IsValid)
            {
                List<ItemMovimiento> items = modelo.Items.Select(i => new ItemMovimiento
                {
                    IdArticulo = i.IdArticulo,
                    Cantidad = i.Cantidad
                }).ToList();

                int numero;
                string error = negocio.RegistrarSalida(modelo.Motivo, modelo.Observacion, items, out numero);
                if (error == null)
                {
                    TempData["Mensaje"] = "Salida N.º " + numero + " registrada. El stock de los artículos ya se actualizó.";
                    return RedirectToAction("Registrar");
                }
                ModelState.AddModelError("", error);
            }

            if (modelo.Items.Count == 0)
            {
                modelo.Items.Add(new ItemMovimientoViewModel());
            }
            Cargar(modelo);
            return View(modelo);
        }

        private void Cargar(SalidaViewModel modelo)
        {
            try
            {
                modelo.Articulos = articulos.Consultar(null, null);
            }
            catch (Exception)
            {
                modelo.Articulos = new List<Articulo>();
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
        }
    }
}
