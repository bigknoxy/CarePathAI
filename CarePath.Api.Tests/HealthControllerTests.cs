using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace CarePath.Api.Tests;

public class HealthControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealth_ReturnsOkStatus()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"status\":\"ok\"", content);
    }
}

public class PatientsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PatientsControllerTests(WebApplicationFactory<Program> factory)
    {
        // The service resolves its default data directory relative to the working
        // directory, which is the test output folder. Point it at the repo data.
        var dataDir = LocateSyntheticDataDirectory();
        _factory = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("CAREPATH_DATA_DIR", dataDir));
    }

    private static string LocateSyntheticDataDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "carepath_ml", "data", "synthetic");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("carepath_ml/data/synthetic not found above test output directory");
    }

    [Fact]
    public async Task GetPatients_ReturnsSyntheticPatients()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/patients");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"id\":1", content);
        Assert.Contains("\"id\":2", content);
        Assert.Contains("\"firstName\":\"Priya\"", content);
        Assert.Contains("\"firstName\":\"Jane\"", content);
    }
}