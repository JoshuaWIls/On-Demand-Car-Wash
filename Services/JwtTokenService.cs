using GreenCarWash.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Generates signed JWT tokens using the secret and expiry configured in appsettings.json.
    /// IConfiguration is injected via constructor (Dependency Injection).
    /// </summary>
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        // Constructor Injection — IConfiguration provided by DI container
        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(int userId, string role)
        {
            var secret      = _configuration["JwtSettings:Secret"]
                              ?? throw new InvalidOperationException("JWT secret is not configured.");
            var expiryMins  = int.Parse(_configuration["JwtSettings:ExpiryMinutes"] ?? "60");
            var issuer      = _configuration["JwtSettings:Issuer"] ?? "GreenCarWash";
            var audience    = _configuration["JwtSettings:Audience"] ?? "GreenCarWashUsers";

            var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,  userId.ToString()),
                new Claim(ClaimTypes.NameIdentifier,    userId.ToString()),
                new Claim(ClaimTypes.Role,              role),
                new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat,
                          DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                          ClaimValueTypes.Integer64)
            };

            var token = new JwtSecurityToken(
                issuer:             issuer,
                audience:           audience,
                claims:             claims,
                notBefore:          DateTime.UtcNow,
                expires:            DateTime.UtcNow.AddMinutes(expiryMins),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
