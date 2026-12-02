using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reglas de negocio de los artículos. Registrar, Actualizar y Eliminar devuelven
    /// null si todo salió bien, o el mensaje para el usuario si no.
    /// </summary>
    public class ArticuloNegocio
    {
        private readonly ArticuloDAO datos = new ArticuloDAO();

        public List<Articulo> Consultar(int? idCategoria, string nomArticulo)
        {
            return datos.Consultar(idCategoria, nomArticulo == null ? null : nomArticulo.Trim());
        }

        public Articulo Obtener(int idArticulo)
        {
            return datos.Obtener(idArticulo);
        }

        public string Registrar(Articulo articulo)
        {
            string error = Validar(articulo);
            if (error != null)
            {
                return error;
            }

            try
            {
                datos.Insertar(articulo);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, "Ya existe un artículo con ese nombre.");
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        public string Actualizar(Articulo articulo)
        {
            string error = Validar(articulo);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (datos.Obtener(articulo.IdArticulo) == null)
                {
                    return "El artículo ya no existe.";
                }
                datos.Actualizar(articulo);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, "Ya existe un artículo con ese nombre.");
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        public string Eliminar(int idArticulo)
        {
            try
            {
                if (datos.Obtener(idArticulo) == null)
                {
                    return "El artículo ya no existe.";
                }
                datos.Eliminar(idArticulo);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, MensajesSql.ErrorGeneral);
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        private static string Validar(Articulo a)
        {
            a.NomArticulo = (a.NomArticulo ?? "").Trim();
            if (a.NomArticulo.Length == 0 || a.NomArticulo.Length > 100)
            {
                return "El nombre debe tener entre 1 y 100 caracteres.";
            }
            if (a.PrecioCompra < 0)
            {
                return "El precio de compra no puede ser negativo.";
            }
            if (a.StockMinimo < 0)
            {
                return "El stock mínimo no puede ser negativo.";
            }
            if (a.StockMaximo < a.StockMinimo)
            {
                return "El stock máximo no puede ser menor que el mínimo.";
            }
            return null;
        }
    }
}
