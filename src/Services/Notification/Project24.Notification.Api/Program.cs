using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Project24.Notification.Application;
using Project24.Notification.Infrastructure;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<NotificationDb>(o => o.UseSqlite($"Data Source={Path.Combine(builder.Environment.ContentRootPath, "project24-notification.db")}"));
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<NotificationService>();
var app = builder.Build();
// Development-only prototype: customer IDs are not authenticated yet.
if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Authentication required before non-development use.");
app.UseSwagger(); app.UseSwaggerUI();
using (var scope = app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<NotificationDb>().Database.EnsureCreatedAsync();
app.MapHealthChecks("/health");
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapPost("/api/notifications", async (CreateNotification request, NotificationService service, IHubContext<NotificationHub> hub, CancellationToken ct) =>
{
    if (request.CustomerId == Guid.Empty || string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > 1000) return Results.BadRequest("Invalid customer or message.");
    var item = await service.CreateAsync(request.CustomerId, request.Message, ct);
    await hub.Clients.Group(request.CustomerId.ToString("D")).SendAsync("NotificationReceived", item, ct);
    return Results.Json(item, statusCode: 201);
});
app.MapGet("/api/notifications/customer/{customerId:guid}", async (Guid customerId, NotificationService service, CancellationToken ct) => Results.Ok(await service.ListAsync(customerId, ct)));
app.MapPut("/api/notifications/customer/{customerId:guid}/{id:guid}/read", async (Guid customerId, Guid id, NotificationService service, CancellationToken ct) => await service.MarkReadAsync(customerId, id, ct) ? Results.NoContent() : Results.NotFound());
app.Run();
public sealed record CreateNotification(Guid CustomerId, string Message);
public sealed class NotificationHub : Hub
{
    public Task Subscribe(Guid customerId) => customerId == Guid.Empty ? throw new HubException("Invalid customer") : Groups.AddToGroupAsync(Context.ConnectionId, customerId.ToString("D"));
    public Task Unsubscribe(Guid customerId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, customerId.ToString("D"));
}
