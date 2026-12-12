// <copyright file="InventoryTransferOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryTransferOrdersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = InventoryTestSupport.Root + "/transfer-orders";

    [Fact]
    public async Task Lifecycle_MovesTheStockThroughTransitToTheDestination_AndFlagsTheDiscrepancies()
    {
        var (_, stock, destination, destinationBin, owner) = await SeedAsync();
        using var client = owner;

        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 100 });
        var id = created.GetProperty("id").GetString()!;
        var line = LineId(created, 0);
        using var early = await client.PostAsync($"{Orders}/{id}/ship", content: null);
        var approved = await StepAsync(client, id, "approve");
        using var twice = await client.PostAsync($"{Orders}/{id}/approve", content: null);
        var shipped = await StepAsync(client, id, "ship");

        var number = created.GetProperty("transfer_number").GetString()!;
        Assert.StartsWith("TO-" + DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture) + "-", number, StringComparison.Ordinal);
        Assert.Equal(12, number.Length);
        Assert.Equal(("draft", "inter_warehouse", false), (created.GetProperty("status").GetString(), created.GetProperty("purpose").GetString(), created.GetProperty("is_inter_company").GetBoolean()));
        Assert.Equal(("2030-01-31", "Restock the shop"), (created.GetProperty("requested_date").GetString(), created.GetProperty("notes").GetString()));
        Assert.Equal(Quantity(100m), created.GetProperty("lines")[0].GetProperty("quantity").GetString());
        Assert.Equal("inventory_transfer_wrong_status", await CodeOfAsync(early));
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal("in_transit", shipped.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, shipped.GetProperty("transit_bin_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, shipped.GetProperty("shipped_at").ValueKind);
        var shippedLine = shipped.GetProperty("lines")[0];
        Assert.Equal((Quantity(100m), Quantity(0m), Quantity(100m)), (shippedLine.GetProperty("quantity_shipped").GetString(), shippedLine.GetProperty("quantity_received").GetString(), shippedLine.GetProperty("quantity_in_transit").GetString()));
        Assert.Equal((stock.Lot.ToString(), Quantity(100m)), (shippedLine.GetProperty("shipped_lots")[0].GetProperty("lot_id").GetString(), shippedLine.GetProperty("shipped_lots")[0].GetProperty("quantity_shipped").GetString()));
        Assert.Equal(400m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
        Assert.Equal(100m, await factory.InTransitAsync(stock.ItemA));

        var partial = await StepAsync(client, id, "receive", new { lines = new[] { new { line_id = line, quantity = 40 } } });
        using var tooMuch = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = line, quantity = 70 } } });

        Assert.Equal("partially_received", partial.GetProperty("status").GetString());
        Assert.Equal((Quantity(40m), Quantity(60m)), (partial.GetProperty("lines")[0].GetProperty("quantity_received").GetString(), partial.GetProperty("lines")[0].GetProperty("quantity_in_transit").GetString()));
        Assert.Equal(40m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
        Assert.Equal("inventory_transfer_receipt_too_large", await CodeOfAsync(tooMuch));

        var last = await StepAsync(client, id, "receive", new { final = true, lines = new[] { new { line_id = line, quantity = 50, damaged_qty = 5, discrepancy_reason = "crushed pallet" } } });
        using var closing = await client.PostAsync($"{Orders}/{id}/close", content: null);

        Assert.Equal("discrepancy_pending", last.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, last.GetProperty("received_at").ValueKind);
        Assert.Equal((Quantity(90m), Quantity(5m), Quantity(5m)), (last.GetProperty("lines")[0].GetProperty("quantity_received").GetString(), last.GetProperty("lines")[0].GetProperty("quantity_damaged").GetString(), last.GetProperty("lines")[0].GetProperty("quantity_in_transit").GetString()));
        Assert.Equal(90m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
        Assert.Equal(10m, await factory.InTransitAsync(stock.ItemA));
        var discrepancies = await factory.DiscrepanciesAsync(Guid.Parse(id));
        Assert.Equal([(10m, "pending_approval")], discrepancies);
        Assert.Equal("inventory_transfer_wrong_status", await CodeOfAsync(closing));
        var shown = await DataOfAsync(await client.GetAtAsync($"{Orders}/{id}"));
        Assert.Equal("discrepancy_pending", shown.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Receive_WithoutLines_ReceivesEverythingInTransit_AndTheReceivedOrderCloses()
    {
        var (_, stock, destination, destinationBin, owner) = await SeedAsync();
        using var client = owner;
        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, lot_id = stock.Lot, quantity = 30 });
        var id = created.GetProperty("id").GetString()!;
        _ = await StepAsync(client, id, "approve");
        var shipped = await StepAsync(client, id, "ship");

        var received = await StepAsync(client, id, "receive");
        using var again = await client.PostAsync($"{Orders}/{id}/receive", content: null);
        var closed = await StepAsync(client, id, "close");
        using var cancel = await client.PostAsync($"{Orders}/{id}/cancel", content: null);

        Assert.Equal(stock.Lot.ToString(), shipped.GetProperty("lines")[0].GetProperty("lot_id").GetString());
        Assert.Equal("received", received.GetProperty("status").GetString());
        Assert.Equal(30m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("closed_at").ValueKind);
        Assert.Equal("inventory_transfer_wrong_status", await CodeOfAsync(cancel));
        Assert.Empty(await factory.DiscrepanciesAsync(Guid.Parse(id)));
    }

    [Fact]
    public async Task Ship_TakesTheStockFromSeveralLotsAndLines_AndTheReceiptPutsBackWhatTravelled()
    {
        var (world, stock, destination, destinationBin, owner) = await SeedAsync();
        using var client = owner;
        var early = await factory.AddDatedLotAsync(world.Tenant, stock.ItemA, stock.Bin, "L-EARLY", 50m, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(90));
        await factory.AddLotlessStockAsync(world.Tenant, stock.Bin, stock.ItemB, 20m);

        var big = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 530 });
        _ = await StepAsync(client, big.GetProperty("id").GetString()!, "approve");
        var bigShipped = await StepAsync(client, big.GetProperty("id").GetString()!, "ship");
        var split = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 5 }, new { stock_item_id = stock.ItemA, quantity = 7 }, new { stock_item_id = stock.ItemB, quantity = 20 });
        var splitId = split.GetProperty("id").GetString()!;
        _ = await StepAsync(client, splitId, "approve");
        var splitShipped = await StepAsync(client, splitId, "ship");

        var lots = bigShipped.GetProperty("lines")[0].GetProperty("shipped_lots");
        Assert.Equal(2, lots.GetArrayLength());
        Assert.Equal(530m, lots.EnumerateArray().Sum(l => l.GetProperty("quantity_shipped").AsDecimal()));
        Assert.Equal(new[] { stock.Lot.ToString(), early.Lot.ToString() }.Order(StringComparer.Ordinal), lots.EnumerateArray().Select(l => l.GetProperty("lot_id").GetString()!).Order(StringComparer.Ordinal));
        Assert.Equal(JsonValueKind.Null, splitShipped.GetProperty("lines")[2].GetProperty("shipped_lots")[0].GetProperty("lot_id").ValueKind);
        Assert.Equal(0m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemB));
        Assert.Equal(8m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));

        _ = await StepAsync(client, big.GetProperty("id").GetString()!, "receive");
        var received = await StepAsync(client, splitId, "receive");

        Assert.Equal("received", received.GetProperty("status").GetString());
        Assert.Equal(542m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
        Assert.Equal(20m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemB));
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA) + await factory.InTransitAsync(stock.ItemB));
    }

    [Fact]
    public async Task Ship_WithTooLittleStock_IsRefused_AndTheOrderStaysApproved()
    {
        var (_, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 20 }, new { stock_item_id = stock.ItemA, quantity = 5000 });
        var id = created.GetProperty("id").GetString()!;
        _ = await StepAsync(client, id, "approve");

        using var refused = await client.PostAsync($"{Orders}/{id}/ship", content: null);
        var shown = await DataOfAsync(await client.GetAtAsync($"{Orders}/{id}"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("inventory_transfer_insufficient_stock", await CodeOfAsync(refused));
        Assert.Equal("approved", shown.GetProperty("status").GetString());
        Assert.Equal(500m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA));
    }

    [Fact]
    public async Task Receive_PutsTheGoodsInTheNamedBin_AndRefusesBinsThatCannotTakeThem()
    {
        var (world, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var shelf = await factory.AddZoneBinAsync(world.Tenant, destination, "storage");
        var quarantine = await factory.AddZoneBinAsync(world.Tenant, destination, "quarantine");
        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 50 });
        var id = created.GetProperty("id").GetString()!;
        var line = LineId(created, 0);
        _ = await StepAsync(client, id, "approve");
        _ = await StepAsync(client, id, "ship");

        using var foreign = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = line, quantity = 5, destination_bin_id = stock.OtherBin } } });
        using var blocked = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = line, quantity = 5, destination_bin_id = quarantine } } });
        using var unknown = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = line, quantity = 5, destination_bin_id = Guid.NewGuid() } } });
        var placed = await StepAsync(client, id, "receive", new { lines = new[] { new { line_id = line, quantity = 10, destination_bin_id = shelf } } });

        Assert.Equal("inventory_transfer_wrong_destination_bin", await CodeOfAsync(foreign));
        Assert.Equal("inventory_transfer_wrong_destination_bin", await CodeOfAsync(blocked));
        Assert.True((await unknown.ReadJsonAsync()).GetProperty("errors").TryGetProperty("lines.0.destination_bin_id", out _));
        Assert.Equal("partially_received", placed.GetProperty("status").GetString());
        Assert.Equal(10m, await factory.BinItemOnHandAsync(shelf, stock.ItemA));
    }

    [Fact]
    public async Task Receive_ValidatesTheLines()
    {
        var (_, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var first = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 10 });
        var second = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 10 });
        var id = first.GetProperty("id").GetString()!;
        var line = LineId(first, 0);
        foreach (var order in new[] { first, second })
        {
            _ = await StepAsync(client, order.GetProperty("id").GetString()!, "approve");
            _ = await StepAsync(client, order.GetProperty("id").GetString()!, "ship");
        }

        using var foreign = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = LineId(second, 0), quantity = 1 } } });
        using var broken = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new object[] { new { line_id = Guid.NewGuid(), quantity = 0, damaged_qty = -1, discrepancy_reason = new string('r', 501) }, new { quantity = 1 }, new { line_id = line, quantity = 1 }, new { line_id = line, quantity = 1 } } });
        using var typed = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { final = "yes", lines = new[] { new { line_id = 5, quantity = "many", damaged_qty = "none", discrepancy_reason = 3, destination_bin_id = "x" } } });
        using var notAList = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = "all" });
        using var unknown = await client.PostAsJsonAsync($"{Orders}/{Guid.NewGuid()}/receive", new { });

        Assert.Equal("inventory_transfer_foreign_line", await CodeOfAsync(foreign));
        var errors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "lines.0.line_id", "lines.0.quantity", "lines.0.damaged_qty", "lines.0.discrepancy_reason", "lines.1.line_id", "lines.3.line_id" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Cancel_AllowsADraftOrAnApprovedOrder_ButNotOneInTransit()
    {
        var (_, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var draft = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 1 });
        var approved = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 1 });
        var moving = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 1 });
        _ = await StepAsync(client, approved.GetProperty("id").GetString()!, "approve");
        _ = await StepAsync(client, moving.GetProperty("id").GetString()!, "approve");
        _ = await StepAsync(client, moving.GetProperty("id").GetString()!, "ship");

        var first = await StepAsync(client, draft.GetProperty("id").GetString()!, "cancel");
        var second = await StepAsync(client, approved.GetProperty("id").GetString()!, "cancel");
        using var refused = await client.PostAsync($"{Orders}/{moving.GetProperty("id").GetString()}/cancel", content: null);
        using var unknown = await client.PostAsync($"{Orders}/{Guid.NewGuid()}/cancel", content: null);
        using var closeDraft = await client.PostAsync($"{Orders}/{Guid.NewGuid()}/close", content: null);

        Assert.Equal("cancelled", first.GetProperty("status").GetString());
        Assert.Equal("cancelled", second.GetProperty("status").GetString());
        Assert.Equal("inventory_transfer_wrong_status", await CodeOfAsync(refused));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, closeDraft.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheOrdersNewestFirst_FilteredByStatusAndWarehouse()
    {
        var (_, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var (otherWarehouse, _) = await factory.AddTransferWarehouseAsync((await factory.SeedInventoryWorldAsync("TrfOther")).Tenant);
        var draft = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 1 });
        var approved = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 2 });
        _ = await StepAsync(client, approved.GetProperty("id").GetString()!, "approve");

        var all = await DataOfAsync(await client.GetAtAsync(Orders));
        var onlyApproved = await DataOfAsync(await client.GetAtAsync($"{Orders}?status=approved"));
        var byWarehouse = await DataOfAsync(await client.GetAtAsync($"{Orders}?warehouse_id={destination}"));
        var strangers = await DataOfAsync(await client.GetAtAsync($"{Orders}?warehouse_id={otherWarehouse}"));
        var paged = await DataOfAsync(await client.GetAtAsync($"{Orders}?per_page=1&page=2"));
        using var badFilter = await client.GetAtAsync($"{Orders}?warehouse_id=nope");

        Assert.Equal(new[] { approved.GetProperty("id").GetString(), draft.GetProperty("id").GetString() }, all.EnumerateArray().Select(o => o.GetProperty("id").GetString()));
        Assert.Equal(approved.GetProperty("id").GetString(), Assert.Single(onlyApproved.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(2, byWarehouse.GetArrayLength());
        Assert.Equal(0, strangers.GetArrayLength());
        Assert.Equal(draft.GetProperty("id").GetString(), Assert.Single(paged.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(1, all[0].GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task Store_ValidatesTheBody()
    {
        var (world, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        _ = world;

        using var empty = await client.PostAsJsonAsync(Orders, new { });
        using var same = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = stock.Warehouse, lines = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        using var broken = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = Guid.NewGuid(), destination_warehouse_id = Guid.NewGuid(), notes = new string('n', 2001), lines = new object[] { new { quantity = 0 }, new { stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = -1 }, new { stock_item_id = stock.ItemA } } });
        using var typed = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = 1, destination_warehouse_id = "x", requested_date = "soon", notes = 4, lines = new[] { new { stock_item_id = 7, lot_id = "y", quantity = "lots" } } });
        using var notAList = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = destination, lines = "everything" });
        using var emptyLines = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = destination, lines = Array.Empty<object>() });
        using var tooMany = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = destination, lines = Enumerable.Range(0, 501).Select(_ => new { stock_item_id = stock.ItemA, quantity = 1 }).ToArray() });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "source_warehouse_id", "destination_warehouse_id", "lines" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await same.ReadJsonAsync()).GetProperty("errors").TryGetProperty("destination_warehouse_id", out _));
        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "source_warehouse_id", "destination_warehouse_id", "notes", "lines.0.stock_item_id", "lines.0.quantity", "lines.1.stock_item_id", "lines.1.lot_id", "lines.1.quantity", "lines.2.quantity" })
        {
            Assert.True(brokenErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAList.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
    }

    [Fact]
    public async Task TransferOrders_AreLimitedToTheTenantAndTheModule_AndWritesNeedTheWriteAccess()
    {
        var (world, stock, destination, _, owner) = await SeedAsync();
        using var client = owner;
        var foreign = await factory.SeedInventoryWorldAsync("TrfForeign");
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 1 });
        var id = created.GetProperty("id").GetString()!;

        using var readerShow = await reader.GetAtAsync($"{Orders}/{id}");
        using var readerList = await reader.GetAtAsync(Orders);
        using var readerCreate = await reader.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = destination, lines = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        using var readerApprove = await reader.PostAsync($"{Orders}/{id}/approve", content: null);
        using var deniedList = await denied.GetAtAsync(Orders);
        using var outsiderShow = await outsider.GetAtAsync($"{Orders}/{id}");
        using var outsiderApprove = await outsider.PostAsync($"{Orders}/{id}/approve", content: null);
        using var outsiderCreate = await outsider.PostAsJsonAsync(Orders, new { source_warehouse_id = stock.Warehouse, destination_warehouse_id = destination, lines = new[] { new { stock_item_id = stock.ItemA, quantity = 1 } } });
        var foreignList = await DataOfAsync(await outsider.GetAtAsync(Orders));

        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerApprove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outsiderShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outsiderApprove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outsiderCreate.StatusCode);
        Assert.Equal(0, foreignList.GetArrayLength());
    }

    private static string Quantity(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("code").GetString()!;

    private static async Task<JsonElement> DataOfAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<JsonElement> CreateAsync(HttpClient client, Guid source, Guid destination, params object[] lines)
    {
        using var response = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = source, destination_warehouse_id = destination, requested_date = "2030-01-31", notes = "Restock the shop", lines });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await DataOfAsync(response);
    }

    private static async Task<JsonElement> StepAsync(HttpClient client, string order, string step, object? body = null)
    {
        using var response = body is null ? await client.PostAsync($"{Orders}/{order}/{step}", content: null) : await client.PostAsJsonAsync($"{Orders}/{order}/{step}", body);
        return await DataOfAsync(response);
    }

    private static string LineId(JsonElement order, int index) => order.GetProperty("lines")[index].GetProperty("id").GetString()!;

    private async Task<(InventoryWorld World, InventoryStockWorld Stock, Guid Destination, Guid DestinationBin, HttpClient Owner)> SeedAsync()
    {
        var world = await factory.SeedInventoryWorldAsync("Trf");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (destination, bin) = await factory.AddTransferWarehouseAsync(world.Tenant);
        return (world, stock, destination, bin, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }
}
