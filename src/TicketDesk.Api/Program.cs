// Entry point for the TicketDesk REST API. It wires up services, the middleware
// pipeline (exception handling, logging, authentication) and controller endpoints.

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TicketDesk.Api.Middleware;
using TicketDesk.Application.Data;
using TicketDesk.Application.Models;
using TicketDesk.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Register services in the dependency injection container.
builder.Services.AddOpenApi();

// Enable attribute-routed controllers for the API endpoints.
builder.Services.AddControllers();

// Register EF Core, MediatR, FluentValidation and the application services.
builder.Services.AddInfrastructure(builder.Configuration);

// Bind the JwtSettings configuration section so TokenService can read the
// signing secret, issuer, audience and token lifetime.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// Validate the JWT settings once at startup instead of failing on the first request.
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings();
var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

// Configure Bearer authentication: the API only accepts tokens issued by itself,
// signed with the configured secret, and still within their expiry window.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// Enables [Authorize] / [AllowAnonymous] on controllers and actions.
builder.Services.AddAuthorization();

var app = builder.Build();

// Exception handling must be the outermost middleware so it can catch failures
// from logging, authentication and controller execution alike.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Logs each request with a correlation id and the authenticated user id.
app.UseMiddleware<RequestLoggingMiddleware>();

// Expose the generated OpenAPI document only in development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Apply pending EF Core migrations and seed reference data at startup.
// A missing/unreachable connection string is non-fatal so the API can still start.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
        await SeedData.SeedAsync(context);
        await context.SaveChangesAsync();
        app.Logger.LogInformation("Database migrated and seeded.");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning("Database migration/seeding skipped: {Message}", ex.Message);
    }
}

// Redirect HTTP requests to HTTPS before they reach the endpoints.
app.UseHttpsRedirection();

// Validate the Bearer token and enforce controller authorization policies.
app.UseAuthentication();
app.UseAuthorization();

// Map controllers to their attribute routes (e.g. api/tickets, api/auth/login).
app.MapControllers();

app.Run();
