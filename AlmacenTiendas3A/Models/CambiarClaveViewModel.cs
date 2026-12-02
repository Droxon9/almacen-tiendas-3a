using System.ComponentModel.DataAnnotations;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Formulario para cambiar la contraseña del usuario con sesión iniciada.
    /// </summary>
    public class CambiarClaveViewModel
    {
        [Required(ErrorMessage = "Ingrese su contraseña actual")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string ClaveActual { get; set; }

        [Required(ErrorMessage = "Ingrese la contraseña nueva")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "La contraseña nueva debe tener entre 6 y 50 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña nueva")]
        public string ClaveNueva { get; set; }

        [Required(ErrorMessage = "Repita la contraseña nueva")]
        [System.ComponentModel.DataAnnotations.Compare("ClaveNueva", ErrorMessage = "La confirmación no coincide con la contraseña nueva")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña nueva")]
        public string Confirmar { get; set; }
    }
}
