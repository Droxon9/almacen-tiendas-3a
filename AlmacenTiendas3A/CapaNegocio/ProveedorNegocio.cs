using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reglas de negocio de los proveedores. Registrar, Actualizar y Eliminar devuelven
    /// null si todo salió bien, o el mensaje para el usuario si no.
    /// </summary>
    public class ProveedorNegocio
    {
        private readonly ProveedorDAO datos = new ProveedorDAO();

        public List<Proveedor> Listar()
        {
            return datos.Listar();
        }

        public Proveedor Obtener(int idProveedor)
        {
            return datos.Obtener(idProveedor);
        }

        public string Registrar(Proveedor proveedor)
        {
            string error = Validar(proveedor);
            if (error != null)
            {
                return error;
            }

            try
            {
                datos.Insertar(proveedor);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, "Ya existe un proveedor con ese RUC.");
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        public string Actualizar(Proveedor proveedor)
        {
            string error = Validar(proveedor);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (datos.Obtener(proveedor.IdProveedor) == null)
                {
                    return "El proveedor ya no existe.";
                }
                datos.Actualizar(proveedor);
                return null;
            }
            catch (SqlException ex)
            {
                return MensajesSql.Traducir(ex, "Ya existe un proveedor con ese RUC.");
            }
            catch (Exception)
            {
                return MensajesSql.ErrorGeneral;
            }
        }

        public string Eliminar(int idProveedor)
        {
            try
            {
                if (datos.Obtener(idProveedor) == null)
                {
                    return "El proveedor ya no existe.";
                }
                datos.Eliminar(idProveedor);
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

        private static string Validar(Proveedor p)
        {
            p.NomProveedor = (p.NomProveedor ?? "").Trim();
            p.RucProveedor = (p.RucProveedor ?? "").Trim();
            p.TelProveedor = (p.TelProveedor ?? "").Trim();
            p.DirProveedor = (p.DirProveedor ?? "").Trim();

            if (p.NomProveedor.Length == 0 || p.NomProveedor.Length > 100)
            {
                return "El nombre debe tener entre 1 y 100 caracteres.";
            }
            if (!Regex.IsMatch(p.RucProveedor, "^[0-9]{11}$"))
            {
                return "El RUC debe tener exactamente 11 dígitos.";
            }
            if (p.TelProveedor.Length > 15)
            {
                return "El teléfono no puede pasar de 15 caracteres.";
            }
            if (p.DirProveedor.Length > 150)
            {
                return "La dirección no puede pasar de 150 caracteres.";
            }
            return null;
        }
    }
}
