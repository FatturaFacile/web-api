// <copyright file="InventoryPutawayExecuteTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPutawayExecuteTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/putaway";

    [Fact]
    public async Task Putaway_MovesTheStockToTheDestinationBin_AsAPutawayMovement()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, quantity = 30, lot_id = stock.Lot });
        using var quants = await owner.GetAtAsync($"{InventoryTestSupport.Root}/quants?stock_item_id={stock.ItemA}");
        using var movements = await owner.GetAtAsync($"{InventoryTestSupport.Root}/movements?movement_type=PUTAWAY");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("PUTAWAY", data.GetProperty("movement_type").GetString());
        Assert.Equal(30m, data.GetProperty("quantity").GetDecimal());
        Assert.Equal(stock.Bin.ToString(), data.GetProperty("source_bin_id").GetString());
        Assert.Equal(stock.OtherBin.ToString(), data.GetProperty("destination_bin_id").GetString());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.StartsWith("Putaway BIN-", data.GetProperty("notes").GetString(), StringComparison.Ordinal);
        var held = (await quants.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(q => q.GetProperty("warehouse_bin_id").GetString()!, q => q.GetProperty("quantity").GetDecimal());
        Assert.Equal(470m, held[stock.Bin.ToString()]);
        Assert.Equal(30m, held[stock.OtherBin.ToString()]);
        Assert.Equal(1, (await movements.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Putaway_WithoutADestination_TakesTheBestSuggestionButNeverTheSourceBin()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var dock = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "DOCK", b => b.SetTypes("receiving", WarehouseBin.DefaultStorageType));
        _ = await factory.AddQuantAsync(world.Tenant, dock, stock.ItemA, 20m);

        using var fromDock = await owner.PostAsJsonAsync(Root, new { source_bin_id = dock, stock_item_id = stock.ItemA, quantity = 20 });
        using var fromStorage = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, stock_item_id = stock.ItemA, quantity = 5 });

        Assert.Equal(HttpStatusCode.Created, fromDock.StatusCode);
        Assert.Equal(stock.Bin.ToString(), (await fromDock.ReadJsonAsync()).GetProperty("data").GetProperty("destination_bin_id").GetString());
        Assert.Equal(HttpStatusCode.Created, fromStorage.StatusCode);
        Assert.Equal(stock.OtherBin.ToString(), (await fromStorage.ReadJsonAsync()).GetProperty("data").GetProperty("destination_bin_id").GetString());
    }

    [Fact]
    public async Task Putaway_RefusesWhenNoBinCanTakeTheStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant);
        var staging = await factory.AddBinAsync(world.Tenant, warehouse, "receiving", "receiving");
        _ = await factory.AddQuantAsync(world.Tenant, staging.Bin, stock.ItemA, 10m);

        using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = staging.Bin, stock_item_id = stock.ItemA, quantity = 10 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_putaway_no_bin", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Putaway_RefusesStockInQuarantine()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quarantine = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "quarantine", "quarantine");
        _ = await factory.AddQuantAsync(world.Tenant, quarantine.Bin, stock.ItemA, 10m);

        using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = quarantine.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, quantity = 10 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_putaway_quarantine", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Putaway_RefusesASourceBinWithoutAPlaceInAWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orphan = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "receiving", "receiving");
        await factory.DeleteZoneAsync(orphan.Zone);

        using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = orphan.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_putaway_source_unlocated", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Putaway_RefusesADestinationThatDoesNotTakeIt()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherStock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var locked = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "LOCKED", b => b.SetLock(true, "Damaged"));
        var receiving = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "DOCK", b => b.SetTypes("receiving", WarehouseBin.DefaultStorageType));
        var quarantineZone = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "quarantine", "storage");
        var small = await factory.AddBinNextToAsync(world.Tenant, stock.Bin, "SMALL", b => b.SetCapacity(5m, null, null, null));

        var refusals = new Dictionary<string, Guid>
        {
            ["inventory_putaway_bin_refused"] = locked,
            ["inventory_putaway_other_warehouse"] = otherStock.OtherBin,
            ["inventory_putaway_no_capacity"] = small,
        };
        foreach (var (code, destination) in refusals)
        {
            using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = destination, stock_item_id = stock.ItemA, quantity = 10 });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }

        foreach (var destination in new[] { receiving, quarantineZone.Bin })
        {
            using var response = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = destination, stock_item_id = stock.ItemA, quantity = 10 });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("inventory_putaway_bin_refused", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Putaway_RefusesMissingStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tooMuch = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, quantity = 501 });
        using var wrongItem = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemB, quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal("insufficient_stock", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongItem.StatusCode);
    }

    [Fact]
    public async Task Putaway_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { source_bin_id = Guid.NewGuid(), destination_bin_id = Guid.NewGuid(), stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = 0, warehouse_id = stock.Warehouse, temperature_control = "ambient", packaging_unit = "box", abc_class = "A", limit = 0 });
        using var same = await owner.PostAsJsonAsync(Root, new { source_bin_id = stock.Bin, destination_bin_id = stock.Bin, stock_item_id = stock.ItemA, quantity = 1, limit = (int?)null });
        using var typed = await owner.PostAsJsonAsync(Root, new { source_bin_id = "nope", quantity = "lots" });

        foreach (var response in new[] { empty, invalid, same, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "source_bin_id", "stock_item_id", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "source_bin_id", "destination_bin_id", "stock_item_id", "lot_id", "quantity", "warehouse_id", "temperature_control", "packaging_unit", "abc_class", "limit" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var sameErrors = (await same.ReadJsonAsync()).GetProperty("errors");
        Assert.True(sameErrors.TryGetProperty("destination_bin_id", out _));
        Assert.True(sameErrors.TryGetProperty("limit", out _));
    }

    [Fact]
    public async Task Putaway_NeedsWriteAccess_AndStaysInTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Putaway");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = new { source_bin_id = stock.Bin, destination_bin_id = stock.OtherBin, stock_item_id = stock.ItemA, quantity = 1 };

        using var byReader = await reader.PostAsJsonAsync(Root, body);
        using var byDenied = await denied.PostAsJsonAsync(Root, body);
        using var byStranger = await stranger.PostAsJsonAsync(Root, body);

        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, byStranger.StatusCode);
    }
}
