namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Indicadores de la pantalla principal. Los entrega el procedimiento sp_ResumenInicio.
    /// </summary>
    public class ResumenInicio
    {
        public int TotalArticulos { get; set; }
        public int EntradasMes { get; set; }
        public int SalidasMes { get; set; }
        public int AlertasActivas { get; set; }
    }
}
