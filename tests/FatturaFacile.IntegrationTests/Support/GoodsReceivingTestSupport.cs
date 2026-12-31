// <copyright file="GoodsReceivingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the warehouse, items, catalogue entries and purchase orders of the goods receiving tests.
/// </summary>
public static class GoodsReceivingTestSupport
{
    /// <summary>The route of the goods receipts.</summary>
    public const string Root = "/api/v1/goods-receipts";

    /// <summary>
    /// Seeds the tenant, the users, two warehouses with bins, four items with their catalogue entries and a supplier.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label for the names.</param>
    /// <returns>The seeded records.</returns>
    public static async Task<GoodsReceivingWorld> SeedGoodsReceivingWorldAsync(this ApiFactory factory, string label)
    {
        var basic = await factory.SeedProcurementWorldAsync(label);
        // Posting a receipt books the goods into the general ledger, which needs an open period
        _ = await factory.SeedPostingLedgerAsync(basic.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        var supplier = await factory.AddSupplierAsync(basic.Tenant, "GR-" + Guid.NewGuid().ToString("N")[..6], "Receiving supplier");
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var accountant = $"{label}-acct-{suffix}@api.test";
        var structure = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, accountant, activeTenantId: basic.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, basic.Tenant, user.Id, TenantRoles.Accountant);

            var warehouse = new Warehouse($"WH-{suffix}", "Receiving warehouse");
            var other = new Warehouse($"OW-{suffix}", "Other warehouse");
            warehouse.AssignTenant(basic.Tenant);
            other.AssignTenant(basic.Tenant);
            var category = new StockItemCategory($"CAT-{suffix}", "Goods");
            category.AssignTenant(basic.Tenant);
            ctx.Set<Warehouse>().AddRange(warehouse, other);
            _ = ctx.Set<StockItemCategory>().Add(category);
            _ = await ctx.SaveChangesAsync();

            var bin = await AddBinAsync(ctx, basic.Tenant, warehouse.Id, "Z1", "storage", "B1", suffix);
            var quarantine = await AddBinAsync(ctx, basic.Tenant, warehouse.Id, "QZ", "quarantine", "Q1", suffix);
            var otherBin = await AddBinAsync(ctx, basic.Tenant, other.Id, "Z9", "storage", "B9", suffix);

            var plain = NewItem(basic.Tenant, category.Id, $"PLAIN-{suffix}", "Plain item", "none", null);
            var lot = NewItem(basic.Tenant, category.Id, $"LOT-{suffix}", "Lot item", "lot", null);
            var serial = NewItem(basic.Tenant, category.Id, $"SER-{suffix}", "Serial item", "serial", null);
            var expiry = NewItem(basic.Tenant, category.Id, $"EXP-{suffix}", "Expiry item", "none", 365);
            ctx.Set<StockItem>().AddRange(plain, lot, serial, expiry);
            _ = await ctx.SaveChangesAsync();
            return (Warehouse: warehouse.Id, Bin: bin, Quarantine: quarantine, Other: other.Id, OtherBin: otherBin, Category: category.Id, plain, lot, serial, expiry);
        });

        var plainCatalog = await factory.AddCatalogAsync(basic.Tenant, supplier, "P-" + suffix, "Plain part", c => c.SetInternalSku(structure.plain.Sku));
        var lotCatalog = await factory.AddCatalogAsync(basic.Tenant, supplier, "L-" + suffix, "Lot part", c => c.SetInternalSku(structure.lot.Sku));
        var serialCatalog = await factory.AddCatalogAsync(basic.Tenant, supplier, "S-" + suffix, "Serial part", c => c.SetInternalSku(structure.serial.Sku));
        var expiryCatalog = await factory.AddCatalogAsync(basic.Tenant, supplier, "E-" + suffix, "Expiry part", c => c.SetInternalSku(structure.expiry.Sku));
        return new GoodsReceivingWorld(
            basic.Tenant,
            basic.Foreign,
            basic.OwnerEmail,
            accountant,
            basic.ReaderEmail,
            basic.DeniedEmail,
            supplier,
            structure.Warehouse,
            structure.Bin,
            structure.Quarantine,
            structure.Other,
            structure.OtherBin,
            structure.Category,
            structure.plain.Id,
            structure.lot.Id,
            structure.serial.Id,
            structure.expiry.Id,
            plainCatalog,
            lotCatalog,
            serialCatalog,
            expiryCatalog);
    }

    /// <summary>
    /// Seeds a "sent" purchase order of the world supplier with the given lines.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="status">The status of the order.</param>
    /// <param name="lines">The lines: the catalogue entry (or <see langword="null"/>) and the ordered quantity.</param>
    /// <returns>The order and its line identifiers, in order.</returns>
    public static Task<(Guid Order, Guid[] Lines)> AddReceivableOrderAsync(this ApiFactory factory, GoodsReceivingWorld world, string status, params (Guid? Catalog, decimal Quantity)[] lines)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var order = new PurchaseOrder(world.Supplier, "PO-GR-" + Guid.NewGuid().ToString("N")[..8], today, "EUR");
            order.AssignTenant(world.Tenant);
            order.MirrorPoNumber();
            order.SetDeliveryDueDate(today.AddDays(7));
            if (string.Equals(status, PurchaseOrderStatus.Sent, StringComparison.Ordinal))
            {
                order.MarkSent(DateTime.UtcNow);
            }

            _ = ctx.Set<PurchaseOrder>().Add(order);
            var ids = new List<Guid>();
            var number = 1;
            foreach (var (catalog, quantity) in lines)
            {
                var line = new PurchaseOrderLine(order.Id, number++, "Line " + number.ToString(CultureInfo.InvariantCulture), quantity);
                line.AssignTenant(world.Tenant);
                line.LinkSources(catalog, null);
                line.ApplyTerms(new PurchaseOrderLineTerms { Uom = "PCE", BaseUom = "PCE", UomConversionFactor = 1m, QuantityBaseOrdered = quantity, UnitPrice = 10m, TaxRate = 10m, LineNetAmount = quantity * 10m, LineTaxAmount = quantity, LineTotalAmount = quantity * 11m });
                _ = ctx.Set<PurchaseOrderLine>().Add(line);
                ids.Add(line.Id);
            }

            _ = await ctx.SaveChangesAsync();
            return (order.Id, ids.ToArray());
        });
    }

    /// <summary>
    /// Builds a valid receipt body for lines of an order.
    /// </summary>
    /// <param name="world">The world.</param>
    /// <param name="order">The order.</param>
    /// <param name="lines">The lines of the body (anonymous objects or dictionaries).</param>
    /// <param name="condition">The package condition.</param>
    /// <returns>The JSON body.</returns>
    public static IDictionary<string, object?> ReceiptBody(GoodsReceivingWorld world, Guid order, IReadOnlyCollection<object> lines, string condition = "intact")
    {
        ArgumentNullException.ThrowIfNull(world);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["purchase_order_id"] = order,
            ["warehouse_id"] = world.Warehouse,
            ["supplier_ddt_number"] = "DDT-1",
            ["supplier_ddt_date"] = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["physical_arrival_date"] = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["package_count"] = 2,
            ["package_condition"] = condition,
            ["lines"] = lines,
        };
    }

    /// <summary>
    /// Saves a tolerance setting directly in the database.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="scopeType">The scope.</param>
    /// <param name="scopeId">The record of the scope.</param>
    /// <param name="over">The over-delivery tolerance.</param>
    /// <param name="under">The under-delivery tolerance.</param>
    /// <param name="mode">The enforcement mode.</param>
    /// <returns>The setting identifier.</returns>
    public static Task<Guid> AddToleranceAsync(this ApiFactory factory, Guid tenant, string scopeType, Guid? scopeId, decimal over, decimal under, string mode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var setting = new Domain.GoodsReceiving.GoodsReceivingToleranceSetting(scopeType, scopeId);
            setting.AssignTenant(tenant);
            setting.Set(over, under, mode);
            _ = ctx.Set<Domain.GoodsReceiving.GoodsReceivingToleranceSetting>().Add(setting);
            _ = await ctx.SaveChangesAsync();
            return setting.Id;
        });
    }

    private static StockItem NewItem(Guid tenant, Guid category, string sku, string name, string tracking, int? shelfLifeDays)
    {
        var item = new StockItem(category, sku, name);
        item.AssignTenant(tenant);
        item.Describe(null, "4006381" + RandomNumberGenerator.GetInt32(100000, 999999).ToString(CultureInfo.InvariantCulture), null, "PCE", tracking);
        if (shelfLifeDays is { } days)
        {
            item.SetLogistics(new StockItemLogistics(days, null, null, null, null, null, null, null));
        }

        return item;
    }

    private static async Task<Guid> AddBinAsync(Infrastructure.Persistence.ApplicationDbContext ctx, Guid tenant, Guid warehouse, string zoneCode, string zoneType, string binCode, string suffix)
    {
        var zone = new WarehouseZone(warehouse, zoneCode, zoneCode + " zone");
        zone.AssignTenant(tenant);
        zone.SetType(zoneType);
        _ = ctx.Set<WarehouseZone>().Add(zone);
        _ = await ctx.SaveChangesAsync();
        var aisle = new WarehouseAisle(zone.Id, "A1");
        aisle.AssignTenant(tenant);
        _ = ctx.Set<WarehouseAisle>().Add(aisle);
        _ = await ctx.SaveChangesAsync();
        var rack = new WarehouseRack(aisle.Id, "R1");
        rack.AssignTenant(tenant);
        _ = ctx.Set<WarehouseRack>().Add(rack);
        _ = await ctx.SaveChangesAsync();
        var bin = new WarehouseBin(rack.Id, binCode, $"BIN-{suffix}-{binCode}");
        bin.AssignTenant(tenant);
        _ = ctx.Set<WarehouseBin>().Add(bin);
        _ = await ctx.SaveChangesAsync();
        return bin.Id;
    }
}
