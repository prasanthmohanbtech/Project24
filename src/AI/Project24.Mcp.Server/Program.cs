using ModelContextProtocol.Server;
using System.ComponentModel;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddHttpClient("product", c => { c.BaseAddress = new Uri("http://127.0.0.1:5001/"); c.Timeout = TimeSpan.FromSeconds(15); });
builder.Services.AddHttpClient("inventory", c => { c.BaseAddress = new Uri("http://127.0.0.1:5002/"); c.Timeout = TimeSpan.FromSeconds(15); });
builder.Services.AddMcpServer().WithHttpTransport().WithTools<CatalogTools>();
var app = builder.Build();
app.MapHealthChecks("/health");
app.MapMcp("/mcp");
app.Run();
[McpServerToolType]
public sealed class CatalogTools(IHttpClientFactory clients)
{
    [McpServerTool, Description("Search the actual Project24 product catalog by keyword.")]
    public Task<string> SearchProducts(string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keyword.Length > 200) throw new ArgumentException("Keyword must contain 1–200 characters.");
        return Read("product", "api/products/search?keyword=" + Uri.EscapeDataString(keyword) + "&pageNumber=1&pageSize=10", cancellationToken);
    }
    [McpServerTool, Description("Get product details by product GUID.")]
    public Task<string> GetProductDetails(Guid productId, CancellationToken cancellationToken) => Read("product", $"api/products/{productId:D}", cancellationToken);
    [McpServerTool, Description("Get current inventory records by product GUID.")]
    public Task<string> CheckStock(Guid productId, CancellationToken cancellationToken) => Read("inventory", $"api/inventory/product/{productId:D}", cancellationToken);
    private async Task<string> Read(string service, string path, CancellationToken ct)
    {
        using var response = await clients.CreateClient(service).GetAsync(path, ct);
        if (!response.IsSuccessStatusCode) return $"Service returned HTTP {(int)response.StatusCode}. No result available.";
        return await response.Content.ReadAsStringAsync(ct);
    }
}
