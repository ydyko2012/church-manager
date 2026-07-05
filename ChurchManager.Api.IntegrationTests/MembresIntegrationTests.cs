using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ChurchManager.Api.IntegrationTests;

public class MembresIntegrationTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task CreatePersonneThenMembre_ShouldSucceedAndBeListed()
    {
        var client = factory.CreateClient();
        var token = await LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var personneResponse = await client.PostAsJsonAsync("/api/personnes", new
        {
            Identifiant = $"P-{Guid.NewGuid():N}",
            NomCourant = "Jean Dupont",
            TypePersonne = "Physique"
        });
        Assert.Equal(HttpStatusCode.Created, personneResponse.StatusCode);

        using var personneJson = JsonDocument.Parse(await personneResponse.Content.ReadAsStringAsync());
        var personneId = personneJson.RootElement.GetProperty("personneId").GetInt32();

        var membreIdentifier = $"M-{Guid.NewGuid():N}";
        var membreResponse = await client.PostAsJsonAsync("/api/membres", new
        {
            PersonneId = personneId,
            Identifiant = membreIdentifier,
            EstActif = true
        });
        Assert.Equal(HttpStatusCode.Created, membreResponse.StatusCode);

        var membresListResponse = await client.GetAsync("/api/membres");
        membresListResponse.EnsureSuccessStatusCode();

        var membres = await membresListResponse.Content.ReadFromJsonAsync<List<MembreView>>();
        Assert.NotNull(membres);
        Assert.Contains(membres!, m => m.PersonneId == personneId && m.Identifiant == membreIdentifier);
    }

    private static async Task<string> LoginAsAdminAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Username = "admin",
            Password = "Admin@123"
        });
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("token").GetString()
            ?? throw new InvalidOperationException("JWT token is missing in login response.");
    }

    private sealed class MembreView
    {
        public int PersonneId { get; set; }
        public string Identifiant { get; set; } = string.Empty;
    }
}
