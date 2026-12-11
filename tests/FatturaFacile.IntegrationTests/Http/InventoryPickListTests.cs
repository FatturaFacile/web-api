// <copyright file="InventoryPickListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPickListTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/pick-lists";

    [Fact]
    public async Task Generate_HoldsTheStock_AndReturnsTheStopsInWalkingOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 40 } } });
        using var lot = await owner.GetAtAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.StartsWith("PICK-", data.GetProperty("pick_list_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal(stock.Warehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.StartsWith("WH-", data.GetProperty("warehouse").GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("shortages").ValueKind);
        var line = data.GetProperty("lines")[0];
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal("pending", line.GetProperty("status").GetString());
        Assert.Equal(40m, line.GetProperty("quantity_to_pick").GetDecimal());
        Assert.Equal(0m, line.GetProperty("quantity_picked").GetDecimal());
        Assert.Equal(1, line.GetProperty("sequence_number").GetInt32());
        Assert.Equal("B1", line.GetProperty("bin").GetProperty("code").GetString());
        Assert.Equal("Item A", line.GetProperty("item").GetProperty("name").GetString());
        Assert.StartsWith("LOT-", line.GetProperty("lot").GetProperty("lot_number").GetString(), StringComparison.Ordinal);
        var quant = (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("quants")[0];
        Assert.Equal(40m, quant.GetProperty("quantity_reserved").GetDecimal());
    }

    [Fact]
    public async Task Generate_AssignsThePicker_AndRecordsTheOriginDocument()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var picker = Guid.NewGuid();
        var origin = Guid.NewGuid();

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, assigned_picker_user_id = picker, origin_document_type = "sales_orders", origin_document_id = origin, items = new[] { new { stock_item_id = stock.ItemA, quantity = 1, lot_id = stock.Lot } } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("assigned", data.GetProperty("status").GetString());
        Assert.Equal(picker.ToString(), data.GetProperty("assigned_picker_user_id").GetString());
        Assert.Equal("sales_orders", data.GetProperty("origin_document_type").GetString());
        Assert.Equal(origin.ToString(), data.GetProperty("origin_document_id").GetString());
    }

    [Fact]
    public async Task Generate_ListsWhatTheWarehouseCannotCover_AsShortages_AndNeverHoldsTheSameUnitsTwice()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 300 }, new { stock_item_id = stock.ItemA, quantity = 300 } } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var lines = data.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("quantity_to_pick").GetDecimal()).Order().ToList();
        Assert.Equal([200m, 300m], lines);
        var shortage = data.GetProperty("shortages")[0];
        Assert.Equal(stock.ItemA.ToString(), shortage.GetProperty("stock_item_id").GetString());
        Assert.Equal("300.0000", shortage.GetProperty("requested").GetString());
        Assert.Equal("100.0000", shortage.GetProperty("short").GetString());
    }

    [Fact]
    public async Task Generate_RefusesARequestNothingCanCover()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemB, quantity = 1 } } });
        using var wrongLot = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 1, lot_id = Guid.NewGuid() } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_pick_nothing_to_pick", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongLot.StatusCode);
    }

    [Fact]
    public async Task Generate_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var blank = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { quantity = 0.00001 } }, origin_document_type = new string('x', 300) });
        using var unknown = await owner.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), items = new[] { new { stock_item_id = Guid.NewGuid(), quantity = 1, lot_id = Guid.NewGuid(), reservation_id = Guid.NewGuid() } } });
        using var noQuantity = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA } } });
        using var typed = await owner.PostAsJsonAsync(Root, new { warehouse_id = "nope", items = "many" });
        using var emptyItems = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = Array.Empty<object>() });

        foreach (var response in new[] { empty, blank, unknown, noQuantity, typed, emptyItems })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("warehouse_id", out _));
        Assert.True(emptyErrors.TryGetProperty("items", out _));
        var blankErrors = (await blank.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "origin_document_type", "items.0.stock_item_id", "items.0.quantity" })
        {
            Assert.True(blankErrors.TryGetProperty(field, out _), field);
        }

        var unknownErrors = (await unknown.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warehouse_id", "items.0.stock_item_id", "items.0.lot_id", "items.0.reservation_id" })
        {
            Assert.True(unknownErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await noQuantity.ReadJsonAsync()).GetProperty("errors").TryGetProperty("items.0.quantity", out _));
        Assert.True((await emptyItems.ReadJsonAsync()).GetProperty("errors").TryGetProperty("items", out _));
    }

    [Fact]
    public async Task List_ShowsNewestFirst_FiltersAndPages()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await GenerateAsync(owner, stock, 10);
        var second = await GenerateAsync(owner, stock, 20);
        using var cancelled = await owner.PostAsJsonAsync($"{Root}/{second.GetProperty("id").GetString()}/cancel", new { });
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);

        using var all = await owner.GetAtAsync(Root);
        using var drafts = await owner.GetAtAsync($"{Root}?status=draft");
        using var gone = await owner.GetAtAsync($"{Root}?status=cancelled");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}&per_page=1");
        using var otherWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var badWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        Assert.Equal(second.GetProperty("id").GetString(), rows[0].GetProperty("id").GetString());
        Assert.Equal(1, rows[0].GetProperty("lines").GetArrayLength());
        Assert.Equal(1, (await drafts.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await gone.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWarehouse.StatusCode);
    }

    [Fact]
    public async Task NextStop_GuidesThePickerToThePendingStop_UntilTheListIsDone()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 20);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();

        using var pending = await owner.GetAtAsync($"{Root}/{id}/next-stop");
        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 20, destination_bin_id = stock.OtherBin });
        using var done = await owner.GetAtAsync($"{Root}/{id}/next-stop");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/next-stop");

        var next = (await pending.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, next.GetProperty("remaining_stops").GetInt32());
        var line = next.GetProperty("line");
        Assert.Equal(lineId, line.GetProperty("id").GetString());
        Assert.Equal("B1", line.GetProperty("bin_code").GetString());
        Assert.StartsWith("BIN-", line.GetProperty("bin_barcode").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("SKU-A-", line.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal("Item A", line.GetProperty("item_name").GetString());
        Assert.StartsWith("LOT-", line.GetProperty("lot_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("20.0000", line.GetProperty("quantity_to_pick").GetString());
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var finished = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, finished.GetProperty("remaining_stops").GetInt32());
        Assert.Equal(JsonValueKind.Null, finished.GetProperty("line").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Confirm_MovesThePickedStockToTheDestinationBin_AndCompletesTheList()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 40);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();

        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 40, destination_bin_id = stock.OtherBin });
        using var shown = await owner.GetAtAsync($"{Root}/{id}");
        using var lot = await owner.GetAtAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}");
        using var movements = await owner.GetAtAsync($"{InventoryTestSupport.Root}/movements?movement_type=PICK");
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 1 });

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var line = (await confirmed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("picked", line.GetProperty("status").GetString());
        Assert.Equal(40m, line.GetProperty("quantity_picked").GetDecimal());
        Assert.Equal(stock.OtherBin.ToString(), line.GetProperty("destination_bin_id").GetString());
        Assert.Equal(JsonValueKind.String, line.GetProperty("picked_at").ValueKind);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("completed_at").ValueKind);
        var quants = (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("quants").EnumerateArray().ToDictionary(q => q.GetProperty("warehouse_bin_id").GetString()!, q => (OnHand: q.GetProperty("quantity_on_hand").GetDecimal(), Reserved: q.GetProperty("quantity_reserved").GetDecimal()));
        Assert.Equal((460m, 0m), quants[stock.Bin.ToString()]);
        Assert.Equal((40m, 0m), quants[stock.OtherBin.ToString()]);
        var moved = (await movements.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, moved.GetArrayLength());
        Assert.Equal(stock.OtherBin.ToString(), moved[0].GetProperty("destination_bin_id").GetString());
        Assert.Equal(stock.Bin.ToString(), moved[0].GetProperty("source_bin_id").GetString());
        Assert.Equal(40m, moved[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("inventory_pick_line_closed", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Confirm_AShortPickWithoutADestination_TakesTheStockOut_AndFreesTheDifference()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 20);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();

        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 5 });
        using var lot = await owner.GetAtAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}");
        using var movements = await owner.GetAtAsync($"{InventoryTestSupport.Root}/movements?movement_type=PICK");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var line = (await confirmed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("shorted", line.GetProperty("status").GetString());
        Assert.Equal(5m, line.GetProperty("quantity_picked").GetDecimal());
        Assert.Equal(JsonValueKind.Null, line.GetProperty("destination_bin_id").ValueKind);
        var quant = (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("quants")[0];
        Assert.Equal(495m, quant.GetProperty("quantity_on_hand").GetDecimal());
        Assert.Equal(0m, quant.GetProperty("quantity_reserved").GetDecimal());
        var taken = (await movements.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(JsonValueKind.Null, taken.GetProperty("destination_bin_id").ValueKind);
        Assert.Equal(-5m, taken.GetProperty("signed_quantity").GetDecimal());
    }

    [Fact]
    public async Task Confirm_ZeroPicked_JustFreesTheHold()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 20);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();

        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 0, destination_bin_id = stock.OtherBin });
        using var lot = await owner.GetAtAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var line = (await confirmed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("shorted", line.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, line.GetProperty("destination_bin_id").ValueKind);
        var quant = (await lot.ReadJsonAsync()).GetProperty("data").GetProperty("quants")[0];
        Assert.Equal(500m, quant.GetProperty("quantity_on_hand").GetDecimal());
        Assert.Equal(0m, quant.GetProperty("quantity_reserved").GetDecimal());
    }

    [Fact]
    public async Task Confirm_KeepsTheListPickingWhileAStopIsPending()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var generated = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 300 }, new { stock_item_id = stock.ItemA, quantity = 100 } } });
        var list = (await generated.ReadJsonAsync()).GetProperty("data");
        var id = list.GetProperty("id").GetString();
        var first = list.GetProperty("lines")[0].GetProperty("id").GetString();
        var quantity = list.GetProperty("lines")[0].GetProperty("quantity_to_pick").GetDecimal();

        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{first}/confirm", new { quantity });
        using var shown = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal("picking", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Confirm_ValidatesTheQuantityAndTheDestination_AndFindsOnlyTheLinesOfTheList()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 20);
        var other = await GenerateAsync(owner, stock, 10);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();
        var foreignLine = other.GetProperty("lines")[0].GetProperty("id").GetString();

        using var missing = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { });
        using var negative = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = -1 });
        using var unknownBin = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 1, destination_bin_id = Guid.NewGuid() });
        using var tooMuch = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 21 });
        using var otherList = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{foreignLine}/confirm", new { quantity = 1 });
        using var unknownLine = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{Guid.NewGuid()}/confirm", new { quantity = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("quantity", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.True((await negative.ReadJsonAsync()).GetProperty("errors").TryGetProperty("quantity", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownBin.StatusCode);
        Assert.True((await unknownBin.ReadJsonAsync()).GetProperty("errors").TryGetProperty("destination_bin_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal("inventory_pick_quantity_exceeded", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, otherList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLine.StatusCode);
    }

    [Fact]
    public async Task Confirm_RefusesALotThatWasBlockedAfterTheListWasGenerated()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 20);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();
        using var blocked = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/lots/{stock.Lot}/block", new { reason = "Contaminated" });
        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);

        using var refused = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 20 });
        using var nothing = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("inventory_pick_lot_restricted", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal("inventory_pick_nothing_to_pick", (await nothing.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Cancel_FreesTheHeldStock_AndRefusesAClosedList()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 500);
        var id = list.GetProperty("id").GetString();

        using var cancelled = await owner.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var regenerated = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 500 } } });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        var data = (await cancelled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.Equal("cancelled", data.GetProperty("lines")[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("inventory_pick_list_closed", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, regenerated.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await regenerated.ReadJsonAsync()).GetProperty("data").GetProperty("shortages").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Cancel_RefusesACompletedList()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 5);
        var id = list.GetProperty("id").GetString();
        var lineId = list.GetProperty("lines")[0].GetProperty("id").GetString();
        using var confirmed = await owner.PostAsJsonAsync($"{Root}/{id}/lines/{lineId}/confirm", new { quantity = 5 });
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);

        using var refused = await owner.PostAsJsonAsync($"{Root}/{id}/cancel", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("inventory_pick_list_closed", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Pick");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var list = await GenerateAsync(owner, stock, 5);
        var id = list.GetProperty("id").GetString();

        using var read = await reader.GetAtAsync($"{Root}/{id}");
        using var write = await reader.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        using var listDenied = await denied.GetAtAsync(Root);
        using var foreign = await stranger.GetAtAsync($"{Root}/{id}");
        using var foreignCancel = await stranger.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var foreignWarehouse = await stranger.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listDenied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignWarehouse.StatusCode);
    }

    private static async Task<JsonElement> GenerateAsync(HttpClient client, InventoryStockWorld stock, decimal quantity)
    {
        using var response = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity } } });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
