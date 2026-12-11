// <copyright file="InventoryReservationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryReservationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/reservations";
    private const string Future = "2099-01-01T00:00:00Z";

    [Fact]
    public async Task Store_ReservesTheStock_AndHoldsItOnTheStockRecord()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var document = Guid.NewGuid();
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, warehouse_id = stock.Warehouse, quantity = 30, source_type = "sales_orders", source_id = document, expires_at = Future });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(30m, data.GetProperty("quantity_reserved").GetDecimal());
        Assert.Equal("active", data.GetProperty("status").GetString());
        Assert.Equal("sales_orders", data.GetProperty("source_document_type").GetString());
        Assert.Equal(document.ToString(), data.GetProperty("source_document_id").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("expires_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("allocated_by").ValueKind);
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("item").GetProperty("id").GetString());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse").GetProperty("id").GetString());
        var allocation = Assert.Single(data.GetProperty("allocations").EnumerateArray());
        Assert.Equal(stock.Bin.ToString(), allocation.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(stock.Lot.ToString(), allocation.GetProperty("lot_id").GetString());
        Assert.Equal(30m, allocation.GetProperty("quantity").GetDecimal());
        Assert.Equal(30m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Store_TakesFromOneLotOrOneBin_WhenAsked()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var emptyLot = await factory.AddEmptyLotAsync(world.Tenant, stock.ItemA, "LOT-EMPTY");
        var otherLot = await factory.AddEmptyLotAsync(world.Tenant, stock.ItemA, "LOT-OTHER");
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemA, 40m, otherLot);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var byLot = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 10, new { lot_id = otherLot }));
        using var byBin = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 5, new { warehouse_bin_id = stock.Bin }));
        using var noStockInLot = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 1, new { lot_id = emptyLot }));
        using var tooMuchInBin = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 41, new { warehouse_bin_id = stock.OtherBin }));

        Assert.Equal(HttpStatusCode.Created, byLot.StatusCode);
        var lotAllocation = (await byLot.ReadJsonAsync()).GetProperty("data").GetProperty("allocations")[0];
        Assert.Equal(stock.OtherBin.ToString(), lotAllocation.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(HttpStatusCode.Created, byBin.StatusCode);
        Assert.Equal(stock.Bin.ToString(), (await byBin.ReadJsonAsync()).GetProperty("data").GetProperty("allocations")[0].GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noStockInLot.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuchInBin.StatusCode);
        Assert.Equal(10m, await factory.BinReservedAsync(stock.OtherBin, stock.ItemA));
        Assert.Equal(5m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Store_RefusesWhatTheAvailableStockDoesNotCover()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 480));
        using var second = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 21));
        using var withoutStock = await owner.PostAsJsonAsync(Root, Body(stock.ItemB, stock.Warehouse, 1));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal("inventory_reservation_insufficient_stock", (await second.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutStock.StatusCode);
        Assert.Equal(480m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Store_SkipsTheStockOfAQuarantinedLot()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.QuarantineLotAsync(stock.Lot);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 1));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Store_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { stock_item_id = Guid.NewGuid(), warehouse_id = Guid.NewGuid(), quantity = 0, source_type = new string('x', 101), source_id = Guid.NewGuid(), warehouse_bin_id = Guid.NewGuid(), lot_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync(Root, new { stock_item_id = "x", warehouse_id = 3, quantity = "many", source_type = 5, source_id = "y", warehouse_bin_id = "z", lot_id = "w", expires_at = "tomorrow" });

        foreach (var response in new[] { empty, invalid, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "quantity", "source_type", "source_id" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "quantity", "source_type", "warehouse_bin_id", "lot_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "warehouse_id", "quantity", "source_type", "source_id", "warehouse_bin_id", "lot_id", "expires_at" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Store_RefusesAnExpiryThatIsNotInTheFuture()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 1, new { expires_at = "2000-01-01T00:00:00Z" }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("expires_at", out _));
        Assert.Equal(0m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task List_FiltersByWarehouseItemAndStatus()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 50m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var forA = await StoreAsync(owner, stock.ItemA, stock.Warehouse, 10);
        var forB = await StoreAsync(owner, stock.ItemB, stock.Warehouse, 5);
        using var release = await owner.PostAsync($"{Root}/{forB}/release", content: null);
        Assert.Equal(HttpStatusCode.OK, release.StatusCode);

        using var all = await owner.GetAtAsync(Root);
        using var byItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemB}");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var elsewhere = await owner.GetAtAsync($"{Root}?warehouse_id={otherWarehouse}");
        using var active = await owner.GetAtAsync($"{Root}?status=active");
        using var released = await owner.GetAtAsync($"{Root}?status=released");
        using var paged = await owner.GetAtAsync($"{Root}?per_page=1");
        using var bad = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        Assert.Equal(new[] { forA, forB }.Order(), Ids(await all.ReadJsonAsync()).Order());
        Assert.Equal(new[] { forB }, Ids(await byItem.ReadJsonAsync()));
        Assert.Equal(2, Ids(await byWarehouse.ReadJsonAsync()).Length);
        Assert.Empty(Ids(await elsewhere.ReadJsonAsync()));
        Assert.Equal(new[] { forA }, Ids(await active.ReadJsonAsync()));
        Assert.Equal(new[] { forB }, Ids(await released.ReadJsonAsync()));
        Assert.Single(Ids(await paged.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Release_GivesTheStockBack_AndIsIdempotent()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await StoreAsync(owner, stock.ItemA, stock.Warehouse, 70);
        Assert.Equal(70m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));

        using var first = await owner.PostAsync($"{Root}/{id}/release", content: null);
        var afterFirst = await factory.BinReservedAsync(stock.Bin, stock.ItemA);
        using var second = await owner.PostAsync($"{Root}/{id}/release", content: null);
        using var missing = await owner.PostAsync($"{Root}/{Guid.NewGuid()}/release", content: null);
        using var listed = await owner.GetAtAsync($"{Root}?status=released");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await first.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(0m, afterFirst);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(0m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(new[] { id }, Ids(await listed.ReadJsonAsync()));
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Reserve");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await StoreAsync(owner, stock.ItemA, stock.Warehouse, 1);

        using var read = await reader.GetAtAsync(Root);
        using var write = await reader.PostAsJsonAsync(Root, Body(stock.ItemA, stock.Warehouse, 1));
        using var release = await reader.PostAsync($"{Root}/{id}/release", content: null);
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var releaseByStranger = await stranger.PostAsync($"{Root}/{id}/release", content: null);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Empty(Ids(await listByStranger.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, releaseByStranger.StatusCode);
    }

    private static string[] Ids(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!)];

    private static Dictionary<string, object?> Body(Guid item, Guid warehouse, decimal quantity, object? extra = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["stock_item_id"] = item,
            ["warehouse_id"] = warehouse,
            ["quantity"] = quantity,
            ["source_type"] = "sales_orders",
            ["source_id"] = Guid.NewGuid(),
        };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        return body;
    }

    private static async Task<string> StoreAsync(HttpClient client, Guid item, Guid warehouse, decimal quantity)
    {
        using var response = await client.PostAsJsonAsync(Root, Body(item, warehouse, quantity));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }
}
