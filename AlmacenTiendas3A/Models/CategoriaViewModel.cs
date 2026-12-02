using System.ComponentModel.DataAnnotations;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Datos del formulario de categoría (registrar y editar). Las reglas se declaran
    /// con DataAnnotations y el controlador las consulta con ModelState.IsValid.
    /// </summary>
    public class CategoriaViewModel
    {
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre de la categoría")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        [Display(Name = "Nombre de la categoría")]
        public string NomCategoria { get; set; }
    }
}
