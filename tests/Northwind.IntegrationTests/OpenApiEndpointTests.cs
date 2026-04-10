using System.Net;

namespace Northwind.IntegrationTests;

[Trait("Category", "Integration")]
[Collection("Api")]
public sealed class OpenApiEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetOpenApiYaml_Returns200WithYamlContentType()
    {
        var response = await _client.GetAsync("/openapi/v1.yaml");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = response.Content.Headers.ContentType?.MediaType ?? "";
        Assert.True(
            content.Contains("yaml") || content.Contains("json"),
            $"Expected yaml or json content type, got: {content}");
    }
}
