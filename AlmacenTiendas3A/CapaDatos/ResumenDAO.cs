using System.Data;
using System.Data.SqlClient;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaDatos
{
    /// <summary>
    /// Lee los indicadores de la pantalla principal con el procedimiento sp_ResumenInicio.
    /// </summary>
    public class ResumenDAO
    {
        public ResumenInicio Obtener()
        {
            ResumenInicio resumen = new ResumenInicio();

            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ResumenInicio", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        resumen.TotalArticulos = (int)dr["totalArticulos"];
                        resumen.EntradasMes = (int)dr["entradasMes"];
                        resumen.SalidasMes = (int)dr["salidasMes"];
                        resumen.AlertasActivas = (int)dr["alertasActivas"];
                    }
                }
            }
            return resumen;
        }
    }
}
