
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace GimnasioApi.Datos
{
    // Esta clase se encarga de generar los tokens JWT
    public class TokenService(
        SymmetricSecurityKey key,
        string issuer,
        string audience,
        int durationInMinutes)
    {
        // Método que genera el token para el usuario autenticado
        public string GenerarToken(int userId, string usuario, string rol)
        {
            // Guardamos los datos del usuario dentro del token
            var claims = new List<Claim>
            {
                new("userId", userId.ToString()),
                new("unique_name", usuario),
                new("role", rol)
            };

            // Creamos el token con su tiempo de duración
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(durationInMinutes),
                signingCredentials: new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                )
            );

            // Convertimos el token a una cadena de texto
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
