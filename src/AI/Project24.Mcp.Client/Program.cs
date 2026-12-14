using ModelContextProtocol.Client;
await using var client = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri("http://127.0.0.1:5009/mcp"), Name = "Project24" }));
var tools = await client.ListToolsAsync();
foreach (var tool in tools) Console.WriteLine($"{tool.Name}: {tool.Description}");
if (args.Length > 0)
{
    var search = tools.First(t => string.Equals(t.Name.Replace("_", ""), "SearchProducts", StringComparison.OrdinalIgnoreCase));
    var result = await client.CallToolAsync(search.Name, new Dictionary<string, object?> { ["keyword"] = string.Join(" ", args) });
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(result));
}
