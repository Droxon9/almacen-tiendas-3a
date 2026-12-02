using System.Collections.Generic;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Datos para dibujar una fila del detalle (entradas y salidas). Indice es el
    /// número de la fila, o "__i__" en la plantilla que el JavaScript clona.
    /// </summary>
    public class FilaDetalleViewModel
    {
        public string Indice { get; set; }
        public ItemMovimientoViewModel Item { get; set; }
        public IEnumerable<Articulo> Articulos { get; set; }

        /// <summary>true en entradas (pide precio unitario); false en salidas (muestra stock).</summary>
        public bool ConPrecio { get; set; }
    }
}
