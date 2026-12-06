using Ehgezly.Application.Interfaces.Iserv;
using Ehgezly.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ehgezly.Infrastructure.Identity
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime ExpiresAt) GenerateToken(ApplicationUser user, IList<string> roles)
        {
            var jwt = _configuration.GetSection("Jwt");

            var keyText = jwt["Key"]
                ?? throw new InvalidOperationException("Jwt:Key is missing from configuration.");
            var keyBytes = Encoding.UTF8.GetBytes(keyText);
            if (keyBytes.Length < 32)
                throw new InvalidOperationException("Jwt:Key must be at least 32 characters.");

            var minutes = int.TryParse(jwt["ExpiryMinutes"], out var m) ? m : 60;
            var expiresAt = DateTime.UtcNow.AddMinutes(minutes);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Name, user.UserName ?? string.Empty)
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}