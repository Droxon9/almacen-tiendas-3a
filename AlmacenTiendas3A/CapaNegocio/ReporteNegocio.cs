using System;
using System.Collections.Generic;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reportes de solo lectura: Kardex, stock bajo y datos del dashboard.
    /// </summary>
    public class ReporteNegocio
    {
        private readonly ReporteDAO datos = new ReporteDAO();

        /// <summary>Devuelve null si el rango de fechas no es válido.</summary>
        public List<FilaKardex> Kardex(int idArticulo, DateTime fechaInicio, DateTime fechaFin)
        {
            if (idArticulo <= 0 || fechaFin.Date < fechaInicio.Date)
            {
                return null;
            }
            return datos.Kardex(idArticulo, fechaInicio, fechaFin);
        }

        public List<FilaStockBajo> StockBajo()
        {
            return datos.StockBajo();
        }

        public List<FilaResumenArticulo> ResumenPorArticulo()
        {
            return datos.ResumenPorArticulo();
        }
    }
}
