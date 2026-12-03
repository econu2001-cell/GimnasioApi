
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al administrador y al entrenador gestionar las rutinas
    [ApiController]
    [Route("api/rutinas")]
    [Authorize(Roles = "ADMIN,ENTRENADOR")]
    public class RutinasController : ControllerBase
    {
        private readonly RutinaRepository _repository;
        private readonly EntrenadorRepository _entrenadorRepository;
        private readonly GimnasioApi.Datos.GimnasioContext _context;

        public RutinasController(
            RutinaRepository repository,
            GimnasioApi.Datos.GimnasioContext context,
            EntrenadorRepository entrenadorRepository)
        {
            _repository = repository;
            _context = context;
            _entrenadorRepository = entrenadorRepository;
        }

        // Obtenemos el entrenador que inició sesión
        private async Task<Entrenadore?> ObtenerEntrenadorActual()
        {
            // Obtenemos el identificador del usuario desde el token
            var userIdTexto = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdTexto, out int userId))
            {
                return null;
            }

            // Buscamos el perfil del entrenador
            return await _entrenadorRepository.ObtenerPorUsuarioIdAsync(userId);
        }

        // Consultamos todas las rutinas registradas
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var rutinas = await _repository.ObtenerTodasAsync();

            // Si es entrenador, mostramos solo las rutinas de sus socios asignados
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Consultamos los socios asignados al entrenador
                var sociosAsignados = await _entrenadorRepository
                    .ObtenerSociosAsignadosAsync(entrenador.EntrenadorId);

                // Obtenemos los identificadores de los socios asignados
                var idsSocios = sociosAsignados.Select(s => s.SocioId).ToList();

                // Filtramos las rutinas de esos socios
                rutinas = rutinas
                    .Where(r => idsSocios.Contains(r.SocioId))
                    .ToList();
            }

            var resultado = rutinas.Select(r => new
            {
                r.RutinaId,
                r.SocioId,
                socio = r.Socio.User.UserName,
                r.EntrenadorId,
                entrenador = r.Entrenador != null ? r.Entrenador.User.UserName : null,
                r.Nombre,
                r.Objetivo,
                r.FechaInicio,
                r.FechaFin,
                r.Activa
            });

            return Ok(resultado);
        }

        // Consultamos una rutina por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var rutina = await _repository.ObtenerPorIdAsync(id);

            if (rutina == null)
            {
                return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
            }

            // Verificamos si el usuario es entrenador
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Verificamos si el socio está asignado al entrenador
                var estaAsignado = await _entrenadorRepository.SocioEstaAsignadoAsync(
                    rutina.SocioId,
                    entrenador.EntrenadorId
                );

                if (!estaAsignado)
                {
                    return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
                }
            }

            var resultado = new
            {
                rutina.RutinaId,
                rutina.SocioId,
                rutina.EntrenadorId,
                rutina.Nombre,
                rutina.Objetivo,
                rutina.FechaInicio,
                rutina.FechaFin,
                rutina.Activa,
                ejercicios = rutina.RutinaEjercicios
                    .OrderBy(re => re.Orden)
                    .Select(re => new
                    {
                        re.EjercicioId,
                        nombre = re.Ejercicio.Nombre,
                        re.Orden,
                        re.Series,
                        re.Repeticiones,
                        re.PesoObjetivoKg,
                        re.DuracionSegundos,
                        re.DescansoSegundos,
                        re.Notas
                    })
            };

            return Ok(resultado);
        }

        // Registramos una nueva rutina
        [HttpPost]
        public async Task<IActionResult> Registrar(RutinaCreateDto datos)
        {
            var socio = await _context.Socios
                .FirstOrDefaultAsync(s => s.SocioId == datos.SocioId && s.IsActive);

            if (socio == null)
            {
                return BadRequest(new { mensaje = "El socio no existe o está inactivo" });
            }

            // Verificamos si el usuario es entrenador
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Verificamos si el socio está asignado al entrenador
                var estaAsignado = await _entrenadorRepository.SocioEstaAsignadoAsync(
                    datos.SocioId,
                    entrenador.EntrenadorId
                );

                if (!estaAsignado)
                {
                    return BadRequest(new { mensaje = "No puede registrar rutinas para un socio que no tiene asignado" });
                }

                // Asignamos automáticamente la rutina al entrenador actual
                datos.EntrenadorId = entrenador.EntrenadorId;
            }

            // Verificamos que el entrenador exista y esté activo
            if (datos.EntrenadorId.HasValue)
            {
                var entrenador = await _context.Entrenadores
                    .FirstOrDefaultAsync(e =>
                        e.EntrenadorId == datos.EntrenadorId.Value && e.IsActive);

                if (entrenador == null)
                {
                    return BadRequest(new { mensaje = "El entrenador no existe o está inactivo" });
                }
            }

            // Verificamos que la fecha final no sea anterior a la inicial
            if (datos.FechaFin.HasValue && datos.FechaFin.Value < datos.FechaInicio)
            {
                return BadRequest(new { mensaje = "La fecha final no puede ser anterior a la fecha de inicio" });
            }

            var rutina = new Rutina
            {
                SocioId = datos.SocioId,
                EntrenadorId = datos.EntrenadorId,
                Nombre = datos.Nombre.Trim(),
                Objetivo = datos.Objetivo,
                FechaInicio = datos.FechaInicio,
                FechaFin = datos.FechaFin,
                Activa = true,
                CreatedAt = DateTime.Now
            };

            await _repository.AgregarAsync(rutina);

            return Ok(new
            {
                mensaje = "Rutina registrada correctamente",
                rutinaId = rutina.RutinaId
            });
        }

        // Actualizamos los datos de una rutina
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, RutinaUpdateDto datos)
        {
            var rutina = await _repository.ObtenerPorIdAsync(id);

            if (rutina == null)
            {
                return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
            }

            // Verificamos si el usuario es entrenador
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Verificamos si el socio está asignado al entrenador
                var estaAsignado = await _entrenadorRepository.SocioEstaAsignadoAsync(
                    rutina.SocioId,
                    entrenador.EntrenadorId
                );

                if (!estaAsignado)
                {
                    return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
                }
            }

            // Verificamos que la fecha final no sea anterior a la inicial
            if (datos.FechaFin.HasValue && datos.FechaFin.Value < datos.FechaInicio)
            {
                return BadRequest(new { mensaje = "La fecha final no puede ser anterior a la fecha de inicio" });
            }

            rutina.Nombre = datos.Nombre.Trim();
            rutina.Objetivo = datos.Objetivo;
            rutina.FechaInicio = datos.FechaInicio;
            rutina.FechaFin = datos.FechaFin;
            rutina.Activa = datos.Activa;

            await _repository.ActualizarAsync(rutina);

            return Ok(new
            {
                mensaje = "Rutina actualizada correctamente",
                rutinaId = rutina.RutinaId
            });
        }

        // Agregamos un ejercicio a una rutina
        [HttpPost("{rutinaId}/ejercicios")]
        public async Task<IActionResult> AgregarEjercicio(
            int rutinaId,
            RutinaEjercicioCreateDto datos)
        {
            // Buscamos la rutina
            var rutina = await _repository.ObtenerPorIdAsync(rutinaId);

            if (rutina == null || !rutina.Activa)
            {
                return NotFound(new { mensaje = "No se encontró una rutina activa" });
            }

            // Verificamos si el usuario es entrenador
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Verificamos si el socio está asignado al entrenador
                var estaAsignado = await _entrenadorRepository.SocioEstaAsignadoAsync(
                    rutina.SocioId,
                    entrenador.EntrenadorId
                );

                if (!estaAsignado)
                {
                    return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
                }
            }

            // Verificamos que el ejercicio exista y esté activo
            var ejercicio = await _context.Ejercicios
                .FirstOrDefaultAsync(e =>
                    e.EjercicioId == datos.EjercicioId && e.IsActive);

            if (ejercicio == null)
            {
                return BadRequest(new { mensaje = "El ejercicio no existe o está inactivo" });
            }

            // Verificamos que el ejercicio no esté agregado a la rutina
            var existe = await _context.RutinaEjercicios
                .AnyAsync(re =>
                    re.RutinaId == rutinaId &&
                    re.EjercicioId == datos.EjercicioId);

            if (existe)
            {
                return BadRequest(new { mensaje = "El ejercicio ya está agregado a esta rutina" });
            }

            // Creamos la relación entre la rutina y el ejercicio
            var rutinaEjercicio = new RutinaEjercicio
            {
                RutinaId = rutinaId,
                EjercicioId = datos.EjercicioId,
                Orden = datos.Orden,
                Series = datos.Series,
                Repeticiones = datos.Repeticiones,
                PesoObjetivoKg = datos.PesoObjetivoKg,
                DuracionSegundos = datos.DuracionSegundos,
                DescansoSegundos = datos.DescansoSegundos,
                Notas = datos.Notas
            };

            await _context.RutinaEjercicios.AddAsync(rutinaEjercicio);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Ejercicio agregado correctamente a la rutina",
                rutinaId = rutinaId,
                ejercicioId = datos.EjercicioId
            });
        }

        // Desactivamos una rutina sin eliminarla de la base de datos
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rutina = await _repository.ObtenerPorIdAsync(id);

            if (rutina == null)
            {
                return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
            }

            // Verificamos si el usuario es entrenador
            if (User.IsInRole("ENTRENADOR"))
            {
                var entrenador = await ObtenerEntrenadorActual();

                if (entrenador == null)
                {
                    return NotFound(new { mensaje = "No se encontró el perfil del entrenador" });
                }

                // Verificamos si el socio está asignado al entrenador
                var estaAsignado = await _entrenadorRepository.SocioEstaAsignadoAsync(
                    rutina.SocioId,
                    entrenador.EntrenadorId
                );

                if (!estaAsignado)
                {
                    return NotFound(new { mensaje = "No se encontró la rutina solicitada" });
                }
            }

            rutina.Activa = false;

            await _repository.ActualizarAsync(rutina);

            return Ok(new
            {
                mensaje = "Rutina desactivada correctamente",
                rutinaId = rutina.RutinaId
            });
        }
    }
}
