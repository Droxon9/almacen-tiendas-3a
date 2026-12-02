using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Formulario de entrada de mercadería: proveedor, observación y detalle de artículos.
    /// </summary>
    public class EntradaViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor")]
        [Display(Name = "Proveedor")]
        public int IdProveedor { get; set; }

        [StringLength(200, ErrorMessage = "La observación no puede pasar de 200 caracteres")]
        [Display(Name = "Observación")]
        public string Observacion { get; set; }

        public List<ItemMovimientoViewModel> Items { get; set; }

        public IEnumerable<SelectListItem> Proveedores { get; set; }
        public IEnumerable<AlmacenTiendas3A.Entidades.Articulo> Articulos { get; set; }

        public EntradaViewModel()
        {
            Items = new List<ItemMovimientoViewModel>();
        }
    }
}
