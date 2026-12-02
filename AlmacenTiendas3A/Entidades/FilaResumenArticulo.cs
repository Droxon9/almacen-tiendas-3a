namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Datos por artículo para el dashboard: stock y valor (vista v_StockActual)
    /// y total de entradas y salidas (vista v_ResumenMovimientos).
    /// </summary>
    public class FilaResumenArticulo
    {
        public string NomArticulo { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public decimal ValorStock { get; set; }
        public int TotalEntradas { get; set; }
        public int TotalSalidas { get; set; }
    }
}
