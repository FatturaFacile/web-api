// <copyright file="WmsPickingWaveSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the sales orders, the stock and the cart a wave preview needs: the first item has 10 free units (and 100 in quarantine), the
/// second 3.
/// </summary>
public static class WmsPickingWaveSupport
{
    /// <summary>Seeds the world of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The seeded records.</returns>
    public static Task<WmsPickingWaveWorld> SeedPickingWaveWorldAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, tenantId);
    }

    private static async Task<WmsPickingWaveWorld> SeedCoreAsync(ApiFactory factory, Guid tenantId)
    {
        var warehouse = await factory.AddWarehouseAsync(tenantId, "Waves", primary: true);
        var customer = await factory.AddContactAsync(tenantId, "Acme Spa");
        var otherCustomer = await factory.AddContactAsync(tenantId, "Beta GmbH");
        var carrier = await factory.AddShippingCarrierAsync(tenantId);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var firstCategory = new StockItemCategory("C-WAVE-1", "Goods one");
            firstCategory.AssignTenant(tenantId);
            var secondCategory = new StockItemCategory("C-WAVE-2", "Goods two");
            secondCategory.AssignTenant(tenantId);
            ctx.StockItemCategories.AddRange(firstCategory, secondCategory);
            _ = await ctx.SaveChangesAsync();
            var (firstItem, firstProduct) = await AddStockedProductAsync(ctx, tenantId, firstCategory.Id, "WAVE-1");
            var (secondItem, secondProduct) = await AddStockedProductAsync(ctx, tenantId, secondCategory.Id, "WAVE-2");
            var (storage, quarantine) = await AddBinsAsync(ctx, tenantId, warehouse);
            AddQuant(ctx, tenantId, storage, firstItem, 10m);
            AddQuant(ctx, tenantId, storage, secondItem, 3m);
            AddQuant(ctx, tenantId, quarantine, firstItem, 100m);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var express = NewOrder(ctx, tenantId, customer, today, 1, "Express", [(firstProduct, 4m, 0m)]);
            var standard = NewOrder(ctx, tenantId, customer, today, 2, "Carrier DHL", [(firstProduct, 8m, 0m), (secondProduct, 2m, 0m)]);
            var economy = NewOrder(ctx, tenantId, customer, today, 3, "economy", [(secondProduct, 5m, 0m)]);
            var late = NewOrder(ctx, tenantId, otherCustomer, today, 4, null, [(firstProduct, 1m, 0m)]);
            var covered = NewOrder(ctx, tenantId, customer, today, 5, null, [(firstProduct, 1m, 0m)]);
            var draft = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            draft.AssignTenant(tenantId);
            _ = ctx.Set<SalesOrder>().Add(draft);
            var cart = new PickingCart(warehouse, "CART-1", null, 6, WmsCartStatuses.Available, null);
            cart.AssignTenant(tenantId);
            _ = ctx.Set<PickingCart>().Add(cart);

            // A cart made through the API gets one slot for each compartment
            for (var number = 1; number <= 6; number++)
            {
                var slotCode = "CART-1-0" + number.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var slot = new PickingCartSlot(cart.Id, number, slotCode, "BC-" + slotCode + "-" + Guid.NewGuid().ToString("N")[^6..]);
                slot.AssignTenant(tenantId);
                _ = ctx.Set<PickingCartSlot>().Add(slot);
            }

            _ = await ctx.SaveChangesAsync();

            ctx.Entry(express).Property(nameof(SalesOrder.ShippingAddress)).CurrentValue = /*lang=json,strict*/ "{\"country\":\"it\",\"postal_code\":\"20100\",\"zone\":\"North\"}";
            ctx.Entry(standard).Property(nameof(SalesOrder.ShippingAddress)).CurrentValue = "Bahnhofstrasse 1, 8001 Zurich CH";
            var pickList = new StockPickList(warehouse, "PL-" + Guid.NewGuid().ToString("N")[..8]);
            pickList.AssignTenant(tenantId);
            pickList.Generate(null, "sales_order", covered.Id, null);
            _ = ctx.Set<StockPickList>().Add(pickList);
            _ = await ctx.SaveChangesAsync();
            return new WmsPickingWaveWorld(warehouse, customer, otherCustomer, express.Id, standard.Id, economy.Id, late.Id, covered.Id, carrier, secondCategory.Id, cart.Id);
        });
    }

    private static async Task<(Guid Item, Guid Product)> AddStockedProductAsync(ApplicationDbContext ctx, Guid tenantId, Guid category, string sku)
    {
        var product = new CatalogProduct(sku, "Product " + sku);
        product.AssignTenant(tenantId);
        product.SetPricing(costPrice: 1m, 2m, 8.1m);
        _ = ctx.CatalogProducts.Add(product);
        _ = await ctx.SaveChangesAsync();
        var item = new StockItem(category, sku, "Item " + sku);
        item.AssignTenant(tenantId);
        item.SetCostAndSize(1m, 1m, 2.5m, 0.01m);
        item.Link(null, product.Id);
        _ = ctx.StockItems.Add(item);
        _ = await ctx.SaveChangesAsync();
        return (item.Id, product.Id);
    }

    private static async Task<(WarehouseBin Storage, WarehouseBin Quarantine)> AddBinsAsync(ApplicationDbContext ctx, Guid tenantId, Guid warehouse)
    {
        var zone = new WarehouseZone(warehouse, "WZ1", "Wave zone");
        zone.AssignTenant(tenantId);
        _ = ctx.WarehouseZones.Add(zone);
        _ = await ctx.SaveChangesAsync();
        var aisle = new WarehouseAisle(zone.Id, "WA1");
        aisle.AssignTenant(tenantId);
        _ = ctx.WarehouseAisles.Add(aisle);
        _ = await ctx.SaveChangesAsync();
        var rack = new WarehouseRack(aisle.Id, "WR1");
        rack.AssignTenant(tenantId);
        _ = ctx.WarehouseRacks.Add(rack);
        _ = await ctx.SaveChangesAsync();
        var storage = new WarehouseBin(rack.Id, "WB1", "BC-WB1-" + Guid.NewGuid().ToString("N")[..6]);
        storage.AssignTenant(tenantId);
        var quarantine = new WarehouseBin(rack.Id, "WQ1", "BC-WQ1-" + Guid.NewGuid().ToString("N")[..6]);
        quarantine.AssignTenant(tenantId);
        quarantine.SetTypes("quarantine", "standard");
        ctx.WarehouseBins.AddRange(storage, quarantine);
        _ = await ctx.SaveChangesAsync();
        return (storage, quarantine);
    }

    private static void AddQuant(ApplicationDbContext ctx, Guid tenantId, WarehouseBin bin, Guid item, decimal quantity)
    {
        var quant = new StockQuant(bin.Id, item, null);
        quant.AssignTenant(tenantId);
        quant.Add(quantity);
        _ = ctx.Set<StockQuant>().Add(quant);
    }

    private static SalesOrder NewOrder(ApplicationDbContext ctx, Guid tenantId, Guid customer, DateOnly today, int dueInDays, string? shippingMethod, (Guid Product, decimal Quantity, decimal Reserved)[] lines)
    {
        var order = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
        order.AssignTenant(tenantId);
        order.SetDueDate(today.AddDays(dueInDays));
        order.SetCommercialTerms(null, null, null, shippingMethod);
        order.Confirm(DateTime.UtcNow.AddMinutes(-5));
        _ = ctx.Set<SalesOrder>().Add(order);
        var position = 1;
        foreach (var (product, quantity, reserved) in lines)
        {
            var item = new SalesOrderItem(order.Id, "Line " + position.ToString(System.Globalization.CultureInfo.InvariantCulture), quantity, 1m, 8.1m);
            item.AssignTenant(tenantId);
            item.SetProduct(product);
            item.SetPosition(position++);
            item.SetFulfillment(0m, reserved, 0m);
            _ = ctx.Set<SalesOrderItem>().Add(item);
        }

        return order;
    }
}
