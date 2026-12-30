// <copyright file="InventoryPackingShipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPackingShipTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Lists = InventoryPackShipSupport.PickLists;
    private const string Packing = InventoryPackShipSupport.PackingLists;
    private const string Waves = InventoryWaveSupport.Root;

    [Fact]
    public async Task Ship_StagesTheWavePicks_PacksThem_IssuesTheNote_AndCompletesTheWaveWithTheLastList()
    {
        var s = await SeedAsync("ShipWave");
        var (orderOne, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 12m));
        var (orderTwo, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 30m));
        await factory.ConfirmOrderAsync(orderOne);
        await factory.ConfirmOrderAsync(orderTwo);
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        using var released = await client.PostAsJsonAsync(Waves, new { warehouse_id = s.Warehouse, staging_bin_id = s.Staging, sales_order_ids = new[] { orderOne, orderTwo } });
        Assert.Equal(HttpStatusCode.Created, released.StatusCode);
        var wave = await released.DataAsync();
        var waveId = wave.GetProperty("id").GetString();

        var listIds = await client.PickWaveAsync(wave);

        Assert.Equal(42m, await factory.BinOnHandAsync(s.Staging, s.ItemA));
        using var shippedEarly = await client.PostAsJsonAsync($"{Lists}/{Guid.NewGuid()}/ship", new { });
        Assert.Equal(HttpStatusCode.NotFound, shippedEarly.StatusCode);

        using var packed = await client.PostAsJsonAsync($"{Lists}/{listIds[0]}/packing-list", new { });
        Assert.Equal(HttpStatusCode.Created, packed.StatusCode);
        var packing = await packed.DataAsync();
        Assert.StartsWith("PACK-", packing.GetProperty("packing_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, packing.GetProperty("total_packages").GetInt32());
        var box = Assert.Single(packing.GetProperty("packages").EnumerateArray());
        Assert.Equal("box", box.GetProperty("package_type").GetString());
        Assert.Equal(12m, box.GetProperty("net_weight_kg").GetDecimal());
        Assert.Equal(12m, packing.GetProperty("gross_weight_kg").GetDecimal());
        Assert.Equal(0.12m, packing.GetProperty("total_volume_m3").GetDecimal());
        using var packedAgain = await client.PostAsJsonAsync($"{Lists}/{listIds[0]}/packing-list", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, packedAgain.StatusCode);

        using var shipped = await client.PostAsJsonAsync($"{Lists}/{listIds[0]}/ship", new { });
        Assert.Equal(HttpStatusCode.Created, shipped.StatusCode);
        var result = await shipped.DataAsync();
        Assert.Equal("shipped", result.GetProperty("status").GetString());
        Assert.Equal(orderOne.ToString(), result.GetProperty("sales_order_id").GetString());
        Assert.StartsWith("DDT-", result.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        var line = Assert.Single(result.GetProperty("lines").EnumerateArray());
        Assert.Equal(12m, line.GetProperty("quantity").GetDecimal());
        var noteId = Guid.Parse(result.GetProperty("delivery_note_id").GetString()!);
        Assert.Equal(30m, await factory.BinOnHandAsync(s.Staging, s.ItemA));
        var (_, notePackages, noteGross, noteNet) = await factory.NoteOfAsync(noteId);
        Assert.Equal((1, 12m, 12m), (notePackages, noteGross, noteNet));

        using var shown = await client.GetAtAsync($"{Packing}/{packing.GetProperty("id").GetString()}");
        Assert.Equal(noteId.ToString(), (await shown.DataAsync()).GetProperty("delivery_note_id").GetString());
        using var shippedAgain = await client.PostAsJsonAsync($"{Lists}/{listIds[0]}/ship", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shippedAgain.StatusCode);
        using var midWave = await client.GetAtAsync($"{Waves}/{waveId}");
        Assert.Equal("released", (await midWave.DataAsync()).GetProperty("status").GetString());

        using var shippedLast = await client.PostAsJsonAsync($"{Lists}/{listIds[1]}/ship", new { });
        Assert.Equal(HttpStatusCode.Created, shippedLast.StatusCode);
        Assert.Equal(0m, await factory.BinOnHandAsync(s.Staging, s.ItemA));
        using var finished = await client.GetAtAsync($"{Waves}/{waveId}");
        Assert.Equal("completed", (await finished.DataAsync()).GetProperty("status").GetString());
        using var cancelDone = await client.PostAsJsonAsync($"{Waves}/{waveId}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelDone.StatusCode);
    }

    [Fact]
    public async Task Ship_RefusesAListThatIsNotDone_NotOfAnOrder_OrWhosePicksWereNotStaged()
    {
        var s = await SeedAsync("ShipRefuse");
        var (order, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 5m));
        await factory.ConfirmOrderAsync(order);
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        using var open = await client.PostAsJsonAsync(Lists, new { warehouse_id = s.Warehouse, origin_document_type = "sales_orders", origin_document_id = order, items = new[] { new { stock_item_id = s.ItemA, quantity = 5 } } });
        var openId = (await open.DataAsync()).GetProperty("id").GetString();
        var anonymous = await client.PickedListAsync(s.Warehouse, s.ItemA, 2m, Guid.NewGuid(), s.Staging);
        var taken = await client.PickedListAsync(s.Warehouse, s.ItemA, 3m, order, stagingBinId: null);

        using var notDone = await client.PostAsJsonAsync($"{Lists}/{openId}/ship", new { });
        using var notStaged = await client.PostAsJsonAsync($"{Lists}/{taken}/ship", new { });
        using var unknownOrder = await client.PostAsJsonAsync($"{Lists}/{anonymous}/ship", new { });

        Assert.Equal("inventory_shipment_not_shippable", (await notDone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_shipment_picks_not_staged", (await notStaged.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownOrder.StatusCode);
    }

    [Fact]
    public async Task Ship_RefusesMoreThanTheOrderHasOpen_AndAListWithoutAnOrigin()
    {
        var s = await SeedAsync("ShipMore");
        var (order, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 2m));
        await factory.ConfirmOrderAsync(order);
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        var bigger = await client.PickedListAsync(s.Warehouse, s.ItemA, 6m, order, s.Staging);
        using var plain = await client.PostAsJsonAsync(Lists, new { warehouse_id = s.Warehouse, items = new[] { new { stock_item_id = s.ItemA, quantity = 1 } } });
        var plainList = await plain.DataAsync();
        using var plainPick = await client.PostAsJsonAsync($"{Lists}/{plainList.GetProperty("id").GetString()}/lines/{plainList.GetProperty("lines")[0].GetProperty("id").GetString()}/confirm", new { quantity = 1, destination_bin_id = s.Staging });

        using var tooMuch = await client.PostAsJsonAsync($"{Lists}/{bigger}/ship", new { });
        using var noOrigin = await client.PostAsJsonAsync($"{Lists}/{plainList.GetProperty("id").GetString()}/ship", new { });

        Assert.Equal(HttpStatusCode.OK, plainPick.StatusCode);
        Assert.Equal("inventory_shipment_more_than_ordered", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_shipment_not_sales_order", (await noOrigin.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Pack_FollowsTheItemMaster_AndAsksForEveryPickedUnitWhenTheRequestDescribesThePackages()
    {
        var s = await SeedAsync("PackMaster");
        await factory.SetPackagingAsync(s.ItemA, unitsPerCarton: 10, cartonsPerPallet: 2, cartonTare: 0.5m, palletTare: 20m);
        var (order, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 25m));
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        var byMaster = await client.PickedListAsync(s.Warehouse, s.ItemA, 25m, order, s.Staging);
        var instructed = await client.PickedListAsync(s.Warehouse, s.ItemA, 8m, order, s.Staging);
        var notes = await factory.AddDeliveryNoteAsync(s.Tenant, s.Customer, "DDT-PACK-1", s.Product);

        using var master = await client.PostAsJsonAsync($"{Lists}/{byMaster}/packing-list", new { delivery_note_id = notes });
        Assert.Equal(HttpStatusCode.Created, master.StatusCode);
        var packing = await master.DataAsync();
        Assert.Equal((2, 3, 2), (packing.GetProperty("total_packages").GetInt32(), packing.GetProperty("cartons_count").GetInt32(), packing.GetProperty("pallets_count").GetInt32()));
        Assert.Equal(25m, packing.GetProperty("net_weight_kg").GetDecimal());
        Assert.Equal(66.5m, packing.GetProperty("gross_weight_kg").GetDecimal());
        Assert.Equal(0.25m, packing.GetProperty("total_volume_m3").GetDecimal());
        Assert.Equal(5, packing.GetProperty("packages").GetArrayLength());
        Assert.Contains(packing.GetProperty("packages").EnumerateArray(), p => p.GetProperty("parent_package_id").ValueKind == System.Text.Json.JsonValueKind.String);
        Assert.Equal(notes.ToString(), packing.GetProperty("delivery_note_id").GetString());
        var (_, notePackages, noteGross, noteNet) = await factory.NoteOfAsync(notes);
        Assert.Equal((2, 66.5m, 25m), (notePackages, noteGross, noteNet));

        using var tooMuch = await client.PostAsJsonAsync($"{Lists}/{instructed}/packing-list", new { packages = new[] { new { package_type = "carton", items = new[] { new { stock_item_id = s.ItemA, lot_id = s.ItemALot, quantity = 9 } } } } });
        using var leftOver = await client.PostAsJsonAsync($"{Lists}/{instructed}/packing-list", new { packages = new[] { new { package_type = "carton", tare_weight_kg = 0.3, items = new[] { new { stock_item_id = s.ItemA, lot_id = s.ItemALot, quantity = 5 } } } } });
        using var foreign = await client.PostAsJsonAsync($"{Lists}/{instructed}/packing-list", new { packages = new[] { new { package_type = "box", items = new[] { new { stock_item_id = s.ItemB, quantity = 1 } } } } });
        Assert.Equal("inventory_packing_package_too_much", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_packing_goods_unpacked", (await leftOver.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_packing_package_too_much", (await foreign.ReadJsonAsync()).GetProperty("code").GetString());

        using var mixed = await client.PostAsJsonAsync($"{Lists}/{instructed}/packing-list", new { packages = new object[] { new { package_type = "carton", tare_weight_kg = 0.3, items = new[] { new { stock_item_id = s.ItemA, lot_id = s.ItemALot, quantity = 5 } } }, new { package_type = "box", tare_weight_kg = 0.2, items = new[] { new { stock_item_id = s.ItemA, lot_id = s.ItemALot, quantity = 3 } } } } });
        Assert.Equal(HttpStatusCode.Created, mixed.StatusCode);
        var split = await mixed.DataAsync();
        Assert.Equal((2, 1, 0), (split.GetProperty("total_packages").GetInt32(), split.GetProperty("cartons_count").GetInt32(), split.GetProperty("pallets_count").GetInt32()));
        Assert.Equal(8.5m, split.GetProperty("gross_weight_kg").GetDecimal());
    }

    [Fact]
    public async Task Pack_RefusesInvalidBodies_ANothingPickedList_AndUnknownRecords()
    {
        var s = await SeedAsync("PackInvalid");
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        using var created = await client.PostAsJsonAsync(Lists, new { warehouse_id = s.Warehouse, items = new[] { new { stock_item_id = s.ItemA, quantity = 3 } } });
        var untouched = (await created.DataAsync()).GetProperty("id").GetString();

        using var nothing = await client.PostAsJsonAsync($"{Lists}/{untouched}/packing-list", new { });
        using var unknown = await client.PostAsJsonAsync($"{Lists}/{Guid.NewGuid()}/packing-list", new { });
        using var noBody = await client.PostAsync($"{Lists}/{untouched}/packing-list", null);
        using var empty = await client.PostAsJsonAsync($"{Lists}/{untouched}/packing-list", new { packages = Array.Empty<object>() });
        using var invalid = await client.PostAsJsonAsync($"{Lists}/{untouched}/packing-list", new { delivery_note_id = Guid.NewGuid(), packages = new object[] { new { package_type = "crate", tare_weight_kg = -1, items = Array.Empty<object>() }, new { items = new object[] { new { stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = 0 }, new { quantity = (int?)null } } } } });
        using var typed = await client.PostAsJsonAsync($"{Lists}/{untouched}/packing-list", new { delivery_note_id = 4, packages = new object[] { 5, new { package_type = 3, tare_weight_kg = "x", items = new object[] { 1, new { stock_item_id = "y", lot_id = 2, quantity = "z" } } } } });
        using var scalar = await client.PostAsJsonAsync($"{Lists}/{untouched}/packing-list", new { packages = "one" });

        Assert.Equal("inventory_packing_nothing_picked", (await nothing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("inventory_packing_nothing_picked", (await noBody.ReadJsonAsync()).GetProperty("code").GetString());
        (await empty.ReadJsonAsync()).AssertErrors("packages");
        (await invalid.ReadJsonAsync()).AssertErrors(
            "delivery_note_id",
            "packages.0.package_type",
            "packages.0.tare_weight_kg",
            "packages.0.items",
            "packages.1.package_type",
            "packages.1.items.0.stock_item_id",
            "packages.1.items.0.lot_id",
            "packages.1.items.0.quantity",
            "packages.1.items.1.stock_item_id",
            "packages.1.items.1.quantity");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, scalar.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsThePackingList_AndRefusesAnUnknownOne()
    {
        var s = await SeedAsync("PackShow");
        var (order, _) = await factory.AddOrderWithLinesAsync(s.Tenant, s.Customer, (s.Product, 4m));
        using var client = await factory.CreateBearerClientAsync(s.Owner);
        var picked = await client.PickedListAsync(s.Warehouse, s.ItemA, 4m, order, s.Staging);
        using var packed = await client.PostAsJsonAsync($"{Lists}/{picked}/packing-list", new { });
        var id = (await packed.DataAsync()).GetProperty("id").GetString();

        using var found = await client.GetAtAsync($"{Packing}/{id}");
        using var missing = await client.GetAtAsync($"{Packing}/{Guid.NewGuid()}");

        var data = await found.DataAsync();
        Assert.Equal(picked.ToString(), data.GetProperty("stock_pick_list_id").GetString());
        Assert.Equal(4m, data.GetProperty("packages")[0].GetProperty("items")[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsWriteAccessToPackAndShip()
    {
        var s = await SeedAsync("PackAccess");
        using var reader = await factory.CreateBearerClientAsync(s.Reader);
        using var denied = await factory.CreateBearerClientAsync(s.Denied);

        using var pack = await reader.PostAsJsonAsync($"{Lists}/{Guid.NewGuid()}/packing-list", new { });
        using var ship = await reader.PostAsJsonAsync($"{Lists}/{Guid.NewGuid()}/ship", new { });
        using var show = await denied.GetAtAsync($"{Packing}/{Guid.NewGuid()}");
        using var readShow = await reader.GetAtAsync($"{Packing}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, pack.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ship.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, readShow.StatusCode);
    }

    private async Task<WaveWorld> SeedAsync(string label)
    {
        var world = await factory.SeedInventoryWorldAsync(label);
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Ship Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "SP-" + Guid.NewGuid().ToString("N")[..6]);
        var emptyProduct = await factory.AddProductAsync(world.Tenant, "SE-" + Guid.NewGuid().ToString("N")[..6]);
        await factory.LinkItemToProductAsync(stock.ItemA, product);
        await factory.LinkItemToProductAsync(stock.ItemB, emptyProduct);
        var staging = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "staging");
        var shipping = await factory.AddTypedBinAsync(world.Tenant, stock.Bin, "shipping");
        return new WaveWorld(world.Tenant, world.OwnerEmail, world.ReaderEmail, world.DeniedEmail, stock.Warehouse, stock.Bin, staging, shipping, customer, product, emptyProduct) { ItemA = stock.ItemA, ItemALot = stock.Lot, ItemB = stock.ItemB };
    }
}
