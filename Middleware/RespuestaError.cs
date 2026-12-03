
namespace GimnasioApi.Middleware
{
    // Esta clase define la respuesta que se enviará cuando ocurra un error
    public class RespuestaError
    {
        // Código HTTP del error
        public int CodigoEstado { get; set; }

        // Mensaje que explica el error
        public string Mensaje { get; set; } = null!;

        // Ruta donde ocurrió el error
        public string Ruta { get; set; } = null!;
    }
}
