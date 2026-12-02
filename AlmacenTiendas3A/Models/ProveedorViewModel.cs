using System.ComponentModel.DataAnnotations;

namespace AlmacenTiendas3A.Models
{
    /// <summary>
    /// Datos del formulario de proveedor (registrar y editar).
    /// </summary>
    public class ProveedorViewModel
    {
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre o razón social")]
        [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres")]
        [Display(Name = "Razón social")]
        public string NomProveedor { get; set; }

        [Required(ErrorMessage = "Ingrese el RUC")]
        [RegularExpression("^[0-9]{11}$", ErrorMessage = "El RUC debe tener exactamente 11 dígitos")]
        [Display(Name = "RUC")]
        public string RucProveedor { get; set; }

        [StringLength(15, ErrorMessage = "El teléfono no puede pasar de 15 caracteres")]
        [RegularExpression("^[0-9 +-]*$", ErrorMessage = "El teléfono solo admite números, espacios, + y -")]
        [Display(Name = "Teléfono")]
        public string TelProveedor { get; set; }

        [StringLength(150, ErrorMessage = "La dirección no puede pasar de 150 caracteres")]
        [Display(Name = "Dirección")]
        public string DirProveedor { get; set; }
    }
}
