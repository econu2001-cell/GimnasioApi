
using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para actualizar una membresía
    public class MembresiaUpdateDto
    {
        [Required(ErrorMessage = "El nombre de la membresía es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres")]
        public string Nombre { get; set; } = null!;

        [StringLength(300, ErrorMessage = "La descripción no debe superar los 300 caracteres")]
        public string? Descripcion { get; set; }

        [Range(1, 3650, ErrorMessage = "La duración debe ser mayor a cero")]
        public int DuracionDias { get; set; }

        [Range(typeof(decimal), "0", "999999", ErrorMessage = "El precio no puede ser negativo")]
        public decimal Precio { get; set; }

        public bool EsRenovable { get; set; }
    }
}
