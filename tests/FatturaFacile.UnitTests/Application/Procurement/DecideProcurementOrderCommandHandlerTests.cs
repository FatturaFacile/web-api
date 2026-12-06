// <copyright file="DecideProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DecideProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ApprovesAnOrderThatWaitsForApproval()
    {
        var order = Pending(Guid.NewGuid());

        var dto = await _harness.Send(Decision(order, approve: true));

        Assert.Equal((PurchaseOrderStatus.Approved, _harness.ActingUser, false, _harness.Now), (dto.Status, dto.ApprovedBy, dto.IsLocked, dto.ApprovedAt));
        Assert.Equal("approved", Assert.Single(_harness.Events).Name);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TheCreatorCannotApproveItsOwnOrder()
    {
        var order = Pending(_harness.ActingUser);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(Decision(order, approve: true)));

        Assert.Equal("purchase_order_four_eyes_violation", error.Code);
        Assert.Equal(PurchaseOrderStatus.PendingApproval, order.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesToApproveAnOrderThatDoesNotWaitForApproval()
    {
        var order = Pending(Guid.NewGuid());
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.Draft);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(Decision(order, approve: true)));

        Assert.Equal("purchase_order_not_approvable", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsAnOrderThatWaitsForApprovalEvenForItsCreator()
    {
        var order = Pending(_harness.ActingUser);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsLocked), true);

        var dto = await _harness.Send(Decision(order, approve: false));

        Assert.Equal((PurchaseOrderStatus.Rejected, false), (dto.Status, dto.IsLocked));
        Assert.Equal("rejected", Assert.Single(_harness.Events).Name);
    }

    [Fact]
    public async Task Handle_RefusesToRejectAnOrderThatDoesNotWaitForApproval()
    {
        var order = Pending(Guid.NewGuid());
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.Approved);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(Decision(order, approve: false)));

        Assert.Equal("purchase_order_not_rejectable", error.Code);
    }

    [Fact]
    public async Task Handle_RequiresAnAuthenticatedUser()
    {
        var order = Pending(Guid.NewGuid());
        _ = _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(Decision(order, approve: true)));

        Assert.Equal(PurchaseOrderStatus.PendingApproval, order.Status);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DecideProcurementOrderCommand(Guid.NewGuid(), Approve: true, new PurchaseOrderDecisionInput())));

    private static DecideProcurementOrderCommand Decision(PurchaseOrder order, bool approve) =>
        new(order.Id, approve, new PurchaseOrderDecisionInput());

    private PurchaseOrder Pending(Guid creator)
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.StampCreated(_harness.Now, creator);
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.PendingApproval);
        return order;
    }
}
