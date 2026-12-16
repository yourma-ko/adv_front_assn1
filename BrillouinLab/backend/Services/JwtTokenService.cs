using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BrillouinRecommendation.DTOs.Auth;
using BrillouinRecommendation.DTOs.Users;
using BrillouinRecommendation.Models;
using BrillouinRecommendation.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BrillouinRecommendation.Services;

public sealed class JwtTokenService(IOptions<JwtSettings> options)
{
    public AuthResponse CreateToken(User user)
    {
        var settings = options.Value;
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(settings.AccessTokenMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("role", user.Role)
            }),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(descriptor);

        return new AuthResponse(
            handler.WriteToken(token),
            "Bearer",
            expiresAt,
            UserResponse.FromUser(user));
    }
}
