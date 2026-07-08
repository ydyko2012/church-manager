using Microsoft.EntityFrameworkCore;
using ChurchManager.Api.Data;

namespace ChurchManager.Api.Tests.Helpers;

/// <summary>
/// Factory pour créer des contextes de base de données InMemory pour les tests
/// </summary>
public class TestDbContextFactory
{
    public static ChurchManagerContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ChurchManagerContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ChurchManagerContext(options);
        context.Database.EnsureCreated();
        
        return context;
    }

    public static ChurchManagerContext SeedTestData(ChurchManagerContext context)
    {
        // Créer des données de test
        // Note: Utiliser les DTOs et services du projet API en production
        // Pour les tests, on va utiliser les modèles directement avec précaution
        
        try
        {
            // Les données de test sont minimales car elles dépendent de DbSets disponibles
            context.SaveChanges();
        }
        catch
        {
            // Ignorer si les DbSets ne sont pas disponibles en test
        }
        
        return context;
    }
}
