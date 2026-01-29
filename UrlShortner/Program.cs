using Microsoft.Extensions.Diagnostics.HealthChecks;
using UrlShortner.Extensions;
using UrlShortner.Helathchecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbSettings(builder.Configuration);
builder.Services.AddServices();
builder.Services.AddHealthChecks()
    //.AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    .AddCheck<SqlHealthCheck>("custom-sql-health-check", HealthStatus.Unhealthy);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
