using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;
using Microsoft.IdentityModel.Tokens;

namespace EnglobaSystem.Api.Infrastructure.Services;

public sealed class TokenService(IConfiguration config) : ITokenService
{
    public string GenerateToken(User user)
    {
        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(config["Jwt:Key"]!);

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.Role, user.AccessLevel.ToString()) 
            }),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = credentials
        };

        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
}