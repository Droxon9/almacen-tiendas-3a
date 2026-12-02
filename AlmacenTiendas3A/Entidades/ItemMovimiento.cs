namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Una línea del detalle de una entrada o de una salida de almacén.
    /// En las salidas no se usa PrecioUnitario.
    /// </summary>
    public class ItemMovimiento
    {
        public int IdArticulo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
