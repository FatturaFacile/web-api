// <copyright file="ProductionOrderRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Application.ProductionOrders.Costing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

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
        _ = services.AddScoped<ProductionConfirmationRecorder>();
        _ = services.AddScoped<ProductionInspections>();
        _ = services.AddScoped<ProductionReleaser>();
        _ = services.AddScoped<ProductionCapacityGuard>();
        _ = services.AddScoped<ProductionReservations>();
        _ = services.AddScoped<ProductionOrderCloser>();
        _ = services.AddScoped<ProductionCostingReader>();
        _ = services.AddScoped<ProductionSecondaryOutputReceiver>();
        _ = services.AddScoped<FinishedGoodsRevaluator>();
        _ = services.Replace(ServiceDescriptor.Scoped<IProductionOrderSource, ManufacturingProductionOrderSource>());
        return services;
    }
}
