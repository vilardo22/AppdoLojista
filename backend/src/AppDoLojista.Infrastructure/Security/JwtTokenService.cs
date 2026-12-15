using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AppDoLojista.Application.Abstractions;
using AppDoLojista.Application.Settings;
using Microsoft.IdentityModel.Tokens;

namespace AppDoLojista.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(JwtSettings settings) => _settings = settings;

    public string GenerateCustomerToken(Guid tenantId, Guid customerId, string name)
    {
        var claims = new[]
        {
            new Claim("sub", customerId.ToString()),
            new Claim("tenant_id", tenantId.ToString()),
            new Claim("name", name),
            new Claim("role", "customer"),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(_settings.CustomerTokenDays),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
