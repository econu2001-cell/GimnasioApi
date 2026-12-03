
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para registrar un entrenador
    public class EntrenadorCreateDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener mínimo 8 caracteres")]
        public string Password { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        [StringLength(120, ErrorMessage = "La especialidad no debe superar los 120 caracteres")]
        public string? Especialidad { get; set; }

        [StringLength(250, ErrorMessage = "Las certificaciones no deben superar los 250 caracteres")]
        public string? Certificaciones { get; set; }
    }
}
