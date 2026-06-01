using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SimpleEDMS.interfaces;
using SimpleEDMS.model;

namespace SimpleEDMS.services;

public class JwtTokenService(IOptions<JwtOptions> jwtOptions, TimeProvider timeProvider) : IJwtTokenService
{
    public AuthToken CreateToken(Worker worker)
    {
        var options = jwtOptions.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddHours(options.ExpirationHours);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, worker.Id.ToString()),
            new(ClaimTypes.NameIdentifier, worker.Id.ToString()),
            new(ClaimTypes.Name, worker.FullName),
            new(ClaimTypes.Email, worker.Email),
            new("position", worker.Position.ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthToken
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}
