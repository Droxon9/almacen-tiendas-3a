using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Acceso a datos de la tabla Proveedor con ADO.NET y stored procedures.
    /// </summary>
    public class ProveedorDAO
    {
        public List<Proveedor> Listar()
        {
            List<Proveedor> lista = new List<Proveedor>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ListarProveedores", cn))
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

        /// <summary>Devuelve el proveedor o null si no existe.</summary>
        public Proveedor Obtener(int idProveedor)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerProveedor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProveedor", idProveedor);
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

        public void Insertar(Proveedor proveedor)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarProveedor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AgregarDatos(cmd, proveedor);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Proveedor proveedor)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarProveedor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProveedor", proveedor.IdProveedor);
                AgregarDatos(cmd, proveedor);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina el proveedor. Si tiene entradas, el procedimiento lanza un error
        /// (RAISERROR) que llega como SqlException.
        /// </summary>
        public void Eliminar(int idProveedor)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_EliminarProveedor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProveedor", idProveedor);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AgregarDatos(SqlCommand cmd, Proveedor p)
        {
            cmd.Parameters.AddWithValue("@nomProveedor", p.NomProveedor);
            cmd.Parameters.AddWithValue("@rucProveedor", p.RucProveedor);
            cmd.Parameters.AddWithValue("@telProveedor", string.IsNullOrEmpty(p.TelProveedor) ? (object)DBNull.Value : p.TelProveedor);
            cmd.Parameters.AddWithValue("@dirProveedor", string.IsNullOrEmpty(p.DirProveedor) ? (object)DBNull.Value : p.DirProveedor);
        }

        private static Proveedor Leer(SqlDataReader dr)
        {
            return new Proveedor
            {
                IdProveedor = (int)dr["idProveedor"],
                NomProveedor = dr["nomProveedor"].ToString(),
                RucProveedor = dr["rucProveedor"].ToString(),
                TelProveedor = dr["telProveedor"] == DBNull.Value ? "" : dr["telProveedor"].ToString(),
                DirProveedor = dr["dirProveedor"] == DBNull.Value ? "" : dr["dirProveedor"].ToString()
            };
        }
    }
}
