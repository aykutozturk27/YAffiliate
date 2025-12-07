using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace YAffiliate.Application.Registrations;

public static class DependencyInjection
{
    /// <summary>
    /// Adds application-level services, including MediatR handlers, to the specified service collection.
    /// </summary>
    /// <remarks>This method registers MediatR services by scanning the assembly containing the
    /// executing assembly type. Call this method during application startup to ensure required services are available
    /// for dependency injection.</remarks>
    /// <param name="services">The service collection to which the application services will be added. Cannot be null.</param>
    /// <returns>The same service collection instance with application services registered.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // MediatR
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddFluentValidationAutoValidation(options =>
        {
            options.DisableDataAnnotationsValidation = true;
        });

        return services;
    }
}
