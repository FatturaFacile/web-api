// <copyright file="UpdateProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ProcurementOrderFixtures;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_UpdatesTheDraftAndSaves()
    {
        var supplier = _harness.AddOrderableSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");

        var dto = await _harness.Send(new UpdateProcurementOrderCommand(order.Id, new PurchaseOrderInput { Notes = Text("Hello") }));

        Assert.Equal(("Hello", order.Id), (dto.Notes, dto.Id));
        Assert.Equal("updated", Assert.Single(_harness.Events).Name);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesALockedOrdersAndOrdersThatAreNotDrafts()
    {
        var supplier = _harness.AddOrderableSupplier();
        var locked = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        ProcurementHarness.SetProperty(locked, nameof(PurchaseOrder.IsLocked), true);
        var approved = _harness.AddOrder(supplier.Id, "PO-2", "2026-12-01", status: PurchaseOrderStatus.Approved);

        var first = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new UpdateProcurementOrderCommand(locked.Id, new PurchaseOrderInput())));
        var second = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new UpdateProcurementOrderCommand(approved.Id, new PurchaseOrderInput())));

        Assert.Equal("purchase_order_not_editable", first.Code);
        Assert.Equal("purchase_order_not_editable", second.Code);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateProcurementOrderCommand(Guid.NewGuid(), new PurchaseOrderInput())));
}
