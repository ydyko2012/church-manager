using ChurchManager.Api.Models.Auth;
using ChurchManager.Api.Models.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services, ChurchManagerContext context)
    {
        if (!await context.Profils.AnyAsync())
        {
            context.Profils.AddRange(
                new Profil { Libelle = "SuperAdmin", Description = "Accès total" },
                new Profil { Libelle = "Secretaire", Description = "Gestion administrative" });
            await context.SaveChangesAsync();
        }

        if (!await context.Permissions.AnyAsync())
        {
            context.Permissions.AddRange(
                new Permission { Code = "CREATE", Description = "Création" },
                new Permission { Code = "READ", Description = "Lecture" },
                new Permission { Code = "UPDATE", Description = "Modification" },
                new Permission { Code = "DELETE", Description = "Suppression" });
            await context.SaveChangesAsync();
        }

        if (!await context.Fonctionnalites.AnyAsync())
        {
            context.Fonctionnalites.AddRange(
                new Fonctionnalite { Code = "MEMBRES", Libelle = "Membres et Organisation", Type = "MODULE" },
                new Fonctionnalite { Code = "EVENEMENTS", Libelle = "Evènements", Type = "MODULE" },
                new Fonctionnalite { Code = "AUTH", Libelle = "Authentification", Type = "MODULE" },
                new Fonctionnalite { Code = "PARAMS", Libelle = "Paramètres généraux", Type = "MODULE" });
            await context.SaveChangesAsync();
        }

        var superAdmin = await context.Profils.FirstAsync(p => p.Libelle == "SuperAdmin");

        if (!await context.Utilisateurs.AnyAsync())
        {
            var hasher = services.GetRequiredService<IPasswordHasher<Utilisateur>>();
            var user = new Utilisateur
            {
                Username = "admin",
                ProfilId = superAdmin.ProfilId,
                Actif = true
            };
            user.PasswordHash = hasher.HashPassword(user, "Admin@123");

            context.Utilisateurs.Add(user);
            await context.SaveChangesAsync();
        }

        if (!await context.Devises.AnyAsync())
        {
            context.Devises.Add(new Devise
            {
                Nom = "Franc CFA",
                Monnaie = "FCFA",
                MonnaieLettre = "Franc CFA",
                CodeIso = "XOF"
            });
            await context.SaveChangesAsync();
        }
    }
}
