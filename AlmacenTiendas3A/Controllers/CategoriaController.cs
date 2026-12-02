using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AlmacenTiendas3A.CapaNegocio;
using AlmacenTiendas3A.Entidades;
using AlmacenTiendas3A.Models;
using AlmacenTiendas3A.Seguridad;

namespace AlmacenTiendas3A.Controllers
{
    /// <summary>
    /// Mantenimiento de categorías (listar, registrar, editar y eliminar).
    /// Solo el rol Administrador puede entrar.
    /// </summary>
    [Autorizar(Roles = "Administrador")]
    public class CategoriaController : Controller
    {
        private readonly CategoriaNegocio negocio = new CategoriaNegocio();

        // GET: /Categoria
        [HttpGet]
        public ActionResult Index()
        {
            List<Categoria> lista = new List<Categoria>();
            try
            {
                lista = negocio.Listar();
            }
            catch (Exception)
            {
                ViewBag.Error = "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
            return View(lista);
        }

        // GET: /Categoria/Crear  (formulario vacío)
        [HttpGet]
        public ActionResult Crear()
        {
            return View(new CategoriaViewModel());
        }

        // POST: /Categoria/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CategoriaViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string error = negocio.Registrar(new Categoria { NomCategoria = modelo.NomCategoria });
            if (error != null)
            {
                ModelState.AddModelError("NomCategoria", error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Categoría registrada correctamente.";
            return RedirectToAction("Index");
        }

        // GET: /Categoria/Editar/5  (formulario con los datos actuales)
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Categoria categoria;
            try
            {
                categoria = negocio.Obtener(id);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo conectar con la base de datos. Intente nuevamente.";
                return RedirectToAction("Index");
            }

            if (categoria == null)
            {
                return HttpNotFound();
            }
            return View(new CategoriaViewModel { IdCategoria = categoria.IdCategoria, NomCategoria = categoria.NomCategoria });
        }

        // POST: /Categoria/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(CategoriaViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string error = negocio.Actualizar(new Categoria { IdCategoria = modelo.IdCategoria, NomCategoria = modelo.NomCategoria });
            if (error != null)
            {
                ModelState.AddModelError("NomCategoria", error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Categoría actualizada correctamente.";
            return RedirectToAction("Index");
        }

        // POST: /Categoria/Eliminar/5  (es POST para que un enlace no pueda borrar datos)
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
                TempData["Mensaje"] = "Categoría eliminada correctamente.";
            }
            return RedirectToAction("Index");
        }
    }
}
