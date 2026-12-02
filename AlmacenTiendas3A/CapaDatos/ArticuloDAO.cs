using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Acceso a datos de la tabla Articulo con ADO.NET y stored procedures.
    /// El stock actual no se escribe aquí: solo lo cambian las entradas y las salidas.
    /// </summary>
    public class ArticuloDAO
    {
        /// <summary>
        /// Consulta con filtros opcionales (sp_ConsultarArticulos). null = sin filtro.
        /// </summary>
        public List<Articulo> Consultar(int? idCategoria, string nomArticulo)
        {
            List<Articulo> lista = new List<Articulo>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ConsultarArticulos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCategoria", idCategoria.HasValue ? (object)idCategoria.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@nomArticulo", string.IsNullOrWhiteSpace(nomArticulo) ? (object)DBNull.Value : nomArticulo);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Articulo
                        {
                            IdArticulo = (int)dr["idArticulo"],
                            NomArticulo = dr["nomArticulo"].ToString(),
                            NomCategoria = dr["nomCategoria"].ToString(),
                            PrecioCompra = (decimal)dr["precioCompra"],
                            StockActual = (int)dr["stockActual"],
                            StockMinimo = (int)dr["stockMinimo"],
                            StockMaximo = (int)dr["stockMaximo"],
                            EstadoStock = dr["estadoStock"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        /// <summary>Devuelve el artículo o null si no existe.</summary>
        public Articulo Obtener(int idArticulo)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerArticulo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idArticulo", idArticulo);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Articulo
                        {
                            IdArticulo = (int)dr["idArticulo"],
                            NomArticulo = dr["nomArticulo"].ToString(),
                            IdCategoria = (int)dr["idCategoria"],
                            PrecioCompra = (decimal)dr["precioCompra"],
                            StockActual = (int)dr["stockActual"],
                            StockMinimo = (int)dr["stockMinimo"],
                            StockMaximo = (int)dr["stockMaximo"]
                        };
                    }
                }
            }
            return null;
        }

        public void Insertar(Articulo articulo)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarArticulo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nomArticulo", articulo.NomArticulo);
                cmd.Parameters.AddWithValue("@idCategoria", articulo.IdCategoria);
                cmd.Parameters.AddWithValue("@precioCompra", articulo.PrecioCompra);
                cmd.Parameters.AddWithValue("@stockMinimo", articulo.StockMinimo);
                cmd.Parameters.AddWithValue("@stockMaximo", articulo.StockMaximo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Articulo articulo)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarArticulo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idArticulo", articulo.IdArticulo);
                cmd.Parameters.AddWithValue("@nomArticulo", articulo.NomArticulo);
                cmd.Parameters.AddWithValue("@idCategoria", articulo.IdCategoria);
                cmd.Parameters.AddWithValue("@precioCompra", articulo.PrecioCompra);
                cmd.Parameters.AddWithValue("@stockMinimo", articulo.StockMinimo);
                cmd.Parameters.AddWithValue("@stockMaximo", articulo.StockMaximo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina el artículo. Si tiene movimientos, el procedimiento lanza un error
        /// (RAISERROR) que llega como SqlException.
        /// </summary>
        public void Eliminar(int idArticulo)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_EliminarArticulo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idArticulo", idArticulo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
