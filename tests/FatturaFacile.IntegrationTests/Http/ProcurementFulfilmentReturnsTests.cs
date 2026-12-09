// <copyright file="ProcurementFulfilmentReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Return_ByDefaultIsACreditReturnThatKeepsTheReceivedQuantity()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRet");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);

        var data = await http.PostForDataAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 3m), HttpStatusCode.Created);

        Assert.Equal((received.Order.ToString(), supplier.ToString(), "credit_requested", 30m, DateText(0)), (data.GetProperty("purchase_order_id").GetString(), data.GetProperty("supplier_id").GetString(), data.GetProperty("status").GetString(), data.GetProperty("total_amount").AsDecimal(), data.GetProperty("return_date").GetString()));
        Assert.False(string.IsNullOrEmpty(data.GetProperty("return_number").GetString()));
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((3m, 10m, 30m, received.ReceiptLine), (line.GetProperty("quantity_returned").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("line_total").AsDecimal(), line.GetProperty("purchase_receipt_line_id").GetString()));
        var (receivedQuantity, returnedQuantity, _, _, _) = await factory.LineStateAsync(received.LineId);
        Assert.Equal((10m, 3m), (receivedQuantity, returnedQuantity));
        Assert.Equal("received", (await factory.OrderStateAsync(received.Order)).Status);
    }

    [Fact]
    public async Task Return_AsAReplacementReducesTheReceivedQuantityAndReopensTheOrder()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetRepl");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);

        var data = await http.PostForDataAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 4m, "replacement"), HttpStatusCode.Created);

        Assert.Equal("replacement_requested", data.GetProperty("status").GetString());
        var (receivedQuantity, returnedQuantity, _, _, closed) = await factory.LineStateAsync(received.LineId);
        Assert.Equal((6m, 0m, false), (receivedQuantity, returnedQuantity, closed));
        Assert.Equal("partially_received", (await factory.OrderStateAsync(received.Order)).Status);
    }

    [Fact]
    public async Task Return_ByReceiptLineAndReceiptStoresTheReasonAndNotes()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetByLine");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);

        var data = await http.PostForDataAsync(
            OrderPath(received.Order, "returns"),
            new { purchase_receipt_id = received.Receipt, supplier_id = supplier, return_date = DateText(0), return_type = "credit", reason = " Defective ", notes = "Pallet 4", lines = new[] { new { purchase_receipt_line_id = received.ReceiptLine, quantity_returned = 2m, reason = "Cracked" } } },
            HttpStatusCode.Created);

        Assert.Equal("Defective", data.GetProperty("reason").GetString());
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((received.ReceiptLine, "Cracked", received.LineId.ToString()), (line.GetProperty("purchase_receipt_line_id").GetString(), line.GetProperty("reason").GetString(), line.GetProperty("purchase_order_line_id").GetString()));
    }

    [Fact]
    public async Task Return_OfMoreThanWhatIsLeftToReturnIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetOver");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);

        using var tooMany = await http.PostAsJsonAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 11m));
        _ = await http.PostForDataAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 6m), HttpStatusCode.Created);
        using var rest = await http.PostAsJsonAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 5m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rest.StatusCode);
        Assert.Equal(["lines.0.quantity_returned"], await tooMany.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_returned"], await rest.ErrorKeysAsync());
        Assert.Equal(6m, (await factory.LineStateAsync(received.LineId)).Returned);
    }

    [Fact]
    public async Task Return_OfGoodsThatWereNeverReceivedIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetNone");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var byOrderLine = await http.PostAsJsonAsync(OrderPath(order, "returns"), ReturnBody(lineId, 1m));
        using var byReceiptLine = await http.PostAsJsonAsync(OrderPath(order, "returns"), new { return_date = DateText(0), lines = new[] { new { purchase_receipt_line_id = Guid.NewGuid(), quantity_returned = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, byOrderLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, byReceiptLine.StatusCode);
        Assert.Equal(["lines.0.purchase_receipt_line_id"], await byOrderLine.ErrorKeysAsync());
        Assert.Equal(["lines.0.purchase_receipt_line_id"], await byReceiptLine.ErrorKeysAsync());
    }

    [Fact]
    public async Task Return_AgainstTheReceiptOfAnotherOrderDoesNotMatchTheGoods()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetOtherRcpt");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await ReceiveNewOrderAsync(http, world.Tenant, supplier);
        var second = await ReceiveNewOrderAsync(http, world.Tenant, supplier);

        using var response = await http.PostAsJsonAsync(OrderPath(first.Order, "returns"), new { purchase_receipt_id = second.Receipt, return_date = DateText(0), lines = new[] { new { purchase_order_line_id = first.LineId, quantity_returned = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.purchase_receipt_line_id"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Return_ToAnotherSupplierOrWithAnUnknownReceiptIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetSupplier");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);
        var lines = new[] { new { purchase_order_line_id = received.LineId, quantity_returned = 1m } };

        using var otherSupplier = await http.PostAsJsonAsync(OrderPath(received.Order, "returns"), new { supplier_id = Guid.NewGuid(), return_date = DateText(0), lines });
        using var unknownReceipt = await http.PostAsJsonAsync(OrderPath(received.Order, "returns"), new { purchase_receipt_id = Guid.NewGuid(), return_date = DateText(0), lines });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownReceipt.StatusCode);
        Assert.Equal(["supplier_id"], await otherSupplier.ErrorKeysAsync());
        Assert.Equal(["purchase_receipt_id"], await unknownReceipt.ErrorKeysAsync());
        Assert.Equal(0m, (await factory.LineStateAsync(received.LineId)).Returned);
    }

    [Fact]
    public async Task Return_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetBody");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invalid = new
        {
            return_date = DateText(0),
            return_type = "swap",
            reason = new string('r', 256),
            notes = new string('n', 2001),
            lines = new[] { new { quantity_returned = 0m, unit_price = -1m, reason = new string('x', 256) } },
        };

        using var empty = await http.PostAsJsonAsync(OrderPath(order, "returns"), new { });
        using var array = await http.PostAsJsonAsync(OrderPath(order, "returns"), new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(OrderPath(order, "returns"), "{ not json");
        using var response = await http.PostAsJsonAsync(OrderPath(order, "returns"), invalid);
        using var typed = await http.PostAsJsonAsync(OrderPath(order, "returns"), new { return_date = "x", purchase_receipt_id = "x", return_type = 5, lines = "x" });

        Assert.All(new[] { empty, array, malformed, response, typed }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["lines", "return_date"], await empty.ErrorKeysAsync());
        Assert.Equal(["lines", "return_date"], await array.ErrorKeysAsync());
        Assert.Equal(["lines.0.purchase_order_line_id", "lines.0.quantity_returned", "lines.0.reason", "lines.0.unit_price", "notes", "reason", "return_type"], await response.ErrorKeysAsync());
        Assert.Equal(["lines", "purchase_receipt_id", "return_date", "return_type"], await typed.ErrorKeysAsync());
    }

    [Fact]
    public async Task Return_OfAnUnknownOrderIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRet404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), "returns"), ReturnBody(Guid.NewGuid(), 1m));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Return_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRetIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var received = await ReceiveNewOrderAsync(http, world.Tenant, supplier);
        var key = "return-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 3m), key);
        using var replay = await http.PostIdempotentAsync(OrderPath(received.Order, "returns"), ReturnBody(received.LineId, 3m), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(3m, (await factory.LineStateAsync(received.LineId)).Returned);
    }

    private async Task<ReceivedOrder> ReceiveNewOrderAsync(HttpClient http, Guid tenant, Guid supplier)
    {
        var order = await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        var receipt = await http.PostForDataAsync(OrderPath(order, "goods-receipt"), ReceiptBody(lineId, 10m), HttpStatusCode.Created);
        var receiptLine = Assert.Single(receipt.GetProperty("lines").EnumerateArray()).Id();
        return new ReceivedOrder(order, lineId, Guid.Parse(receipt.Id()), receiptLine);
    }

    private sealed record ReceivedOrder(Guid Order, Guid LineId, Guid Receipt, string ReceiptLine);
}
