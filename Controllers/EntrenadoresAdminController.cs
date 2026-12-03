
using GimnasioApi.Datos;
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite al administrador gestionar entrenadores
    [ApiController]
    [Route("api/admin/entrenadores")]
    [Authorize(Roles = "ADMIN")]
    public class EntrenadoresAdminController : ControllerBase
    {
        private readonly AdministradorEntrenadorRepository _repository;
        private readonly GimnasioContext _context;
        private readonly PasswordHasher<string> _passwordHasher;

        // Recibimos los servicios necesarios para administrar entrenadores
        public EntrenadoresAdminController(
            AdministradorEntrenadorRepository repository,
            GimnasioContext context)
        {
            _repository = repository;
            _context = context;
            _passwordHasher = new PasswordHasher<string>();
        }

        // Consultamos todos los entrenadores registrados
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var entrenadores = await _repository.ObtenerTodosAsync();

            var resultado = entrenadores.Select(e => new
            {
                e.EntrenadorId,
                e.User.UserName,
                e.User.Email,
                e.User.PhoneNumber,
                e.Especialidad,
                e.Certificaciones,
                e.FechaIngreso,
                e.IsActive
            });

            return Ok(resultado);
        }

        // Consultamos un entrenador por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var entrenador = await _repository.ObtenerPorIdAsync(id);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador solicitado"
                });
            }

            return Ok(new
            {
                entrenador.EntrenadorId,
                entrenador.User.UserName,
                entrenador.User.Email,
                entrenador.User.PhoneNumber,
                entrenador.Especialidad,
                entrenador.Certificaciones,
                entrenador.FechaIngreso,
                entrenador.IsActive
            });
        }

        // Registramos un nuevo entrenador
        [HttpPost]
        public async Task<IActionResult> Registrar(EntrenadorCreateDto datos)
        {
            // Verificamos si el nombre de usuario ya existe
            var existeUsuario = await _context.Users
                .AnyAsync(u => u.NormalizedUserName == datos.UserName.ToUpper());

            if (existeUsuario)
            {
                return BadRequest(new
                {
                    mensaje = "El nombre de usuario ya está registrado"
                });
            }

            // Verificamos si el correo ya existe
            var existeCorreo = await _context.Users
                .AnyAsync(u => u.NormalizedEmail == datos.Email.ToUpper());

            if (existeCorreo)
            {
                return BadRequest(new
                {
                    mensaje = "El correo ya está registrado"
                });
            }

            // Buscamos el rol ENTRENADOR
            var rol = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == "ENTRENADOR" && r.IsActive);

            if (rol == null)
            {
                return BadRequest(new
                {
                    mensaje = "No se encontró el rol ENTRENADOR"
                });
            }

            // Creamos el usuario del entrenador
            var usuario = new User
            {
                UserName = datos.UserName,
                NormalizedUserName = datos.UserName.ToUpper(),
                Email = datos.Email,
                NormalizedEmail = datos.Email.ToUpper(),
                PhoneNumber = datos.PhoneNumber,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            // Protegemos la contraseña mediante un hash
            usuario.PasswordHash = _passwordHasher.HashPassword(
                usuario.UserName,
                datos.Password
            );

            // Creamos el perfil del entrenador
            var entrenador = new Entrenadore
            {
                User = usuario,
                Especialidad = datos.Especialidad,
                Certificaciones = datos.Certificaciones,
                FechaIngreso = DateOnly.FromDateTime(DateTime.Now),
                IsActive = true
            };

            // Guardamos el entrenador y su usuario relacionado
            await _repository.AgregarAsync(entrenador);

            // Asignamos el rol ENTRENADOR al usuario
            var usuarioRol = new UserRole
            {
                UserId = usuario.UserId,
                RoleId = rol.RoleId
            };

            await _context.UserRoles.AddAsync(usuarioRol);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Entrenador registrado correctamente",
                entrenadorId = entrenador.EntrenadorId,
                usuario = usuario.UserName,
                rol = rol.Name
            });
        }

        // Actualizamos los datos de un entrenador
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id,
            EntrenadorCreateDto datos)
        {
            var entrenador = await _repository.ObtenerPorIdAsync(id);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador solicitado"
                });
            }

            // Actualizamos los datos del entrenador
            entrenador.Especialidad = datos.Especialidad;
            entrenador.Certificaciones = datos.Certificaciones;
            entrenador.User.PhoneNumber = datos.PhoneNumber;

            await _repository.ActualizarAsync(entrenador);

            return Ok(new
            {
                mensaje = "Entrenador actualizado correctamente",
                entrenadorId = entrenador.EntrenadorId
            });
        }

        // Desactivamos un entrenador
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var entrenador = await _repository.ObtenerPorIdAsync(id);

            if (entrenador == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el entrenador solicitado"
                });
            }

            entrenador.IsActive = false;
            entrenador.User.IsActive = false;

            await _repository.ActualizarAsync(entrenador);

            return Ok(new
            {
                mensaje = "Entrenador desactivado correctamente",
                entrenadorId = entrenador.EntrenadorId
            });
        }
    }
}
