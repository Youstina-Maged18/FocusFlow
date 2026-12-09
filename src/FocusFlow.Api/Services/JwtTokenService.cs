using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FocusFlow.Api.Configuration;
using FocusFlow.Api.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FocusFlow.Api.Services {
    public interface IJwtTokenService {
        (string Token, DateTimeOffset ExpiresAt) CreateToken(User user);
    }

    public class JwtTokenService : IJwtTokenService {
        private readonly JwtSettings _settings;

        public JwtTokenService(IOptions<JwtSettings> options) {
            _settings = options.Value;
        }

        public (string Token, DateTimeOffset ExpiresAt) CreateToken(User user) {
            var expiresAt = DateTimeOffset.UtcNow
                .AddMinutes(_settings.ExpirationMinutes);

            var claims = new List<Claim> {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Name, user.Name)
            };

            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.Key));

            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt.UtcDateTime,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
