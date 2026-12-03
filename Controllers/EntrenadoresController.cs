
using GimnasioApi.Datos;
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al entrenador consultar sus socios y registrar asistencias
    [ApiController]
    [Route("api/entrenadores")]
    [Authorize(Roles = "ENTRENADOR")]
    public class EntrenadoresController : ControllerBase
    {
        private readonly EntrenadorRepository _repository;
        private readonly GimnasioContext _context;

        // Recibimos los servicios necesarios para trabajar con los entrenadores
        public EntrenadoresController(
            EntrenadorRepository repository,
            GimnasioContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Consultamos los socios asignados al entrenador que inició sesión
        [HttpGet("mis-socios")]
        public async Task<IActionResult> ObtenerMisSocios()
        {
            // Obtenemos el identificador del usuario desde el token JWT
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Buscamos el perfil del entrenador
            var entrenador = await _repository.ObtenerPorUsuarioIdAsync(userId);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador"
                });
            }

            // Consultamos solamente sus socios asignados
            var socios = await _repository.ObtenerSociosAsignadosAsync(
                entrenador.EntrenadorId
            );

            var resultado = socios.Select(s => new
            {
                s.SocioId,
                s.User.UserName,
                s.User.Email,
                s.FechaNacimiento,
                s.Genero,
                s.IsActive
            });

            return Ok(resultado);
        }

        // Consultamos los datos de un socio asignado al entrenador
        [HttpGet("mis-socios/{socioId}")]
        public async Task<IActionResult> ObtenerSocioAsignado(int socioId)
        {
            // Obtenemos el identificador del usuario desde el token JWT
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Buscamos el perfil del entrenador
            var entrenador = await _repository.ObtenerPorUsuarioIdAsync(userId);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador"
                });
            }

            // Verificamos que el socio esté asignado al entrenador
            var asignado = await _repository.SocioEstaAsignadoAsync(
                socioId,
                entrenador.EntrenadorId
            );

            if (!asignado)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el socio asignado"
                });
            }

            // Buscamos los datos del socio
            var socio = await _context.Socios
                .FindAsync(socioId);

            if (socio == null || !socio.IsActive)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el socio"
                });
            }

            return Ok(new
            {
                socio.SocioId,
                socio.FechaNacimiento,
                socio.Genero,
                socio.AlturaCm,
                socio.PesoKg,
                socio.EmergenciaNombre,
                socio.EmergenciaTelefono
            });
        }

        // Registramos la asistencia de un socio asignado
        [HttpPost("asistencias")]
        public async Task<IActionResult> RegistrarAsistencia(
            AsistenciaCreateDto datos)
        {
            // Obtenemos el identificador del usuario desde el token JWT
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Buscamos el perfil del entrenador
            var entrenador = await _repository.ObtenerPorUsuarioIdAsync(userId);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador"
                });
            }

            // Verificamos que el socio esté asignado al entrenador
            var asignado = await _repository.SocioEstaAsignadoAsync(
                datos.SocioId,
                entrenador.EntrenadorId
            );

            if (!asignado)
            {
                return BadRequest(new
                {
                    mensaje = "El socio no está asignado a este entrenador"
                });
            }

            // Creamos el registro de asistencia
            var asistencia = new Asistencia
            {
                SocioId = datos.SocioId,
                FechaHoraEntrada = DateTime.Now,
                Observaciones = datos.Observaciones,
                RegistradaPorUserId = userId
            };

            // Guardamos la asistencia
            await _repository.RegistrarAsistenciaAsync(asistencia);

            return Ok(new
            {
                mensaje = "Asistencia registrada correctamente",
                asistenciaId = asistencia.AsistenciaId,
                socioId = asistencia.SocioId,
                fechaHoraEntrada = asistencia.FechaHoraEntrada,
                registradaPorUserId = asistencia.RegistradaPorUserId
            });
        }
    }
}
