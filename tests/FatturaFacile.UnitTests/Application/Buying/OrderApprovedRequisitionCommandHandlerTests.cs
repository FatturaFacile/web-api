// <copyright file="OrderApprovedRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class OrderApprovedRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesOneDraftOrderPerSuggestedSupplier()
    {
        var first = _harness.AddSupplier("SUP-1", "Acme");
        var second = _harness.AddSupplier("SUP-2", "Beta");
        var creator = Guid.NewGuid();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        requisition.StampCreated(_harness.Now, creator);
        _ = _harness.AddRequisitionLine(requisition, configure: l => ProcurementHarness.SetProperty(l, nameof(PurchaseRequisitionLine.SuggestedSupplierId), first.Id));
        _ = _harness.AddRequisitionLine(requisition, "Desks", configure: l => ProcurementHarness.SetProperty(l, nameof(PurchaseRequisitionLine.SuggestedSupplierId), second.Id));

        var dto = await _harness.Send(new OrderApprovedRequisitionCommand(requisition.Id));

        Assert.Equal(RequisitionStatuses.Ordered, dto!.Status);
        var orders = _harness.Repository<PurchaseOrder>().Items;
        Assert.Equal(2, orders.Count);
        Assert.All(orders, o => Assert.Equal(((Guid?)requisition.Id, PurchaseOrderStatus.Draft), (o.PurchaseRequisitionId, o.Status)));
        var links = _harness.Repository<RequisitionDocumentLink>().Items;
        Assert.Equal(orders.Select(o => o.Id).Order(), links.Select(l => l.TargetDocumentId).Order());
        Assert.All(links, l => Assert.Equal(RequisitionDocumentLink.OrderTarget, l.TargetDocumentType));
        Assert.Equal([creator], _harness.ActedAs);
        _harness.Transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_LeavesTheRequisitionApprovedWhenALineHasNoSuggestedSupplier()
    {
        var supplier = _harness.AddSupplier();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        _ = _harness.AddRequisitionLine(requisition, configure: l => ProcurementHarness.SetProperty(l, nameof(PurchaseRequisitionLine.SuggestedSupplierId), supplier.Id));
        _ = _harness.AddRequisitionLine(requisition, "Desks");

        var dto = await _harness.Send(new OrderApprovedRequisitionCommand(requisition.Id));

        Assert.Null(dto);
        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
    }

    [Fact]
    public async Task Handle_IgnoresARequisitionThatIsNotApproved()
    {
        var requisition = _harness.AddRequisition();

        Assert.Null(await _harness.Send(new OrderApprovedRequisitionCommand(requisition.Id)));
        Assert.Null(await _harness.Send(new OrderApprovedRequisitionCommand(Guid.NewGuid())));
    }
}
