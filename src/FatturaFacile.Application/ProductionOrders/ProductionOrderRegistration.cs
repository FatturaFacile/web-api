// <copyright file="ProductionOrderRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Registers the services of production order planning and execution.</summary>
public static class ProductionOrderRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProductionOrders(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ProductionOrderStore>();
        _ = services.AddScoped<ProductionOrderReader>();
        _ = services.AddScoped<ProductionStockIssuer>();
        _ = services.AddScoped<ProductionStockReceiver>();
        _ = services.AddScoped<ProductionLedger>();
        _ = services.AddScoped<ProductionMaterialConsumer>();
        _ = services.AddScoped<ProductionReleaser>();
        _ = services.AddScoped<ProductionCapacityGuard>();
        _ = services.AddScoped<ProductionReservations>();
        return services;
    }
}
