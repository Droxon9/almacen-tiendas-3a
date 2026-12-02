using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;
using AlmacenTiendas3A.Models;
using AlmacenTiendas3A.Seguridad;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Consulta y mantenimiento de artículos. Cualquier usuario con sesión puede
    /// consultar; registrar, editar y eliminar es solo del Administrador.
    /// </summary>
    public class ArticuloController : Controller
    {
        private readonly ArticuloNegocio negocio = new ArticuloNegocio();
        private readonly CategoriaNegocio categorias = new CategoriaNegocio();

        // GET: /Articulo?idCategoria=1&nombre=fideos  (consulta con filtros opcionales)
        [HttpGet]
        public ActionResult Index(int? idCategoria, string nombre)
        {
            List<Articulo> lista = new List<Articulo>();
            try
            {
                lista = negocio.Consultar(idCategoria, nombre);
            }
            catch (Exception)
            {
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
            ViewBag.Categorias = ListaCategorias(idCategoria);
            ViewBag.Nombre = nombre;
            return View(lista);
        }

        // GET: /Articulo/Crear
        [Autorizar(Roles = "Administrador")]
        [HttpGet]
        public ActionResult Crear()
        {
            ArticuloViewModel modelo = new ArticuloViewModel();
            modelo.Categorias = ListaCategorias(null);
            return View(modelo);
        }

        // POST: /Articulo/Crear
        [Autorizar(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(ArticuloViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                string error = negocio.Registrar(Convertir(modelo));
                if (error == null)
                {
                    TempData["Mensaje"] = "Artículo registrado correctamente. Su stock inicia en 0 y sube con las entradas.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("NomArticulo", error);
            }
            modelo.Categorias = ListaCategorias(modelo.IdCategoria);
            return View(modelo);
        }

        // GET: /Articulo/Editar/5
        [Autorizar(Roles = "Administrador")]
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Articulo articulo;
            try
            {
                articulo = negocio.Obtener(id);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo conectar con la base de datos. Intente nuevamente.";
                return RedirectToAction("Index");
            }

            if (articulo == null)
            {
                return HttpNotFound();
            }

            return View(new ArticuloViewModel
            {
                IdArticulo = articulo.IdArticulo,
                NomArticulo = articulo.NomArticulo,
                IdCategoria = articulo.IdCategoria,
                PrecioCompra = articulo.PrecioCompra,
                StockMinimo = articulo.StockMinimo,
                StockMaximo = articulo.StockMaximo,
                StockActual = articulo.StockActual,
                Categorias = ListaCategorias(articulo.IdCategoria)
            });
        }

        // POST: /Articulo/Editar
        [Autorizar(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ArticuloViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                string error = negocio.Actualizar(Convertir(modelo));
                if (error == null)
                {
                    TempData["Mensaje"] = "Artículo actualizado correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("NomArticulo", error);
            }
            modelo.Categorias = ListaCategorias(modelo.IdCategoria);
            return View(modelo);
        }

        // POST: /Articulo/Eliminar/5
        [Autorizar(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            string error = negocio.Eliminar(id);
            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] = "Artículo eliminado correctamente.";
            }
            return RedirectToAction("Index");
        }

        private static Articulo Convertir(ArticuloViewModel m)
        {
            return new Articulo
            {
                IdArticulo = m.IdArticulo,
                NomArticulo = m.NomArticulo,
                IdCategoria = m.IdCategoria,
                PrecioCompra = m.PrecioCompra.GetValueOrDefault(),
                StockMinimo = m.StockMinimo.GetValueOrDefault(),
                StockMaximo = m.StockMaximo.GetValueOrDefault()
            };
        }

        // Desplegable de categorías; si falla la base queda vacío y el formulario avisa al guardar.
        private IEnumerable<SelectListItem> ListaCategorias(int? seleccionada)
        {
            try
            {
                return categorias.Listar().Select(c => new SelectListItem
                {
                    Value = c.IdCategoria.ToString(),
                    Text = c.NomCategoria,
                    Selected = seleccionada.HasValue && seleccionada.Value == c.IdCategoria
                }).ToList();
            }
            catch (Exception)
            {
                return new List<SelectListItem>();
            }
        }
    }
}
