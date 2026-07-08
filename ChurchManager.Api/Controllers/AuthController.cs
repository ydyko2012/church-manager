using ChurchManager.Api.Authorization;
using ChurchManager.Api.Contracts.Auth;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Auth;
using ChurchManager.Api.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    ChurchManagerContext context,
    IPasswordHasher<Utilisateur> passwordHasher,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        if (await context.Utilisateurs.AnyAsync(u => u.Username == username))
        {
            return Conflict(new { message = "Ce nom d'utilisateur existe déjà." });
        }

        var profil = request.ProfilId.HasValue
            ? await context.Profils.FirstOrDefaultAsync(p => p.ProfilId == request.ProfilId.Value)
            : await context.Profils.FirstOrDefaultAsync(p => p.Libelle == "Secretaire")
                ?? await context.Profils.FirstAsync();

        if (profil is null)
        {
            return BadRequest(new { message = "Aucun profil valide n'existe." });
        }

        var user = new Utilisateur
        {
            Username = username,
            ProfilId = profil.ProfilId
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        context.Utilisateurs.Add(user);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMe), new { }, new
        {
            user.UtilisateurId,
            user.Username,
            Profil = profil.Libelle
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var user = await context.Utilisateurs
            .Include(u => u.Profil)
                .ThenInclude(p => p!.ProfilPermissions)
                    .ThenInclude(pp => pp.Permission)
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user is null || !user.Actif)
        {
            return Unauthorized(new { message = "Identifiants invalides." });
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Identifiants invalides." });
        }

        var role = user.Profil?.Libelle ?? "User";
        var permissions = user.Profil?.ProfilPermissions
            .Select(pp => pp.Permission?.Code)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code!)
            .ToArray()
            ?? Array.Empty<string>();

        var token = jwtTokenService.GenerateToken(user, role, permissions);

        return Ok(new
        {
            token,
            permissions,
            utilisateur = new
            {
                user.UtilisateurId,
                user.Username,
                Profil = role
            }
        });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetMe()
    {
        return Ok(new
        {
            userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            username = User.Identity?.Name,
            profil = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
            permissions = User.Claims
                .Where(c => c.Type == AuthorizationPolicies.PermissionClaimType)
                .Select(c => c.Value)
                .Distinct()
                .ToArray()
        });
    }
}
