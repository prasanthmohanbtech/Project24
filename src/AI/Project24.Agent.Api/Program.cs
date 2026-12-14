using System.Net.Http.Json;
using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddHttpClient("ollama", client => {
    client.BaseAddress = new Uri("http://127.0.0.1:11434/");
    client.Timeout = TimeSpan.FromMinutes(3);
});
var app = builder.Build();
app.MapHealthChecks("/health");
app.MapPost("/api/ai/chat", async (ChatRequest request, IHttpClientFactory factory, CancellationToken ct) => {
    if (string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > 4000)
        return Results.BadRequest(new { error = "Message must contain 1–4000 characters." });
    try {
        using var response = await factory.CreateClient("ollama").PostAsJsonAsync("api/chat", new {
            model = "qwen3:1.7b", stream = false,
            messages = new[] { new { role = "system", content = "You are Project24's shopping assistant. Do not invent product availability or prices. You cannot place orders." }, new { role = "user", content = request.Message } },
            options = new { num_ctx = 2048, num_predict = 512 }
        }, ct);
        if (!response.IsSuccessStatusCode) return Results.Problem("Local model request failed.", statusCode: 502);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return Results.Ok(new { reply = json.RootElement.GetProperty("message").GetProperty("content").GetString() });
    } catch (HttpRequestException) { return Results.Problem("Ollama unavailable.", statusCode: 503); }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Results.Problem("Model timed out.", statusCode: 504); }
});
app.Run();
record ChatRequest(string Message);
