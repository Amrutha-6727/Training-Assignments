using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Bajaj.Corporate.Events.Application.Service;

public sealed class TokenGeneratorService(IConfiguration configuration) : ITokenGenerator
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(60);

    public string GenerateToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(user.Role);

        var secret = configuration["BajajJwt:Secret"];
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException("BajajJwt:Secret must be configured with at least 32 UTF-8 bytes.");
        }

        var issuer = configuration["BajajJwt:Issuer"]
            ?? throw new InvalidOperationException("BajajJwt:Issuer is not configured.");
        var audience = configuration["BajajJwt:Audience"]
            ?? throw new InvalidOperationException("BajajJwt:Audience is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.RoleName)
        };
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: now.Add(TokenLifetime),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
