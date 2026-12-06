// <copyright file="SupplierSuspensionEnforcerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierSuspensionEnforcerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task CancelOpenOrdersAsync_CancelsTheDraftAndPendingOrdersOfTheSupplierOnly()
    {
        var supplier = _harness.AddSupplier("SUP-1");
        var other = _harness.AddSupplier("SUP-2");
        var draft = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01");
        var pending = _harness.AddOrder(supplier.Id, "PO-2", "2026-01-02", status: PurchaseOrderStatus.PendingApproval);
        var approved = _harness.AddOrder(supplier.Id, "PO-3", "2026-01-03");
        ProcurementHarness.ForceStatus(approved, PurchaseOrderStatus.Approved);
        var foreign = _harness.AddOrder(other.Id, "PO-4", "2026-01-04");

        var cancelled = await _harness.Service<SupplierSuspensionEnforcer>().CancelOpenOrdersAsync(supplier.Id, CancellationToken.None);

        Assert.Equal(2, cancelled);
        Assert.Equal(PurchaseOrderStatus.Cancelled, draft.Status);
        Assert.Equal(PurchaseOrderStatus.Cancelled, pending.Status);
        Assert.Equal(PurchaseOrderStatus.Approved, approved.Status);
        Assert.Equal(PurchaseOrderStatus.Draft, foreign.Status);
    }

    [Fact]
    public async Task CancelOpenOrdersAsync_ReturnsZeroWhenNothingIsOpen()
    {
        var supplier = _harness.AddSupplier();

        var cancelled = await _harness.Service<SupplierSuspensionEnforcer>().CancelOpenOrdersAsync(supplier.Id, CancellationToken.None);

        Assert.Equal(0, cancelled);
    }

    [Fact]
    public async Task CancelOpenOrdersAsync_SkipsAnOrderThatDisappearedBeforeItWasReloaded()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01");
        var repository = new Mock<IRepository<PurchaseOrder>>();
        _ = repository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<PurchaseOrder, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([order]);
        _ = repository
            .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PurchaseOrder?)null);

        var cancelled = await new SupplierSuspensionEnforcer(repository.Object).CancelOpenOrdersAsync(supplier.Id, CancellationToken.None);

        Assert.Equal(0, cancelled);
        Assert.Equal(PurchaseOrderStatus.Draft, order.Status);
        repository.Verify(r => r.Update(It.IsAny<PurchaseOrder>()), Times.Never);
    }
}
