// <copyright file="CancelProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CancelProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CancelsTheOrderWithTheDefaultReason()
    {
        var order = Order();

        var dto = await _harness.Send(new CancelProcurementOrderCommand(order.Id, Reason: null));

        Assert.Equal(PurchaseOrderStatus.Cancelled, dto.Status);
        var (DocumentType, DocumentId, Name, Payload) = Assert.Single(_harness.Events);
        Assert.Equal(("cancelled", CancelProcurementOrderCommandHandler.DefaultReason), (Name, Payload!["reason"]));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("  ")]
    [InlineData("")]
    public async Task Handle_ABlankReasonFallsBackToTheDefault(string reason)
    {
        var order = Order();

        _ = await _harness.Send(new CancelProcurementOrderCommand(order.Id, reason));

        Assert.Equal(CancelProcurementOrderCommandHandler.DefaultReason, Assert.Single(_harness.Events).Payload!["reason"]);
    }

    [Fact]
    public async Task Handle_RecordsTheGivenReasonTrimmed()
    {
        var order = Order();

        _ = await _harness.Send(new CancelProcurementOrderCommand(order.Id, " Supplier closed "));

        Assert.Equal("Supplier closed", Assert.Single(_harness.Events).Payload!["reason"]);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Closed)]
    public async Task Handle_RefusesTheStatusesTheMachineDoesNotLetCancel(string status)
    {
        var order = Order();
        ProcurementHarness.ForceStatus(order, status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new CancelProcurementOrderCommand(order.Id, Reason: null)));

        Assert.Equal("purchase_order_not_cancellable", error.Code);
        Assert.Equal(status, order.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesAnOrderWithReceivedQuantity()
    {
        var order = Order(PurchaseOrderStatus.Approved);
        _ = _harness.AddOrderLine(order, 5m, 10m, l => ProcurementHarness.SetProperty(l, nameof(PurchaseOrderLine.QuantityReceived), 1m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CancelProcurementOrderCommand(order.Id, Reason: null)));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Handle_ReleasesTheAgreementConsumptionAndTheBudget()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 100m, null));
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(100m));
        contractLine.Release(10m);
        var order = Order(PurchaseOrderStatus.Approved);
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.BudgetCommittedAmount), 50m);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsBudgetEncumbered), true);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsLocked), true);
        _ = _harness.AddOrderLine(order, 5m, 10m, l => l.LinkSources(supplierCatalogId: null, contractLine.Id));

        var dto = await _harness.Send(new CancelProcurementOrderCommand(order.Id, Reason: null));

        Assert.Equal((PurchaseOrderStatus.Cancelled, false, false, "0.00"), (dto.Status, dto.IsLocked, dto.IsBudgetEncumbered, dto.BudgetCommittedAmount));
        Assert.Equal((5m, 50m), (contractLine.ReleasedQuantity, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelProcurementOrderCommand(Guid.NewGuid(), Reason: null)));

    private PurchaseOrder Order(string status = PurchaseOrderStatus.Draft)
    {
        var supplier = _harness.AddSupplier();
        return _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01", status: status);
    }
}
