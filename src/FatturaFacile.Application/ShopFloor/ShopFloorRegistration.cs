// <copyright file="ShopFloorRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShopFloor.Mes;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ShopFloor;

/// <summary>Registers the services of the MES board and the shop floor.</summary>
public static class ShopFloorRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddShopFloor(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TenantMemberLookup>();
        _ = services.AddScoped<MesPhaseViewFactory>();
        _ = services.AddScoped<MesPhaseRunner>();
        _ = services.AddScoped<MesPhaseIntervals>();
        return services;
    }
}
