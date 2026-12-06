// <copyright file="RunOrderRemindersCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RunOrderRemindersCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_SendsAnAutomaticReminderForEveryDueOrder()
    {
        var first = LateOrder(PurchaseOrderStatus.Sent);
        var second = LateOrder(PurchaseOrderStatus.Confirmed, expected: "2026-11-10");
        var third = LateOrder(PurchaseOrderStatus.PartiallyReceived);

        var result = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(3, result.Sent);
        Assert.All(new[] { first, second, third }, order => Assert.Equal(1, order.ReminderCount));
        var reminders = _harness.Repository<PurchaseOrderReminder>().Items;
        Assert.Equal(3, reminders.Count);
        Assert.All(reminders, reminder => Assert.Equal((PurchaseOrderReminder.AutoTrigger, null), (reminder.Trigger, reminder.SentBy)));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_JournalsEveryReminderOnItsOrder()
    {
        var first = LateOrder(PurchaseOrderStatus.Sent);
        var second = LateOrder(PurchaseOrderStatus.Sent);

        _ = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(new[] { first.Id, second.Id }.Order(), _harness.Events.Where(e => string.Equals(e.Name, "reminder_sent", StringComparison.Ordinal)).Select(e => e.DocumentId).Order());
        Assert.All(_harness.Events, e => Assert.Equal("auto", e.Payload!["trigger"]));
    }

    [Fact]
    public async Task Handle_SkipsTheOrdersRemindedLessThanAWeekAgo()
    {
        var recent = LateOrder(PurchaseOrderStatus.Sent);
        ProcurementHarness.SetProperty(recent, nameof(PurchaseOrder.ReminderCount), 1);
        ProcurementHarness.SetProperty(recent, nameof(PurchaseOrder.LastReminderAt), _harness.Now.AddDays(-3));
        var stale = LateOrder(PurchaseOrderStatus.Sent);
        ProcurementHarness.SetProperty(stale, nameof(PurchaseOrder.ReminderCount), 1);
        ProcurementHarness.SetProperty(stale, nameof(PurchaseOrder.LastReminderAt), _harness.Now.AddDays(-7));

        var result = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(1, result.Sent);
        Assert.Equal((1, 2), (recent.ReminderCount, stale.ReminderCount));
    }

    [Fact]
    public async Task Handle_StopsAfterTheMaximumAutomaticLevel()
    {
        var capped = LateOrder(PurchaseOrderStatus.Sent);
        ProcurementHarness.SetProperty(capped, nameof(PurchaseOrder.ReminderCount), OrderReminderSender.MaxAutomaticLevel);
        ProcurementHarness.SetProperty(capped, nameof(PurchaseOrder.LastReminderAt), _harness.Now.AddDays(-30));
        var below = LateOrder(PurchaseOrderStatus.Sent);
        ProcurementHarness.SetProperty(below, nameof(PurchaseOrder.ReminderCount), OrderReminderSender.MaxAutomaticLevel - 1);
        ProcurementHarness.SetProperty(below, nameof(PurchaseOrder.LastReminderAt), _harness.Now.AddDays(-30));

        var result = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(1, result.Sent);
        Assert.Equal((OrderReminderSender.MaxAutomaticLevel, OrderReminderSender.MaxAutomaticLevel), (capped.ReminderCount, below.ReminderCount));
    }

    [Fact]
    public async Task Handle_IgnoresTheOrdersThatAreNotLateOrNotWaitingForGoods()
    {
        _ = LateOrder(PurchaseOrderStatus.Approved);
        _ = LateOrder(PurchaseOrderStatus.Closed);
        _ = LateOrder(PurchaseOrderStatus.Sent, expected: "2026-12-20");

        var result = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(0, result.Sent);
        Assert.Empty(_harness.Repository<PurchaseOrderReminder>().Items);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Handle_SavesEvenWhenNothingIsDue()
    {
        var result = await _harness.Send(new RunOrderRemindersCommand());

        Assert.Equal(0, result.Sent);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<RunOrderRemindersCommand, OrderReminderRunDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private PurchaseOrder LateOrder(string status, string expected = "2026-11-20")
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order, expected: expected);
        return order;
    }
}
