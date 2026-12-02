using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Acceso a datos de la tabla Categoria con ADO.NET (SqlConnection, SqlCommand y
    /// SqlDataReader) y los procedimientos sp_*Categoria. No valida nada: las reglas
    /// están en la capa de negocio.
    /// </summary>
    public class CategoriaDAO
    {
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ListarCategorias", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(Leer(dr));
                    }
                }
            }
            return lista;
        }

        /// <summary>Devuelve la categoría o null si no existe.</summary>
        public Categoria Obtener(int idCategoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return Leer(dr);
                    }
                }
            }
            return null;
        }

        public void Insertar(Categoria categoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nomCategoria", categoria.NomCategoria);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Categoria categoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCategoria", categoria.IdCategoria);
                cmd.Parameters.AddWithValue("@nomCategoria", categoria.NomCategoria);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina la categoría. Si tiene artículos asociados, el procedimiento lanza
        /// un error (RAISERROR) que llega como SqlException.
        /// </summary>
        public void Eliminar(int idCategoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_EliminarCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Categoria Leer(SqlDataReader dr)
        {
            return new Categoria
            {
                IdCategoria = (int)dr["idCategoria"],
                NomCategoria = dr["nomCategoria"].ToString()
            };
        }
    }
}
