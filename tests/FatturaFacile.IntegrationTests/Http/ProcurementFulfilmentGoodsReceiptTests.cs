// <copyright file="ProcurementFulfilmentGoodsReceiptTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentGoodsReceiptTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GoodsReceipt_OfAPartOfTheOrder_MovesItToPartiallyReceived()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcv");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = " DN-7 ", received_date = DateText(0), notes = "Dock 2", lines = new[] { new { purchase_order_line_id = lineId, quantity_received = 4m } } }, HttpStatusCode.Created);

        Assert.Equal((order.ToString(), "DN-7", DateText(0), "passed", false), (data.GetProperty("purchase_order_id").GetString(), data.GetProperty("supplier_delivery_note_ref").GetString(), data.GetProperty("received_date").GetString(), data.GetProperty("inspection_status").GetString(), data.GetProperty("inspection_required").GetBoolean()));
        Assert.False(string.IsNullOrEmpty(data.GetProperty("receipt_number").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("received_by_user_id").ValueKind);
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((lineId.ToString(), 4m, 4m, 0m, "not_required"), (line.GetProperty("purchase_order_line_id").GetString(), line.GetProperty("quantity_received").AsDecimal(), line.GetProperty("quantity_accepted").AsDecimal(), line.GetProperty("quantity_rejected").AsDecimal(), line.GetProperty("inspection_status").GetString()));
        Assert.Equal(10m, line.GetProperty("unit_cost").AsDecimal());
        Assert.Equal("partially_received", (await factory.OrderStateAsync(order)).Status);
        var (received, _, _, _, closed) = await factory.LineStateAsync(lineId);
        Assert.Equal((4m, false), (received, closed));
        var detail = await http.ReadDataAsync($"{OrdersRoot}/{order}");
        _ = Assert.Single(detail.GetProperty("receipts").EnumerateArray());
    }

    [Fact]
    public async Task GoodsReceipt_OfTheRemainingQuantity_CompletesTheOrder()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvFull");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 4m), HttpStatusCode.Created);
        var afterFirst = (await factory.OrderStateAsync(order)).Status;
        _ = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 6m), HttpStatusCode.Created);

        Assert.Equal("partially_received", afterFirst);
        Assert.Equal("received", (await factory.OrderStateAsync(order)).Status);
        var (received, _, _, _, closed) = await factory.LineStateAsync(lineId);
        Assert.Equal((10m, true), (received, closed));
    }

    [Theory]
    [InlineData("approved")]
    [InlineData("confirmed")]
    public async Task GoodsReceipt_OfTheWholeQuantityReceivesTheOrderAtOnce(string status)
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvWhole");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 10m), HttpStatusCode.Created);

        Assert.Equal("received", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task GoodsReceipt_RejectedQuantitiesAreNotReceivedIntoTheOrder()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvReject");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN-1", received_date = DateText(0), lines = new[] { new { purchase_order_line_id = lineId, quantity_received = 5m, quantity_rejected = 2m, rejection_reason = "Damaged" } } }, HttpStatusCode.Created);

        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((3m, 2m, "Damaged"), (line.GetProperty("quantity_accepted").AsDecimal(), line.GetProperty("quantity_rejected").AsDecimal(), line.GetProperty("rejection_reason").GetString()));
        Assert.Equal(3m, (await factory.LineStateAsync(lineId)).Received);
    }

    [Fact]
    public async Task GoodsReceipt_StoresTheTraceabilityAndInspectionData()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvTrace");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            supplier_delivery_note_ref = "DN-1",
            received_date = DateText(0),
            inspection_required = true,
            lines = new object[]
            {
                new { purchase_order_line_id = lineId, quantity_received = 2m, lot_number = "L-1", serial_numbers = new object[] { "A", 7, string.Empty } },
            },
        };

        var data = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), body, HttpStatusCode.Created);
        var single = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN-2", received_date = DateText(0), inspection_status = "conditional", lines = new[] { new { purchase_order_line_id = lineId, quantity_received = 1m, serial_number = "S-1" } } }, HttpStatusCode.Created);

        Assert.Equal(("pending", true), (data.GetProperty("inspection_status").GetString(), data.GetProperty("inspection_required").GetBoolean()));
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(("pending", "L-1"), (line.GetProperty("inspection_status").GetString(), line.GetProperty("lot_number").GetString()));
        Assert.Equal(["A", "7"], line.GetProperty("serial_numbers").EnumerateArray().Select(serial => serial.GetString()));
        Assert.Equal("conditional", single.GetProperty("inspection_status").GetString());
        Assert.Equal(["S-1"], Assert.Single(single.GetProperty("lines").EnumerateArray()).GetProperty("serial_numbers").EnumerateArray().Select(serial => serial.GetString()));
    }

    [Fact]
    public async Task GoodsReceipt_BeyondTheOverReceiptToleranceIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvOver");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 11m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.quantity_accepted"], await response.ErrorKeysAsync());
        Assert.Equal(0m, (await factory.LineStateAsync(lineId)).Received);
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task GoodsReceipt_WithinTheSupplierToleranceIsAccepted()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvTol");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", configure: s => s.SetTolerances(10m, null));
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 11m), HttpStatusCode.Created);

        Assert.Equal(11m, (await factory.LineStateAsync(lineId)).Received);
        Assert.Equal("received", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task GoodsReceipt_AcceptedAndRejectedMustAddUpToTheReceivedQuantity()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvSum");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN-1", received_date = DateText(0), lines = new[] { new { purchase_order_line_id = lineId, quantity_received = 5m, quantity_accepted = 5m, quantity_rejected = 2m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.quantity_accepted"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task GoodsReceipt_ALineOfAnotherOrderIsAnError()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvForeignLine");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var other = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var otherLine = Assert.Single(await factory.LineIdsAsync(other));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), ReceiptBody(otherLine, 1m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.purchase_order_line_id"], await response.ErrorKeysAsync());
        Assert.Equal(0m, (await factory.LineStateAsync(otherLine)).Received);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("pending_approval")]
    [InlineData("rejected")]
    [InlineData("closed")]
    [InlineData("cancelled")]
    [InlineData("received")]
    public async Task GoodsReceipt_IsForbiddenWhenTheOrderIsNotReceivable(string status)
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, string.Equals(status, "received", StringComparison.Ordinal) ? PurchaseOrderStatus.Sent : status);
        if (string.Equals(status, "received", StringComparison.Ordinal))
        {
            await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.Status), status);
        }

        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 1m));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
        Assert.Equal(0m, (await factory.LineStateAsync(lineId)).Received);
    }

    [Fact]
    public async Task GoodsReceipt_TheCreatorOfTheOrderCannotReceiveItsGoods()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvCreator");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (_, email) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(email);
        var order = await owner.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await owner.PostAsJsonAsync(OrderPath(order, "submit-approval"), new { });
        var lineId = Assert.Single(await factory.LineIdsAsync(order));

        using var own = await owner.PostAsJsonAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 1m));
        var data = await second.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 1m), HttpStatusCode.Created);

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("received_by_user_id").ValueKind);
        Assert.Equal(1m, (await factory.LineStateAsync(lineId)).Received);
    }

    [Fact]
    public async Task GoodsReceipt_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvBody");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invalid = new
        {
            supplier_delivery_note_ref = "DN",
            received_date = DateText(0),
            inspection_status = "bad",
            receipt_number = "R-1",
            notes = new string('n', 2001),
            lines = new[]
            {
                new { lot_number = new string('l', 101), serial_number = new string('s', 101), rejection_reason = new string('r', 501), serial_numbers = new[] { "A", "A" } },
            },
        };

        using var empty = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { });
        using var array = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(OrderPath(order, "goods-receipt"), "{ not json");
        using var response = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), invalid);
        using var typed = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN", received_date = "01/02/2026", warehouse_id = "x", inspection_required = "maybe", lines = "x" });
        using var warehouse = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN", received_date = DateText(0), warehouse_id = Guid.NewGuid(), lines = new[] { new { purchase_order_line_id = Guid.NewGuid(), quantity_received = 1m } } });
        using var quantities = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = "DN", received_date = DateText(0), lines = new object[] { new { purchase_order_line_id = Guid.NewGuid(), quantity_received = 0m }, new { purchase_order_line_id = Guid.NewGuid(), quantity_received = 1.00001m, quantity_accepted = -1m, quantity_rejected = 0.00001m } } });
        using var longNote = await http.PostAsJsonAsync(OrderPath(order, "goods-receipt"), new { supplier_delivery_note_ref = new string('d', 101), received_date = DateText(0), lines = new[] { new { purchase_order_line_id = Guid.NewGuid(), quantity_received = 1m } } });

        Assert.All(new[] { empty, array, malformed, response, typed, warehouse, quantities, longNote }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["lines", "received_date", "supplier_delivery_note_ref"], await empty.ErrorKeysAsync());
        Assert.Equal(["lines", "received_date", "supplier_delivery_note_ref"], await array.ErrorKeysAsync());
        Assert.Equal(["inspection_status", "lines.0.lot_number", "lines.0.purchase_order_line_id", "lines.0.quantity_received", "lines.0.rejection_reason", "lines.0.serial_number", "lines.0.serial_numbers.1", "notes", "receipt_number"], await response.ErrorKeysAsync());
        Assert.Equal(["inspection_required", "lines", "received_date", "warehouse_id"], await typed.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await warehouse.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_received", "lines.1.quantity_accepted", "lines.1.quantity_received", "lines.1.quantity_rejected"], await quantities.ErrorKeysAsync());
        Assert.Equal(["supplier_delivery_note_ref"], await longNote.ErrorKeysAsync());
    }

    [Fact]
    public async Task GoodsReceipt_OfAnUnknownOrderIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcv404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), "goods-receipt"), ReceiptBody(Guid.NewGuid(), 1m));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GoodsReceipt_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRcvIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "receipt-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 4m), key);
        using var replay = await http.PostIdempotentAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 4m), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(4m, (await factory.LineStateAsync(lineId)).Received);
    }
}
