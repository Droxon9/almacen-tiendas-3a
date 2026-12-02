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
    /// Registro de entradas de mercadería (Proceso 1). Cabecera y detalle se guardan
    /// en una sola transacción; el stock sube con cada línea.
    /// </summary>
    public class EntradaController : Controller
    {
        private readonly MovimientoNegocio negocio = new MovimientoNegocio();
        private readonly ProveedorNegocio proveedores = new ProveedorNegocio();
        private readonly ArticuloNegocio articulos = new ArticuloNegocio();

        // GET: /Entrada/Registrar
        [HttpGet]
        public ActionResult Registrar()
        {
            EntradaViewModel modelo = new EntradaViewModel();
            modelo.Items.Add(new ItemMovimientoViewModel());
            Cargar(modelo);
            return View(modelo);
        }

        // POST: /Entrada/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(EntradaViewModel modelo)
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
                    Cantidad = i.Cantidad,
                    PrecioUnitario = i.PrecioUnitario
                }).ToList();

                int numero;
                string error = negocio.RegistrarEntrada(modelo.IdProveedor, modelo.Observacion, items, out numero);
                if (error == null)
                {
                    TempData["Mensaje"] = "Entrada N.º " + numero + " registrada. El stock de los artículos ya se actualizó.";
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

        private void Cargar(EntradaViewModel modelo)
        {
            try
            {
                modelo.Proveedores = proveedores.Listar().Select(p => new SelectListItem
                {
                    Value = p.IdProveedor.ToString(),
                    Text = p.NomProveedor + " (RUC " + p.RucProveedor + ")",
                    Selected = p.IdProveedor == modelo.IdProveedor
                }).ToList();
                modelo.Articulos = articulos.Consultar(null, null);
            }
            catch (Exception)
            {
                modelo.Proveedores = new List<SelectListItem>();
                modelo.Articulos = new List<Articulo>();
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
        }
    }
}
