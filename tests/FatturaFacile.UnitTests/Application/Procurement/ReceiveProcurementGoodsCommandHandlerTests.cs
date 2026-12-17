// <copyright file="ReceiveProcurementGoodsCommandHandlerTests.cs" company="Fattura Facile">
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

public sealed class ReceiveProcurementGoodsCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReceivesTheGoodsAndPresentsTheReceiptWithItsLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m))));

        Assert.Equal((order.Id, _harness.ActingUser, new DateOnly(2026, 12, 2), "DN-1"), (dto.PurchaseOrderId, dto.ReceivedByUserId, dto.ReceivedDate, dto.SupplierDeliveryNoteRef));
        Assert.StartsWith("PO-2026-", dto.ReceiptNumber, StringComparison.Ordinal);
        var row = Assert.Single(dto.Lines!);
        Assert.Equal((line.Id, "10.0000", "10.0000", "0.0000"), (row.PurchaseOrderLineId, row.QuantityReceived, row.QuantityAccepted, row.QuantityRejected));
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    /// <summary>
    /// The accrual of the receipt is booked with its lines.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task Handle_BooksTheAccrualOfTheReceipt()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 4m))));

        _harness.GoodsReceiptJournal.Verify(
            j => j.PostAsync(It.Is<PurchaseReceipt>(r => r.Id == dto.Id), It.Is<IReadOnlyList<PurchaseReceiptLine>>(l => l.Count == 1), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_APartialReceiptMovesTheOrderToPartiallyReceived()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var line = _harness.AddFulfilmentLine(order);

        _ = await _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 4m))));

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Equal(4m, line.QuantityReceived);
    }

    [Fact]
    public async Task Handle_JournalsTheReceipt()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m))));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal("goods_received", recorded.Name);
        Assert.Equal(dto.ReceiptNumber, recorded.Payload!["receipt_number"]);
        Assert.Equal(1, recorded.Payload["lines_count"]);
    }

    [Fact]
    public async Task Handle_RefusesAnUnauthenticatedCaller()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m)))));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TheCreatorOfTheOrderCannotReceiveItsGoods()
    {
        var order = _harness.AddFulfilmentOrder(creator: _harness.ActingUser);
        var line = _harness.AddFulfilmentLine(order);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m)))));

        Assert.Equal("purchase_order_not_receivable", error.Code);
        Assert.Empty(_harness.Repository<PurchaseReceipt>().Items);
    }

    [Fact]
    public async Task Handle_ANotherUserThanTheCreatorMayReceive()
    {
        var order = _harness.AddFulfilmentOrder(creator: Guid.NewGuid());
        var line = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m))));

        Assert.Equal(_harness.ActingUser, dto.ReceivedByUserId);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotReceiveGoods(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(line.Id, 10m)))));

        Assert.Equal("purchase_order_not_receivable", error.Code);
        Assert.Equal(status, order.Status);
    }

    [Fact]
    public async Task Handle_FailsWhenALineDoesNotBelongToTheOrderAndSavesNothing()
    {
        var order = _harness.AddFulfilmentOrder();
        _ = _harness.AddFulfilmentLine(order);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ReceiveProcurementGoodsCommand(order.Id, Input(Line(Guid.NewGuid(), 1m)))));

        Assert.Equal("lines.0.purchase_order_line_id", Assert.Single(error.Errors.Keys));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReceiveProcurementGoodsCommand(Guid.NewGuid(), Input(Line(Guid.NewGuid(), 1m)))));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ReceiveProcurementGoodsCommand, PurchaseReceiptDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static ReceiptInput Input(params ReceiptLineInput[] lines) => new()
    {
        SupplierDeliveryNoteRef = "DN-1",
        ReceivedDate = new DateOnly(2026, 12, 2),
        Lines = lines,
    };

    private static ReceiptLineInput Line(Guid orderLineId, decimal received) => new() { PurchaseOrderLineId = orderLineId, QuantityReceived = received };
}
