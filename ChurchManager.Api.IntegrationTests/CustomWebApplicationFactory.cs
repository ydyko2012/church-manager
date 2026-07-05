using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ChurchManager.Api.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"ChurchManagerTestDb-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<ChurchManagerContext>));

            services.AddDbContext<ChurchManagerContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ChurchManagerContext>();
            db.Database.EnsureCreated();

            if (!db.Profils.Any())
            {
                db.Profils.Add(new Profil { Libelle = "SuperAdmin", Description = "Accès total" });
                db.SaveChanges();
            }

            if (!db.Utilisateurs.Any())
            {
                var superAdmin = db.Profils.First(p => p.Libelle == "SuperAdmin");
                var user = new Utilisateur
                {
                    Username = "admin",
                    ProfilId = superAdmin.ProfilId,
                    Actif = true
                };

                var hasher = new PasswordHasher<Utilisateur>();
                user.PasswordHash = hasher.HashPassword(user, "Admin@123");
                db.Utilisateurs.Add(user);
                db.SaveChanges();
            }
        });
    }
}
