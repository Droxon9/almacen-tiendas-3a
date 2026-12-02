using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Consultas de lectura para reportes: Kardex y stock bajo (procedimientos) y
    /// datos del dashboard (vistas v_StockActual y v_ResumenMovimientos).
    /// </summary>
    public class ReporteDAO
    {
        public List<FilaKardex> Kardex(int idArticulo, DateTime fechaInicio, DateTime fechaFin)
        {
            List<FilaKardex> lista = new List<FilaKardex>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_KardexArticulo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idArticulo", SqlDbType.Int).Value = idArticulo;
                cmd.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
                cmd.Parameters.Add("@fechaFin", SqlDbType.Date).Value = fechaFin.Date;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new FilaKardex
                        {
                            Fecha = (DateTime)dr["fecha"],
                            Tipo = dr["tipo"].ToString(),
                            Cantidad = (int)dr["cantidad"],
                            PrecioUnitario = dr["precioUnitario"] == DBNull.Value ? (decimal?)null : (decimal)dr["precioUnitario"],
                            SaldoAcumulado = (int)dr["saldoAcumulado"]
                        });
                    }
                }
            }
            return lista;
        }

        public List<FilaStockBajo> StockBajo()
        {
            List<FilaStockBajo> lista = new List<FilaStockBajo>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_StockBajo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new FilaStockBajo
                        {
                            IdArticulo = (int)dr["idArticulo"],
                            NomArticulo = dr["nomArticulo"].ToString(),
                            NomCategoria = dr["nomCategoria"].ToString(),
                            StockActual = (int)dr["stockActual"],
                            StockMinimo = (int)dr["stockMinimo"],
                            StockMaximo = (int)dr["stockMaximo"],
                            Diferencia = (int)dr["diferencia"],
                            CantidadSugerida = (int)dr["cantidadSugerida"]
                        });
                    }
                }
            }
            return lista;
        }

        /// <summary>
        /// Stock, valor y totales de entradas y salidas por artículo, uniendo las dos vistas.
        /// </summary>
        public List<FilaResumenArticulo> ResumenPorArticulo()
        {
            const string sql =
                "SELECT s.nomArticulo, s.stockActual, s.stockMinimo, s.stockMaximo, s.valorStock, " +
                "       m.totalEntradas, m.totalSalidas " +
                "FROM   v_StockActual s " +
                "JOIN   v_ResumenMovimientos m ON s.idArticulo = m.idArticulo " +
                "ORDER  BY s.nomArticulo";

            List<FilaResumenArticulo> lista = new List<FilaResumenArticulo>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new FilaResumenArticulo
                        {
                            NomArticulo = dr["nomArticulo"].ToString(),
                            StockActual = (int)dr["stockActual"],
                            StockMinimo = (int)dr["stockMinimo"],
                            StockMaximo = (int)dr["stockMaximo"],
                            ValorStock = (decimal)dr["valorStock"],
                            TotalEntradas = (int)dr["totalEntradas"],
                            TotalSalidas = (int)dr["totalSalidas"]
                        });
                    }
                }
            }
            return lista;
        }
    }
}
