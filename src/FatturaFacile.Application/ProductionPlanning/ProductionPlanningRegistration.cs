// <copyright file="ProductionPlanningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Registers the services of manufacturing planning.</summary>
public static class ProductionPlanningRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProductionPlanning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<MrpDemandReader>();
        _ = services.AddScoped<MrpPlanner>();
        _ = services.AddScoped<PlanningItemNames>();
        return services;
    }
}
