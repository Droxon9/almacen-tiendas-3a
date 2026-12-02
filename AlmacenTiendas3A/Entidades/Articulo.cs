namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Artículo del almacén. Corresponde a la tabla Articulo de BD_Tiendas3A.
    /// NomCategoria y EstadoStock solo vienen llenos en las consultas con JOIN.
    /// </summary>
    public class Articulo
    {
        public int IdArticulo { get; set; }
        public string NomArticulo { get; set; }
        public int IdCategoria { get; set; }
        public string NomCategoria { get; set; }
        public decimal PrecioCompra { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public string EstadoStock { get; set; }
    }
}
