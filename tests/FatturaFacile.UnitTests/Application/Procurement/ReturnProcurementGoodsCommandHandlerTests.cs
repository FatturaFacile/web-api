// <copyright file="ReturnProcurementGoodsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReturnProcurementGoodsCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    /// <summary>
    /// The entry of the returned goods is booked and linked to the return.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task Handle_BooksTheReturnedGoodsAndKeepsTheEntry()
    {
        var (order, line, _) = Received();
        var entry = Guid.NewGuid();
        _harness.PurchaseReturnJournal
            .Setup(j => j.PostAsync(It.IsAny<PurchaseReturn>(), It.IsAny<IReadOnlyList<PurchaseReturnLine>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entry);

        var dto = await _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 4m))));

        Assert.Equal(entry, Assert.Single(_harness.Repository<PurchaseReturn>().Items, r => r.Id == dto.Id).JournalEntryId);
    }

    [Fact]
    public async Task Handle_ReturnsTheGoodsForACreditAndPresentsTheReturnWithItsLines()
    {
        var (order, line, receiptLine) = Received();

        var dto = await _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 4m))));

        Assert.Equal((order.Id, order.SupplierId, new DateOnly(2026, 12, 3), PurchaseReturnStatuses.CreditRequested, 20m), (dto.PurchaseOrderId, dto.SupplierId, dto.ReturnDate, dto.Status, dto.TotalAmount));
        var row = Assert.Single(dto.Lines!);
        Assert.Equal((line.Id, receiptLine.Id, "4.0000", "5.0000", "20.00"), (row.PurchaseOrderLineId, row.PurchaseReceiptLineId, row.QuantityReturned, row.UnitPrice, row.LineTotal));
        Assert.Equal(4m, receiptLine.QuantityReturned);
        Assert.Equal(4m, line.QuantityReturned);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_AReplacementReturnTakesTheGoodsBackOutOfTheReceivedQuantity()
    {
        var (order, line, _) = Received();

        var dto = await _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 4m)) with { ReturnType = "replacement" }));

        Assert.Equal(PurchaseReturnStatuses.ReplacementRequested, dto.Status);
        Assert.Equal(6m, line.QuantityReceived);
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
    }

    [Fact]
    public async Task Handle_JournalsTheReturn()
    {
        var (order, line, _) = Received();

        var dto = await _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 2m))));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal("return_created", recorded.Name);
        Assert.Equal(dto.ReturnNumber, recorded.Payload!["return_number"]);
        Assert.Equal(10m, recorded.Payload["total"]);
    }

    [Fact]
    public async Task Handle_RefusesAnUnauthenticatedCaller()
    {
        var (order, line, _) = Received();
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 1m)))));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsWhenMoreThanTheReturnableQuantityIsReturnedAndSavesNothing()
    {
        var (order, line, _) = Received();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ReturnProcurementGoodsCommand(order.Id, Input(Line(line.Id, 11m)))));

        Assert.Equal("lines.0.quantity_returned", Assert.Single(error.Errors.Keys));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReturnProcurementGoodsCommand(Guid.NewGuid(), Input(Line(Guid.NewGuid(), 1m)))));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ReturnProcurementGoodsCommand, PurchaseReturnDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static ReturnInput Input(params ReturnLineInput[] lines) => new() { ReturnDate = new DateOnly(2026, 12, 3), Lines = lines };

    private static ReturnLineInput Line(Guid orderLineId, decimal returned) => new() { PurchaseOrderLineId = orderLineId, QuantityReturned = returned };

    private (PurchaseOrder Order, PurchaseOrderLine Line, PurchaseReceiptLine ReceiptLine) Received()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Received);
        var line = _harness.AddFulfilmentLine(order);
        line.RecordReceived(10m, 10m, closed: true);
        var receipt = _harness.AddPurchaseReceipt(order);
        var receiptLine = _harness.AddPurchaseReceiptLine(receipt, line);
        return (order, line, receiptLine);
    }
}
