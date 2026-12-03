
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para agregar un ejercicio a una rutina
    public class RutinaEjercicioCreateDto
    {
        [Required(ErrorMessage = "El identificador del ejercicio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un ejercicio válido")]
        public int EjercicioId { get; set; }

        [Range(1, 100, ErrorMessage = "El orden debe estar entre 1 y 100")]
        public int Orden { get; set; }

        [Range(1, 100, ErrorMessage = "Las series deben estar entre 1 y 100")]
        public int? Series { get; set; }

        [Range(1, 1000, ErrorMessage = "Las repeticiones deben estar entre 1 y 1000")]
        public int? Repeticiones { get; set; }

        [Range(typeof(decimal), "0", "9999", ErrorMessage = "El peso no puede ser negativo")]
        public decimal? PesoObjetivoKg { get; set; }

        [Range(1, 86400, ErrorMessage = "La duración debe ser mayor a cero")]
        public int? DuracionSegundos { get; set; }

        [Range(0, 3600, ErrorMessage = "El descanso debe estar entre 0 y 3600 segundos")]
        public int? DescansoSegundos { get; set; }

        [StringLength(250, ErrorMessage = "Las notas no deben superar los 250 caracteres")]
        public string? Notas { get; set; }
    }
}
