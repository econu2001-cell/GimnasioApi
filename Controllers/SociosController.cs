using GimnasioApi.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GimnasioApi.Datos;
using GimnasioApi.Dto;
using GimnasioApi.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    // Este controlador permite consultar los socios del gimnasio
    [ApiController]
    [Route("api/socios")]
    [Authorize(Roles = "ADMIN")]
    public class SociosController : ControllerBase
    {
        private readonly SocioRepository _repository;
        private readonly GimnasioContext _context;
        private readonly PasswordHasher<string> _passwordHasher;


        // Recibimos los servicios necesarios para trabajar con los socios
        public SociosController(
            SocioRepository repository,
            GimnasioContext context)
        {
            _repository = repository;
            _context = context;
            _passwordHasher = new PasswordHasher<string>();
        }

        // Consultamos todos los socios registrados
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var socios = await _repository.ObtenerTodosAsync();

            var resultado = socios.Select(s => new
            {
                s.SocioId,
                s.User.UserName,
                s.User.Email,
                s.FechaNacimiento,
                s.Genero,
                s.AlturaCm,
                s.PesoKg,
                s.IsActive
            });

            return Ok(resultado);
        }

        // Consultamos un socio por su identificador
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var socio = await _repository.ObtenerPorIdAsync(id);

            if (socio == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el socio solicitado"
                });
            }

            return Ok(new
            {
                socio.SocioId,
                socio.User.UserName,
                socio.User.Email,
                socio.FechaNacimiento,
                socio.Genero,
                socio.AlturaCm,
                socio.PesoKg,
                socio.IsActive
            });
        }

        // Registramos un nuevo socio
        [HttpPost]
        public async Task<IActionResult> Registrar(SocioCreateDto datos)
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

            // Buscamos el rol SOCIO
            var rol = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == "SOCIO" && r.IsActive);

            if (rol == null)
            {
                return BadRequest(new
                {
                    mensaje = "No se encontró el rol SOCIO"
                });
            }

            // Creamos el usuario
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

            // Creamos el perfil del socio
            var socio = new Socio
            {
                FechaNacimiento = datos.FechaNacimiento,
                Genero = datos.Genero,
                AlturaCm = datos.AlturaCm,
                PesoKg = datos.PesoKg,
                EmergenciaNombre = datos.EmergenciaNombre,
                EmergenciaTelefono = datos.EmergenciaTelefono,
                FechaRegistro = DateOnly.FromDateTime(DateTime.Now),
                IsActive = true
            };

            // Guardamos el usuario y su perfil
            await _repository.AgregarConUsuarioAsync(usuario, socio);

            // Asignamos el rol SOCIO al usuario
            var usuarioRol = new UserRole
            {
                UserId = usuario.UserId,
                RoleId = rol.RoleId
            };

            await _context.UserRoles.AddAsync(usuarioRol);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Socio registrado correctamente",
                socioId = socio.SocioId,
                usuario = usuario.UserName,
                rol = rol.Name
            });

        }

        // Actualizamos los datos de un socio
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, SocioUpdateDto datos)
        {
            // Buscamos al socio por su identificador
            var socio = await _repository.ObtenerPorIdAsync(id);

            if (socio == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el socio solicitado"
                });
            }

            // Actualizamos los datos personales del socio
            socio.FechaNacimiento = datos.FechaNacimiento;
            socio.Genero = datos.Genero;
            socio.AlturaCm = datos.AlturaCm;
            socio.PesoKg = datos.PesoKg;
            socio.EmergenciaNombre = datos.EmergenciaNombre;
            socio.EmergenciaTelefono = datos.EmergenciaTelefono;

            // Guardamos los cambios
            await _repository.ActualizarAsync(socio);

            return Ok(new
            {
                mensaje = "Socio actualizado correctamente",
                socioId = socio.SocioId
            });
        }

        // Desactivamos un socio
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            // Buscamos al socio por su identificador
            var socio = await _repository.ObtenerPorIdAsync(id);

            if (socio == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el socio solicitado"
                });
            }

            // Cambiamos el estado del socio
            socio.IsActive = false;

            // También desactivamos su usuario
            socio.User.IsActive = false;

            // Guardamos los cambios
            await _repository.ActualizarAsync(socio);

            return Ok(new
            {
                mensaje = "Socio desactivado correctamente",
                socioId = socio.SocioId
            });
        }


    }
}