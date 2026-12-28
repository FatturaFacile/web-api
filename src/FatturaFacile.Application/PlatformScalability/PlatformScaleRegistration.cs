// <copyright file="PlatformScaleRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Registers the services of the datasets and background tasks.</summary>
public static class PlatformScaleRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPlatformScale(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<PlanLimitsResolver>()
            .AddScoped<PlatformDataSources>()
            .AddScoped<PlatformScaleAccess>()
            .AddScoped<BackgroundTaskFinder>()
            .AddScoped<BackgroundTaskIntake>()
            .AddScoped<PlatformExportTask>()
            .AddScoped<PlatformImportTask>();
        return services;
    }
}
