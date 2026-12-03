
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para registrar una rutina
    public class RutinaCreateDto
    {
        [Required(ErrorMessage = "El identificador del socio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un socio válido")]
        public int SocioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un entrenador válido")]
        public int? EntrenadorId { get; set; }

        [Required(ErrorMessage = "El nombre de la rutina es obligatorio")]
        [StringLength(120, ErrorMessage = "El nombre no debe superar los 120 caracteres")]
        public string Nombre { get; set; } = null!;

        [StringLength(300, ErrorMessage = "El objetivo no debe superar los 300 caracteres")]
        public string? Objetivo { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateOnly FechaInicio { get; set; }

        public DateOnly? FechaFin { get; set; }
    }
}
