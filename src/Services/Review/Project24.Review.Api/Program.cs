using Microsoft.EntityFrameworkCore;
using Project24.Review.Application;
using Project24.Review.Infrastructure;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(); builder.Services.AddHealthChecks();
builder.Services.AddDbContext<ReviewDb>(o => o.UseSqlite($"Data Source={Path.Combine(builder.Environment.ContentRootPath, "project24-review.db")}"));
builder.Services.AddScoped<IReviewRepository, ReviewRepository>(); builder.Services.AddScoped<ReviewService>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Authentication required before non-development use.");
app.UseSwagger(); app.UseSwaggerUI();
using (var scope = app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<ReviewDb>().Database.EnsureCreatedAsync();
app.MapHealthChecks("/health");
app.MapPost("/api/reviews", async (CreateReview request, ReviewService service, CancellationToken ct) =>
{
    try { return Results.Json(await service.CreateAsync(request.ProductId, request.CustomerId, request.Rating, request.Comment, ct), statusCode: 201); }
    catch (ArgumentException ex) { return Results.BadRequest(ex.Message); }
    catch (DuplicateReviewException) { return Results.Conflict("Customer already reviewed this product."); }
});
app.MapGet("/api/reviews/products/{productId:guid}", async (Guid productId, int? page, ReviewService service, CancellationToken ct) =>
{
    if (page is < 1 or > 1000000) return Results.BadRequest("Invalid page.");
    return Results.Ok(await service.ListAsync(productId, page ?? 1, ct));
});
app.MapGet("/api/reviews/products/{productId:guid}/summary", async (Guid productId, ReviewService service, CancellationToken ct) => Results.Ok(await service.SummaryAsync(productId, ct)));
app.MapPut("/api/reviews/{id:guid}", async (Guid id, EditReview request, ReviewService service, CancellationToken ct) =>
{
    try { return await service.EditAsync(id, request.CustomerId, request.Rating, request.Comment, ct) ? Results.NoContent() : Results.NotFound(); }
    catch (ArgumentException ex) { return Results.BadRequest(ex.Message); }
});
app.MapDelete("/api/reviews/{id:guid}/customers/{customerId:guid}", async (Guid id, Guid customerId, ReviewService service, CancellationToken ct) => await service.DeleteAsync(id, customerId, ct) ? Results.NoContent() : Results.NotFound());
app.Run();
public sealed record CreateReview(Guid ProductId, Guid CustomerId, int Rating, string Comment);
public sealed record EditReview(Guid CustomerId, int Rating, string Comment);
