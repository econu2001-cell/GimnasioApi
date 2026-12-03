
using GimnasioApi.Datos;
using GimnasioApi.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly GimnasioContext _context;
        private readonly TokenService _tokenService;
        private readonly PasswordHasher<string> _passwordHasher;

        // Recibimos los servicios necesarios para el inicio de sesión
        public AuthController(
            GimnasioContext context,
            TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<string>();
        }

        // Método para iniciar sesión
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto datos)
        {
            // Buscamos al usuario por su nombre
            var usuario = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.NormalizedUserName == datos.UserName.ToUpper());

            // Verificamos si el usuario existe y está activo
            if (usuario == null || !usuario.IsActive)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos"
                });
            }

            // Verificamos que la contraseña coincida con el hash guardado
            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario.UserName,
                usuario.PasswordHash,
                datos.Password
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos"
                });
            }

            // Consultamos el rol activo del usuario
            var rol = await _context.UserRoles
                .Where(ur => ur.UserId == usuario.UserId && ur.Role.IsActive)
                .Select(ur => ur.Role.Name)
                .FirstOrDefaultAsync();

            if (rol == null)
            {
                return Unauthorized(new
                {
                    mensaje = "El usuario no tiene un rol asignado"
                });
            }

            // Actualizamos la fecha del último inicio de sesión
            usuario.LastLoginAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Generamos el token JWT del usuario
            var token = _tokenService.GenerarToken(
                usuario.UserId,
                usuario.UserName,
                rol
            );

            return Ok(new
            {
                mensaje = "Inicio de sesión correcto",
                usuario = usuario.UserName,
                rol = rol,
                token = token
            });
        }

    }


}

