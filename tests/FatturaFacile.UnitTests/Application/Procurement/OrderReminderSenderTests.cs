// <copyright file="OrderReminderSenderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderReminderSenderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void MaxAutomaticLevel_IsThree() => Assert.Equal(3, OrderReminderSender.MaxAutomaticLevel);

    [Fact]
    public async Task SendAsync_RecordsTheFirstReminderOfTheOrder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var lineId = Guid.NewGuid();
        var user = Guid.NewGuid();

        var reminder = await Sender().SendAsync(order, Finding(order, 4, lineId), PurchaseOrderReminder.ManualTrigger, user, CancellationToken.None);

        Assert.Equal((order.Id, 1, "email", "manual", 4, user, _harness.Now, _harness.Tenant), (reminder.PurchaseOrderId, reminder.Level, reminder.Channel, reminder.Trigger, reminder.DaysOverdue, reminder.SentBy, reminder.SentAt, reminder.TenantId));
        Assert.Equal([lineId], JsonSerializer.Deserialize<List<Guid>>(reminder.OverdueLineIds));
        Assert.Matches("^REM-" + order.PoNumber + "-1-[0-9A-F]{6}$", reminder.MessageReference);
        Assert.Equal((1, _harness.Now), (order.ReminderCount, order.LastReminderAt!.Value));
        Assert.Same(reminder, Assert.Single(_harness.Repository<PurchaseOrderReminder>().Added));
    }

    [Fact]
    public async Task SendAsync_JournalsTheReminder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);

        var reminder = await Sender().SendAsync(order, Finding(order, 9, Guid.NewGuid()), PurchaseOrderReminder.AutoTrigger, sentBy: null, CancellationToken.None);

        var (DocumentType, DocumentId, Name, Payload) = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "reminder_sent"), (DocumentId, Name));
        Assert.Equal(1, Payload!["level"]);
        Assert.Equal(9, Payload["days_overdue"]);
        Assert.Equal("auto", Payload["trigger"]);
        Assert.Equal(reminder.MessageReference, Payload["message_reference"]);
        Assert.Null(reminder.SentBy);
    }

    [Fact]
    public async Task SendAsync_CountsTheLevelOfEveryReminder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var finding = Finding(order, 2, Guid.NewGuid());

        var first = await Sender().SendAsync(order, finding, PurchaseOrderReminder.AutoTrigger, null, CancellationToken.None);
        var second = await Sender().SendAsync(order, finding, PurchaseOrderReminder.AutoTrigger, null, CancellationToken.None);

        Assert.Equal((1, 2, 2), (first.Level, second.Level, order.ReminderCount));
        Assert.Contains("-2-", second.MessageReference, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "email")]
    [InlineData("pdf", "email")]
    [InlineData("email", "email")]
    [InlineData("edi", "edi")]
    [InlineData("peppol", "peppol")]
    public async Task SendAsync_UsesTheChannelTheOrderWasDispatchedThrough(string? dispatched, string expected)
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        if (dispatched is not null)
        {
            order.RecordDispatch(dispatched);
        }

        var reminder = await Sender().SendAsync(order, Finding(order, 1, Guid.NewGuid()), PurchaseOrderReminder.AutoTrigger, null, CancellationToken.None);

        Assert.Equal(expected, reminder.Channel);
    }

    [Fact]
    public async Task SendAsync_NamesAnOrderWithoutAPoNumberByItsOrderNumber()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "ORD-77", "2026-12-01");

        var reminder = await Sender().SendAsync(order, Finding(order, 1, Guid.NewGuid()), PurchaseOrderReminder.AutoTrigger, null, CancellationToken.None);

        Assert.Null(order.PoNumber);
        Assert.Matches("^REM-ORD-77-1-[0-9A-F]{6}$", reminder.MessageReference);
    }

    [Fact]
    public async Task SendAsync_RejectsInvalidArguments()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var finding = Finding(order, 1, Guid.NewGuid());

        await Assert.ThrowsAsync<ArgumentNullException>(() => Sender().SendAsync(null!, finding, "auto", null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Sender().SendAsync(order, null!, "auto", null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Sender().SendAsync(order, finding, null!, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Sender().SendAsync(order, finding, " ", null, CancellationToken.None));
        Assert.Equal(0, order.ReminderCount);
    }

    private static OverdueFinding Finding(PurchaseOrder order, int days, Guid lineId) => new(order, days, [lineId], NextReminderDue: true);

    private OrderReminderSender Sender() => _harness.Service<OrderReminderSender>();
}
