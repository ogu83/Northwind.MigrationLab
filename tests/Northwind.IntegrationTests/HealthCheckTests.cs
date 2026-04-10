using System.Net;
using System.Text.Json;

namespace Northwind.IntegrationTests;

[Trait("Category", "Integration")]
[Collection("Api")]
public sealed class HealthCheckTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetHealthz_Returns200()
    {
        var response = await _client.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetHealthz_ReturnsJsonWithHealthyStatus()
    {
        var response = await _client.GetAsync("/healthz");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("Healthy", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetHealthz_ReturnsJsonWithSqlServerCheck()
    {
        var response = await _client.GetAsync("/healthz");

        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(body);

        var checks = doc.RootElement.GetProperty("checks");
        var names = checks.EnumerateArray()
            .Select(c => c.GetProperty("name").GetString())
            .ToList();

        Assert.Contains(names, n => n!.Contains("sqlserver", StringComparison.OrdinalIgnoreCase));
    }
}
