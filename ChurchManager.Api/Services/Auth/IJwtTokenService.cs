using ChurchManager.Api.Models.Auth;

namespace ChurchManager.Api.Services.Auth;

public interface IJwtTokenService
{
    string GenerateToken(Utilisateur utilisateur, string profil, IEnumerable<string> permissions);
}
