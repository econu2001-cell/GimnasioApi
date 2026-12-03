

using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para asignar una membresía a un socio
    public class SocioMembresiaCreateDto
    {
        [Required(ErrorMessage = "El identificador del socio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un socio válido")]
        public int SocioId { get; set; }

        [Required(ErrorMessage = "El identificador de la membresía es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una membresía válida")]
        public int MembresiaId { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateOnly FechaInicio { get; set; }

        [Range(typeof(decimal), "0", "99999999", ErrorMessage = "El monto pagado no puede ser negativo")]
        public decimal MontoPagado { get; set; }

        [StringLength(300, ErrorMessage = "Las notas no deben superar los 300 caracteres")]
        public string? Notas { get; set; }
    }
}
