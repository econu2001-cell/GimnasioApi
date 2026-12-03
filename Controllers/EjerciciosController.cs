
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al administrador gestionar ejercicios
    [ApiController]
    [Route("api/ejercicios")]
    [Authorize(Roles = "ADMIN")]
    public class EjerciciosController : ControllerBase
    {
        private readonly EjercicioRepository _repository;

        public EjerciciosController(EjercicioRepository repository)
        {
            _repository = repository;
        }

        // Consultamos todos los ejercicios registrados
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var ejercicios = await _repository.ObtenerTodosAsync();
            return Ok(ejercicios);
        }

        // Consultamos un ejercicio por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var ejercicio = await _repository.ObtenerPorIdAsync(id);

            if (ejercicio == null)
            {
                return NotFound(new { mensaje = "No se encontró el ejercicio solicitado" });
            }

            return Ok(ejercicio);
        }

        // Registramos un nuevo ejercicio
        [HttpPost]
        public async Task<IActionResult> Registrar(EjercicioCreateDto datos)
        {
            var nombre = datos.Nombre.Trim();

            var existe = await _repository.ExisteNombreAsync(nombre);

            if (existe)
            {
                return BadRequest(new { mensaje = "Ya existe un ejercicio con ese nombre" });
            }

            var ejercicio = new Ejercicio
            {
                Nombre = nombre,
                Descripcion = datos.Descripcion,
                GrupoMuscular = datos.GrupoMuscular,
                IsActive = true
            };

            await _repository.AgregarAsync(ejercicio);

            return Ok(new
            {
                mensaje = "Ejercicio registrado correctamente",
                ejercicioId = ejercicio.EjercicioId
            });
        }

        // Actualizamos los datos de un ejercicio
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, EjercicioCreateDto datos)
        {
            var ejercicio = await _repository.ObtenerPorIdAsync(id);

            if (ejercicio == null)
            {
                return NotFound(new { mensaje = "No se encontró el ejercicio solicitado" });
            }

            var nombre = datos.Nombre.Trim();

            var existe = await _repository.ExisteOtroNombreAsync(nombre, id);

            if (existe)
            {
                return BadRequest(new { mensaje = "Ya existe otro ejercicio con ese nombre" });
            }

            ejercicio.Nombre = nombre;
            ejercicio.Descripcion = datos.Descripcion;
            ejercicio.GrupoMuscular = datos.GrupoMuscular;

            await _repository.ActualizarAsync(ejercicio);

            return Ok(new
            {
                mensaje = "Ejercicio actualizado correctamente",
                ejercicioId = ejercicio.EjercicioId
            });
        }

        // Desactivamos un ejercicio sin eliminarlo de la base de datos
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var ejercicio = await _repository.ObtenerPorIdAsync(id);

            if (ejercicio == null)
            {
                return NotFound(new { mensaje = "No se encontró el ejercicio solicitado" });
            }

            ejercicio.IsActive = false;

            await _repository.ActualizarAsync(ejercicio);

            return Ok(new
            {
                mensaje = "Ejercicio desactivado correctamente",
                ejercicioId = ejercicio.EjercicioId
            });
        }
    }
}
