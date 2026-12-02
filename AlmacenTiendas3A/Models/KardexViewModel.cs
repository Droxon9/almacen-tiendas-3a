using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Filtros y resultado de la consulta de Kardex de un artículo.
    /// </summary>
    public class KardexViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un artículo")]
        [Display(Name = "Artículo")]
        public int IdArticulo { get; set; }

        [Required(ErrorMessage = "Ingrese la fecha de inicio")]
        [DataType(DataType.Date)]
        [Display(Name = "Desde")]
        public DateTime? FechaInicio { get; set; }

        [Required(ErrorMessage = "Ingrese la fecha de fin")]
        [DataType(DataType.Date)]
        [Display(Name = "Hasta")]
        public DateTime? FechaFin { get; set; }

        public IEnumerable<SelectListItem> Articulos { get; set; }

        /// <summary>null = todavía no se consultó.</summary>
        public List<FilaKardex> Filas { get; set; }

        public string NomArticulo { get; set; }
    }
}
