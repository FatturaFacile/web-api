// <copyright file="GoodsReceivingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Lookups;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.GoodsReceiving.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.GoodsReceiving;

/// <summary>
/// Registers the services of the goods receiving module.
/// </summary>
public static class GoodsReceivingRegistration
{
    /// <summary>Adds the goods receiving services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddGoodsReceiving(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<GoodsReceivingAccess>();
        _ = services.AddScoped<ToleranceResolver>();
        _ = services.AddScoped<QualityGate>();
        _ = services.AddScoped<TrackingValidator>();
        _ = services.AddScoped<OrderLineItemIndex>();
        _ = services.AddScoped<WarehouseLocations>();
        _ = services.AddScoped<GoodsReceiptWriter>();
        _ = services.AddScoped<GoodsReceiptLineWriter>();
        _ = services.AddScoped<ReceiptReferences>();
        _ = services.AddScoped<PurchaseOrderFinder>();
        _ = services.AddScoped<GoodsReceiptViewBuilder>();
        _ = services.AddScoped<ScopeDirectory>();
        return services;
    }
}
