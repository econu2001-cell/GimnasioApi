
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GimnasioApi.Datos;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite administrar las membresías del gimnasio
    [ApiController]
    [Route("api/membresias")]
    [Authorize(Roles = "ADMIN")]
    public class MembresiasController : ControllerBase
    {
        private readonly MembresiaRepository _repository;
        private readonly GimnasioContext _context;

        // Recibimos los servicios necesarios para trabajar con las membresías
        public MembresiasController(
            MembresiaRepository repository,
            GimnasioContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Consultamos todas las membresías registradas
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var membresias = await _repository.ObtenerTodasAsync();

            return Ok(membresias);
        }

        // Consultamos una membresía por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var membresia = await _repository.ObtenerPorIdAsync(id);

            if (membresia == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la membresía solicitada"
                });
            }

            return Ok(membresia);
        }

        // Registramos una nueva membresía
        [HttpPost]
        public async Task<IActionResult> Registrar(MembresiaCreateDto datos)
        {
            // Verificamos si el nombre ya está registrado
            var existe = await _context.Membresias
                .AnyAsync(m => m.Nombre == datos.Nombre);

            if (existe)
            {
                return BadRequest(new
                {
                    mensaje = "Ya existe una membresía con ese nombre"
                });
            }

            // Creamos la nueva membresía
            var membresia = new Membresia
            {
                Nombre = datos.Nombre,
                Descripcion = datos.Descripcion,
                DuracionDias = datos.DuracionDias,
                Precio = datos.Precio,
                EsRenovable = datos.EsRenovable,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            // Guardamos la membresía
            await _repository.AgregarAsync(membresia);

            return Ok(new
            {
                mensaje = "Membresía registrada correctamente",
                membresiaId = membresia.MembresiaId,
                nombre = membresia.Nombre
            });
        }

        // Actualizamos los datos de una membresía
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id,
            MembresiaUpdateDto datos)
        {
            var membresia = await _repository.ObtenerPorIdAsync(id);

            if (membresia == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la membresía solicitada"
                });
            }

            // Verificamos si el nombre pertenece a otra membresía
            var existe = await _context.Membresias
                .AnyAsync(m =>
                    m.Nombre == datos.Nombre &&
                    m.MembresiaId != id);

            if (existe)
            {
                return BadRequest(new
                {
                    mensaje = "Ya existe otra membresía con ese nombre"
                });
            }

            // Actualizamos los datos de la membresía
            membresia.Nombre = datos.Nombre;
            membresia.Descripcion = datos.Descripcion;
            membresia.DuracionDias = datos.DuracionDias;
            membresia.Precio = datos.Precio;
            membresia.EsRenovable = datos.EsRenovable;

            await _repository.ActualizarAsync(membresia);

            return Ok(new
            {
                mensaje = "Membresía actualizada correctamente",
                membresiaId = membresia.MembresiaId
            });
        }

        // Desactivamos una membresía
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var membresia = await _repository.ObtenerPorIdAsync(id);

            if (membresia == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la membresía solicitada"
                });
            }

            membresia.IsActive = false;

            await _repository.ActualizarAsync(membresia);

            return Ok(new
            {
                mensaje = "Membresía desactivada correctamente",
                membresiaId = membresia.MembresiaId
            });
        }
    }
}
