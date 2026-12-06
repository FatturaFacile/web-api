// <copyright file="PurchaseOrderFulfilmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderFulfilmentTests
{
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Close_MovesAnApprovedOrderToClosedAndStampsTheMoment()
    {
        var order = Approved();

        order.Close(At);

        Assert.Equal((PurchaseOrderStatus.Closed, At), (order.Status, order.ClosedAt));
    }

    [Fact]
    public void Close_RefusesADraft()
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2026, 12, 1), "EUR");

        _ = Assert.Throws<BusinessRuleViolationException>(() => order.Close(At));
        Assert.Null(order.ClosedAt);
    }

    [Theory]
    [InlineData(true, PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(false, PurchaseOrderStatus.Approved)]
    public void Reopen_GoesBackToPartiallyReceivedOrApproved(bool received, string expected)
    {
        var order = Approved();
        order.Close(At);

        order.Reopen(received);

        Assert.Equal((expected, null), (order.Status, order.ClosedAt));
    }

    [Fact]
    public void RecordDispatch_RemembersTheChannel()
    {
        var order = Approved();

        order.RecordDispatch("peppol");

        Assert.Equal("peppol", order.DispatchChannel);
    }

    [Fact]
    public void RecordReminder_CountsTheRemindersAndReturnsTheLevel()
    {
        var order = Approved();

        var first = order.RecordReminder(At);
        var second = order.RecordReminder(At.AddDays(7));

        Assert.Equal((1, 2, 2, At.AddDays(7)), (first, second, order.ReminderCount, order.LastReminderAt));
    }

    [Fact]
    public void ApplyConfirmation_ConfirmsTheOrderAndStoresThePromisedDate()
    {
        var order = Approved();
        order.SetDeliveryDueDate(new DateOnly(2026, 12, 20));
        var promised = new DateOnly(2026, 12, 28);

        order.ApplyConfirmation(" SC-77 ", At, promised, confirm: true);

        Assert.Equal((PurchaseOrderStatus.Confirmed, "SC-77", At, promised, promised), (order.Status, order.SupplierConfirmationNumber, order.ConfirmedAt, order.PromisedDeliveryDate, order.DeliveryDueDate));
        Assert.Equal(new DateOnly(2026, 12, 20), order.ExpectedDeliveryDate);
    }

    [Fact]
    public void ApplyConfirmation_WithoutAPromisedDateKeepsTheDeliveryDueDate()
    {
        var order = Approved();
        order.SetDeliveryDueDate(new DateOnly(2026, 12, 20));

        order.ApplyConfirmation("SC-77", At, promised: null, confirm: true);

        Assert.Equal((new DateOnly(2026, 12, 20), null), (order.DeliveryDueDate, order.PromisedDeliveryDate));
    }

    [Fact]
    public void ApplyConfirmation_CanKeepTheCurrentStatus()
    {
        var order = Approved();
        order.ChangeStatus(PurchaseOrderStatus.PartiallyReceived);

        order.ApplyConfirmation("SC-77", At, promised: null, confirm: false);

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
    }

    private static PurchaseOrder Approved()
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2026, 12, 1), "EUR");
        order.Approve(At, approver: null);
        return order;
    }
}
