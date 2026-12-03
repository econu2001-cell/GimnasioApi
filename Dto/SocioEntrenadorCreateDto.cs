
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para asignar un socio a un entrenador
    public class SocioEntrenadorCreateDto
    {
        [Required(ErrorMessage = "El identificador del socio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un socio válido")]
        public int SocioId { get; set; }

        [Required(ErrorMessage = "El identificador del entrenador es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un entrenador válido")]
        public int EntrenadorId { get; set; }
    }
}
