using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para registrar un socio
    public class SocioCreateDto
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

        public DateOnly? FechaNacimiento { get; set; }

        public string? Genero { get; set; }

        public decimal? AlturaCm { get; set; }

        public decimal? PesoKg { get; set; }

        public string? EmergenciaNombre { get; set; }

        public string? EmergenciaTelefono { get; set; }
    }
}