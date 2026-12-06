// <copyright file="PurchaseOrderGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderGuardTests
{
    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void RequireEditable_AcceptsAnUnlockedDraft() => Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireEditable(NewOrder())));

    [Theory]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    public void RequireEditable_RefusesAnyOtherStatus(string status)
    {
        var order = NewOrder(status);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireEditable(order));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotEditable, error.Code);
    }

    [Fact]
    public void RequireEditable_RefusesALockedDraft()
    {
        var order = NewOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsLocked), true);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireEditable(order));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotEditable, error.Code);
    }

    [Fact]
    public void RequireEditable_RejectsANullOrder() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireEditable(null!));

    [Fact]
    public void RequireSubmittable_AcceptsAnUnlockedDraft() => Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireSubmittable(NewOrder())));

    [Theory]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public void RequireSubmittable_RefusesAnyOtherStatus(string status)
    {
        var order = NewOrder(status);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireSubmittable(order));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotSubmittable, error.Code);
    }

    [Fact]
    public void RequireSubmittable_RefusesALockedDraft()
    {
        var order = NewOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsLocked), true);

        _ = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireSubmittable(order));
    }

    [Fact]
    public void RequireSubmittable_RejectsANullOrder() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireSubmittable(null!));

    [Fact]
    public void RequireApprovable_AcceptsAPendingOrderCreatedBySomeoneElse()
    {
        var order = NewOrder(PurchaseOrderStatus.PendingApproval);
        order.StampCreated(Moment, Guid.NewGuid());

        Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireApprovable(order, Guid.NewGuid())));
    }

    [Fact]
    public void RequireApprovable_AcceptsAPendingOrderWithoutACreator()
    {
        var order = NewOrder(PurchaseOrderStatus.PendingApproval);

        Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireApprovable(order, Guid.NewGuid())));
    }

    [Fact]
    public void RequireApprovable_AcceptsASystemApprovalOfAnOrderWithACreator()
    {
        var order = NewOrder(PurchaseOrderStatus.PendingApproval);
        order.StampCreated(Moment, Guid.NewGuid());

        Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireApprovable(order, approver: null)));
    }

    [Fact]
    public void RequireApprovable_RefusesTheCreatorAsTheApprover()
    {
        var creator = Guid.NewGuid();
        var order = NewOrder(PurchaseOrderStatus.PendingApproval);
        order.StampCreated(Moment, creator);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireApprovable(order, creator));

        Assert.Equal(ProcurementErrors.PurchaseOrderFourEyes, error.Code);
    }

    [Fact]
    public void RequireApprovable_ChecksTheFourEyesRuleBeforeTheStatus()
    {
        var creator = Guid.NewGuid();
        var order = NewOrder();
        order.StampCreated(Moment, creator);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireApprovable(order, creator));

        Assert.Equal(ProcurementErrors.PurchaseOrderFourEyes, error.Code);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    public void RequireApprovable_RefusesAnOrderThatWaitsForNoApproval(string status)
    {
        var order = NewOrder(status);
        order.StampCreated(Moment, Guid.NewGuid());

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireApprovable(order, Guid.NewGuid()));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotApprovable, error.Code);
    }

    [Fact]
    public void RequireApprovable_RejectsANullOrder() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireApprovable(null!, Guid.NewGuid()));

    [Fact]
    public void RequireRejectable_AcceptsAPendingOrder() => Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireRejectable(NewOrder(PurchaseOrderStatus.PendingApproval))));

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Rejected)]
    public void RequireRejectable_RefusesAnyOtherStatus(string status)
    {
        var order = NewOrder(status);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireRejectable(order));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotRejectable, error.Code);
    }

    [Fact]
    public void RequireRejectable_RejectsANullOrder() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireRejectable(null!));

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    public void RequireCancellable_AcceptsAStatusThatMayBeCancelled(string status) => Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireCancellable(NewOrder(status))));

    [Theory]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Received)]
    public void RequireCancellable_RefusesACancelledOrAFinishedOrder(string status)
    {
        var order = NewOrder(status);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderGuard.RequireCancellable(order));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotCancellable, error.Code);
    }

    [Fact]
    public void RequireCancellable_RejectsANullOrder() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireCancellable(null!));

    [Fact]
    public void RequireTransition_AcceptsAnAllowedMove() => Assert.Null(Record.Exception(() => PurchaseOrderGuard.RequireTransition(NewOrder(), PurchaseOrderStatus.Sent)));

    [Fact]
    public void RequireTransition_RefusesStayingInTheSameStatus()
    {
        var order = NewOrder();

        var error = Assert.Throws<RequestValidationException>(() => PurchaseOrderGuard.RequireTransition(order, PurchaseOrderStatus.Draft));

        Assert.Equal(["status"], error.Errors.Keys);
        Assert.Equal(["An order in status draft cannot move to draft."], error.Errors["status"]);
    }

    [Fact]
    public void RequireTransition_RefusesAMoveTheStateMachineDoesNotAllow()
    {
        var order = NewOrder();

        var error = Assert.Throws<RequestValidationException>(() => PurchaseOrderGuard.RequireTransition(order, PurchaseOrderStatus.Received));

        Assert.Equal(["An order in status draft cannot move to received."], error.Errors["status"]);
    }

    [Fact]
    public void RequireTransition_RejectsNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireTransition(null!, PurchaseOrderStatus.Sent));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderGuard.RequireTransition(NewOrder(), null!));
    }

    private static PurchaseOrder NewOrder(string status = PurchaseOrderStatus.Draft)
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2026, 12, 1), "EUR");
        ProcurementHarness.ForceStatus(order, status);
        return order;
    }
}
