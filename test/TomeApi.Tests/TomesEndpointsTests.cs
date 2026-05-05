using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

using VictorFrye.Arcanum.Core.Tomes;

using Xunit;

namespace VictorFrye.Arcanum.TomeApi.Tests;

public class TomesEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TomesEndpointsTests(WebApplicationFactory<Program> factory)
    {
        // Generate the database name once per test class instance, NOT inside the options lambda.
        // If Guid.NewGuid() were inside `options => UseInMemoryDatabase(...)`, it would be called
        // on every request (DbContextOptions is Scoped), giving each request a different database.
        var dbName = "TestDb_" + Guid.NewGuid();

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove all services involving TomesDbContext (context, options, pool, lease, provider config, etc.)
                // AddNpgsqlDbContext uses AddDbContextPool, so we need to clear pool and the pooled context registration too.
                var toRemove = services
                    .Where(d => d.ServiceType == typeof(TomesDbContext)
                             || (d.ServiceType.IsGenericType && d.ServiceType.GenericTypeArguments.Contains(typeof(TomesDbContext)))
                             || (d.ImplementationType?.IsGenericType == true && d.ImplementationType.GenericTypeArguments.Contains(typeof(TomesDbContext))))
                    .ToList();
                foreach (var d in toRemove) services.Remove(d);

                // Register InMemory database with a fixed name captured above
                services.AddDbContext<TomesDbContext>(options =>
                    options.UseInMemoryDatabase(dbName));
            });
        });
    }

    private HttpClient CreateClient() => _factory.CreateClient();

    [Fact]
    public async Task GetAllTomes_ReturnsOkWithList()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("/tomes");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tomes = await response.Content.ReadFromJsonAsync<List<Tome>>();
        Assert.NotNull(tomes);
    }

    [Fact]
    public async Task GetTomeById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var client = CreateClient();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync($"/tomes/{nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateTome_ReturnsCreatedWithTome()
    {
        // Arrange
        var client = CreateClient();
        var newTome = new Tome
        {
            Title = "Test Grimoire",
            Type = TomeType.Spellbook,
            Description = "A test tome"
        };

        // Act
        var response = await client.PostAsJsonAsync("/tomes", newTome);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<Tome>();
        Assert.NotNull(created);
        Assert.Equal("Test Grimoire", created.Title);
        Assert.NotEqual(Guid.Empty, created.Id);
    }

    [Fact]
    public async Task DeleteTome_WhenExists_ReturnsNoContent()
    {
        // Arrange
        var client = CreateClient();
        var newTome = new Tome { Title = "Doomed Tome", Type = TomeType.Logbook };
        var createResponse = await client.PostAsJsonAsync("/tomes", newTome);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<Tome>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);

        // Verify the tome is reachable before attempting deletion
        var verifyResponse = await client.GetAsync($"/tomes/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, verifyResponse.StatusCode);

        // Act
        var deleteResponse = await client.DeleteAsync($"/tomes/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}
