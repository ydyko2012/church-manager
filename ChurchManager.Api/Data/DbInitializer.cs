using ChurchManager.Api.Models.Auth;
using ChurchManager.Api.Models.Core;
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
        var secretaire = await context.Profils.FirstAsync(p => p.Libelle == "Secretaire");

        var permissions = await context.Permissions.ToListAsync();
        var readPermission = permissions.First(p => p.Code == "READ");
        var createPermission = permissions.First(p => p.Code == "CREATE");
        var updatePermission = permissions.First(p => p.Code == "UPDATE");
        var deletePermission = permissions.First(p => p.Code == "DELETE");

        if (!await context.ProfilPermissions.AnyAsync())
        {
            context.ProfilPermissions.AddRange(
                // SuperAdmin: full access
                new ProfilPermission { ProfilId = superAdmin.ProfilId, PermissionId = readPermission.PermissionId },
                new ProfilPermission { ProfilId = superAdmin.ProfilId, PermissionId = createPermission.PermissionId },
                new ProfilPermission { ProfilId = superAdmin.ProfilId, PermissionId = updatePermission.PermissionId },
                new ProfilPermission { ProfilId = superAdmin.ProfilId, PermissionId = deletePermission.PermissionId },
                // Secretaire: lecture + création + modification
                new ProfilPermission { ProfilId = secretaire.ProfilId, PermissionId = readPermission.PermissionId },
                new ProfilPermission { ProfilId = secretaire.ProfilId, PermissionId = createPermission.PermissionId },
                new ProfilPermission { ProfilId = secretaire.ProfilId, PermissionId = updatePermission.PermissionId }
            );
            await context.SaveChangesAsync();
        }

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

        // ============ PHASE 1 - Seed reference data ============
        
        if (!await context.Sexes.AnyAsync())
        {
            context.Sexes.AddRange(
                new Sexe { Code = "M", Libelle = "Masculin", Description = "Sexe masculin" },
                new Sexe { Code = "F", Libelle = "Féminin", Description = "Sexe féminin" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.SituationsMatrimoniales.AnyAsync())
        {
            context.SituationsMatrimoniales.AddRange(
                new SituationMatrimoniale { Code = "CEL", Libelle = "Célibataire", Description = "Célibataire" },
                new SituationMatrimoniale { Code = "MAR", Libelle = "Marié(e)", Description = "Marié ou Mariée" },
                new SituationMatrimoniale { Code = "VEU", Libelle = "Veuf(ve)", Description = "Veuf ou Veuve" },
                new SituationMatrimoniale { Code = "DIV", Libelle = "Divorcé(e)", Description = "Divorcé ou Divorcée" }
            );
            await context.SaveChangesAsync();
        }

        // ============ PHASE 2 - Seed reference data ============
        
        if (!await context.TypeOrganisations.AnyAsync())
        {
            context.TypeOrganisations.AddRange(
                new TypeOrganisation { Code = "EGLISE", Libelle = "Église", Description = "Église locale" },
                new TypeOrganisation { Code = "MINISTERE", Libelle = "Ministère", Description = "Ministère/Département" },
                new TypeOrganisation { Code = "GROUPE", Libelle = "Groupe", Description = "Groupe de base" },
                new TypeOrganisation { Code = "SOCIETE", Libelle = "Société", Description = "Société/Fellowship" },
                new TypeOrganisation { Code = "COMITE", Libelle = "Comité", Description = "Comité ou Commission" }
            );
            await context.SaveChangesAsync();
        }

        // ============ PHASE 3 - Events Module Seed Data ============
        
        if (!await context.TypeEvenements.AnyAsync())
        {
            context.TypeEvenements.AddRange(
                new TypeEvenement { Code = "CULTE", Libelle = "Culte", Description = "Service d'adoration/culte principal" },
                new TypeEvenement { Code = "CONF", Libelle = "Conférence", Description = "Conférence ou enseignement" },
                new TypeEvenement { Code = "SEM", Libelle = "Séminaire", Description = "Séminaire ou retraite" },
                new TypeEvenement { Code = "PRIERE", Libelle = "Prière", Description = "Séance de prière collective" },
                new TypeEvenement { Code = "FORM", Libelle = "Formation", Description = "Session de formation ou cours" },
                new TypeEvenement { Code = "SOCIAL", Libelle = "Social", Description = "Événement social ou convivial" },
                new TypeEvenement { Code = "REUNION", Libelle = "Réunion", Description = "Réunion administrative ou de gouvernance" }
            );
            await context.SaveChangesAsync();
        }
    }
}
