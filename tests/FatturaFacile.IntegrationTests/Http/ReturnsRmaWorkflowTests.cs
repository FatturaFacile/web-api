// <copyright file="ReturnsRmaWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The workflow of a return authorisation: approval, receipt, inspection with its stock movements, resolution, refusal, closing and
/// the dashboard.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsRmaWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rmas = Root + "/rmas";

    [Fact]
    public async Task Rma_IsApprovedReceivedInspectedResolvedAndClosedByTheRules()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaFlow");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        using var created = await client.PostAsJsonAsync(Rmas, new
        {
            contact_id = world.Customer,
            invoice_id = sale.Invoice,
            reason_code = "defective",
            lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 }, new { invoice_item_id = sale.Item, quantity = 1 } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        var lineA = data.GetProperty("lines")[0].Id();
        var lineB = data.GetProperty("lines")[1].Id();

        using var receiveEarly = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { });
        using var inspectEarly = await client.PostAsJsonAsync($"{Rmas}/{id}/inspect", new { lines = new[] { new { id = lineA, disposition = "restock" } } });
        using var resolveEarly = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { resolution_type = "refund" });
        using var closeEarly = await client.PostAsJsonAsync($"{Rmas}/{id}/close", new { });
        using var unknownWarehouse = await client.PostAsJsonAsync($"{Rmas}/{id}/approve", new { warehouse_id = Guid.NewGuid() });
        using var badApprove = await client.PostAsJsonAsync($"{Rmas}/{id}/approve", new { warehouse_id = "x" });
        var approved = await client.DoAsync(id, "approve", new { warehouse_id = warehouse });
        using var approveAgain = await client.PostAsJsonAsync($"{Rmas}/{id}/approve", new { });
        using var locked = await client.PutAsJsonAsync($"{Rmas}/{id}", new { notes = "late" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "return_status_transition"), (receiveEarly.StatusCode, await receiveEarly.ErrorKeyListAsync(), await receiveEarly.ProblemCodeAsync()));
        Assert.Equal(["status"], await inspectEarly.ErrorKeysAsync());
        Assert.Equal(["status"], await resolveEarly.ErrorKeysAsync());
        Assert.Equal(["status"], await closeEarly.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await unknownWarehouse.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await badApprove.ErrorKeysAsync());
        Assert.Equal(("approved", warehouse.ToString()), (approved.GetProperty("status").GetString(), approved.GetProperty("warehouse_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        Assert.Equal(["received", "rejected"], [.. approved.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.Equal(["status"], await approveAgain.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "return_rma_locked"), (locked.StatusCode, await locked.ErrorKeyListAsync(), await locked.ProblemCodeAsync()));

        using var tooMuch = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { lines = new[] { new { id = lineA, quantity_received = 2 } } });
        using var foreignLine = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { lines = new[] { new { id = Guid.NewGuid(), quantity_received = 1 } } });
        using var badLines = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { lines = new[] { new { quantity_received = -1 } } });
        using var nothing = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { lines = new[] { new { id = lineA, quantity_received = 0 }, new { id = lineB, quantity_received = 0 } } });
        using var otherWarehouse = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { warehouse_id = Guid.NewGuid() });
        var received = await client.DoAsync(id, "receive", new { lines = new[] { new { id = lineA, quantity_received = 0.5 } } });
        using var receiveAgain = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { });

        Assert.Equal(("lines", "return_received_exceeds"), (await tooMuch.ErrorKeyListAsync(), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(["lines.0.id"], await foreignLine.ErrorKeysAsync());
        Assert.Equal(["lines.0.id", "lines.0.quantity_received"], await badLines.ErrorKeysAsync());
        Assert.Equal(("lines", "return_nothing_received"), (await nothing.ErrorKeyListAsync(), await nothing.ProblemCodeAsync()));
        Assert.Equal(["warehouse_id"], await otherWarehouse.ErrorKeysAsync());
        Assert.Equal(("received", 0.5m, 1m), (received.GetProperty("status").GetString(), received.GetProperty("lines")[0].GetProperty("quantity_received").AsDecimal(), received.GetProperty("lines")[1].GetProperty("quantity_received").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, received.GetProperty("received_at").ValueKind);
        Assert.Equal(["status"], await receiveAgain.ErrorKeysAsync());

        var supplier = await factory.AddSupplierAsync(world.Tenant, "RMA-" + Guid.NewGuid().ToString("N")[..6]);
        async Task<HttpResponseMessage> InspectAsync(object lines) => await client.PostAsJsonAsync($"{Rmas}/{id}/inspect", lines);

        using var noLines = await InspectAsync(new { });
        using var foreignInspect = await InspectAsync(new { lines = new[] { new { id = Guid.NewGuid(), disposition = "scrap" } } });
        using var noDisposition = await InspectAsync(new { lines = new[] { new { id = lineA, disposition = "scrap" } } });
        using var badDisposition = await InspectAsync(new { lines = new[] { new { id = lineA, disposition = "bin" } } });
        using var inspectedTooMuch = await InspectAsync(new { lines = new object[] { new { id = lineA, disposition = "scrap", quantity_inspected = 1 }, new { id = lineB, disposition = "scrap" } } });
        using var noSupplier = await InspectAsync(new { lines = new object[] { new { id = lineA, disposition = "return_to_supplier" }, new { id = lineB, disposition = "scrap" } } });
        using var unknownSupplier = await InspectAsync(new { lines = new object[] { new { id = lineA, disposition = "return_to_supplier", supplier_id = Guid.NewGuid() }, new { id = lineB, disposition = "scrap" } } });
        using var unknownRestockWarehouse = await InspectAsync(new { lines = new object[] { new { id = lineA, disposition = "restock", warehouse_id = Guid.NewGuid() }, new { id = lineB, disposition = "scrap" } } });
        using var inspectResponse = await InspectAsync(new
        {
            lines = new object[]
            {
                new { id = lineA, disposition = "restock", quantity_inspected = 0.5, notes = "Box ok" },
                new { id = lineB, disposition = "return_to_supplier", supplier_id = supplier, notes = "Cracked" },
            },
        });
        var inspected = (await inspectResponse.ReadJsonAsync()).GetProperty("data");
        using var inspectAgain = await InspectAsync(new { lines = new[] { new { id = lineA, disposition = "scrap" } } });

        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
        Assert.Equal(["lines.0.id"], await foreignInspect.ErrorKeysAsync());
        Assert.Equal(("lines", "return_disposition_required"), (await noDisposition.ErrorKeyListAsync(), await noDisposition.ProblemCodeAsync()));
        Assert.Equal(["lines.0.disposition"], await badDisposition.ErrorKeysAsync());
        Assert.Equal(("lines", "return_inspected_exceeds"), (await inspectedTooMuch.ErrorKeyListAsync(), await inspectedTooMuch.ProblemCodeAsync()));
        Assert.Equal(("lines", "return_supplier_required"), (await noSupplier.ErrorKeyListAsync(), await noSupplier.ProblemCodeAsync()));
        Assert.Equal(["lines"], await unknownSupplier.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await unknownRestockWarehouse.ErrorKeysAsync());
        Assert.Equal("inspected", inspected.GetProperty("status").GetString());
        var first = inspected.GetProperty("lines")[0];
        var second = inspected.GetProperty("lines")[1];
        Assert.Equal((0.5m, "restock", "Box ok", warehouse.ToString()), (first.GetProperty("quantity_inspected").AsDecimal(), first.GetProperty("disposition").GetString(), first.GetProperty("inspection_notes").GetString(), first.GetProperty("disposition_warehouse_id").GetString()));
        Assert.Equal((1m, "return_to_supplier", supplier.ToString(), "Cracked"), (second.GetProperty("quantity_inspected").AsDecimal(), second.GetProperty("disposition").GetString(), second.GetProperty("supplier_id").GetString(), second.GetProperty("inspection_notes").GetString()));
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("stock_movement_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, second.GetProperty("stock_movement_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, inspected.GetProperty("inspected_at").ValueKind);
        Assert.Equal(["status"], await inspectAgain.ErrorKeysAsync());
        Assert.Equal(1.5m, await OnHandAsync(item));

        using var noType = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { });
        using var badType = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { resolution_type = "gift" });
        using var noReference = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { resolution_type = "credit_note" });
        var resolved = await client.DoAsync(id, "resolve", new { resolution_type = "refund", notes = "Refunded" });
        using var resolveAgain = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { resolution_type = "refund" });
        var closed = await client.DoAsync(id, "close", new { });
        using var closeAgain = await client.PostAsJsonAsync($"{Rmas}/{id}/close", new { });
        using var rejectClosed = await client.PostAsJsonAsync($"{Rmas}/{id}/reject", new { reason = "Too late" });

        Assert.Equal(["resolution_type"], await noType.ErrorKeysAsync());
        Assert.Equal(["resolution_type"], await badType.ErrorKeysAsync());
        Assert.Equal(("credit_note_reference", "return_credit_note_reference_required"), (await noReference.ErrorKeyListAsync(), await noReference.ProblemCodeAsync()));
        Assert.Equal(("resolved", "refund", 135m, "Refunded"), (resolved.GetProperty("status").GetString(), resolved.GetProperty("resolution_type").GetString(), resolved.GetProperty("refund_amount").AsDecimal(), resolved.GetProperty("resolution_notes").GetString()));
        Assert.Equal(JsonValueKind.Null, resolved.GetProperty("credit_note_reference").ValueKind);
        Assert.Equal(["status"], await resolveAgain.ErrorKeysAsync());
        Assert.Equal(("closed", 0), (closed.GetProperty("status").GetString(), closed.GetProperty("allowed_transitions").GetArrayLength()));
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("closed_at").ValueKind);
        Assert.Equal(["status"], await closeAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await rejectClosed.ErrorKeysAsync());
    }

    [Fact]
    public async Task Rma_IsSettledWithACreditNoteAReplacementOrARepair()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaSettle");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);

        async Task<JsonElement> ThroughInspectionAsync(string disposition, object? extra = null)
        {
            var rma = await client.RequestRmaAsync(world, sale, 1m);
            var id = rma.Id();
            _ = await client.DoAsync(id, "approve", new { });
            var received = await client.DoAsync(id, "receive", new { });
            Assert.Equal(warehouse.ToString(), received.GetProperty("warehouse_id").GetString());
            var lineId = received.GetProperty("lines")[0].Id();
            var body = extra is null ? new Dictionary<string, object?> { ["id"] = lineId, ["disposition"] = disposition } : new Dictionary<string, object?> { ["id"] = lineId, ["disposition"] = disposition, ["supplier_id"] = extra };
            return await client.DoAsync(id, "inspect", new { lines = new[] { body } });
        }

        var supplier = await factory.AddSupplierAsync(world.Tenant, "RMA-" + Guid.NewGuid().ToString("N")[..6]);
        var toSupplier = await ThroughInspectionAsync("return_to_supplier", supplier);
        var credited = await client.DoAsync(toSupplier.Id(), "resolve", new { resolution_type = "credit_note", refund_amount = 10, credit_note_reference = "NC-9" });
        var refurbished = await ThroughInspectionAsync("refurbish");
        var repaired = await client.DoAsync(refurbished.Id(), "resolve", new { resolution_type = "repair" });
        var restocked = await ThroughInspectionAsync("restock");
        var replaced = await client.DoAsync(restocked.Id(), "resolve", new { resolution_type = "replacement", warehouse_id = warehouse });

        Assert.Equal(supplier.ToString(), toSupplier.GetProperty("lines")[0].GetProperty("supplier_id").GetString());
        Assert.Equal(("credit_note", 10m, "NC-9"), (credited.GetProperty("resolution_type").GetString(), credited.GetProperty("refund_amount").AsDecimal(), credited.GetProperty("credit_note_reference").GetString()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (refurbished.GetProperty("lines")[0].GetProperty("stock_movement_id").ValueKind, refurbished.GetProperty("lines")[0].GetProperty("disposition_warehouse_id").ValueKind));
        Assert.Equal(("repair", JsonValueKind.Null, JsonValueKind.Null), (repaired.GetProperty("resolution_type").GetString(), repaired.GetProperty("refund_amount").ValueKind, repaired.GetProperty("credit_note_reference").ValueKind));
        Assert.Equal(("replacement", JsonValueKind.Null), (replaced.GetProperty("resolution_type").GetString(), replaced.GetProperty("refund_amount").ValueKind));
        Assert.Equal(1m, await OnHandAsync(item));
    }

    [Fact]
    public async Task Rma_IsRefusedAndClosed()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaReject");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var first = await client.RequestRmaAsync(world, sale, 1m);
        var second = await client.RequestRmaAsync(world, sale, 1m);

        using var noReason = await client.PostAsJsonAsync($"{Rmas}/{first.Id()}/reject", new { });
        var rejected = await client.DoAsync(first.Id(), "reject", new { reason = "Not eligible" });
        using var rejectAgain = await client.PostAsJsonAsync($"{Rmas}/{first.Id()}/reject", new { reason = "Again" });
        using var approveRejected = await client.PostAsJsonAsync($"{Rmas}/{first.Id()}/approve", new { });
        var closed = await client.DoAsync(first.Id(), "close", new { });
        _ = await client.DoAsync(second.Id(), "approve", new { });
        var afterApproval = await client.DoAsync(second.Id(), "reject", new { reason = "Goods lost" });

        Assert.Equal(["reason"], await noReason.ErrorKeysAsync());
        Assert.Equal(("rejected", "Not eligible"), (rejected.GetProperty("status").GetString(), rejected.GetProperty("rejection_reason").GetString()));
        Assert.Equal(["closed"], [.. rejected.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.NotEqual(JsonValueKind.Null, rejected.GetProperty("rejected_at").ValueKind);
        Assert.Equal(["status"], await rejectAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await approveRejected.ErrorKeysAsync());
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.Equal(("rejected", "Goods lost"), (afterApproval.GetProperty("status").GetString(), afterApproval.GetProperty("rejection_reason").GetString()));
    }

    [Fact]
    public async Task Rma_NeedsAWarehouseAndAStockedProductToMoveStock()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaStock");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);

        var noWarehouse = await client.RequestRmaAsync(world, sale, 1m);
        _ = await client.DoAsync(noWarehouse.Id(), "approve", new { });
        using var cannotReceive = await client.PostAsJsonAsync($"{Rmas}/{noWarehouse.Id()}/receive", new { });

        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var received = await client.DoAsync(noWarehouse.Id(), "receive", new { });
        var withoutItem = await client.DoAsync(noWarehouse.Id(), "inspect", new { lines = new[] { new { id = received.GetProperty("lines")[0].Id(), disposition = "restock" } } });

        var binless = await client.RequestRmaAsync(world, sale, 1m);
        _ = await client.DoAsync(binless.Id(), "approve", new { });
        var binlessReceived = await client.DoAsync(binless.Id(), "receive", new { });
        _ = await factory.AddStockedProductAsync(world, warehouse, withBin: false);
        using var noBin = await client.PostAsJsonAsync($"{Rmas}/{binless.Id()}/inspect", new { lines = new[] { new { id = binlessReceived.GetProperty("lines")[0].Id(), disposition = "restock" } } });

        var untracked = await client.RequestRmaAsync(world, sale, 1m);
        _ = await client.DoAsync(untracked.Id(), "approve", new { });
        var untrackedReceived = await client.DoAsync(untracked.Id(), "receive", new { });
        _ = await factory.AddBinAsync(world.Tenant, warehouse, "storage", "storage");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var product = await ctx.CatalogProducts.IgnoreQueryFilters().FirstAsync(p => p.Id == world.Product);
            product.SetTracking(false);
            return await ctx.SaveChangesAsync();
        });
        var notTracked = await client.DoAsync(untracked.Id(), "inspect", new { lines = new[] { new { id = untrackedReceived.GetProperty("lines")[0].Id(), disposition = "restock" } } });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var product = await ctx.CatalogProducts.IgnoreQueryFilters().FirstAsync(p => p.Id == world.Product);
            product.SetTracking(true);
            return await ctx.SaveChangesAsync();
        });

        var freshSale = await client.SellAsync(world, 5);
        var empty = await client.RequestRmaAsync(world, freshSale, 1m);
        _ = await client.DoAsync(empty.Id(), "approve", new { });
        var emptyReceived = await client.DoAsync(empty.Id(), "receive", new { });
        var scrapped = await client.DoAsync(empty.Id(), "inspect", new { lines = new[] { new { id = emptyReceived.GetProperty("lines")[0].Id(), disposition = "scrap" } } });
        using var noStock = await client.PostAsJsonAsync($"{Rmas}/{empty.Id()}/resolve", new { resolution_type = "replacement" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warehouse_id", "return_warehouse_required"), (cannotReceive.StatusCode, await cannotReceive.ErrorKeyListAsync(), await cannotReceive.ProblemCodeAsync()));
        Assert.Equal(JsonValueKind.Null, withoutItem.GetProperty("lines")[0].GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(warehouse.ToString(), withoutItem.GetProperty("lines")[0].GetProperty("disposition_warehouse_id").GetString());
        Assert.Equal(("warehouse_id", "return_stock_no_bin"), (await noBin.ErrorKeyListAsync(), await noBin.ProblemCodeAsync()));
        Assert.Equal(JsonValueKind.Null, notTracked.GetProperty("lines")[0].GetProperty("stock_movement_id").ValueKind);
        Assert.Equal("inspected", scrapped.GetProperty("status").GetString());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines", "insufficient_stock"), (noStock.StatusCode, await noStock.ErrorKeyListAsync(), await noStock.ProblemCodeAsync()));
    }

    [Fact]
    public async Task Summary_CountsTheReturnAuthorisationsToo()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaSummary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var sale = await client.SellAsync(world, 5);
        _ = await client.RequestRmaAsync(world, sale, 2m, "changed_mind");
        var second = await client.RequestRmaAsync(world, sale, 1m, "defective");
        var lineId = second.GetProperty("lines")[0].Id();
        _ = await client.DoAsync(second.Id(), "approve", new { });
        _ = await client.DoAsync(second.Id(), "receive", new { });
        _ = await client.DoAsync(second.Id(), "inspect", new { lines = new[] { new { id = lineId, disposition = "scrap" } } });
        _ = await client.DoAsync(second.Id(), "resolve", new { resolution_type = "refund" });

        using var summary = await client.GetAtAsync(Root + "/summary");
        var data = (await summary.ReadJsonAsync()).GetProperty("data");
        var totals = data.GetProperty("totals");

        Assert.Equal((2, 1, 90m), (totals.GetProperty("rma_count").GetInt32(), totals.GetProperty("open_rma_count").GetInt32(), totals.GetProperty("refund_value").AsDecimal()));
        var reasons = data.GetProperty("by_reason").EnumerateArray().Select(r => (r.GetProperty("reason_code").GetString(), r.GetProperty("rma_count").GetInt32(), r.GetProperty("quantity").AsDecimal())).ToArray();
        Assert.Equal([("changed_mind", 1, 2m), ("defective", 1, 1m)], reasons);
        var product = data.GetProperty("by_product")[0];
        Assert.Equal((3m, 3m, 100m), (product.GetProperty("returned_quantity").AsDecimal(), product.GetProperty("sold_quantity").AsDecimal(), product.GetProperty("return_rate").AsDecimal()));
        Assert.Equal((1, 1, 0), (data.GetProperty("by_status").GetProperty("requested").GetInt32(), data.GetProperty("by_status").GetProperty("resolved").GetInt32(), data.GetProperty("by_status").GetProperty("closed").GetInt32()));
        Assert.Equal(1, data.GetProperty("ageing")[0].GetProperty("count").GetInt32());
    }

    private Task<decimal> OnHandAsync(Guid stockItem) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var quants = await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.StockItemId == stockItem).ToListAsync();
            return quants.Sum(q => q.QuantityOnHand);
        });
}
