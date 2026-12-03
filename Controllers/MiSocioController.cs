
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al socio consultar su propia información
    [ApiController]
    [Route("api/mi-socio")]
    [Authorize(Roles = "SOCIO")]
    public class MiSocioController : ControllerBase
    {
        private readonly SocioRepository _repository;

        // Recibimos el repositorio de socios
        public MiSocioController(SocioRepository repository)
        {
            _repository = repository;
        }

        // Consultamos el historial de asistencias del socio
        [HttpGet("mis-asistencias")]
        public async Task<IActionResult> ObtenerMisAsistencias()
        {
            // Obtenemos el identificador del usuario desde el token JWT
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Consultamos solamente las asistencias del usuario autenticado
            var asistencias = await _repository
                .ObtenerAsistenciasPorUsuarioAsync(userId);

            return Ok(asistencias);
        }

        
        // Consultamos las asistencias mediante un procedimiento almacenado
        [HttpGet("mis-asistencias-procedimiento")]
        public async Task<IActionResult> ObtenerMisAsistenciasProcedimiento()
        {
            // Obtenemos el identificador del usuario desde el token
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Buscamos el perfil del socio
            var socio = await _repository.ObtenerSocioPorUsuarioIdAsync(userId);

            if (socio == null)
            {
                return NotFound(new { mensaje = "No se encontró el socio" });
            }

            // Ejecutamos el procedimiento almacenado
            var asistencias = await _repository.ObtenerAsistenciasPorProcedimientoAsync(socio.SocioId);

            // Devolvemos solamente los datos necesarios de cada asistencia
            var resultado = asistencias.Select(a => new
            {
                a.AsistenciaId,
                a.SocioId,
                a.FechaHoraEntrada,
                a.FechaHoraSalida,
                a.Observaciones,
                a.RegistradaPorUserId
            });

            return Ok(resultado);
                    }


        // Consultamos el plan de entrenamiento del socio
        [HttpGet("mi-plan")]
        public async Task<IActionResult> ObtenerMiPlan()
        {
            // Obtenemos el identificador del usuario desde el token JWT
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return Unauthorized();
            }

            // Consultamos solamente las rutinas activas del usuario autenticado
            var rutinas = await _repository
                .ObtenerRutinasPorUsuarioAsync(userId);

            // Mostramos los datos de las rutinas y sus ejercicios
            var resultado = rutinas.Select(r => new
            {
                r.RutinaId,
                r.Nombre,
                r.Objetivo,
                r.FechaInicio,
                r.FechaFin,
                r.Activa,

                ejercicios = r.RutinaEjercicios
                    .OrderBy(re => re.Orden)
                    .Select(re => new
                    {
                        re.EjercicioId,
                        nombre = re.Ejercicio.Nombre,
                        re.Ejercicio.GrupoMuscular,
                        re.Series,
                        re.Repeticiones,
                        re.PesoObjetivoKg,
                        re.DuracionSegundos,
                        re.DescansoSegundos,
                        re.Notas
                    })
            });

            return Ok(resultado);
        }
    }
}
