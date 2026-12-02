using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Registra entradas y salidas de almacén. Cada una se guarda en una sola
    /// transacción: cabecera + todas las líneas del detalle. Si una línea falla
    /// (por ejemplo, stock insuficiente en una salida) se deshace todo con Rollback
    /// y no queda ningún registro a medias.
    /// </summary>
    public class MovimientoDAO
    {
        /// <summary>Registra la entrada completa y devuelve su número.</summary>
        public int RegistrarEntrada(int idProveedor, string observacion, List<ItemMovimiento> items)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idEntrada;
                        using (SqlCommand cmd = new SqlCommand("sp_CrearEncabezadoEntrada", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@idProveedor", idProveedor);
                            cmd.Parameters.AddWithValue("@observacion", string.IsNullOrEmpty(observacion) ? (object)DBNull.Value : observacion);
                            SqlParameter salida = cmd.Parameters.Add("@idEntrada", SqlDbType.Int);
                            salida.Direction = ParameterDirection.Output;
                            cmd.ExecuteNonQuery();
                            idEntrada = (int)salida.Value;
                        }

                        foreach (ItemMovimiento item in items)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_AgregarItemEntrada", cn, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@idEntrada", idEntrada);
                                cmd.Parameters.AddWithValue("@idArticulo", item.IdArticulo);
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.Parameters.AddWithValue("@precioUnitario", item.PrecioUnitario);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idEntrada;
                    }
                    catch (Exception)
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Registra la salida completa y devuelve su número.</summary>
        public int RegistrarSalida(string motivo, string observacion, List<ItemMovimiento> items)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idSalida;
                        using (SqlCommand cmd = new SqlCommand("sp_CrearEncabezadoSalida", cn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@motivo", motivo);
                            cmd.Parameters.AddWithValue("@observacion", string.IsNullOrEmpty(observacion) ? (object)DBNull.Value : observacion);
                            SqlParameter salida = cmd.Parameters.Add("@idSalida", SqlDbType.Int);
                            salida.Direction = ParameterDirection.Output;
                            cmd.ExecuteNonQuery();
                            idSalida = (int)salida.Value;
                        }

                        foreach (ItemMovimiento item in items)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_AgregarItemSalida", cn, tx))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@idSalida", idSalida);
                                cmd.Parameters.AddWithValue("@idArticulo", item.IdArticulo);
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return idSalida;
                    }
                    catch (Exception)
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
