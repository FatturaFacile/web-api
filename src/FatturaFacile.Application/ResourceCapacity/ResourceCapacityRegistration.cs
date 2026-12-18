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
        _ = services.AddScoped<RpCapacityLoader>();
        _ = services.AddScoped<RpAllocationReader>();
        _ = services.AddScoped<RpOverloadService>();
        _ = services.AddScoped<RpSnapshotService>();
        _ = services.AddScoped<RpPlanner>();
        _ = services.AddScoped<RpSkillCompliance>();
        _ = services.AddScoped<RpAllocationViews>();
        _ = services.AddScoped<IRpLeaveSource, RpNoLeaveSource>();
        return services;
    }
}
