// <copyright file="DeleteProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RemovesTheDraftAndReleasesTheAgreementConsumption()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 100m, null));
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(100m));
        contractLine.Release(5m);
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        _ = _harness.AddOrderLine(order, 5m, 10m, l => l.LinkSources(supplierCatalogId: null, contractLine.Id));

        var deleted = await _harness.Send(new DeleteProcurementOrderCommand(order.Id));

        Assert.True(deleted);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal((0m, 50m), (contractLine.ReleasedQuantity, contract.ConsumedAmount));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesALockedOrAnOrderThatIsNotADraft()
    {
        var supplier = _harness.AddSupplier();
        var locked = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        ProcurementHarness.SetProperty(locked, nameof(PurchaseOrder.IsLocked), true);
        var sent = _harness.AddOrder(supplier.Id, "PO-2", "2026-12-01", status: PurchaseOrderStatus.Sent);

        var first = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DeleteProcurementOrderCommand(locked.Id)));
        var second = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DeleteProcurementOrderCommand(sent.Id)));

        Assert.Equal("purchase_order_not_editable", first.Code);
        Assert.Equal("purchase_order_not_editable", second.Code);
        Assert.Equal(2, _harness.Repository<PurchaseOrder>().Items.Count);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteProcurementOrderCommand(Guid.NewGuid())));
}
