using Microsoft.EntityFrameworkCore;
using Project24.Payment.Application;
using Project24.Payment.Infrastructure;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(); builder.Services.AddHealthChecks();
builder.Services.AddDbContext<PaymentDb>(o=>o.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource=Path.Combine(builder.Environment.ContentRootPath,"project24-payment.db") }.ToString()));
builder.Services.AddScoped<IPaymentRepository,PaymentRepository>(); builder.Services.AddScoped<PaymentService>();
var app=builder.Build();
if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Simulation API is development only.");
using(var scope=app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<PaymentDb>().Database.EnsureCreatedAsync();
app.UseSwagger(); app.UseSwaggerUI(); app.MapHealthChecks("/health");
app.MapGet("/api/payments/orders/{orderId:guid}",async (Guid orderId,PaymentService service,CancellationToken ct)=>
    await service.GetAsync(orderId,ct) is { } p ? Results.Ok(p) : Results.NotFound());
app.MapPost("/api/payments/simulate",async (PaymentRequest request,PaymentService service,CancellationToken ct)=>
{
    try { return Results.Ok(await service.PayAsync(request.OrderId,request.AmountPaise,request.Succeed,ct)); }
    catch(ArgumentException e) { return Results.BadRequest(new { error=e.Message }); }
    catch(InvalidOperationException e) { return Results.Conflict(new { error=e.Message }); }
});
app.MapPost("/api/payments/orders/{orderId:guid}/refund",async (Guid orderId,PaymentService service,CancellationToken ct)=>
{
    try { return await service.RefundAsync(orderId,ct) is { } p ? Results.Ok(p) : Results.NotFound(); }
    catch(DbUpdateConcurrencyException) { return Results.Conflict(new { error="Concurrent update; retry." }); }
    catch(InvalidOperationException e) { return Results.Conflict(new { error=e.Message }); }
});
app.Run();
public sealed record PaymentRequest(Guid OrderId,long AmountPaise,bool Succeed);
