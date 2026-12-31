// <copyright file="InventoryTransferTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryTransferTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Url = InventoryTestSupport.Root + "/movements/transfer";

    [Fact]
    public async Task Transfer_MovesTheStockBetweenTwoBins_AndRecordsOneInternalTransfer()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 40, stock_lot_id = stock.Lot, unit_cost = 3, movement_type = "INTERNAL_TRANSFER", reference_type = "manual", notes = "rebalance" });
        using var second = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 10 });
        using var lot = await owner.GetAtAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}");
        using var listed = await owner.GetAtAsync($"{InventoryTestSupport.Root}/movements?movement_type=INTERNAL_TRANSFER");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("INTERNAL_TRANSFER", data.GetProperty("movement_type").GetString());
        Assert.Equal(40m, data.GetProperty("quantity").GetDecimal());
        Assert.Equal(40m, data.GetProperty("signed_quantity").GetDecimal());
        Assert.Equal(3m, data.GetProperty("unit_cost").GetDecimal());
        Assert.Equal(120m, data.GetProperty("total_valuation").GetDecimal());
        Assert.Equal(stock.Lot.ToString(), data.GetProperty("stock_lot_id").GetString());
        Assert.Equal("manual", data.GetProperty("reference_type").GetString());
        Assert.Equal("rebalance", data.GetProperty("notes").GetString());
        Assert.Equal("B1", data.GetProperty("source_bin").GetProperty("code").GetString());
        Assert.Equal("B2", data.GetProperty("destination_bin").GetProperty("code").GetString());
        Assert.Equal("Item A", data.GetProperty("item").GetProperty("name").GetString());

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(stock.Lot.ToString(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("stock_lot_id").GetString());
        var quants = (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("quants").EnumerateArray().ToDictionary(q => q.GetProperty("warehouse_bin_id").GetString()!, q => q.GetProperty("quantity_on_hand").GetDecimal());
        Assert.Equal(450m, quants[stock.Bin.ToString()]);
        Assert.Equal(50m, quants[stock.OtherBin.ToString()]);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Transfer_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Url, new { });
        using var sameBin = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.Bin, quantity = 1 });
        using var tiny = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 0.00001, unit_cost = -1, movement_type = "SALE", reference_type = new string('x', 300), notes = new string('n', 1001) });
        using var unknown = await owner.PostAsJsonAsync(Url, new { stock_item_id = Guid.NewGuid(), warehouse_id = Guid.NewGuid(), source_bin_id = Guid.NewGuid(), destination_bin_id = Guid.NewGuid(), quantity = 1, stock_lot_id = Guid.NewGuid(), stock_serial_number_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync(Url, new { stock_item_id = "nope", quantity = "many", reference_id = 5 });

        foreach (var response in new[] { empty, sameBin, tiny, unknown, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "quantity", "source_bin_id", "destination_bin_id" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await sameBin.ReadJsonAsync()).GetProperty("errors").TryGetProperty("destination_bin_id", out _));
        var tinyErrors = (await tiny.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "quantity", "unit_cost", "movement_type", "reference_type", "notes" })
        {
            Assert.True(tinyErrors.TryGetProperty(field, out _), field);
        }

        var unknownErrors = (await unknown.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "source_bin_id", "destination_bin_id", "stock_lot_id", "stock_serial_number_id" })
        {
            Assert.True(unknownErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Transfer_RefusesBinsOfAnotherWarehouse_AndMissingStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var elsewhere = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var crossWarehouse = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = elsewhere.Bin, quantity = 1 });
        using var tooMuch = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 501 });
        using var nothingThere = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemB, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossWarehouse.StatusCode);
        Assert.Equal("inventory_transfer_bins_outside_warehouse", (await crossWarehouse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal("insufficient_stock", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothingThere.StatusCode);
        Assert.Equal("insufficient_stock", (await nothingThere.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Transfer_KeepsRestrictedLotsOutOfNormalBins_ButLetsThemIntoTheQuarantineArea()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var quarantineBin = await AddBinAsync(world.Tenant, stock.Warehouse, "quarantine");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var blocked = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}/block", new { reason = "Contaminated" });
        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);

        using var refused = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 5, stock_lot_id = stock.Lot });
        using var allowed = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = quarantineBin, quantity = 5, stock_lot_id = stock.Lot });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("inventory_lot_restricted", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
    }

    [Fact]
    public async Task Transfer_RefusesRestrictedSerialNumbers_AndUsesTheLotOfASerial()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var quarantineBin = await AddBinAsync(world.Tenant, stock.Warehouse, "scrap_expired");
        var (scrapped, blocked, fine) = await AddSerialsAsync(world.Tenant, stock);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var scrappedMove = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1, stock_serial_number_id = scrapped });
        using var blockedMove = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1, stock_serial_number_id = blocked });
        using var scrappedToQuarantine = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = quarantineBin, quantity = 1, stock_serial_number_id = scrapped });
        using var fineMove = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1, stock_serial_number_id = fine });
        // The lot alone is restricted: the serial number is refused because of the lot it belongs to
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == stock.Lot);
            lot.Block("quarantine", "Recall", userId: null, DateTime.UtcNow);
            return await ctx.SaveChangesAsync();
        });
        using var lotOnly = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1, stock_serial_number_id = fine });

        // Quarantining the lot through the API restricts its serial numbers too
        using var lotBlock = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}/quarantine", new { reason = "Recall" });
        using var lotOfSerial = await owner.PostAsJsonAsync(Url, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1, stock_serial_number_id = fine });

        Assert.Equal("inventory_serial_restricted", (await scrappedMove.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_serial_restricted", (await blockedMove.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, scrappedToQuarantine.StatusCode);
        Assert.Equal(HttpStatusCode.Created, fineMove.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lotBlock.StatusCode);
        Assert.Equal("inventory_lot_restricted", (await lotOnly.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_serial_restricted", (await lotOfSerial.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Transfer_IsTenantScoped_AndNeedsWriteAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Xfer");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Xfer");
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, quantity = 1 };

        using var foreignMove = await stranger.PostAsJsonAsync(Url, body);
        using var readerMove = await reader.PostAsJsonAsync(Url, body);
        using var deniedMove = await denied.PostAsJsonAsync(Url, body);
        using var anonymousMove = await anonymous.PostAsJsonAsync(Url, body);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignMove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerMove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedMove.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousMove.StatusCode);
    }

    private async Task<Guid> AddBinAsync(Guid tenant, Guid warehouse, string zoneType) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var zone = new WarehouseZone(warehouse, "Q" + suffix, "Zone " + suffix);
            zone.AssignTenant(tenant);
            zone.SetType(zoneType);
            _ = ctx.WarehouseZones.Add(zone);
            _ = await ctx.SaveChangesAsync();
            var aisle = new WarehouseAisle(zone.Id, "QA");
            aisle.AssignTenant(tenant);
            _ = ctx.WarehouseAisles.Add(aisle);
            _ = await ctx.SaveChangesAsync();
            var rack = new WarehouseRack(aisle.Id, "QR");
            rack.AssignTenant(tenant);
            _ = ctx.WarehouseRacks.Add(rack);
            _ = await ctx.SaveChangesAsync();
            var bin = new WarehouseBin(rack.Id, "Q" + suffix, "QBIN-" + suffix);
            bin.AssignTenant(tenant);
            _ = ctx.WarehouseBins.Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });

    private async Task<(Guid Scrapped, Guid Blocked, Guid Fine)> AddSerialsAsync(Guid tenant, InventoryStockWorld stock) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var scrapped = new StockSerialNumber(stock.ItemA, "SC-" + suffix);
            scrapped.AssignTenant(tenant);
            scrapped.Place("scrapped", stock.Bin, null);
            var blocked = new StockSerialNumber(stock.ItemA, "BL-" + suffix);
            blocked.AssignTenant(tenant);
            blocked.Place("in_stock", stock.Bin, null);
            blocked.Restrict("blocked", "damaged", null, DateTime.UtcNow);
            var fine = new StockSerialNumber(stock.ItemA, "OK-" + suffix);
            fine.AssignTenant(tenant);
            fine.Place("in_stock", stock.Bin, stock.Lot);
            ctx.StockSerialNumbers.AddRange(scrapped, blocked, fine);
            _ = await ctx.SaveChangesAsync();
            return (scrapped.Id, blocked.Id, fine.Id);
        });
}
