using System;

namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Una línea del Kardex de un artículo (resultado de sp_KardexArticulo).
    /// PrecioUnitario es null en las salidas.
    /// </summary>
    public class FilaKardex
    {
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public int Cantidad { get; set; }
        public decimal? PrecioUnitario { get; set; }
        public int SaldoAcumulado { get; set; }
    }
}
