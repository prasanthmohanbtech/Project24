using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Project24.Product.Api;
using Project24.Product.Infrastructure.Persistence;
using Xunit;

public sealed class ProductApiTests : IAsyncLifetime
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"project24-test-{Guid.NewGuid():N}.db");
    private WebApplicationFactory<ApiAssemblyMarker> factory = null!;
    private HttpClient client = null!;
    public async Task InitializeAsync()
    {
        factory = new WebApplicationFactory<ApiAssemblyMarker>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:ProductDatabase", $"Data Source={path};Pooling=False");
        });
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        Assert.Equal(path, db.Database.GetDbConnection().DataSource);
        await db.Database.MigrateAsync();
        client = factory.CreateClient();
    }
    public async Task DisposeAsync()
    {
        client?.Dispose();
        if (factory is not null) await factory.DisposeAsync();
        foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(path + suffix);
    }
    private static object Payload(decimal amount = 100) => new { name = "Test phone", description = "Test", sku = "TEST-001", amount, currency = "INR" };
    private async Task<Guid> CreateAsync()
    {
        using var response = await client.PostAsJsonAsync("/api/products", Payload());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetGuid();
    }
    [Theory]
    [InlineData("/health")]
    [InlineData("/swagger/v1/swagger.json")]
    [InlineData("/api/products")]
    public async Task EndpointReturnsOk(string url)
    {
        using var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task CreateAndRead()
    {
        var id = await CreateAsync();
        var body = await client.GetFromJsonAsync<JsonElement>($"/api/products/{id}");
        Assert.Equal(100m, body.GetProperty("amount").GetDecimal());
    }
    [Fact]
    public async Task DuplicateSkuReturnsConflict()
    {
        await CreateAsync();
        using var response = await client.PostAsJsonAsync("/api/products", Payload());
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
    [Fact]
    public async Task InvalidPriceReturnsBadRequest()
    {
        using var response = await client.PostAsJsonAsync("/api/products", Payload(-1));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task InvalidPaginationReturnsBadRequest()
    {
        using var response = await client.GetAsync("/api/products?pageNumber=0");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task SearchReturnsMatchingProduct()
    {
        var id = await CreateAsync();
        var body = await client.GetFromJsonAsync<JsonElement>("/api/products/search?keyword=TEST-001");
        Assert.Equal(id, body.GetProperty("items")[0].GetProperty("id").GetGuid());
    }
    [Fact]
    public async Task UpdatePersistsPrice()
    {
        var id = await CreateAsync();
        using var response = await client.PutAsJsonAsync($"/api/products/{id}", new { name = "Updated", description = "Test", amount = 200, currency = "INR", isActive = true });
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var body = await client.GetFromJsonAsync<JsonElement>($"/api/products/{id}");
        Assert.Equal(200m, body.GetProperty("amount").GetDecimal());
    }
    [Fact]
    public async Task DeleteReturnsNotFoundOnRead()
    {
        var id = await CreateAsync();
        using var deleted = await client.DeleteAsync($"/api/products/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var response = await client.GetAsync($"/api/products/{id}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
