// <copyright file="CloseProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CloseProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Received)]
    public async Task Handle_ClosesTheOrderAndStampsTheClosingMoment(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new CloseProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.Closed, dto.Status);
        Assert.Equal(PurchaseOrderStatus.Closed, order.Status);
        Assert.Equal(_harness.Now, order.ClosedAt);
        Assert.Single(dto.Lines);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_JournalsTheClosingWithoutAPayload()
    {
        var order = _harness.AddFulfilmentOrder();

        _ = await _harness.Send(new CloseProcurementOrderCommand(order.Id));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "closed"), (recorded.DocumentId, recorded.Name));
        Assert.Null(recorded.Payload);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Rejected)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    [InlineData(PurchaseOrderStatus.Closed)]
    public async Task Handle_RefusesTheStatusesThatCannotBeClosed(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new CloseProcurementOrderCommand(order.Id)));

        Assert.Equal("purchase_order_not_closable", error.Code);
        Assert.Equal(status, order.Status);
        Assert.Empty(_harness.Events);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CloseProcurementOrderCommand(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<CloseProcurementOrderCommand, PurchaseOrderDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
