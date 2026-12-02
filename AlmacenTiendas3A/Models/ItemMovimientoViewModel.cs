using System.ComponentModel.DataAnnotations;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Una línea del detalle en los formularios de entrada y salida.
    /// En la salida no se usa PrecioUnitario.
    /// </summary>
    public class ItemMovimientoViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el artículo")]
        public int IdArticulo { get; set; }

        [Range(1, 1000000, ErrorMessage = "La cantidad debe ser mayor que cero")]
        public int Cantidad { get; set; }

        [Range(0, 99999999.99, ErrorMessage = "El precio no puede ser negativo")]
        public decimal PrecioUnitario { get; set; }
    }
}
