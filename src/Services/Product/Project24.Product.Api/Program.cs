using Microsoft.Data.Sqlite;
using Project24.Product.Api.Middleware;
using Project24.Product.Application;
using Project24.Product.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger and OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Global exception handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Health checks
builder.Services.AddHealthChecks();

// Database configuration
string connectionString =
    builder.Configuration.GetConnectionString("ProductDatabase")
    ?? throw new InvalidOperationException(
        "ProductDatabase connection string is missing.");

var sqliteConnection =
    new SqliteConnectionStringBuilder(connectionString);

if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        sqliteConnection.DataSource);
}

// Clean Architecture dependencies
builder.Services.AddApplication();

builder.Services.AddInfrastructure(
    sqliteConnection.ToString());

var app = builder.Build();

// Global exception middleware
app.UseExceptionHandler();

// Swagger - Development environment only
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Project24 Product API v1");

        options.DocumentTitle = "Project24 Product API";
    });
}

app.UseRouting();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();
