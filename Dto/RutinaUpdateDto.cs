
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para actualizar una rutina
    public class RutinaUpdateDto
    {
        [Required(ErrorMessage = "El nombre de la rutina es obligatorio")]
        [StringLength(120, ErrorMessage = "El nombre no debe superar los 120 caracteres")]
        public string Nombre { get; set; } = null!;

        [StringLength(300, ErrorMessage = "El objetivo no debe superar los 300 caracteres")]
        public string? Objetivo { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateOnly FechaInicio { get; set; }

        public DateOnly? FechaFin { get; set; }

        public bool Activa { get; set; }
    }
}
