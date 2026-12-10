// <copyright file="InventoryRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Variants;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Inventory;

/// <summary>
/// Registers the services of the inventory handlers (barcodes, labels, product variants, stock levels).
/// </summary>
public static class InventoryRegistration
{
    /// <summary>
    /// Adds the inventory services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddInventory(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<BarcodeService>();
        _ = services.AddScoped<ProductVariantFactory>();
        _ = services.AddScoped<ProductStockReader>();
        _ = services.AddScoped<LabelPresetRegistry>();
        _ = services.AddScoped<LabelLayoutResolver>();
        return services;
    }
}
