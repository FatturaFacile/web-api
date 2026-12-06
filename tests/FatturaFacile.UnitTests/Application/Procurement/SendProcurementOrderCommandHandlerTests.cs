// <copyright file="SendProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SendProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    public async Task Handle_SendsADraftOrAnApprovedOrder(string status)
    {
        var order = Order(status);

        var dto = await _harness.Send(new SendProcurementOrderCommand(order.Id));

        Assert.Equal((PurchaseOrderStatus.Sent, _harness.Now), (dto.Status, dto.SentAt));
        Assert.Equal("sent", Assert.Single(_harness.Events).Name);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Sent)]
    public async Task Handle_RefusesAnOrderThatCannotMoveToSent(string status)
    {
        var order = Order(PurchaseOrderStatus.Draft);
        ProcurementHarness.ForceStatus(order, status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new SendProcurementOrderCommand(order.Id)));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Null(order.SentAt);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SendProcurementOrderCommand(Guid.NewGuid())));

    private PurchaseOrder Order(string status)
    {
        var supplier = _harness.AddSupplier();
        return _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01", status: status);
    }
}
