// <copyright file="WmsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the records the WMS tests point to.
/// </summary>
public static class WmsTestSupport
{
    /// <summary>
    /// Adds a shipping carrier to a tenant.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The carrier code.</param>
    /// <returns>The carrier identifier.</returns>
    public static Task<Guid> AddShippingCarrierAsync(this ApiFactory factory, Guid tenantId, string code = "DHL")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var carrier = new ShippingCarrier(code, "Carrier " + code, "manual");
            carrier.AssignTenant(tenantId);
            _ = ctx.Set<ShippingCarrier>().Add(carrier);
            _ = await ctx.SaveChangesAsync();
            return carrier.Id;
        });
    }

    /// <summary>
    /// Adds a stock item (with its own category) to a company.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="sku">The SKU.</param>
    /// <param name="active">Whether the item is active.</param>
    /// <returns>The item.</returns>
    public static Task<Guid> AddStockItemAsync(this ApiFactory factory, Guid tenantId, string sku, bool active = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new StockItemCategory("C-" + sku, "Goods " + sku);
            category.AssignTenant(tenantId);
            _ = ctx.StockItemCategories.Add(category);
            _ = await ctx.SaveChangesAsync();
            var item = new StockItem(category.Id, sku, "Item " + sku);
            item.AssignTenant(tenantId);
            item.SetCostAndSize(1m, 1m, 2.5m, 0.01m);
            item.SetActive(active);
            _ = ctx.StockItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
    }
}
