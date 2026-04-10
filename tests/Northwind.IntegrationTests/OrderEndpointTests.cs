using System.Net;
using System.Net.Http.Json;

namespace Northwind.IntegrationTests;

[Trait("Category", "Integration")]
[Collection("Api")]
public sealed class OrderEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetOrders_Returns200()
    {
        var response = await _client.GetAsync("/api/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_Returns404_WhenNotFound()
    {
        var response = await _client.GetAsync($"/api/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostOrder_Returns201WithLocation_WhenValid()
    {
        var body = new { customerId = "CUST-1", items = Array.Empty<object>() };

        var response = await _client.PostAsJsonAsync("/api/orders", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task PostOrder_Returns400ProblemDetails_WhenCustomerIdMissing()
    {
        var body = new { customerId = "", items = Array.Empty<object>() };

        var response = await _client.PostAsJsonAsync("/api/orders", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("application/problem+json",
            response.Content.Headers.ContentType?.MediaType ?? "");
    }

    [Fact]
    public async Task PostImportOrders_Returns202()
    {
        var response = await _client.PostAsync("/api/import/orders", null);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }
}
