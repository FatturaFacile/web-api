// <copyright file="InventoryWaveTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryWaveTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryWaveSupport.Root;

    [Fact]
    public async Task Release_BuildsOnePickListPerOrder_AndTheWaveCanBeShownListedAndCancelled()
    {
        var s = await SeedAsync("WvRelease");
        var (orderOne, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 12m), (null, 3m));
        var (orderTwo, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 30m));
        var (unstocked, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (null, 5m));
        using var client = await factory.CreateBearerClientAsync(s.Owner);

        using var released = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Staging, sales_order_ids = new[] { orderOne, orderTwo, unstocked }, notes = "Morning wave" });

        Assert.Equal(HttpStatusCode.Created, released.StatusCode);
        var wave = await released.DataAsync();
        Assert.Equal(("released", 2), (wave.GetProperty("status").GetString(), wave.GetProperty("pick_lists").GetArrayLength()));
        Assert.StartsWith("WAVE-", wave.GetProperty("wave_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(0, wave.GetProperty("shortages").GetArrayLength());
        Assert.Equal(1, wave.GetProperty("pick_lists")[0].GetProperty("lines").GetArrayLength());
        var id = wave.GetProperty("id").GetString();

        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");
        using var list = await client.GetAtAsync(Root);
        using var byWarehouse = await client.GetAtAsync($"{Root}?warehouse_id={s.Warehouse}&status=released");
        using var none = await client.GetAtAsync($"{Root}?status=cancelled");
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");
        using var invalid = await client.GetAtAsync($"{Root}?warehouse_id=x&status=lost");
        Assert.Equal(2, (await show.DataAsync()).GetProperty("pick_lists").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var summary = (await list.DataAsync())[0].GetProperty("pick_lists");
        Assert.Equal(2, summary.GetArrayLength());
        Assert.StartsWith("PICK-", summary[0].GetProperty("pick_list_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, (await byWarehouse.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "status");

        using var again = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Staging, sales_order_ids = new[] { orderOne } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);

        var waveId = Guid.Parse(id!);
        using var cancelled = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var cancelledAgain = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var cancelUnknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/cancel", new { });
        Assert.Equal("cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(2, await factory.WaveListsAsync(waveId, "cancelled"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancelUnknown.StatusCode);
    }

    [Fact]
    public async Task Release_ListsWhatTheWarehouseCannotCover_AndRefusesAWaveWithNothingToPick()
    {
        var s = await SeedAsync("WvShort");
        var (big, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 600m));
        var (empty, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.EmptyProduct, 4m));
        using var client = await factory.CreateBearerClientAsync(s.Owner);

        using var partial = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Shipping, sales_order_ids = new[] { big, empty } });
        using var nothing = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Staging, sales_order_ids = new[] { empty } });

        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        var wave = await partial.DataAsync();
        var shortages = wave.GetProperty("shortages").EnumerateArray().ToList();
        Assert.Equal(2, shortages.Count);
        Assert.Contains(shortages, x => string.Equals(x.GetProperty("sales_order_id").GetString(), big.ToString(), StringComparison.Ordinal));
        Assert.Contains(shortages, x => string.Equals(x.GetProperty("sales_order_id").GetString(), empty.ToString(), StringComparison.Ordinal));
        Assert.Equal(1, wave.GetProperty("pick_lists").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
    }

    [Fact]
    public async Task Release_RefusesInvalidBodies_AndABinThatCannotStage()
    {
        var s = await SeedAsync("WvInvalid");
        var (order, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 1m));
        var other = await factory.AddPlainWarehouseAsync(s.Tenant, "OTHER-" + Guid.NewGuid().ToString("N")[..5]);
        using var client = await factory.CreateBearerClientAsync(s.Owner);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), staging_bin_id = Guid.NewGuid(), sales_order_ids = new[] { "x", order.ToString(), order.ToString(), Guid.NewGuid().ToString() }, notes = new string('n', 2001) });
        using var typed = await client.PostAsJsonAsync(Root, new { warehouse_id = 1, sales_order_ids = "one" });
        using var tooMany = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Staging, sales_order_ids = Enumerable.Range(0, 201).Select(_ => Guid.NewGuid()).ToArray() });
        using var storage = await client.PostAsJsonAsync(Root, new { warehouse_id = s.Warehouse, staging_bin_id = s.Storage, sales_order_ids = new[] { order } });
        using var elsewhere = await client.PostAsJsonAsync(Root, new { warehouse_id = other, staging_bin_id = s.Staging, sales_order_ids = new[] { order } });

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "staging_bin_id", "sales_order_ids");
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "staging_bin_id", "sales_order_ids.0", "sales_order_ids.2", "sales_order_ids.3", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await tooMany.ReadJsonAsync()).AssertErrors("sales_order_ids");
        (await storage.ReadJsonAsync()).AssertErrors("staging_bin_id");
        (await elsewhere.ReadJsonAsync()).AssertErrors("staging_bin_id");
    }

    [Fact]
    public async Task Access_NeedsTheModule_AndWriteAccessToRelease()
    {
        var s = await SeedAsync("WvAccess");
        using var reader = await factory.CreateBearerClientAsync(s.Reader);
        using var denied = await factory.CreateBearerClientAsync(s.Denied);

        using var list = await reader.GetAtAsync(Root);
        using var release = await reader.PostAsJsonAsync(Root, new { });
        using var cancel = await reader.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/cancel", new { });
        using var deniedList = await denied.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    private async Task<WaveWorld> SeedAsync(string label)
    {
        var world = await factory.SeedInventoryWorldAsync(label);
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Wave Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "WP-" + Guid.NewGuid().ToString("N")[..6]);
        var emptyProduct = await factory.AddProductAsync(world.Tenant, "WE-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        await factory.LinkItemToProductAsync(stock.ItemB, emptyProduct);
        var staging = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "staging");
        var shipping = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "shipping");
        return new WaveWorld(world.Tenant, world.OwnerEmail, world.ReaderEmail, world.DeniedEmail, stock.Warehouse, stock.Bin, staging, shipping, customer, product, emptyProduct);
    }
}
