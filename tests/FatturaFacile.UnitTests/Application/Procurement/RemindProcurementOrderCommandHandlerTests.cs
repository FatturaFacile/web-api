// <copyright file="RemindProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RemindProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RecordsAManualReminderForTheOverdueLines()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var late = _harness.AddFulfilmentLine(order, expected: "2026-11-20");
        _ = _harness.AddFulfilmentLine(order, expected: "2026-12-20");

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Equal((order.Id, 1, "email", "manual", 11), (dto.PurchaseOrderId, dto.Level, dto.Channel, dto.Trigger, dto.DaysOverdue));
        Assert.Equal(new[] { late.Id }, dto.OverdueLineIds);
        Assert.Equal((_harness.ActingUser, _harness.Now), (dto.SentBy, dto.SentAt));
        Assert.StartsWith("REM-PO-1-1-", dto.MessageReference, StringComparison.Ordinal);
        Assert.Equal((1, _harness.Now), (order.ReminderCount, order.LastReminderAt));
        Assert.Single(_harness.Repository<PurchaseOrderReminder>().Added);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public async Task Handle_RemindsTheOrdersThatAreWaitingForGoods(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-25");

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Equal(6, dto.DaysOverdue);
    }

    [Fact]
    public async Task Handle_NumbersTheReminderAfterThePreviousOnes()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.ReminderCount), 2);

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Equal(3, dto.Level);
        Assert.Contains("-3-", dto.MessageReference, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_AManualReminderIgnoresTheIntervalAndTheAutomaticLevelCap()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.ReminderCount), OrderReminderSender.MaxAutomaticLevel);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.LastReminderAt), _harness.Now);

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Equal(OrderReminderSender.MaxAutomaticLevel + 1, dto.Level);
    }

    [Theory]
    [InlineData("edi", "edi")]
    [InlineData("peppol", "peppol")]
    [InlineData("email", "email")]
    [InlineData("pdf", "email")]
    public async Task Handle_RemindsThroughTheChannelOfTheLastDispatchWithPdfFallingBackToEmail(string dispatched, string expected)
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");
        order.RecordDispatch(dispatched);

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Equal(expected, dto.Channel);
    }

    [Fact]
    public async Task Handle_RecordsAnAnonymousReminderWhenThereIsNoCurrentUser()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        Assert.Null(dto.SentBy);
    }

    [Fact]
    public async Task Handle_JournalsTheReminder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");

        var dto = await _harness.Send(new RemindProcurementOrderCommand(order.Id));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "reminder_sent"), (recorded.DocumentId, recorded.Name));
        Assert.Equal(1, recorded.Payload!["level"]);
        Assert.Equal(11, recorded.Payload["days_overdue"]);
        Assert.Equal("manual", recorded.Payload["trigger"]);
        Assert.Equal(dto.MessageReference, recorded.Payload["message_reference"]);
    }

    [Fact]
    public async Task Handle_RefusesAnOrderWithoutOverdueOpenLines()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-12-20");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new RemindProcurementOrderCommand(order.Id)));

        Assert.Equal("status", Assert.Single(error.Errors.Keys));
        Assert.Equal("The order has no overdue open lines.", Assert.Single(error.Errors["status"]));
        Assert.Equal(0, order.ReminderCount);
        Assert.Empty(_harness.Events);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesAnOrderWhoseLateLinesAreClosed()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(order, 10m, 5m, l =>
        {
            l.SetExpectedDelivery(TestDays.Of("2026-11-20"));
            l.RecordReceived(10m, 10m, closed: true);
        });

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new RemindProcurementOrderCommand(order.Id)));
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotBeReminded(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-11-20");

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new RemindProcurementOrderCommand(order.Id)));

        Assert.Equal("purchase_order_not_remindable", error.Code);
        Assert.Equal(0, order.ReminderCount);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RemindProcurementOrderCommand(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<RemindProcurementOrderCommand, PurchaseOrderReminderDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
