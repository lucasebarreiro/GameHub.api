using GameHub.api.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GameHub.api.Helpers;

public class JwtTokenGenerator (IConfiguration configuration) //el Configuration permite leer appsettings.json
{
    // Método que genera el token JWT
    // Recibe un usuario ya autenticado
    public string GenerateToken(User user)
    {
        // Obtenemos la sección "Jwt" del appsettings.json
        var jwtSettings = configuration.GetSection("Jwt");

        // Creamos los claims que van dentro del token
        // Los claims representan información del usuario
        var claims = new[]
        {
                // Identificador único del usuario
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

                // Nombre de usuario
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),

                // Rol del usuario (permite usar [Authorize(Roles = "Admin")])
                new Claim(ClaimTypes.Role, user.Role)
            };

        // Convertimos la clave secreta a bytes
        // Esta clave se usa para firmar el token
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
        );

        // Definimos el algoritmo de firmado
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        // Creamos el token JWT
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],           // Quién emite el token
            audience: jwtSettings["Audience"],       // Quién lo consume
            claims: claims,                          // Datos del usuario
            expires: DateTime.UtcNow.AddMinutes(     // Tiempo de expiración
                int.Parse(jwtSettings["DurationInMinutes"]!)
            ),
            signingCredentials: credentials          // Firma del token
        );

        // Convertimos el token a string y lo devolvemos
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
