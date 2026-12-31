// <copyright file="ReturnsSupplierReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The returns to a supplier: draft, change, shipment with its stock movements, credit, closing, cancellation, the drafts of the
/// return authorisations, access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsSupplierReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string SupplierReturns = Root + "/supplier-returns";

    [Fact]
    public async Task SupplierReturn_IsDraftedShownListedAndChanged()
    {
        var world = await factory.SeedReturnsWorldAsync("SupDraft");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Parts supplier");
        var otherSupplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Other supplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(SupplierReturns, new
        {
            supplier_id = supplier,
            reason_code = "defective",
            carrier = "DHL",
            tracking_number = "TRK-1",
            currency = "CHF",
            notes = "Cracked housing",
            lines = new[] { new { product_id = world.Product, quantity = 2, unit_cost = 40, serial_number = "SN-9", lot_number = "LOT-9", description = "Router housing" } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        var second = await client.DraftSupplierReturnAsync(new { supplier_id = otherSupplier, lines = new[] { new { product_id = world.Product, quantity = 1, unit_cost = 10 } } });
        using var shown = await client.GetAtAsync($"{SupplierReturns}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal((Number(1), "draft", "Parts supplier", "defective", "DHL", "TRK-1", "CHF", 80m, "Cracked housing"), (data.GetProperty("return_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("supplier_name").GetString(), data.GetProperty("reason_code").GetString(), data.GetProperty("carrier").GetString(), data.GetProperty("tracking_number").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("credit_expected").AsDecimal(), data.GetProperty("notes").GetString()));
        Assert.Equal(["shipped", "cancelled"], [.. data.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        var line = data.GetProperty("lines")[0];
        Assert.Equal((world.Product.ToString(), "Router housing", 2m, 40m, "SN-9", "LOT-9", JsonValueKind.Null), (line.GetProperty("product_id").GetString(), line.GetProperty("description").GetString(), line.GetProperty("quantity").AsDecimal(), line.GetProperty("unit_cost").AsDecimal(), line.GetProperty("serial_number").GetString(), line.GetProperty("lot_number").GetString(), line.GetProperty("stock_movement_id").ValueKind));
        Assert.Equal((Number(2), "EUR", 10m, "Returned router"), (second.GetProperty("return_number").GetString(), second.GetProperty("currency").GetString(), second.GetProperty("credit_expected").AsDecimal(), second.GetProperty("lines")[0].GetProperty("description").GetString()));
        Assert.Equal((HttpStatusCode.OK, id), (shown.StatusCode, (await shown.ReadJsonAsync()).GetProperty("data").Id()));

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(SupplierReturns + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        var totals = new List<int>();
        foreach (var query in new[] { string.Empty, "?status=draft", "?status=shipped", $"?supplier_id={supplier}", $"?supplier_id={Guid.NewGuid()}", "?search=0002", "?search=TRK-1" })
        {
            totals.Add((await ListAsync(query)).GetProperty("meta").GetProperty("total").GetInt32());
        }

        Assert.Equal([2, 2, 0, 1, 0, 1, 1], totals);
        var sorted = await ListAsync("?sort_by=return_number&sort_dir=asc");
        Assert.Equal([Number(1), Number(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("return_number").GetString()!)]);

        using var changed = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new
        {
            supplier_id = otherSupplier,
            carrier = "UPS",
            reason_code = "other",
            notes = "Changed",
            lines = new[] { new { product_id = world.Product, quantity = 3, unit_cost = 50 }, new { product_id = world.Product, quantity = 1, unit_cost = 5 } },
        });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var cleared = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { notes = (string?)null, tracking_number = (string?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");
        using var untouched = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { });
        var untouchedData = (await untouched.ReadJsonAsync()).GetProperty("data");
        using var withCredit = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { credit_expected = 12.5, currency = "USD" });
        var creditData = (await withCredit.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((otherSupplier.ToString(), "UPS", "other", "Changed", 155m, 2), (changedData.GetProperty("supplier_id").GetString(), changedData.GetProperty("carrier").GetString(), changedData.GetProperty("reason_code").GetString(), changedData.GetProperty("notes").GetString(), changedData.GetProperty("credit_expected").AsDecimal(), changedData.GetProperty("lines").GetArrayLength()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, "UPS", 2), (clearedData.GetProperty("notes").ValueKind, clearedData.GetProperty("tracking_number").ValueKind, clearedData.GetProperty("carrier").GetString(), clearedData.GetProperty("lines").GetArrayLength()));
        Assert.Equal((155m, "UPS"), (untouchedData.GetProperty("credit_expected").AsDecimal(), untouchedData.GetProperty("carrier").GetString()));
        Assert.Equal((12.5m, "USD", 2), (creditData.GetProperty("credit_expected").AsDecimal(), creditData.GetProperty("currency").GetString(), creditData.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task SupplierReturn_IsValidatedWhenDrafted()
    {
        var world = await factory.SeedReturnsWorldAsync("SupValidate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var one = new[] { new { product_id = world.Product, quantity = 1 } };
        var id = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = one })).Id();

        using var empty = await client.PostAsJsonAsync(SupplierReturns, new { });
        using var noLines = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = Array.Empty<object>() });
        using var badLine = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = new[] { new { quantity = 0 } } });
        using var badTypes = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = "x", warehouse_id = 1, rma_id = 2, currency = "EU", credit_expected = -1, lines = one });
        using var longNotes = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, notes = new string('n', 2001), carrier = new string('c', 101), lines = one });
        using var unknownSupplier = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = Guid.NewGuid(), lines = one });
        using var foreignProduct = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = new[] { new { product_id = world.ForeignProduct, quantity = 1 } } });
        using var unknownReason = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, reason_code = "nope", lines = one });
        using var unknownOnChange = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { supplier_id = Guid.NewGuid() });
        using var emptyChange = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { lines = Array.Empty<object>() });
        using var missing = await client.GetAtAsync($"{SupplierReturns}/{Guid.NewGuid()}");
        using var missingChange = await client.PutAsJsonAsync($"{SupplierReturns}/{Guid.NewGuid()}", new { notes = "x" });
        using var badFilter = await client.GetAtAsync(SupplierReturns + "?status=gone&supplier_id=x");
        using var badShip = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { warehouse_id = "x", carrier = new string('c', 101) });
        using var badCredit = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/credit", new { });
        using var negativeCredit = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/credit", new { credit_received = -5 });

        Assert.Equal(["lines", "supplier_id"], await empty.ErrorKeysAsync());
        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
        Assert.Equal(["lines.0.product_id", "lines.0.quantity"], await badLine.ErrorKeysAsync());
        Assert.Equal(["credit_expected", "currency", "rma_id", "supplier_id", "warehouse_id"], await badTypes.ErrorKeysAsync());
        Assert.Equal(["carrier", "notes"], await longNotes.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "supplier_id", "supplier_return_supplier_unknown"), (unknownSupplier.StatusCode, await unknownSupplier.ErrorKeyListAsync(), await unknownSupplier.ProblemCodeAsync()));
        Assert.Equal(("lines.0.product_id", "supplier_return_product_unknown"), (await foreignProduct.ErrorKeyListAsync(), await foreignProduct.ProblemCodeAsync()));
        Assert.Equal(["reason_code"], await unknownReason.ErrorKeysAsync());
        Assert.Equal(["supplier_id"], await unknownOnChange.ErrorKeysAsync());
        Assert.Equal(["lines"], await emptyChange.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "supplier_return_not_found", HttpStatusCode.NotFound), (missing.StatusCode, await missing.ProblemCodeAsync(), missingChange.StatusCode));
        Assert.Equal(["status", "supplier_id"], await badFilter.ErrorKeysAsync());
        Assert.Equal(["carrier", "warehouse_id"], await badShip.ErrorKeysAsync());
        Assert.Equal(["credit_received"], await badCredit.ErrorKeysAsync());
        Assert.Equal(["credit_received"], await negativeCredit.ErrorKeysAsync());
    }

    [Fact]
    public async Task SupplierReturn_IsShippedCreditedAndClosed()
    {
        var world = await factory.SeedReturnsWorldAsync("SupShip");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await StockUpAsync(client, world, 3m);
        Assert.Equal(3m, await OnHandAsync(item));

        var tooMany = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = new[] { new { product_id = world.Product, quantity = 10, unit_cost = 40 } } })).Id();
        var created = await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = new[] { new { product_id = world.Product, quantity = 2, unit_cost = 40 } } });
        var id = created.Id();
        using var noStock = await client.PostAsJsonAsync($"{SupplierReturns}/{tooMany}/ship", new { });
        using var creditEarly = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/credit", new { credit_received = 10 });
        using var closeEarly = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/close", new { });
        using var otherWarehouse = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { warehouse_id = Guid.NewGuid() });
        var shipped = await client.DoSupplierReturnAsync(id, "ship", new { carrier = "UPS", tracking_number = "TRK-9", warehouse_id = warehouse });
        using var shipAgain = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { });
        using var cancelShipped = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/cancel", new { });
        using var restructure = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { lines = new[] { new { product_id = world.Product, quantity = 1 } } });
        using var notesOnly = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { notes = "Waiting for credit" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines", "insufficient_stock"), (noStock.StatusCode, await noStock.ErrorKeyListAsync(), await noStock.ProblemCodeAsync()));
        Assert.Equal(("status", "return_status_transition"), (await creditEarly.ErrorKeyListAsync(), await creditEarly.ProblemCodeAsync()));
        Assert.Equal(["status"], await closeEarly.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await otherWarehouse.ErrorKeysAsync());
        Assert.Equal(("shipped", "UPS", "TRK-9", warehouse.ToString()), (shipped.GetProperty("status").GetString(), shipped.GetProperty("carrier").GetString(), shipped.GetProperty("tracking_number").GetString(), shipped.GetProperty("warehouse_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, shipped.GetProperty("shipped_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, shipped.GetProperty("lines")[0].GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(["credited", "closed"], [.. shipped.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.Equal(1m, await OnHandAsync(item));
        Assert.Equal(["status"], await shipAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await cancelShipped.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "supplier_return_locked"), (restructure.StatusCode, await restructure.ErrorKeyListAsync(), await restructure.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.OK, "Waiting for credit"), (notesOnly.StatusCode, (await notesOnly.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString()));

        var credited = await client.DoSupplierReturnAsync(id, "credit", new { credit_received = 75.5 });
        using var creditAgain = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/credit", new { credit_received = 1 });
        var closed = await client.DoSupplierReturnAsync(id, "close", new { });
        using var closeAgain = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/close", new { });
        using var changeClosed = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { notes = "Late" });
        using var restructureClosed = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { currency = "USD" });

        Assert.Equal(("credited", 75.5m, 80m), (credited.GetProperty("status").GetString(), credited.GetProperty("credit_received").AsDecimal(), credited.GetProperty("credit_expected").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, credited.GetProperty("credited_at").ValueKind);
        Assert.Equal(["status"], await creditAgain.ErrorKeysAsync());
        Assert.Equal(("closed", 0), (closed.GetProperty("status").GetString(), closed.GetProperty("allowed_transitions").GetArrayLength()));
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("closed_at").ValueKind);
        Assert.Equal(["status"], await closeAgain.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "supplier_return_final"), (changeClosed.StatusCode, await changeClosed.ErrorKeyListAsync(), await changeClosed.ProblemCodeAsync()));
        Assert.Equal(["status"], await restructureClosed.ErrorKeysAsync());
    }

    [Fact]
    public async Task SupplierReturn_CanBeClosedWithoutCreditAndCancelledWhileDraft()
    {
        var world = await factory.SeedReturnsWorldAsync("SupCancel");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var lines = new[] { new { product_id = world.Product, quantity = 1, unit_cost = 10 } };
        var first = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines })).Id();
        var second = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines })).Id();

        var cancelled = await client.DoSupplierReturnAsync(first, "cancel", new { });
        using var cancelAgain = await client.PostAsJsonAsync($"{SupplierReturns}/{first}/cancel", new { });
        using var shipCancelled = await client.PostAsJsonAsync($"{SupplierReturns}/{first}/ship", new { });
        var shipped = await client.DoSupplierReturnAsync(second, "ship", new { });
        var closed = await client.DoSupplierReturnAsync(second, "close", new { });

        Assert.Equal(("cancelled", 0), (cancelled.GetProperty("status").GetString(), cancelled.GetProperty("allowed_transitions").GetArrayLength()));
        Assert.NotEqual(JsonValueKind.Null, cancelled.GetProperty("cancelled_at").ValueKind);
        Assert.Equal(["status"], await cancelAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await shipCancelled.ErrorKeysAsync());
        Assert.Equal(JsonValueKind.Null, shipped.GetProperty("lines")[0].GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(("closed", JsonValueKind.Null), (closed.GetProperty("status").GetString(), closed.GetProperty("credit_received").ValueKind));
    }

    [Fact]
    public async Task SupplierReturn_NeedsAWarehouseToShip()
    {
        var world = await factory.SeedReturnsWorldAsync("SupNoWarehouse");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = new[] { new { product_id = world.Product, quantity = 1 } } })).Id();

        using var refused = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warehouse_id", "return_warehouse_required"), (refused.StatusCode, await refused.ErrorKeyListAsync(), await refused.ProblemCodeAsync()));
    }

    [Fact]
    public async Task SupplierReturn_CannotSendBackMoreThanTheGoodsReceiptBrought()
    {
        var world = await factory.SeedReturnsWorldAsync("SupReceipt");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var receiptLine = await factory.AddReceiptLineAsync(world, supplier, 5m);
        var otherLine = await factory.AddReceiptLineAsync(world, supplier, 5m, otherProduct: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        object[] Lines(Guid line, decimal quantity) => [new { product_id = world.Product, quantity, goods_receipt_item_id = line }];

        var first = await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = Lines(receiptLine, 3m) });
        using var tooMuch = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = Lines(receiptLine, 3m) });
        using var twice = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = new object[] { new { product_id = world.Product, quantity = 1, goods_receipt_item_id = receiptLine }, new { product_id = world.Product, quantity = 2, goods_receipt_item_id = receiptLine } } });
        using var unknown = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = Lines(Guid.NewGuid(), 1m) });
        using var otherProduct = await client.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = Lines(otherLine, 1m) });
        var fits = await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = Lines(receiptLine, 2m) });
        using var growing = await client.PutAsJsonAsync($"{SupplierReturns}/{first.Id()}", new { lines = Lines(receiptLine, 4m) });
        var cancelled = await client.DoSupplierReturnAsync(fits.Id(), "cancel", new { });
        using var grown = await client.PutAsJsonAsync($"{SupplierReturns}/{first.Id()}", new { lines = Lines(receiptLine, 5m) });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines.0.quantity", "supplier_return_quantity_exceeds"), (tooMuch.StatusCode, await tooMuch.ErrorKeyListAsync(), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(["lines.1.quantity"], await twice.ErrorKeysAsync());
        Assert.Equal(("lines.0.goods_receipt_item_id", "supplier_return_receipt_line_mismatch"), (await unknown.ErrorKeyListAsync(), await unknown.ProblemCodeAsync()));
        Assert.Equal(["lines.0.goods_receipt_item_id"], await otherProduct.ErrorKeysAsync());
        Assert.Equal(first.GetProperty("lines")[0].GetProperty("goods_receipt_item_id").GetString(), receiptLine.ToString());
        Assert.Equal("draft", fits.GetProperty("status").GetString());
        Assert.Equal(["lines.0.quantity"], await growing.ErrorKeysAsync());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, grown.StatusCode);
    }

    [Fact]
    public async Task Inspection_DraftsASupplierReturnForTheGoodsSentBack()
    {
        var world = await factory.SeedReturnsWorldAsync("SupFromRma");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Router maker");
        var otherSupplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Second maker");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var rma = await client.RequestRmaAsync(world, sale, 3m, "defective");
        var rmaId = rma.Id();
        _ = await client.DoAsync(rmaId, "approve", new { });
        var received = await client.DoAsync(rmaId, "receive", new { });
        var lineId = received.GetProperty("lines")[0].Id();

        var inspected = await client.DoAsync(rmaId, "inspect", new { lines = new[] { new { id = lineId, disposition = "return_to_supplier", supplier_id = supplier, quantity_inspected = 2 } } });
        using var list = await client.GetAtAsync($"{SupplierReturns}?supplier_id={supplier}");
        var drafts = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var none = await client.GetAtAsync($"{SupplierReturns}?supplier_id={otherSupplier}");
        var draft = drafts.Single();
        var shipped = await client.DoSupplierReturnAsync(draft.Id(), "ship", new { });

        Assert.Equal("inspected", inspected.GetProperty("status").GetString());
        Assert.Equal((rmaId, "draft", "defective", warehouse.ToString(), "Router maker"), (draft.GetProperty("rma_id").GetString(), draft.GetProperty("status").GetString(), draft.GetProperty("reason_code").GetString(), draft.GetProperty("warehouse_id").GetString(), draft.GetProperty("supplier_name").GetString()));
        Assert.Equal((lineId, 2m, world.Product.ToString()), (draft.GetProperty("lines")[0].GetProperty("rma_line_id").GetString(), draft.GetProperty("lines")[0].GetProperty("quantity").AsDecimal(), draft.GetProperty("lines")[0].GetProperty("product_id").GetString()));
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("shipped", shipped.GetProperty("status").GetString());
        Assert.Equal(0m, await OnHandAsync(item));
    }

    [Fact]
    public async Task Summary_CountsTheSupplierReturnsAndTheCreditExpected()
    {
        var world = await factory.SeedReturnsWorldAsync("SupSummary");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var lines = new[] { new { product_id = world.Product, quantity = 1, unit_cost = 25 } };
        _ = await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines });
        var shipped = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines })).Id();
        var credited = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines })).Id();
        var closed = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines })).Id();
        _ = await client.DoSupplierReturnAsync(shipped, "ship", new { });
        _ = await client.DoSupplierReturnAsync(credited, "ship", new { });
        _ = await client.DoSupplierReturnAsync(credited, "credit", new { credit_received = 25 });
        _ = await client.DoSupplierReturnAsync(closed, "ship", new { });
        _ = await client.DoSupplierReturnAsync(closed, "close", new { });

        using var summary = await client.GetAtAsync(Root + "/summary");
        var totals = (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("totals");

        Assert.Equal((3, 50m), (totals.GetProperty("open_supplier_returns").GetInt32(), totals.GetProperty("supplier_credit_expected").AsDecimal()));
    }

    [Fact]
    public async Task SupplierReturn_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("SupAccess");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var one = new { supplier_id = supplier, lines = new[] { new { product_id = world.Product, quantity = 1 } } };
        var id = (await owner.DraftSupplierReturnAsync(one)).Id();

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var list = await client.GetAtAsync(SupplierReturns);
            using var show = await client.GetAtAsync($"{SupplierReturns}/{id}");
            using var store = await client.PostAsJsonAsync(SupplierReturns, one);
            using var update = await client.PutAsJsonAsync($"{SupplierReturns}/{id}", new { notes = "x" });
            using var ship = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { });
            using var credit = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/credit", new { credit_received = 1 });
            using var close = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/close", new { });
            using var cancel = await client.PostAsJsonAsync($"{SupplierReturns}/{id}/cancel", new { });
            return [list.StatusCode, show.StatusCode, store.StatusCode, update.StatusCode, ship.StatusCode, credit.StatusCode, close.StatusCode, cancel.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, forbidden, forbidden, forbidden, forbidden, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 8), await TryAsync(denied));
    }

    [Fact]
    public async Task SupplierReturn_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("SupTenantA");
        var other = await factory.SeedReturnsWorldAsync("SupTenantB");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await client.DraftSupplierReturnAsync(new { supplier_id = supplier, lines = new[] { new { product_id = world.Product, quantity = 1 } } })).Id();

        using var show = await foreign.GetAtAsync($"{SupplierReturns}/{id}");
        using var list = await foreign.GetAtAsync(SupplierReturns);
        using var ship = await foreign.PostAsJsonAsync($"{SupplierReturns}/{id}/ship", new { });
        using var cancel = await foreign.PostAsJsonAsync($"{SupplierReturns}/{id}/cancel", new { });
        using var store = await foreign.PostAsJsonAsync(SupplierReturns, new { supplier_id = supplier, lines = new[] { new { product_id = other.Product, quantity = 1 } } });

        Assert.Equal((HttpStatusCode.NotFound, 0, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (show.StatusCode, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), ship.StatusCode, cancel.StatusCode));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "supplier_id"), (store.StatusCode, await store.ErrorKeyListAsync()));
    }

    [Fact]
    public async Task ReasonInUseByASupplierReturn_IsDeactivatedInsteadOfDeleted()
    {
        var world = await factory.SeedReturnsWorldAsync("SupReason");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.DraftSupplierReturnAsync(new { supplier_id = supplier, reason_code = "defective", lines = new[] { new { product_id = world.Product, quantity = 1 } } });
        using var reasons = await client.GetAtAsync(Root + "/reason-codes");
        var reason = (await reasons.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "defective", StringComparison.Ordinal));

        using var removal = await client.DeleteAtAsync($"{Root}/reason-codes/{reason.Id()}");
        using var after = await client.GetAtAsync(Root + "/reason-codes");
        var kept = (await after.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "defective", StringComparison.Ordinal));

        Assert.Equal(HttpStatusCode.OK, removal.StatusCode);
        Assert.False(kept.GetProperty("is_active").GetBoolean());
    }

    private static string Number(int sequence) => string.Create(CultureInfo.InvariantCulture, $"RTV-{Today.Year}-{sequence:0000}");

    private static async Task StockUpAsync(HttpClient client, ReturnsWorld world, decimal quantity)
    {
        var sale = await client.SellAsync(world, 5);
        var rma = await client.RequestRmaAsync(world, sale, quantity);
        var id = rma.Id();
        _ = await client.DoAsync(id, "approve", new { });
        var received = await client.DoAsync(id, "receive", new { });
        _ = await client.DoAsync(id, "inspect", new { lines = new[] { new { id = received.GetProperty("lines")[0].Id(), disposition = "restock" } } });
    }

    private Task<decimal> OnHandAsync(Guid stockItem) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var quants = await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.StockItemId == stockItem).ToListAsync();
            return quants.Sum(q => q.QuantityOnHand);
        });
}
