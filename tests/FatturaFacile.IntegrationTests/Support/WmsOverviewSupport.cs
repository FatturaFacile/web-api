// <copyright file="WmsOverviewSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds a warehouse with bins of every kind, stock, lots, reorder rules, a receipt, a transfer and sales orders.
/// </summary>
public static class WmsOverviewSupport
{
    /// <summary>Seeds the world of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The seeded records.</returns>
    public static Task<WmsOverviewWorld> SeedWmsOverviewAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedWmsOverviewCoreAsync(factory, tenantId);
    }

    private static async Task<WmsOverviewWorld> SeedWmsOverviewCoreAsync(ApiFactory factory, Guid tenantId)
    {
        var warehouse = await factory.AddWarehouseAsync(tenantId, "Overview", primary: true);
        var destination = await factory.AddWarehouseAsync(tenantId, "Destination");
        var itemA = await factory.AddStockItemAsync(tenantId, "SKU-A");
        var itemB = await factory.AddStockItemAsync(tenantId, "SKU-B");
        var supplier = await factory.AddSupplierAsync(tenantId, "OV-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenantId, supplier);
        var customer = await factory.AddContactAsync(tenantId, "Overview customer");
        var zone = await factory.InGlobalScopeAsync(async ctx =>
        {
            var zoneRow = new WarehouseZone(warehouse, "Z1", "Zone one");
            zoneRow.AssignTenant(tenantId);
            _ = ctx.WarehouseZones.Add(zoneRow);
            _ = await ctx.SaveChangesAsync();
            var aisle = new WarehouseAisle(zoneRow.Id, "A1");
            aisle.AssignTenant(tenantId);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = await ctx.SaveChangesAsync();
            var rack = new WarehouseRack(aisle.Id, "R1");
            rack.AssignTenant(tenantId);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = await ctx.SaveChangesAsync();

            var bins = new Dictionary<string, WarehouseBin>();
            foreach (var code in new[] { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9" })
            {
                var bin = new WarehouseBin(rack.Id, code, "BC-" + code + "-" + Guid.NewGuid().ToString("N")[..6]);
                bin.AssignTenant(tenantId);
                bins[code] = bin;
                _ = ctx.WarehouseBins.Add(bin);
            }

            bins["B1"].SetCapacity(null, 100m, 10m, 4);
            bins["B1"].SetGeometry(1, 1m, 2m, 3m, null, null, null);
            bins["B1"].SetRules(true, true, true, null, null, "a");
            bins["B2"].SetTypes("quarantine", "standard");
            bins["B3"].SetLock(true, "damaged rack");
            bins["B3"].SetRules(true, true, false, null, null, null);
            bins["B5"].SetRules(true, true, false, -25m, -15m, "B");
            bins["B6"].SetRules(true, true, false, 2m, 8m, null);
            bins["B7"].SetRules(true, true, false, 26m, 30m, null);
            bins["B8"].SetRules(true, true, false, 15m, 20m, null);
            bins["B9"].SetCapacity(null, 1m, null, null);
            _ = await ctx.SaveChangesAsync();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var soon = new StockLot(itemA, "LOT-SOON");
            soon.AssignTenant(tenantId);
            soon.SetDates(null, null, today.AddDays(5), null, null);
            var expired = new StockLot(itemA, "LOT-OLD");
            expired.AssignTenant(tenantId);
            expired.SetDates(null, null, null, today.AddDays(-3), null);
            var held = new StockLot(itemB, "LOT-HELD");
            held.AssignTenant(tenantId);
            held.SetStatus(true, null);
            held.MoveToQuarantine(null, "mould", DateTime.UtcNow);
            var distant = new StockLot(itemB, "LOT-FAR");
            distant.AssignTenant(tenantId);
            distant.SetDates(null, null, today.AddDays(400), null, null);
            ctx.Set<StockLot>().AddRange(soon, expired, held, distant);
            _ = await ctx.SaveChangesAsync();

            AddQuant(ctx, tenantId, bins["B1"], itemA, soon.Id, 40m, reserved: 5m);
            AddQuant(ctx, tenantId, bins["B1"], itemB, null, 10m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B2"], itemB, null, 7m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B4"], itemA, expired.Id, 3m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B4"], itemB, held.Id, 4m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B4"], itemB, distant.Id, 2m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B9"], itemA, null, 2m, reserved: 0m);
            AddQuant(ctx, tenantId, bins["B5"], itemA, null, 0m, reserved: 0m);

            var critical = new StockReorderRule(warehouse, itemA);
            critical.AssignTenant(tenantId);
            critical.SetLevels(50m, 100m, 200m, 25m);
            var low = new StockReorderRule(warehouse, itemB);
            low.AssignTenant(tenantId);
            low.SetLevels(1m, 20m, 200m, 25m);
            var healthy = new StockReorderRule(destination, itemA);
            healthy.AssignTenant(tenantId);
            healthy.SetLevels(0m, 0m, 10m, 1m);
            ctx.Set<StockReorderRule>().AddRange(critical, low, healthy);

            var transfer = new TransferOrder("TR-" + Guid.NewGuid().ToString("N")[..6], warehouse, destination, "restock");
            transfer.AssignTenant(tenantId);
            transfer.Approve(null, DateTime.UtcNow);
            transfer.Ship(bins["B8"].Id, null, DateTime.UtcNow);
            var shipped = new TransferOrder("TR-" + Guid.NewGuid().ToString("N")[..6], destination, warehouse, "restock");
            shipped.AssignTenant(tenantId);
            shipped.Approve(null, DateTime.UtcNow);
            shipped.Ship(bins["B8"].Id, null, DateTime.UtcNow.AddHours(-2));
            ctx.Set<TransferOrder>().AddRange(transfer, shipped);

            var receipt = new GoodsReceivingReceipt("GRN-" + Guid.NewGuid().ToString("N")[..6], order, supplier);
            receipt.AssignTenant(tenantId);
            ctx.Set<GoodsReceivingReceipt>().Add(receipt);

            var open = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            open.AssignTenant(tenantId);
            open.Confirm(DateTime.UtcNow);
            var covered = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            covered.AssignTenant(tenantId);
            covered.Confirm(DateTime.UtcNow);
            var draft = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            draft.AssignTenant(tenantId);
            ctx.Set<SalesOrder>().AddRange(open, covered, draft);
            _ = await ctx.SaveChangesAsync();

            var pickList = new StockPickList(warehouse, "PL-" + Guid.NewGuid().ToString("N")[..8]);
            pickList.AssignTenant(tenantId);
            pickList.Generate(null, "sales_order", covered.Id, null);
            ctx.Set<StockPickList>().Add(pickList);
            _ = await ctx.SaveChangesAsync();
            return zoneRow.Id;
        });
        return new WmsOverviewWorld(warehouse, destination, zone, itemA, itemB, "DOOR-1");
    }

    private static void AddQuant(DbContext ctx, Guid tenantId, WarehouseBin bin, Guid item, Guid? lot, decimal quantity, decimal reserved)
    {
        var quant = new StockQuant(bin.Id, item, lot);
        quant.AssignTenant(tenantId);
        quant.Add(quantity);
        quant.SetReserved(reserved);
        _ = ctx.Set<StockQuant>().Add(quant);
    }
}
