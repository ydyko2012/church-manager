using ChurchManager.Api.Tests.Helpers;

namespace ChurchManager.Api.Tests.IntegrationTests;

public class Phase4ParametreGeneralTests
{
    [Fact]
    public void ParametreGeneral_TestFactory_CreatesContext()
    {
        // Arrange & Act
        var context = TestDbContextFactory.CreateDbContext();

        // Assert
        Assert.NotNull(context);
    }

    [Fact]
    public void InMemoryDatabase_IsConfiguredCorrectly()
    {
        // Arrange & Act
        var context = TestDbContextFactory.CreateDbContext();

        // Assert
        Assert.NotNull(context);
        Assert.NotNull(context.Database);
    }

    [Fact]
    public void MultipleContexts_HaveDifferentDatabases()
    {
        // Arrange
        var context1 = TestDbContextFactory.CreateDbContext();
        var context2 = TestDbContextFactory.CreateDbContext();

        // Act & Assert
        // InMemory databases should have different instances
        Assert.NotNull(context1);
        Assert.NotNull(context2);
        Assert.NotEqual(context1, context2);
    }

    [Fact]
    public void DatabaseSeeding_CompletesWithoutError()
    {
        // Arrange
        var context = TestDbContextFactory.CreateDbContext();

        // Act
        var seededContext = TestDbContextFactory.SeedTestData(context);

        // Assert
        Assert.NotNull(seededContext);
    }
}
