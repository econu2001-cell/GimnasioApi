using System.ComponentModel.DataAnnotations;

namespace GimnasioApi.Dto
{
    // Esta clase recibe los datos para actualizar un socio
    public class SocioUpdateDto
    {
        public DateOnly? FechaNacimiento { get; set; }

        public string? Genero { get; set; }

        public decimal? AlturaCm { get; set; }

        public decimal? PesoKg { get; set; }

        public string? EmergenciaNombre { get; set; }

        public string? EmergenciaTelefono { get; set; }
    }
}