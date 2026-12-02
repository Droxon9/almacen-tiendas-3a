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
    /// Mantenimiento de proveedores (listar, registrar, editar y eliminar).
    /// Solo el rol Administrador puede entrar.
    /// </summary>
    [Autorizar(Roles = "Administrador")]
    public class ProveedorController : Controller
    {
        private readonly ProveedorNegocio negocio = new ProveedorNegocio();

        // GET: /Proveedor
        [HttpGet]
        public ActionResult Index()
        {
            List<Proveedor> lista = new List<Proveedor>();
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

        // GET: /Proveedor/Crear
        [HttpGet]
        public ActionResult Crear()
        {
            return View(new ProveedorViewModel());
        }

        // POST: /Proveedor/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(ProveedorViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                string error = negocio.Registrar(Convertir(modelo));
                if (error == null)
                {
                    TempData["Mensaje"] = "Proveedor registrado correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("RucProveedor", error);
            }
            return View(modelo);
        }

        // GET: /Proveedor/Editar/5
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Proveedor p;
            try
            {
                p = negocio.Obtener(id);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo conectar con la base de datos. Intente nuevamente.";
                return RedirectToAction("Index");
            }

            if (p == null)
            {
                return HttpNotFound();
            }
            return View(new ProveedorViewModel
            {
                IdProveedor = p.IdProveedor,
                NomProveedor = p.NomProveedor,
                RucProveedor = p.RucProveedor,
                TelProveedor = p.TelProveedor,
                DirProveedor = p.DirProveedor
            });
        }

        // POST: /Proveedor/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ProveedorViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                string error = negocio.Actualizar(Convertir(modelo));
                if (error == null)
                {
                    TempData["Mensaje"] = "Proveedor actualizado correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("RucProveedor", error);
            }
            return View(modelo);
        }

        // POST: /Proveedor/Eliminar/5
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
                TempData["Mensaje"] = "Proveedor eliminado correctamente.";
            }
            return RedirectToAction("Index");
        }

        private static Proveedor Convertir(ProveedorViewModel m)
        {
            return new Proveedor
            {
                IdProveedor = m.IdProveedor,
                NomProveedor = m.NomProveedor,
                RucProveedor = m.RucProveedor,
                TelProveedor = m.TelProveedor,
                DirProveedor = m.DirProveedor
            };
        }
    }
}
