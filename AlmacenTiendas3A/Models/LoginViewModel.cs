using System.ComponentModel.DataAnnotations;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Datos del formulario de inicio de sesión. Las reglas de validación se declaran
    /// aquí con DataAnnotations y el controlador las consulta con ModelState.IsValid.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su usuario")]
        [StringLength(50, ErrorMessage = "El usuario no puede pasar de 50 caracteres")]
        [Display(Name = "Usuario")]
        public string NomUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese su contraseña")]
        [StringLength(50, ErrorMessage = "La contraseña no puede pasar de 50 caracteres")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }
    }
}
