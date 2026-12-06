// <copyright file="ProcurementFulfilmentConfirmationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentConfirmationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Record_WithoutVariance_IsAutoAcceptedAndConfirmsTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConf");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = " SC-1 ", notes = "Thanks" }, HttpStatusCode.Created);

        Assert.Equal(("SC-1", "auto_accepted", false, false, false), (data.GetProperty("confirmation_number").GetString(), data.GetProperty("review_status").GetString(), data.GetProperty("has_variance").GetBoolean(), data.GetProperty("requires_review").GetBoolean(), data.GetProperty("price_applied").GetBoolean()));
        Assert.Equal(("Thanks", DateText(10)), (data.GetProperty("notes").GetString(), data.GetProperty("promised_delivery_date").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("applied_at").ValueKind);
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(("10.0000", "10.0000", 0), (line.GetProperty("ordered_quantity").GetString(), line.GetProperty("confirmed_quantity").GetString(), line.GetProperty("delivery_delay_days").GetInt32()));
        Assert.Equal("confirmed", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal("SC-1", (await factory.OrderFulfilmentStateAsync(order)).ConfirmationNumber);
    }

    [Theory]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("confirmed")]
    public async Task Record_IsAllowedForTheConfirmableStatuses(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfStatus");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1" }, HttpStatusCode.Created);

        Assert.Equal("confirmed", (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("pending_approval")]
    [InlineData("rejected")]
    [InlineData("closed")]
    [InlineData("cancelled")]
    [InlineData("partially_received")]
    public async Task Record_IsForbiddenForOtherStatuses(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var seeded = string.Equals(status, "partially_received", StringComparison.Ordinal) ? PurchaseOrderStatus.Sent : status;
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, seeded);
        if (string.Equals(status, "partially_received", StringComparison.Ordinal))
        {
            await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.Status), status);
        }

        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Record_ALaterDeliveryDayIsAVarianceThatNeedsNoReview()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfLate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1", confirmed_at = DateText(0), confirmed_delivery_date = DateText(15) }, HttpStatusCode.Created);

        Assert.Equal(("auto_accepted", true, false, DateText(15)), (data.GetProperty("review_status").GetString(), data.GetProperty("has_variance").GetBoolean(), data.GetProperty("requires_review").GetBoolean(), data.GetProperty("promised_delivery_date").GetString()));
        Assert.Equal(5, Assert.Single(data.GetProperty("lines").EnumerateArray()).GetProperty("delivery_delay_days").GetInt32());
    }

    [Fact]
    public async Task Record_APriceWithinTheSupplierToleranceIsAutoAcceptedWithoutRepricing()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfTol");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", configure: s => s.SetTolerances(null, 5m));
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1", lines = new[] { new { purchase_order_line_id = lineId, confirmed_unit_price = 10.4m } } }, HttpStatusCode.Created);
        var beyond = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-2", lines = new[] { new { purchase_order_line_id = lineId, confirmed_unit_price = 10.6m } } }, HttpStatusCode.Created);

        Assert.Equal(("auto_accepted", true), (data.GetProperty("review_status").GetString(), data.GetProperty("has_variance").GetBoolean()));
        Assert.Equal(("pending", true), (beyond.GetProperty("review_status").GetString(), beyond.GetProperty("requires_review").GetBoolean()));
        Assert.Equal(10m, (await factory.LineStateAsync(lineId)).UnitPrice);
    }

    [Fact]
    public async Task Record_WithAQuantityOrPriceVariance_WaitsForAReviewAndLeavesTheOrderUntouched()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfPending");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);

        Assert.Equal(("pending", true, true, "16.00", "-2.0000"), (data.GetProperty("review_status").GetString(), data.GetProperty("has_variance").GetBoolean(), data.GetProperty("requires_review").GetBoolean(), data.GetProperty("price_variance_total").GetString(), data.GetProperty("quantity_variance_total").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("applied_at").ValueKind);
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(("2.0000", "20.0000", "16.00", "-2.0000", "Short"), (line.GetProperty("price_variance").GetString(), line.GetProperty("price_variance_percent").GetString(), line.GetProperty("line_total_variance").GetString(), line.GetProperty("quantity_variance").GetString(), line.GetProperty("variance_reason").GetString()));
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
        Assert.Null((await factory.OrderFulfilmentStateAsync(order)).ConfirmationNumber);
    }

    [Fact]
    public async Task Approve_WithApplyPrice_AppliesQuantitiesAndPricesToTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfApprove");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);
        var id = pending.Id();

        var data = await http.PostForDataAsync(OrderPath(order, $"confirmations/{id}/approve"), new { apply_price = true, notes = " Agreed " }, HttpStatusCode.OK);

        Assert.Equal(("approved", true, "Agreed"), (data.GetProperty("review_status").GetString(), data.GetProperty("price_applied").GetBoolean(), data.GetProperty("review_notes").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_at").ValueKind);
        Assert.Equal("confirmed", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal((120m, 12m, 132m), await factory.OrderTotalsAsync(order));
        var (_, _, confirmed, unitPrice, _) = await factory.LineStateAsync(lineId);
        Assert.Equal(12m, unitPrice);
        Assert.Equal(8m, confirmed!.Value);
        Assert.Equal("SC-1", (await factory.OrderFulfilmentStateAsync(order)).ConfirmationNumber);
    }

    [Fact]
    public async Task Approve_WithoutApplyPrice_KeepsTheOrderPrices()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfNoPrice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);

        using var response = await http.PostNoBodyAsync(OrderPath(order, $"confirmations/{pending.Id()}/approve"));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("approved", false), (data.GetProperty("review_status").GetString(), data.GetProperty("price_applied").GetBoolean()));
        Assert.Equal((100m, 10m, 110m), await factory.OrderTotalsAsync(order));
        Assert.Equal(10m, (await factory.LineStateAsync(lineId)).UnitPrice);
    }

    [Fact]
    public async Task Approve_AndReject_RefuseAConfirmationThatIsNotPending()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfNotPending");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accepted = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1" }, HttpStatusCode.Created);

        using var approve = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{accepted.Id()}/approve"), new { });
        using var reject = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{accepted.Id()}/reject"), new { reason = "Too late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reject.StatusCode);
        Assert.Equal(["review_status"], await approve.ErrorKeysAsync());
        Assert.Equal(["review_status"], await reject.ErrorKeysAsync());
    }

    [Fact]
    public async Task Reject_RecordsTheReasonAndLeavesTheOrderUntouched()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfReject");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);

        var data = await http.PostForDataAsync(OrderPath(order, $"confirmations/{pending.Id()}/reject"), new { reason = "  Prices too high " }, HttpStatusCode.OK);
        using var approveAgain = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{pending.Id()}/approve"), new { });

        Assert.Equal(("rejected", "Prices too high"), (data.GetProperty("review_status").GetString(), data.GetProperty("rejection_reason").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_at").ValueKind);
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approveAgain.StatusCode);
        Assert.Equal((100m, 10m, 110m), await factory.OrderTotalsAsync(order));
    }

    [Fact]
    public async Task Reject_RejectsInvalidReasonsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfRejectBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);
        var path = OrderPath(order, $"confirmations/{pending.Id()}/reject");

        using var empty = await http.PostNoBodyAsync(path);
        using var missing = await http.PostAsJsonAsync(path, new { });
        using var array = await http.PostAsJsonAsync(path, new[] { 1 });
        using var shortReason = await http.PostAsJsonAsync(path, new { reason = "ab" });
        using var longReason = await http.PostAsJsonAsync(path, new { reason = new string('r', 2001) });
        using var typed = await http.PostAsJsonAsync(path, new { reason = 5 });

        Assert.All(new[] { empty, missing, array, shortReason, longReason, typed }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["reason"], await empty.ErrorKeysAsync());
        Assert.Equal(["reason"], await shortReason.ErrorKeysAsync());
        Assert.Equal(["reason"], await longReason.ErrorKeysAsync());
        Assert.Equal(["reason"], await typed.ErrorKeysAsync());
    }

    [Fact]
    public async Task Approve_RejectsInvalidBodiesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfApproveBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);
        var path = OrderPath(order, $"confirmations/{pending.Id()}/approve");

        using var longNotes = await http.PostAsJsonAsync(path, new { notes = new string('n', 2001) });
        using var typed = await http.PostAsJsonAsync(path, new { apply_price = "maybe", notes = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, longNotes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(["notes"], await longNotes.ErrorKeysAsync());
        Assert.Equal(["apply_price", "notes"], await typed.ErrorKeysAsync());
    }

    [Fact]
    public async Task ApproveAndReject_AreForbiddenWhenTheOrderIsNoLongerOpen()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfClosed");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);
        await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.Status), PurchaseOrderStatus.Closed);

        using var approve = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{pending.Id()}/approve"), new { });
        using var reject = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{pending.Id()}/reject"), new { reason = "Whatever" });

        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reject.StatusCode);
    }

    [Fact]
    public async Task ApproveAndReject_OfAnUnknownConfirmationOrOneOfAnotherOrderAre404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConf404");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var other = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var otherLine = Assert.Single(await factory.LineIdsAsync(other));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreign = await http.PostForDataAsync(OrderPath(other, "confirmations"), VarianceBody(otherLine), HttpStatusCode.Created);

        using var unknownApprove = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{Guid.NewGuid()}/approve"), new { });
        using var unknownReject = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{Guid.NewGuid()}/reject"), new { reason = "Whatever" });
        using var wrongOrderApprove = await http.PostAsJsonAsync(OrderPath(order, $"confirmations/{foreign.Id()}/approve"), new { });
        using var unknownOrder = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), $"confirmations/{foreign.Id()}/approve"), new { });

        Assert.Equal(HttpStatusCode.NotFound, unknownApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongOrderApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOrder.StatusCode);
    }

    [Fact]
    public async Task Record_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfBody");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            confirmed_at = "nope",
            confirmed_delivery_date = "x",
            notes = new string('n', 2001),
            lines = new[] { new { confirmed_quantity = -1m, confirmed_unit_price = -1m, confirmed_delivery_date = "bad", variance_reason = new string('v', 256) } },
        };

        using var empty = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new { });
        using var array = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(OrderPath(order, "confirmations"), "{ not json");
        using var invalid = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), body);
        using var typed = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new { confirmation_number = 5, lines = "x" });
        using var longNumber = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new { confirmation_number = new string('c', 81) });

        Assert.All(new[] { empty, array, malformed, invalid, typed, longNumber }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["confirmation_number"], await empty.ErrorKeysAsync());
        Assert.Equal(["confirmation_number"], await array.ErrorKeysAsync());
        Assert.Equal(["confirmation_number", "lines"], await typed.ErrorKeysAsync());
        Assert.Equal(["confirmation_number"], await longNumber.ErrorKeysAsync());
        Assert.Equal(
            ["confirmation_number", "confirmed_at", "confirmed_delivery_date", "lines.0.confirmed_delivery_date", "lines.0.confirmed_quantity", "lines.0.confirmed_unit_price", "lines.0.purchase_order_line_id", "lines.0.variance_reason", "notes"],
            await invalid.ErrorKeysAsync());
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Record_ALineOfAnotherOrderIsAnError()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfForeignLine");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var other = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var otherLine = Assert.Single(await factory.LineIdsAsync(other));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1", lines = new[] { new { purchase_order_line_id = otherLine, confirmed_quantity = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.purchase_order_line_id"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Record_OfAnUnknownOrderIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfOrder404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), "confirmations"), new { confirmation_number = "SC-1" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Record_ASecondPendingConfirmationSupersedesTheFirstOne()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfSupersede");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.PostForDataAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), HttpStatusCode.Created);
        var second = await http.PostForDataAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-2", lines = new[] { new { purchase_order_line_id = lineId, confirmed_quantity = 9m } } }, HttpStatusCode.Created);

        var rows = await http.ReadDataAsync(OrderPath(order, "confirmations"));

        Assert.Equal([second.Id(), first.Id()], rows.EnumerateArray().Select(row => row.Id()));
        var older = rows[1];
        Assert.Equal(("rejected", "Superseded by confirmation SC-2."), (older.GetProperty("review_status").GetString(), older.GetProperty("rejection_reason").GetString()));
        Assert.Equal("pending", rows[0].GetProperty("review_status").GetString());
        Assert.Equal(1, rows[0].GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task Confirmations_IsEmptyWithoutConfirmationsAndMissingOrdersAre404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfNone");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OrderPath(order, "confirmations"));
        using var missing = await http.GetAtAsync(OrderPath(Guid.NewGuid(), "confirmations"));

        Assert.Equal(JsonValueKind.Array, rows.ValueKind);
        Assert.Equal(0, rows.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Record_ApproveAndReject_WithAnIdempotencyKey_RunOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("FulConfIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "conf-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), key);
        using var replay = await http.PostIdempotentAsync(OrderPath(order, "confirmations"), VarianceBody(lineId), key);
        var id = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var approveKey = "approve-" + Guid.NewGuid().ToString("N");
        using var approve = await http.PostIdempotentAsync(OrderPath(order, $"confirmations/{id}/approve"), new { }, approveKey);
        using var approveReplay = await http.PostIdempotentAsync(OrderPath(order, $"confirmations/{id}/approve"), new { }, approveKey);
        var rows = await http.ReadDataAsync(OrderPath(order, "confirmations"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approveReplay.StatusCode);
        Assert.Equal("true", Assert.Single(approveReplay.Headers.GetValues("Idempotent-Replayed")));
        _ = Assert.Single(rows.EnumerateArray());
    }

    private static object VarianceBody(Guid lineId) => new
    {
        confirmation_number = "SC-1",
        lines = new[] { new { purchase_order_line_id = lineId, confirmed_quantity = 8m, confirmed_unit_price = 12m, variance_reason = "Short" } },
    };
}
