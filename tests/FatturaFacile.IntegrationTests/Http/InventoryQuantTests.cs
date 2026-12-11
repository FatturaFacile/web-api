// <copyright file="InventoryQuantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryQuantTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/quants";

    [Fact]
    public async Task List_ShowsTheStockWithItsBinItemAndLot_NewestFirst()
    {
        var world = await factory.SeedInventoryWorldAsync("Quant");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 7m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        var newest = rows[0];
        Assert.Equal(stock.ItemB.ToString(), newest.GetProperty("stock_item_id").GetString());
        Assert.Equal(7m, newest.GetProperty("quantity").GetDecimal());
        Assert.Equal(JsonValueKind.Null, newest.GetProperty("lot_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, newest.GetProperty("lot").ValueKind);
        var older = rows[1];
        Assert.Equal(500m, older.GetProperty("quantity").GetDecimal());
        Assert.Equal(0m, older.GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(500m, older.GetProperty("available_quantity").GetDecimal());
        Assert.Equal("B1", older.GetProperty("bin").GetProperty("code").GetString());
        Assert.Equal("Item A", older.GetProperty("item").GetProperty("name").GetString());
        Assert.StartsWith("LOT-", older.GetProperty("lot").GetProperty("lot_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.String, older.GetProperty("created_at").ValueKind);
    }

    [Fact]
    public async Task List_FiltersByWarehouseBinItemLotAndAvailability()
    {
        var world = await factory.SeedInventoryWorldAsync("Quant");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var elsewhere = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var held = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/pick-lists", new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 500 } } });
        Assert.Equal(HttpStatusCode.Created, held.StatusCode);

        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var byOtherWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={elsewhere.Warehouse}&per_page=1");
        using var unknownWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var byBin = await owner.GetAtAsync($"{Root}?warehouse_bin_id={stock.Bin}");
        using var byEmptyBin = await owner.GetAtAsync($"{Root}?warehouse_bin_id={stock.OtherBin}");
        using var byItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemA}");
        using var byOtherItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemB}");
        using var byLot = await owner.GetAtAsync($"{Root}?lot_id={stock.Lot}");
        using var byUnknownLot = await owner.GetAtAsync($"{Root}?lot_id={elsewhere.ItemB}");
        using var available = await owner.GetAtAsync($"{Root}?available_only=1&warehouse_id={stock.Warehouse}");
        using var everything = await owner.GetAtAsync($"{Root}?available_only=0&warehouse_id={stock.Warehouse}");
        using var bad = await owner.GetAtAsync($"{Root}?stock_item_id=nope");

        Assert.Equal(1, (await byWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byOtherWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await unknownWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byBin.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byEmptyBin.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byItem.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byOtherItem.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byLot.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byUnknownLot.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await available.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await everything.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheStockRecord_WithTheReservationStatus()
    {
        var world = await factory.SeedInventoryWorldAsync("Quant");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var held = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/pick-lists", new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 40 } } });
        Assert.Equal(HttpStatusCode.Created, held.StatusCode);
        using var list = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemA}");
        var id = (await list.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();

        using var response = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, data.GetProperty("id").GetString());
        Assert.Equal(40m, data.GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(460m, data.GetProperty("available_quantity").GetDecimal());
        Assert.Equal(stock.Lot.ToString(), data.GetProperty("lot").GetProperty("id").GetString());
        Assert.Equal(stock.Bin.ToString(), data.GetProperty("bin").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Quant");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var list = await owner.GetAtAsync(Root);
        var id = (await list.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();

        using var read = await reader.GetAtAsync($"{Root}/{id}");
        using var listByDenied = await denied.GetAtAsync(Root);
        using var showByDenied = await denied.GetAtAsync($"{Root}/{id}");
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var showByStranger = await stranger.GetAtAsync($"{Root}/{id}");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(stock.ItemA.ToString(), (await read.ReadJsonAsync()).GetProperty("data").GetProperty("stock_item_id").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, showByDenied.StatusCode);
        Assert.Equal(0, (await listByStranger.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, showByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
