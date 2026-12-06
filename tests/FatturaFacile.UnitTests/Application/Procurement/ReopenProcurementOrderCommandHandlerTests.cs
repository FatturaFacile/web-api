// <copyright file="ReopenProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReopenProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReopensAnOrderWithoutReceivedGoodsAsApproved()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);
        _ = _harness.AddFulfilmentLine(order);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.ClosedAt), _harness.Now);

        var dto = await _harness.Send(new ReopenProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.Approved, dto.Status);
        Assert.Null(order.ClosedAt);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ReopensAnOrderWithReceivedGoodsAsPartiallyReceived()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);
        _ = _harness.AddFulfilmentLine(order);
        _ = _harness.AddOrderLine(order, 4m, 5m, l => ProcurementHarness.SetProperty(l, nameof(PurchaseOrderLine.QuantityReceived), 1m));

        var dto = await _harness.Send(new ReopenProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, dto.Status);
        Assert.Equal(2, dto.Lines.Count);
    }

    [Fact]
    public async Task Handle_IgnoresTheReceivedQuantityOfOtherOrders()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);
        _ = _harness.AddFulfilmentLine(order);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);
        _ = _harness.AddOrderLine(other, 4m, 5m, l => ProcurementHarness.SetProperty(l, nameof(PurchaseOrderLine.QuantityReceived), 1m));

        var dto = await _harness.Send(new ReopenProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.Approved, dto.Status);
    }

    [Fact]
    public async Task Handle_JournalsTheReopeningWithoutAPayload()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);

        _ = await _harness.Send(new ReopenProcurementOrderCommand(order.Id));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "reopened"), (recorded.DocumentId, recorded.Name));
        Assert.Null(recorded.Payload);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesAnOrderThatIsNotClosed(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ReopenProcurementOrderCommand(order.Id)));

        Assert.Equal("purchase_order_not_reopenable", error.Code);
        Assert.Equal(status, order.Status);
        Assert.Empty(_harness.Events);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReopenProcurementOrderCommand(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ReopenProcurementOrderCommand, PurchaseOrderDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
