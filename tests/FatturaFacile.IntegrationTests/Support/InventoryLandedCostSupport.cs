// <copyright file="InventoryLandedCostSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the landed cost HTTP tests.
/// </summary>
public static class InventoryLandedCostSupport
{
    /// <summary>
    /// The route of the landed costs.
    /// </summary>
    public const string Root = InventoryTestSupport.Root + "/landed-costs";

    /// <summary>
    /// Seeds the ledger, two goods receipts with their stock movements and the quants that remain.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">A label for the tenant.</param>
    /// <returns>The scenario.</returns>
    public static Task<LandedCostScenario> SeedLandedCostAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedLandedCostCoreAsync(factory, label);
    }

    /// <summary>
    /// Reads the moving average cost of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The cost.</returns>
    public static Task<decimal> AverageCostAsync(this ApiFactory factory, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId)).CurrentMovingAverageCost);
    }

    /// <summary>
    /// Closes the inventory period of a warehouse around a date.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="day">The date inside the period.</param>
    /// <returns>A task that completes when the closing is stored.</returns>
    public static Task CloseInventoryPeriodAsync(this ApiFactory factory, Guid tenantId, Guid warehouseId, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var closing = new InventoryPeriodClosing(warehouseId, day.ToString("yyyy-MM", CultureInfo.InvariantCulture));
            closing.AssignTenant(tenantId);
            closing.Close(new DateOnly(day.Year, day.Month, 1), new DateOnly(day.Year, day.Month, DateTime.DaysInMonth(day.Year, day.Month)), new InventoryPeriodFigures(0, 0m, 0m), 1, null, DateTime.UtcNow);
            _ = ctx.Set<InventoryPeriodClosing>().Add(closing);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a goods receipt header without any stock movement.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="orderId">The purchase order.</param>
    /// <returns>The receipt.</returns>
    public static Task<Guid> AddReceiptHeaderAsync(this ApiFactory factory, Guid tenantId, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = new PurchaseReceipt(orderId, "RCV-H-" + Guid.NewGuid().ToString("N")[..6], DateOnly.FromDateTime(DateTime.UtcNow), Guid.NewGuid());
            receipt.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReceipt>().Add(receipt);
            _ = await ctx.SaveChangesAsync();
            return receipt.Id;
        });
    }

    private static async Task<LandedCostScenario> SeedLandedCostCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedInventoryWorldAsync(label);
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "LC-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddOrderAsync(world.Tenant, supplier, "PO-LC-" + Guid.NewGuid().ToString("N")[..6]);
        var ids = await factory.InGlobalScopeAsync(async ctx =>
        {
            var a = new PurchaseReceipt(order.Id, "RCV-A-" + Guid.NewGuid().ToString("N")[..6], DateOnly.FromDateTime(DateTime.UtcNow), Guid.NewGuid());
            var b = new PurchaseReceipt(order.Id, "RCV-B-" + Guid.NewGuid().ToString("N")[..6], DateOnly.FromDateTime(DateTime.UtcNow), Guid.NewGuid());
            a.AssignTenant(world.Tenant);
            b.AssignTenant(world.Tenant);
            ctx.Set<PurchaseReceipt>().AddRange(a, b);
            var itemA = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == stock.ItemA);
            var itemB = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == stock.ItemB);
            itemA.SetValuationMethod("weighted_average");
            itemB.SetValuationMethod("standard_cost");
            itemB.SetCostAndSize(1m, 1m, null, null);

            // The scenario holds its own stock only: the average cost is spread over what is on hand
            _ = await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.StockItemId == itemA.Id).ExecuteDeleteAsync();
            AddMovement(ctx, (world.Tenant, itemA.Id), (null, stock.Bin), (10m, 2m), (a.Id, DateTime.UtcNow.AddDays(-3)));
            AddMovement(ctx, (world.Tenant, itemA.Id), (stock.Bin, null), (4m, 2m), (null, DateTime.UtcNow.AddDays(-2)));
            AddMovement(ctx, (world.Tenant, itemB.Id), (null, stock.Bin), (30m, 1m), (b.Id, DateTime.UtcNow.AddDays(-3)));
            AddQuant(ctx, (world.Tenant, itemA.Id), stock.Bin, 6m);
            AddQuant(ctx, (world.Tenant, itemB.Id), stock.Bin, 30m);
            _ = await ctx.SaveChangesAsync();
            return (a.Id, b.Id);
        });
        return new LandedCostScenario(world, stock, order.Id, ids.Item1, ids.Item2);
    }

    private static void AddMovement(ApplicationDbContext ctx, (Guid Tenant, Guid Item) of, (Guid? Source, Guid? Destination) ends, (decimal Quantity, decimal UnitCost) amount, (Guid? Receipt, DateTime At) origin)
    {
        var movement = new StockMovement(null, ends.Source is null ? StockMovement.In : StockMovement.Out, amount.Quantity);
        movement.AssignTenant(of.Tenant);
        movement.Document(amount.UnitCost, null, null, null);
        movement.RecordDoubleEntry(of.Item, ends.Source, ends.Destination, null, "PCE", amount.Quantity * amount.UnitCost, "TEST");
        movement.Execute(origin.Receipt is null ? null : "purchase_receipt", origin.Receipt, null, origin.At);
        _ = ctx.StockMovements.Add(movement);
    }

    private static void AddQuant(ApplicationDbContext ctx, (Guid Tenant, Guid Item) of, Guid bin, decimal quantity)
    {
        var quant = new StockQuant(bin, of.Item, null);
        quant.AssignTenant(of.Tenant);
        quant.Add(quantity);
        _ = ctx.Set<StockQuant>().Add(quant);
    }
}
