using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AlmacenTiendas3A.CapaDatos;
using AlmacenTiendas3A.Entidades;

namespace AlmacenTiendas3A.CapaNegocio
{
    /// <summary>
    /// Reglas de negocio de las categorías. Registrar, Actualizar y Eliminar devuelven
    /// null si todo salió bien, o el mensaje que se le muestra al usuario si no.
    /// </summary>
    public class CategoriaNegocio
    {
        // Números de error de SQL Server: 2627 y 2601 = valor duplicado (UNIQUE);
        // 50000 = error lanzado por RAISERROR dentro de un procedimiento.
        private const int ErrorUnicoPK = 2627;
        private const int ErrorUnicoIndice = 2601;
        private const int ErrorPropio = 50000;

        private readonly CategoriaDAO datos = new CategoriaDAO();

        public List<Categoria> Listar()
        {
            return datos.Listar();
        }

        public Categoria Obtener(int idCategoria)
        {
            return datos.Obtener(idCategoria);
        }

        public string Registrar(Categoria categoria)
        {
            string error = ValidarNombre(categoria);
            if (error != null)
            {
                return error;
            }

            try
            {
                datos.Insertar(categoria);
                return null;
            }
            catch (SqlException ex)
            {
                return TraducirError(ex);
            }
            catch (Exception)
            {
                return "No se pudo guardar la categoría. Intente nuevamente.";
            }
        }

        public string Actualizar(Categoria categoria)
        {
            string error = ValidarNombre(categoria);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (datos.Obtener(categoria.IdCategoria) == null)
                {
                    return "La categoría ya no existe.";
                }
                datos.Actualizar(categoria);
                return null;
            }
            catch (SqlException ex)
            {
                return TraducirError(ex);
            }
            catch (Exception)
            {
                return "No se pudo guardar la categoría. Intente nuevamente.";
            }
        }

        public string Eliminar(int idCategoria)
        {
            try
            {
                if (datos.Obtener(idCategoria) == null)
                {
                    return "La categoría ya no existe.";
                }
                datos.Eliminar(idCategoria);
                return null;
            }
            catch (SqlException ex)
            {
                return TraducirError(ex);
            }
            catch (Exception)
            {
                return "No se pudo eliminar la categoría. Intente nuevamente.";
            }
        }

        // Limpia espacios y comprueba que el nombre no quede vacío ni pase de 50 caracteres.
        private static string ValidarNombre(Categoria categoria)
        {
            categoria.NomCategoria = (categoria.NomCategoria ?? "").Trim();
            if (categoria.NomCategoria.Length == 0)
            {
                return "Ingrese el nombre de la categoría.";
            }
            if (categoria.NomCategoria.Length > 50)
            {
                return "El nombre no puede pasar de 50 caracteres.";
            }
            return null;
        }

        private static string TraducirError(SqlException ex)
        {
            if (ex.Number == ErrorUnicoPK || ex.Number == ErrorUnicoIndice)
            {
                return "Ya existe una categoría con ese nombre.";
            }
            if (ex.Number == ErrorPropio)
            {
                // Mensaje escrito en el procedimiento, por ejemplo "tiene artículos asociados".
                return ex.Message;
            }
            return "No se pudo completar la operación. Intente nuevamente.";
        }
    }
}
