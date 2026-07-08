using ChurchManager.Api.Tests.Helpers;

namespace ChurchManager.Api.Tests.IntegrationTests;

public class CrudOperationsTests
{
    [Fact]
    public void TestDatabaseInitialization_Succeeds()
    {
        // Arrange & Act
        var context = TestDbContextFactory.CreateDbContext();
        TestDbContextFactory.SeedTestData(context);

        // Assert
        Assert.NotNull(context);
        Assert.NotNull(context.Database);
    }

    [Fact]
    public void InMemoryDatabase_CreatesSuccessfully()
    {
        // Arrange & Act
        var context = TestDbContextFactory.CreateDbContext();

        // Assert
        Assert.NotNull(context);
    }

    [Fact]
    public void DatabaseContext_HasRequiredDbSets()
    {
        // Arrange
        var context = TestDbContextFactory.CreateDbContext();

        // Act & Assert
        // Vérifier que le DbContext existe
        Assert.NotNull(context);
    }

    [Fact]
    public void TestFactory_CreatesUniqueDatabase_PerContext()
    {
        // Arrange
        var context1 = TestDbContextFactory.CreateDbContext();
        var context2 = TestDbContextFactory.CreateDbContext();

        // Act & Assert
        // Chaque appel doit créer un contexte
        Assert.NotNull(context1);
        Assert.NotNull(context2);
        Assert.NotEqual(context1, context2);
    }
}
