namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Artículo con stock igual o menor al mínimo (resultado de sp_StockBajo).
    /// CantidadSugerida es lo que falta para llegar al stock máximo.
    /// </summary>
    public class FilaStockBajo
    {
        public int IdArticulo { get; set; }
        public string NomArticulo { get; set; }
        public string NomCategoria { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public int Diferencia { get; set; }
        public int CantidadSugerida { get; set; }
    }
}
