using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reglas de las entradas y salidas de almacén. Devuelven null si se registró
    /// (y el número del movimiento en "numero"), o el mensaje para el usuario si no.
    /// </summary>
    public class MovimientoNegocio
    {
        private readonly MovimientoDAO datos = new MovimientoDAO();

        public string RegistrarEntrada(int idProveedor, string observacion, List<ItemMovimiento> items, out int numero)
        {
            numero = 0;
            string error = ValidarItems(items, true);
            if (error != null)
            {
                return error;
            }
            if (idProveedor <= 0)
            {
                return "Seleccione un proveedor.";
            }
            observacion = (observacion ?? "").Trim();
            if (observacion.Length > 200)
            {
                return "La observación no puede pasar de 200 caracteres.";
            }

            try
            {
                numero = datos.RegistrarEntrada(idProveedor, observacion, items);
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

        public string RegistrarSalida(string motivo, string observacion, List<ItemMovimiento> items, out int numero)
        {
            numero = 0;
            string error = ValidarItems(items, false);
            if (error != null)
            {
                return error;
            }
            motivo = (motivo ?? "").Trim();
            if (motivo.Length == 0 || motivo.Length > 100)
            {
                return "El motivo debe tener entre 1 y 100 caracteres.";
            }
            observacion = (observacion ?? "").Trim();
            if (observacion.Length > 200)
            {
                return "La observación no puede pasar de 200 caracteres.";
            }

            try
            {
                numero = datos.RegistrarSalida(motivo, observacion, items);
                return null;
            }
            catch (SqlException ex)
            {
                // Aquí llega, por ejemplo, "Stock insuficiente..." y la transacción ya se deshizo.
                return MensajesSql.Traducir(ex, MensajesSql.ErrorGeneral);
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        private static string ValidarItems(List<ItemMovimiento> items, bool conPrecio)
        {
            if (items == null || items.Count == 0)
            {
                return "Agregue al menos un artículo.";
            }
            if (items.Any(i => i.IdArticulo <= 0))
            {
                return "Seleccione el artículo en todas las líneas.";
            }
            if (items.Any(i => i.Cantidad <= 0))
            {
                return "La cantidad de cada línea debe ser mayor que cero.";
            }
            if (conPrecio && items.Any(i => i.PrecioUnitario < 0))
            {
                return "El precio unitario no puede ser negativo.";
            }
            if (items.GroupBy(i => i.IdArticulo).Any(g => g.Count() > 1))
            {
                return "Un mismo artículo no puede repetirse en el detalle. Sume las cantidades en una sola línea.";
            }
            return null;
        }
    }
}
