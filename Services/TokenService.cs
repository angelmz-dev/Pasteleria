using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Services
{
    public class TokenService : ITokenService
    {
        public const string JwtPlaceholder = "REPLACE_WITH_USER_SECRETS_OR_ENV_VAR";
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static byte[] ObtenerClaveFirmadoBytes(IConfiguration configuration)
        {
            var jwtKey = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey) ||
                string.Equals(jwtKey, JwtPlaceholder, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Jwt:Key no está configurada. En desarrollo ejecuta: dotnet user-secrets set \"Jwt:Key\" \"<tu-llave-segura-minimo-32-caracteres>\"");
            }

            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key debe tener al menos 32 bytes (32 caracteres ASCII) para firmar tokens HMAC-SHA256.");
            }

            return keyBytes;
        }

        public string GenerarToken(Usuarios usuario)
        {
            var rolNormalizado = Roles.Normalizar(usuario.Rol);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, rolNormalizado)
            };

            var llaveSecreta = new SymmetricSecurityKey(ObtenerClaveFirmadoBytes(_configuration));
            var credenciales = new SigningCredentials(llaveSecreta, SecurityAlgorithms.HmacSha256Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: credenciales
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

