// <copyright file="LiquidityPlanningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.LiquidityPlanning;

/// <summary>Registers the services of the liquidity planning module.</summary>
public static class LiquidityPlanningRegistration
{
    /// <summary>Adds the liquidity planning services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddLiquidityPlanning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LiquiditySettingsReader>();
        return services;
    }
}
