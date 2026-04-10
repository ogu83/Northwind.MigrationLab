using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Northwind.IntegrationTests;

/// <summary>
/// Round-trip tests that verify data actually persists and comes back
/// correctly — not just that status codes are right.
/// </summary>
[Trait("Category", "Integration")]
public sealed class OrderRoundTripTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PostOrder_ThenGetById_ReturnsSameCustomerId()
    {
        var body = new { customerId = "CUST-RT-1", items = Array.Empty<object>() };

        var post = await _client.PostAsJsonAsync("/api/orders", body);
        post.EnsureSuccessStatusCode();

        var created = await post.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        var get = await _client.GetAsync($"/api/orders/{id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var order = await get.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("CUST-RT-1", order.GetProperty("customerId").GetString());
    }

    [Fact]
    public async Task PostOrder_ThenGetById_ReturnsStatusDraft()
    {
        var body = new { customerId = "CUST-RT-2", items = Array.Empty<object>() };

        var post = await _client.PostAsJsonAsync("/api/orders", body);
        post.EnsureSuccessStatusCode();

        var created = await post.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        var get = await _client.GetAsync($"/api/orders/{id}");
        var order = await get.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("Draft", order.GetProperty("status").GetString());
    }

    [Fact]
    public async Task PostOrder_AppearsInGetList()
    {
        var body = new { customerId = "CUST-LIST-1", items = Array.Empty<object>() };
        var post = await _client.PostAsJsonAsync("/api/orders", body);
        post.EnsureSuccessStatusCode();

        var list = await _client.GetFromJsonAsync<JsonElement[]>("/api/orders");

        Assert.NotNull(list);
        Assert.Contains(list, o =>
            o.GetProperty("customerId").GetString() == "CUST-LIST-1");
    }

    [Fact]
    public async Task PostTwoOrders_BothAppearInGetList()
    {
        await _client.PostAsJsonAsync("/api/orders",
            new { customerId = "CUST-A", items = Array.Empty<object>() });
        await _client.PostAsJsonAsync("/api/orders",
            new { customerId = "CUST-B", items = Array.Empty<object>() });

        var list = await _client.GetFromJsonAsync<JsonElement[]>("/api/orders");

        Assert.NotNull(list);
        Assert.Contains(list, o => o.GetProperty("customerId").GetString() == "CUST-A");
        Assert.Contains(list, o => o.GetProperty("customerId").GetString() == "CUST-B");
    }

    [Fact]
    public async Task PostOrder_WithItems_ItemsPersistedAndReturned()
    {
        var body = new
        {
            customerId = "CUST-ITEMS-1",
            items = new[]
            {
                new { productName = "Widget", quantity = 3, unitPrice = 9.99 },
                new { productName = "Gadget", quantity = 1, unitPrice = 24.99 },
            },
        };

        var post = await _client.PostAsJsonAsync("/api/orders", body);
        var created = await post.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        var get = await _client.GetAsync($"/api/orders/{id}");
        var order = await get.Content.ReadFromJsonAsync<JsonElement>();

        var items = order.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        Assert.Contains(items, i => i.GetProperty("productName").GetString() == "Widget");
        Assert.Contains(items, i => i.GetProperty("productName").GetString() == "Gadget");
    }

    [Fact]
    public async Task PostImportOrders_ReturnsJobId()
    {
        var response = await _client.PostAsync("/api/import/orders", null);
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var jobId = body.GetProperty("jobId").GetString();

        Assert.False(string.IsNullOrWhiteSpace(jobId));
        Assert.True(Guid.TryParse(jobId, out _));
    }
}
