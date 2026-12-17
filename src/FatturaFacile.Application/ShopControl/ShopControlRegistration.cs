// <copyright file="ShopControlRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShopControl.Quality;
using FatturaFacile.Application.ShopControl.Subcontracting;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ShopControl;

/// <summary>Registers the services of subcontracting, production quality and OEE.</summary>
public static class ShopControlRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddShopControl(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<SubcontractReader>();
        _ = services.AddScoped<SubcontractStock>();
        _ = services.AddScoped<QualityPlanReader>();
        _ = services.AddScoped<InspectionReader>();
        return services;
    }
}
