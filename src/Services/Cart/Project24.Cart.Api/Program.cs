using Microsoft.EntityFrameworkCore;
using Project24.Cart.Application;
using Project24.Cart.Infrastructure;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(); builder.Services.AddHealthChecks();
builder.Services.AddDbContext<CartDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("CartDatabase") ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath,"project24-cart.db")}"));
builder.Services.AddScoped<ICartRepository,CartRepository>(); builder.Services.AddScoped<CartService>();
var app=builder.Build();
app.Use(async (context,next)=> { try { await next(); } catch(ArgumentException ex) { if(context.Response.HasStarted) throw; await Results.Problem(ex.Message,statusCode:400).ExecuteAsync(context); } catch(DbUpdateException) { if(context.Response.HasStarted) throw; await Results.Problem("Database write conflict or failure",statusCode:409).ExecuteAsync(context); } });
if(app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
using(var scope=app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<CartDb>().Database.EnsureCreatedAsync();
app.MapHealthChecks("/health");
app.MapGet("/api/carts/{customerId:guid}",(Guid customerId,CartService service,CancellationToken ct)=>service.Get(customerId,ct));
app.MapPut("/api/carts/{customerId:guid}/items/{productId:guid}",(Guid customerId,Guid productId,SetLine request,CartService service,CancellationToken ct)=>service.Set(customerId,productId,request.Quantity,request.UnitPrice,ct));
app.MapDelete("/api/carts/{customerId:guid}/items/{productId:guid}",async(Guid customerId,Guid productId,CartService service,CancellationToken ct)=> { await service.Remove(customerId,productId,ct); return Results.NoContent(); });
app.MapDelete("/api/carts/{customerId:guid}/items",async(Guid customerId,CartService service,CancellationToken ct)=> { await service.Remove(customerId,null,ct); return Results.NoContent(); });
app.Run();
public sealed record SetLine(int Quantity,decimal UnitPrice);
