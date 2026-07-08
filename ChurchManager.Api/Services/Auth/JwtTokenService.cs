using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ChurchManager.Api.Authorization;
using ChurchManager.Api.Models.Auth;
using Microsoft.IdentityModel.Tokens;

namespace ChurchManager.Api.Services.Auth;

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public string GenerateToken(Utilisateur utilisateur, string profil, IEnumerable<string> permissions)
    {
        var jwtConfig = configuration.GetSection("Jwt");
        var secret = jwtConfig["Key"] ?? throw new InvalidOperationException("Jwt:Key is missing in configuration.");
        var issuer = jwtConfig["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is missing in configuration.");
        var audience = jwtConfig["Audience"] ?? throw new InvalidOperationException("Jwt:Audience is missing in configuration.");
        var expiresInMinutes = int.TryParse(jwtConfig["ExpiresInMinutes"], out var minutes) ? minutes : 180;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, utilisateur.UtilisateurId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, utilisateur.Username),
            new(ClaimTypes.NameIdentifier, utilisateur.UtilisateurId.ToString()),
            new(ClaimTypes.Name, utilisateur.Username),
            new(ClaimTypes.Role, profil),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var permission in permissions.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim(AuthorizationPolicies.PermissionClaimType, permission));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
