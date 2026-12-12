using DukaManager.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var connectionString = builder.Configuration.GetConnectionString("PostgreSql");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<DukaManagerDbContext>(options =>
        options.UseNpgsql(connectionString));
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<DukaManagerDbContext>("postgresql");
}

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length > 0)
{
    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()));
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<RequestCorrelationMiddleware>();
if (allowedOrigins.Length > 0)
{
    app.UseCors();
}

app.MapGet("/", () => Results.Ok(new
{
    application = "Dukamanager API",
    status = "running",
    version = "v1"
})).WithName("ApiInfo");

app.MapGet("/health/live", () => Results.Ok(new { status = "healthy" }))
    .WithName("Liveness");

app.MapHealthChecks("/health/ready").WithName("Readiness");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();

public partial class Program { }
