
using GimnasioApi.Datos;
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite asignar membresías a los socios
    [ApiController]
    [Route("api/socio-membresias")]
    [Authorize(Roles = "ADMIN")]
    public class SocioMembresiasController : ControllerBase
    {
        private readonly SocioMembresiaRepository _repository;
        private readonly GimnasioContext _context;

        // Recibimos los servicios necesarios para trabajar con las asignaciones
        public SocioMembresiasController(
            SocioMembresiaRepository repository,
            GimnasioContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Consultamos todas las membresías asignadas
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var asignaciones = await _repository.ObtenerTodasAsync();

            var resultado = asignaciones.Select(sm => new
            {
                sm.SocioMembresiaId,
                sm.SocioId,
                usuario = sm.Socio.User.UserName,
                sm.MembresiaId,
                membresia = sm.Membresia.Nombre,
                sm.FechaInicio,
                sm.FechaFin,
                sm.Estado,
                sm.MontoPagado,
                sm.Notas
            });

            return Ok(resultado);
        }

        // Consultamos una asignación por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var asignacion = await _repository.ObtenerPorIdAsync(id);

            if (asignacion == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la asignación solicitada"
                });
            }

            return Ok(new
            {
                asignacion.SocioMembresiaId,
                asignacion.SocioId,
                usuario = asignacion.Socio.User.UserName,
                asignacion.MembresiaId,
                membresia = asignacion.Membresia.Nombre,
                asignacion.FechaInicio,
                asignacion.FechaFin,
                asignacion.Estado,
                asignacion.MontoPagado,
                asignacion.Notas
            });
        }


        // Consultamos la última membresía de un socio
        [HttpGet("ultima/{socioId}")]
        public async Task<IActionResult> ObtenerUltimaPorSocio(int socioId)
        {
            // Buscamos la última membresía del socio
            var membresia = await _repository.ObtenerUltimaPorSocioAsync(socioId);

            // Verificamos si encontramos información
            if (membresia == null)
            {
                return NotFound(new
                {
                    mensaje = "El socio no tiene membresías registradas"
                });
            }

            // Devolvemos los datos de la última membresía
            return Ok(new
            {
                membresia.SocioId,
                membresia.MembresiaId,
                membresia.Membresia,
                membresia.Estado,
                membresia.FechaInicio,
                membresia.FechaFin
            });
        }


        // Asignamos una membresía a un socio
        [HttpPost]
        public async Task<IActionResult> Registrar(SocioMembresiaCreateDto datos)
        {
            // Verificamos si el socio existe y está activo
            var socio = await _context.Socios
                .FirstOrDefaultAsync(s =>
                    s.SocioId == datos.SocioId && s.IsActive);

            if (socio == null)
            {
                return BadRequest(new
                {
                    mensaje = "No se encontró un socio activo"
                });
            }

            // Verificamos si la membresía existe y está activa
            var membresia = await _context.Membresias
                .FirstOrDefaultAsync(m =>
                    m.MembresiaId == datos.MembresiaId && m.IsActive);

            if (membresia == null)
            {
                return BadRequest(new
                {
                    mensaje = "No se encontró una membresía activa"
                });
            }

            // Calculamos la fecha de vencimiento según su duración
            var fechaFin = datos.FechaInicio.AddDays(membresia.DuracionDias);

            // Creamos la asignación de membresía
            var asignacion = new SocioMembresium
            {
                SocioId = datos.SocioId,
                MembresiaId = datos.MembresiaId,
                FechaInicio = datos.FechaInicio,
                FechaFin = fechaFin,
                Estado = "ACTIVA",
                MontoPagado = datos.MontoPagado,
                Notas = datos.Notas,
                CreatedAt = DateTime.Now
            };

            // Guardamos la asignación
            await _repository.AgregarAsync(asignacion);

            return Ok(new
            {
                mensaje = "Membresía asignada correctamente",
                socioMembresiaId = asignacion.SocioMembresiaId,
                socioId = asignacion.SocioId,
                membresia = membresia.Nombre,
                fechaInicio = asignacion.FechaInicio,
                fechaFin = asignacion.FechaFin,
                estado = asignacion.Estado
            });
        }
    }
}
