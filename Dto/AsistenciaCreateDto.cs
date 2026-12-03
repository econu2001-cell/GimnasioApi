
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para registrar una asistencia
    public class AsistenciaCreateDto
    {
        [Required(ErrorMessage = "El identificador del socio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un socio válido")]
        public int SocioId { get; set; }

        [StringLength(300, ErrorMessage = "Las observaciones no deben superar los 300 caracteres")]
        public string? Observaciones { get; set; }
    }
}
