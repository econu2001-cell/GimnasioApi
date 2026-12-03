
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para registrar un ejercicio
    public class EjercicioCreateDto
    {
        [Required(ErrorMessage = "El nombre del ejercicio es obligatorio")]
        [StringLength(120, ErrorMessage = "El nombre no debe superar los 120 caracteres")]
        public string Nombre { get; set; } = null!;

        [StringLength(400, ErrorMessage = "La descripción no debe superar los 400 caracteres")]
        public string? Descripcion { get; set; }

        [StringLength(60, ErrorMessage = "El grupo muscular no debe superar los 60 caracteres")]
        public string? GrupoMuscular { get; set; }
    }
}
