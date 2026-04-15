using System.ComponentModel.DataAnnotations;

namespace TiendaSanchezCalidad.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido")]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria")]
        [MinLength(8, ErrorMessage = "La clave debe tener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Clave")]
        public string Clave { get; set; }
    }
}