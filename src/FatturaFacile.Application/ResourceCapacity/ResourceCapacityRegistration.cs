// <copyright file="ResourceCapacityRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Registers the services of the resource planning.</summary>
public static class ResourceCapacityRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddResourceCapacity(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RpResourceDirectory>();
        _ = services.AddScoped<RpProfileViews>();
        return services;
    }
}
