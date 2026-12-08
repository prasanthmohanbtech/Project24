var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks();

// Build the application.
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseRouting();

app.MapControllers();

app.MapHealthChecks("/health");

// Start the application.
app.Run();
