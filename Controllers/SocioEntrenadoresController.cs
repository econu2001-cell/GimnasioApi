
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al administrador asignar socios a entrenadores
    [ApiController]
    [Route("api/socio-entrenadores")]
    [Authorize(Roles = "ADMIN")]
    public class SocioEntrenadoresController : ControllerBase
    {
        private readonly SocioEntrenadorRepository _repository;
        private readonly GimnasioApi.Datos.GimnasioContext _context;

        public SocioEntrenadoresController(
            SocioEntrenadorRepository repository,
            GimnasioApi.Datos.GimnasioContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Consultamos todas las asignaciones
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var asignaciones = await _repository.ObtenerTodasAsync();

            var resultado = asignaciones.Select(se => new
            {
                se.SocioId,
                socio = se.Socio.User.UserName,
                se.EntrenadorId,
                entrenador = se.Entrenador.User.UserName,
                se.FechaAsignacion,
                se.Activo
            });

            return Ok(resultado);
        }

        // Registramos una nueva asignación
        [HttpPost]
        public async Task<IActionResult> Asignar(SocioEntrenadorCreateDto datos)
        {
            // Verificamos que el socio exista y esté activo
            var socio = await _context.Socios
                .FirstOrDefaultAsync(s =>
                    s.SocioId == datos.SocioId && s.IsActive);

            if (socio == null)
            {
                return NotFound(new { mensaje = "No se encontró el socio activo" });
            }

            // Verificamos que el entrenador exista y esté activo
            var entrenador = await _context.Entrenadores
                .FirstOrDefaultAsync(e =>
                    e.EntrenadorId == datos.EntrenadorId && e.IsActive);

            if (entrenador == null)
            {
                return NotFound(new { mensaje = "No se encontró el entrenador activo" });
            }

            // Verificamos si la asignación ya existe
            var existe = await _context.SocioEntrenadors
                .AnyAsync(se =>
                    se.SocioId == datos.SocioId &&
                    se.EntrenadorId == datos.EntrenadorId);

            if (existe)
            {
                return BadRequest(new { mensaje = "Esta asignación ya existe" });
            }

            // Creamos la asignación del socio al entrenador
            var asignacion = new SocioEntrenador
            {
                SocioId = datos.SocioId,
                EntrenadorId = datos.EntrenadorId,
                FechaAsignacion = DateOnly.FromDateTime(DateTime.Now),
                Activo = true
            };

            await _repository.AgregarAsync(asignacion);

            return Ok(new
            {
                mensaje = "Socio asignado al entrenador correctamente",
                socioId = asignacion.SocioId,
                entrenadorId = asignacion.EntrenadorId
            });
        }
    }
}
