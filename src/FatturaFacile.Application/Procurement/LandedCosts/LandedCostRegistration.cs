// <copyright file="LandedCostRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Registers the services of the landed costs of the procurement module.
/// </summary>
public static class LandedCostRegistration
{
    /// <summary>
    /// Registers the landed cost services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddLandedCosts(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<LandedCostAccess>();
        services.TryAddScoped<ILandedCostJournalPoster, LandedCostJournalPoster>();
        return services;
    }
}
