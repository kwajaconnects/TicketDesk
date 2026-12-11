using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketDesk.Application.Common.Behaviors;
using TicketDesk.Application.Data;
using TicketDesk.Application.Interfaces;
using TicketDesk.Infrastructure.Data;
using TicketDesk.Infrastructure.Services;

namespace TicketDesk.Infrastructure.Data;

/// <summary>
/// Registers the infrastructure services, database context, validation, and MediatR pipeline.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Wires up Entity Framework, the service implementations, FluentValidation, and MediatR.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();

        // Request validation (FluentValidation validators live in the Application assembly)
        services.AddValidatorsFromAssemblyContaining<IAppDbContext>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining(typeof(InfrastructureServiceCollectionExtensions));
            cfg.RegisterServicesFromAssemblyContaining(typeof(IAppDbContext));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        return services;
    }
}
