// <copyright file="InventoryStockAsOfTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryStockAsOfTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/quants/as-of";

    [Fact]
    public async Task AsOf_UndoesEveryLaterMovement()
    {
        var world = await factory.SeedInventoryWorldAsync("AsOf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var now = DateTime.UtcNow;
        _ = await factory.AddQuantAsync(world.Tenant, stock.Bin, stock.ItemB, 375m);
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 100m);
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (stock.Bin, stock.OtherBin), 100m, now.AddHours(-1));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (stock.Bin, null), 30m, now.AddMinutes(-30));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (null, stock.Bin), 5m, now.AddMinutes(-10));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var beforeAll = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&stock_item_id={stock.ItemB}&at={At(now.AddHours(-2))}");
        using var midway = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&stock_item_id={stock.ItemB}&at={At(now.AddMinutes(-45))}");
        using var today = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&stock_item_id={stock.ItemB}&at={At(now)}");

        Assert.Equal(HttpStatusCode.OK, beforeAll.StatusCode);
        Assert.Equal<(Guid, decimal)>([(stock.Bin, 500m), (stock.OtherBin, 0m)], Rows(await beforeAll.ReadJsonAsync()));
        Assert.Equal<(Guid, decimal)>([(stock.Bin, 400m), (stock.OtherBin, 100m)], Rows(await midway.ReadJsonAsync()));
        Assert.Equal<(Guid, decimal)>([(stock.Bin, 375m), (stock.OtherBin, 100m)], Rows(await today.ReadJsonAsync()));
    }

    [Fact]
    public async Task AsOf_ListsTheStockOfEveryItem_WithItsLot_WhenNoItemIsGiven()
    {
        var world = await factory.SeedInventoryWorldAsync("AsOf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var elsewhere = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&at={At(DateTime.UtcNow)}");
        using var other = await owner.GetAtAsync($"{Root}?warehouse_id={elsewhere.Warehouse}&at={At(DateTime.UtcNow)}");

        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var row = Assert.Single(rows);
        Assert.Equal(stock.Bin.ToString(), row.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(stock.ItemA.ToString(), row.GetProperty("stock_item_id").GetString());
        Assert.Equal(stock.Lot.ToString(), row.GetProperty("lot_id").GetString());
        Assert.Equal(500m, row.GetProperty("quantity").GetDecimal());
        Assert.Equal(elsewhere.Bin.ToString(), Assert.Single((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("warehouse_bin_id").GetString());
    }

    [Fact]
    public async Task AsOf_ValidatesTheQuery()
    {
        var world = await factory.SeedInventoryWorldAsync("AsOf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.GetAtAsync(Root);
        using var future = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&at={At(DateTime.UtcNow.AddDays(2))}");
        using var malformed = await owner.GetAtAsync($"{Root}?warehouse_id=nope&at=yesterday&stock_item_id=nope");

        foreach (var response in new[] { empty, future, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("warehouse_id", out _));
        Assert.True(emptyErrors.TryGetProperty("at", out _));
        Assert.True((await future.ReadJsonAsync()).GetProperty("errors").TryGetProperty("at", out _));
        var malformedErrors = (await malformed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "at", "stock_item_id" })
        {
            Assert.True(malformedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task AsOf_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("AsOf");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var path = $"{Root}?warehouse_id={stock.Warehouse}&at={At(DateTime.UtcNow)}";

        using var read = await reader.GetAtAsync(path);
        using var byDenied = await denied.GetAtAsync(path);
        using var byStranger = await stranger.GetAtAsync(path);
        using var unknown = await reader.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}&at={At(DateTime.UtcNow)}");

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static (Guid Bin, decimal Quantity)[] Rows(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => (Guid.Parse(r.GetProperty("warehouse_bin_id").GetString()!), r.GetProperty("quantity").GetDecimal()))];

    private static string At(DateTime moment) => Uri.EscapeDataString(moment.ToString("O", System.Globalization.CultureInfo.InvariantCulture));
}
