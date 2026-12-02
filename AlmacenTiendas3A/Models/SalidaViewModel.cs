using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Formulario de salida de mercadería: motivo, observación y detalle de artículos.
    /// </summary>
    public class SalidaViewModel
    {
        [Required(ErrorMessage = "Ingrese el motivo de la salida")]
        [StringLength(100, ErrorMessage = "El motivo no puede pasar de 100 caracteres")]
        [Display(Name = "Motivo")]
        public string Motivo { get; set; }

        [StringLength(200, ErrorMessage = "La observación no puede pasar de 200 caracteres")]
        [Display(Name = "Observación")]
        public string Observacion { get; set; }

        public List<ItemMovimientoViewModel> Items { get; set; }

        public IEnumerable<AlmacenTiendas3A.Entidades.Articulo> Articulos { get; set; }

        public SalidaViewModel()
        {
            Items = new List<ItemMovimientoViewModel>();
        }
    }
}
