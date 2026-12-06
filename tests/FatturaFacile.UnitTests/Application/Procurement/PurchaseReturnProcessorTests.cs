// <copyright file="PurchaseReturnProcessorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReturnProcessorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ProcessAsync_RejectsNullArguments()
    {
        var processor = _harness.Service<PurchaseReturnProcessor>();
        var order = _harness.AddFulfilmentOrder();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => processor.ProcessAsync(null!, new ReturnInput(), _harness.ActingUser, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => processor.ProcessAsync(order, null!, _harness.ActingUser, CancellationToken.None));
    }

    [Fact]
    public async Task ProcessAsync_ACreditReturnRequestsACreditNoteAndKeepsTheOrderStatus()
    {
        var goods = Goods(PurchaseOrderStatus.Received);
        var company = Guid.NewGuid();
        goods.Order.AssignCompany(company);
        var input = new ReturnInput
        {
            ReturnDate = TestDays.Of("2026-12-06"),
            PurchaseReceiptId = goods.Receipt.Id,
            SupplierId = goods.Order.SupplierId,
            Reason = "Wrong item",
            Notes = "Collect on Monday",
            Lines = [new ReturnLineInput { PurchaseOrderLineId = goods.Line.Id, QuantityReturned = 3m, Reason = "Cracked" }],
        };

        var (purchaseReturn, lines) = await Return(goods.Order, input);

        Assert.Equal(("PO-2026-0001", goods.Order.Id, goods.Order.SupplierId, TestDays.Of("2026-12-06"), _harness.ActingUser), (purchaseReturn.ReturnNumber, purchaseReturn.PurchaseOrderId, purchaseReturn.SupplierId, purchaseReturn.ReturnDate, purchaseReturn.ReturnedByUserId));
        Assert.Equal((PurchaseReturnStatuses.CreditRequested, (DateTime?)_harness.Now, goods.Receipt.Id, 15m), (purchaseReturn.Status, purchaseReturn.CreditNoteRequestedAt, purchaseReturn.PurchaseReceiptId, purchaseReturn.TotalAmount));
        Assert.Equal((_harness.Tenant, company, "Wrong item", "Collect on Monday"), (purchaseReturn.TenantId, purchaseReturn.CompanyId, purchaseReturn.Reason, purchaseReturn.Notes));
        var written = Assert.Single(lines);
        Assert.Equal((goods.Line.Id, goods.ReceiptLine.Id, 3m, 5m, 15m, "Cracked"), (written.PurchaseOrderLineId, written.PurchaseReceiptLineId, written.QuantityReturned, written.UnitPrice, written.LineTotal, written.Reason));
        Assert.Equal(_harness.Tenant, written.TenantId);
        Assert.Equal((3m, 10m), (goods.Line.QuantityReturned, goods.Line.QuantityReceived));
        Assert.Equal(3m, goods.ReceiptLine.QuantityReturned);
        Assert.Equal(PurchaseOrderStatus.Received, goods.Order.Status);
        Assert.Same(purchaseReturn, Assert.Single(_harness.Repository<PurchaseReturn>().Added));
        Assert.Same(written, Assert.Single(_harness.Repository<PurchaseReturnLine>().Added));
        var recorded = Assert.Single(_harness.Events);
        Assert.Equal(("return_created", goods.Order.Id), (recorded.Name, recorded.DocumentId));
        Assert.Equal("PO-2026-0001", recorded.Payload!["return_number"]);
        Assert.Equal(15m, (decimal)recorded.Payload["total"]!);
    }

    [Fact]
    public async Task ProcessAsync_TheTypeDefaultsToCredit()
    {
        var goods = Goods();

        var (purchaseReturn, _) = await Return(goods.Order, Input(goods, 1m, type: PurchaseReturnStatuses.CreditType));

        Assert.Equal(PurchaseReturnStatuses.CreditRequested, purchaseReturn.Status);
    }

    [Fact]
    public async Task ProcessAsync_AReplacementReturnTakesTheGoodsOutOfTheReceivedQuantityAndReopensTheOrder()
    {
        var goods = Goods(PurchaseOrderStatus.Received);

        var (purchaseReturn, _) = await Return(goods.Order, Input(goods, 3m, type: PurchaseReturnStatuses.ReplacementType));

        Assert.Equal((PurchaseReturnStatuses.ReplacementRequested, null), (purchaseReturn.Status, purchaseReturn.CreditNoteRequestedAt));
        Assert.Equal((7m, 0m, false), (goods.Line.QuantityReceived, goods.Line.QuantityReturned, goods.Line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, goods.Order.Status);
    }

    [Fact]
    public async Task ProcessAsync_AReplacementOfEverythingMovesTheOrderBackToItsStatusWhenNothingRemainsReceived()
    {
        var goods = Goods(PurchaseOrderStatus.Received);

        _ = await Return(goods.Order, Input(goods, 10m, type: PurchaseReturnStatuses.ReplacementType));

        Assert.Equal((0m, false), (goods.Line.QuantityReceived, goods.Line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.Received, goods.Order.Status);
    }

    [Fact]
    public async Task ProcessAsync_AReplacementOfAnOrderThatCannotMoveIsRefused()
    {
        var goods = Goods(PurchaseOrderStatus.Cancelled);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, Input(goods, 3m, type: PurchaseReturnStatuses.ReplacementType)));

        Assert.Equal("A document in status cancelled cannot move to partially_received.", Assert.Single(error.Errors["status"]));
    }

    [Fact]
    public async Task ProcessAsync_AReturnForAnotherSupplierIsRefused()
    {
        var goods = Goods();
        var input = new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), SupplierId = Guid.NewGuid(), Lines = [] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, input));

        Assert.Equal("Goods go back to the supplier of the order.", Assert.Single(error.Errors["supplier_id"]));
        Assert.Empty(_harness.Repository<PurchaseReturn>().Added);
    }

    [Fact]
    public async Task ProcessAsync_WithoutLinesWritesAnEmptyReturn()
    {
        var goods = Goods();

        var (purchaseReturn, lines) = await Return(goods.Order, new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), Lines = null });

        Assert.Empty(lines);
        Assert.Equal(0m, purchaseReturn.TotalAmount);
        Assert.Equal(0m, (decimal)Assert.Single(_harness.Events).Payload!["total"]!);
    }

    [Fact]
    public async Task ProcessAsync_ALineNamesItsReceiptLineExplicitly()
    {
        var goods = Goods();
        var second = _harness.AddPurchaseReceipt(goods.Order, "RCV-2");
        var secondLine = _harness.AddPurchaseReceiptLine(second, goods.Line, 4m, 4m);
        var input = new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), Lines = [new ReturnLineInput { PurchaseReceiptLineId = secondLine.Id, QuantityReturned = 2m }] };

        var (_, lines) = await Return(goods.Order, input);

        Assert.Equal(secondLine.Id, Assert.Single(lines).PurchaseReceiptLineId);
        Assert.Equal((2m, 0m), (secondLine.QuantityReturned, goods.ReceiptLine.QuantityReturned));
    }

    [Fact]
    public async Task ProcessAsync_AnUnknownReceiptLineIsRefused()
    {
        var goods = Goods();
        var input = new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), Lines = [new ReturnLineInput { PurchaseReceiptLineId = Guid.NewGuid(), QuantityReturned = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, input));

        Assert.Equal("Line 1 names no received goods of this order.", Assert.Single(error.Errors["lines.0.purchase_receipt_line_id"]));
    }

    [Fact]
    public async Task ProcessAsync_AReceiptLineOfAnotherOrderIsRefused()
    {
        var goods = Goods();
        var other = Goods();
        var input = new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), Lines = [new ReturnLineInput { PurchaseReceiptLineId = other.ReceiptLine.Id, QuantityReturned = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, input));

        Assert.Contains("lines.0.purchase_receipt_line_id", error.Errors.Keys);
    }

    [Fact]
    public async Task ProcessAsync_ByOrderLineTheLatestReceiptWithReturnableGoodsIsChosen()
    {
        var goods = Goods();
        goods.ReceiptLine.StampCreated(_harness.Now.AddHours(-2), null);
        var second = _harness.AddPurchaseReceipt(goods.Order, "RCV-2");
        var secondLine = _harness.AddPurchaseReceiptLine(second, goods.Line, 5m, 5m);
        secondLine.StampCreated(_harness.Now.AddHours(-1), null);

        var (_, first) = await Return(goods.Order, Input(goods, 1m));
        var (_, next) = await Return(goods.Order, Input(goods, 1m));
        secondLine.RecordReturned(3m);
        var (_, last) = await Return(goods.Order, Input(goods, 1m));

        Assert.Equal(secondLine.Id, Assert.Single(first).PurchaseReceiptLineId);
        Assert.Equal(secondLine.Id, Assert.Single(next).PurchaseReceiptLineId);
        Assert.Equal(goods.ReceiptLine.Id, Assert.Single(last).PurchaseReceiptLineId);
    }

    [Fact]
    public async Task ProcessAsync_ByOrderLineTheGivenReceiptRestrictsTheChoice()
    {
        var goods = Goods();
        goods.ReceiptLine.StampCreated(_harness.Now.AddHours(-2), null);
        var second = _harness.AddPurchaseReceipt(goods.Order, "RCV-2");
        var secondLine = _harness.AddPurchaseReceiptLine(second, goods.Line, 5m, 5m);
        secondLine.StampCreated(_harness.Now.AddHours(-1), null);
        var input = new ReturnInput
        {
            ReturnDate = TestDays.Of("2026-12-06"),
            PurchaseReceiptId = goods.Receipt.Id,
            Lines = [new ReturnLineInput { PurchaseOrderLineId = goods.Line.Id, QuantityReturned = 1m }],
        };

        var (_, lines) = await Return(goods.Order, input);

        Assert.Equal(goods.ReceiptLine.Id, Assert.Single(lines).PurchaseReceiptLineId);
    }

    [Fact]
    public async Task ProcessAsync_ByOrderLineAFullyReturnedReceiptLineIsNotFound()
    {
        var goods = Goods();
        goods.ReceiptLine.RecordReturned(10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, Input(goods, 1m)));

        Assert.Equal("Line 1 names no received goods of this order.", Assert.Single(error.Errors["lines.0.purchase_receipt_line_id"]));
    }

    [Fact]
    public async Task ProcessAsync_ByOrderLineWithoutAnyReceiptIsNotFound()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var input = new ReturnInput { ReturnDate = TestDays.Of("2026-12-06"), Lines = [new ReturnLineInput { PurchaseOrderLineId = line.Id, QuantityReturned = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(order, input));

        Assert.Contains("lines.0.purchase_receipt_line_id", error.Errors.Keys);
    }

    [Fact]
    public async Task ProcessAsync_ReturningMoreThanTheReturnableQuantityIsRefused()
    {
        var goods = Goods();
        goods.ReceiptLine.RecordReturned(4m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Return(goods.Order, Input(goods, 6.5m)));

        Assert.Equal("Line 1: at most 6.0000 can still be returned from this receipt.", Assert.Single(error.Errors["lines.0.quantity_returned"]));
    }

    [Fact]
    public async Task ProcessAsync_ReturningExactlyTheReturnableQuantityIsAccepted()
    {
        var goods = Goods();
        goods.ReceiptLine.RecordReturned(4m);

        var (purchaseReturn, _) = await Return(goods.Order, Input(goods, 6m));

        Assert.Equal((10m, 30m), (goods.ReceiptLine.QuantityReturned, purchaseReturn.TotalAmount));
    }

    [Fact]
    public async Task ProcessAsync_TheQuantityIsRoundedAndTheTotalSumsTheRoundedLines()
    {
        var goods = Goods();
        var line2 = _harness.AddFulfilmentLine(goods.Order, 10m, 5m);
        line2.RecordReceived(10m, 10m, true);
        _ = _harness.AddPurchaseReceiptLine(goods.Receipt, line2, 10m, 10m);
        var input = new ReturnInput
        {
            ReturnDate = TestDays.Of("2026-12-06"),
            Lines =
            [
                new ReturnLineInput { PurchaseOrderLineId = goods.Line.Id, QuantityReturned = 0.33333m },
                new ReturnLineInput { PurchaseOrderLineId = line2.Id, QuantityReturned = 2m },
            ],
        };

        var (purchaseReturn, lines) = await Return(goods.Order, input);

        Assert.Equal([0.3333m, 2m], lines.Select(l => l.QuantityReturned));
        Assert.Equal([1.67m, 10m], lines.Select(l => l.LineTotal));
        Assert.Equal(11.67m, purchaseReturn.TotalAmount);
    }

    [Fact]
    public async Task ProcessAsync_PricesTheLineWithTheOrderPriceWhateverTheRequestSays()
    {
        var goods = Goods(PurchaseOrderStatus.Received);
        var input = Input(goods, 2m) with { Lines = [new ReturnLineInput { PurchaseOrderLineId = goods.Line.Id, QuantityReturned = 2m, UnitPrice = 99m }] };

        var (purchaseReturn, lines) = await Return(goods.Order, input);

        var written = Assert.Single(lines);
        Assert.Equal((5m, 10m, 10m), (written.UnitPrice, written.LineTotal, purchaseReturn.TotalAmount));
    }

    private static ReturnInput Input(ReceivedGoods goods, decimal quantity, string? type = null) => new()
    {
        ReturnDate = TestDays.Of("2026-12-06"),
        ReturnType = type,
        Lines = [new ReturnLineInput { PurchaseOrderLineId = goods.Line.Id, QuantityReturned = quantity }],
    };

    private ReceivedGoods Goods(string status = PurchaseOrderStatus.Approved)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order);
        line.RecordReceived(10m, 10m, true);
        var receipt = _harness.AddPurchaseReceipt(order);
        return new ReceivedGoods(order, line, receipt, _harness.AddPurchaseReceiptLine(receipt, line, 10m, 10m));
    }

    private Task<(PurchaseReturn Return, IReadOnlyList<PurchaseReturnLine> Lines)> Return(PurchaseOrder order, ReturnInput input) =>
        _harness.Service<PurchaseReturnProcessor>().ProcessAsync(order, input, _harness.ActingUser, CancellationToken.None);

    private sealed record ReceivedGoods(PurchaseOrder Order, PurchaseOrderLine Line, PurchaseReceipt Receipt, PurchaseReceiptLine ReceiptLine);
}
