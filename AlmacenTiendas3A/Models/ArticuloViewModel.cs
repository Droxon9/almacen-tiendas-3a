using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Datos del formulario de artículo (registrar y editar). El stock actual no se
    /// pide: nace en 0 y cambia solo con las entradas y las salidas.
    /// </summary>
    public class ArticuloViewModel : IValidatableObject
    {
        public int IdArticulo { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del artículo")]
        [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres")]
        [Display(Name = "Nombre del artículo")]
        public string NomArticulo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
        [Display(Name = "Categoría")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "Ingrese el precio de compra")]
        [Range(0, 99999999.99, ErrorMessage = "El precio debe estar entre 0 y 99,999,999.99")]
        [Display(Name = "Precio de compra (S/)")]
        public decimal? PrecioCompra { get; set; }

        [Required(ErrorMessage = "Ingrese el stock mínimo")]
        [Range(0, 1000000, ErrorMessage = "El stock mínimo debe estar entre 0 y 1,000,000")]
        [Display(Name = "Stock mínimo")]
        public int? StockMinimo { get; set; }

        [Required(ErrorMessage = "Ingrese el stock máximo")]
        [Range(0, 1000000, ErrorMessage = "El stock máximo debe estar entre 0 y 1,000,000")]
        [Display(Name = "Stock máximo")]
        public int? StockMaximo { get; set; }

        /// <summary>Solo para mostrar en la edición; no se guarda desde el formulario.</summary>
        public int StockActual { get; set; }

        /// <summary>Lista del desplegable de categorías (la llena el controlador).</summary>
        public IEnumerable<SelectListItem> Categorias { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
        {
            if (StockMinimo.HasValue && StockMaximo.HasValue && StockMaximo.Value < StockMinimo.Value)
            {
                yield return new ValidationResult("El stock máximo no puede ser menor que el mínimo", new[] { "StockMaximo" });
            }
        }
    }
}
