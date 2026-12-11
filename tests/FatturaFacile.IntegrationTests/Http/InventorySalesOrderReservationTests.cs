// <copyright file="InventorySalesOrderReservationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventorySalesOrderReservationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root;

    [Fact]
    public async Task Reserve_CoversEveryStockedLine_AndHoldsTheStock()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        var (order, lines) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 12m), (null, 3m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse, expires_at = "2099-01-01T00:00:00Z" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("reserved", 1, 0), (data.GetProperty("status").GetString(), data.GetProperty("reserved_lines").GetInt32(), data.GetProperty("short_lines").GetInt32()));
        Assert.Equal("0.0000", data.GetProperty("short_quantity").GetString());
        Assert.Equal(order.ToString(), data.GetProperty("sales_order_id").GetString());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal(1, data.GetProperty("attempts").GetInt32());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("processed_at").ValueKind);
        var runLines = data.GetProperty("lines");
        Assert.Equal(2, runLines.GetArrayLength());
        Assert.Equal(12m, runLines[0].GetProperty("reserved").GetDecimal());
        Assert.Equal(stock.ItemA.ToString(), runLines[0].GetProperty("stock_item_id").GetString());
        Assert.Equal(JsonValueKind.Null, runLines[1].GetProperty("stock_item_id").ValueKind);
        Assert.Equal(12m, await factory.LineReservedAsync(lines[0]));
        Assert.Equal(12m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Reserve_TakesWhatIsAvailable_AndReportsTheShortage()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var productA = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        var productB = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, productA);
        await factory.LinkItemToProductAsync(stock.ItemB, productB);
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 4m);
        var (order, lines) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (productA, 500m), (productB, 10m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("partial", 1, 1), (data.GetProperty("status").GetString(), data.GetProperty("reserved_lines").GetInt32(), data.GetProperty("short_lines").GetInt32()));
        Assert.Equal("6.0000", data.GetProperty("short_quantity").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("failure_reason").ValueKind);
        Assert.Equal(500m, await factory.LineReservedAsync(lines[0]));
        Assert.Equal(4m, await factory.LineReservedAsync(lines[1]));
    }

    [Fact]
    public async Task Reserve_FailsWhenNothingCanBeReserved()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemB, product);
        var (stocked, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 5m));
        var (unstocked, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (null, 5m));
        var (empty, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var noStock = await owner.PostAsJsonAsync($"{Root}/sales-orders/{stocked}/reserve", new { warehouse_id = stock.Warehouse });
        using var noProducts = await owner.PostAsJsonAsync($"{Root}/sales-orders/{unstocked}/reserve", new { warehouse_id = stock.Warehouse });
        using var noLines = await owner.PostAsJsonAsync($"{Root}/sales-orders/{empty}/reserve", new { warehouse_id = stock.Warehouse });

        var shortData = (await noStock.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("failed", 1), (shortData.GetProperty("status").GetString(), shortData.GetProperty("short_lines").GetInt32()));
        Assert.Equal("No stock is available to reserve.", shortData.GetProperty("failure_reason").GetString());
        foreach (var response in new[] { noProducts, noLines })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal("failed", data.GetProperty("status").GetString());
            Assert.Equal("The order has no lines of stocked products.", data.GetProperty("failure_reason").GetString());
        }
    }

    [Fact]
    public async Task Reserve_AgainReservesOnlyWhatIsStillMissing()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemB, product);
        var (order, lines) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 10m));
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemB, 6m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });
        _ = await factory.AddQuantAsync(world.Tenant, stock.Bin, stock.ItemB, 10m);
        using var second = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });
        using var third = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });

        Assert.Equal("partial", (await first.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("reserved", (await second.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var again = (await third.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("reserved", again.GetProperty("status").GetString());
        Assert.Equal(10m, await factory.LineReservedAsync(lines[0]));
        Assert.Equal(6m, await factory.BinReservedAsync(stock.OtherBin, stock.ItemB));
        Assert.Equal(4m, await factory.BinReservedAsync(stock.Bin, stock.ItemB));
    }

    [Fact]
    public async Task Reserve_ValidatesTheBody_AndFindsTheOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var (order, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { });
        using var unknownWarehouse = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = "x", expires_at = "soon" });
        using var past = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse, expires_at = "2000-01-01T00:00:00Z" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/sales-orders/{Guid.NewGuid()}/reserve", new { warehouse_id = stock.Warehouse });

        foreach (var response in new[] { empty, unknownWarehouse, typed, past })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warehouse_id", out _));
        Assert.True((await unknownWarehouse.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warehouse_id", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typedErrors.TryGetProperty("warehouse_id", out _));
        Assert.True(typedErrors.TryGetProperty("expires_at", out _));
        Assert.True((await past.ReadJsonAsync()).GetProperty("errors").TryGetProperty("expires_at", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ReleaseReservations_GivesEverythingBack()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        var (order, lines) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 8m), (product, 2m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reserved = await owner.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });
        Assert.Equal(HttpStatusCode.OK, reserved.StatusCode);
        Assert.Equal(10m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));

        using var released = await owner.PostAsync($"{Root}/sales-orders/{order}/release-reservations", content: null);
        using var again = await owner.PostAsync($"{Root}/sales-orders/{order}/release-reservations", content: null);
        using var missing = await owner.PostAsync($"{Root}/sales-orders/{Guid.NewGuid()}/release-reservations", content: null);

        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(2, (await released.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetInt32());
        Assert.Equal(0, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0m, await factory.BinReservedAsync(stock.Bin, stock.ItemA));
        Assert.Equal(0m, await factory.LineReservedAsync(lines[0]));
        Assert.Equal(0m, await factory.LineReservedAsync(lines[1]));
    }

    [Fact]
    public async Task AutoReservations_ListTheRuns_WithFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "P-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        var (covered, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (product, 1m));
        var (failing, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer, (null, 1m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var ok = await owner.PostAsJsonAsync($"{Root}/sales-orders/{covered}/reserve", new { warehouse_id = stock.Warehouse });
        using var fail = await owner.PostAsJsonAsync($"{Root}/sales-orders/{failing}/reserve", new { warehouse_id = otherWarehouse });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.OK, fail.StatusCode);

        using var all = await owner.GetAtAsync($"{Root}/sales-order-auto-reservations");
        using var byWarehouse = await owner.GetAtAsync($"{Root}/sales-order-auto-reservations?warehouse_id={otherWarehouse}");
        using var byStatus = await owner.GetAtAsync($"{Root}/sales-order-auto-reservations?status=reserved");
        using var none = await owner.GetAtAsync($"{Root}/sales-order-auto-reservations?warehouse_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}/sales-order-auto-reservations?warehouse_id=nope");

        Assert.Equal(2, Orders(await all.ReadJsonAsync()).Length);
        Assert.Equal(new[] { failing.ToString() }, Orders(await byWarehouse.ReadJsonAsync()));
        Assert.Equal(new[] { covered.ToString() }, Orders(await byStatus.ReadJsonAsync()));
        Assert.Empty(Orders(await none.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Outbound");
        var other = await factory.SeedInventoryWorldAsync("OtherOutbound");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var (order, _) = await factory.AddOrderWithLinesAsync(world.Tenant, customer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var list = await reader.GetAtAsync($"{Root}/sales-order-auto-reservations");
        using var reserve = await reader.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });
        using var release = await reader.PostAsync($"{Root}/sales-orders/{order}/release-reservations", content: null);
        using var listByDenied = await denied.GetAtAsync($"{Root}/sales-order-auto-reservations");
        using var reserveByStranger = await stranger.PostAsJsonAsync($"{Root}/sales-orders/{order}/reserve", new { warehouse_id = stock.Warehouse });
        using var releaseByStranger = await stranger.PostAsync($"{Root}/sales-orders/{order}/release-reservations", content: null);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reserve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.NotEqual(HttpStatusCode.OK, reserveByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, releaseByStranger.StatusCode);
    }

    private static string[] Orders(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("sales_order_id").GetString()!)];
}
