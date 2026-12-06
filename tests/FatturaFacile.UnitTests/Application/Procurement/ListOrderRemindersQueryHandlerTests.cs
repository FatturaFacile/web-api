// <copyright file="ListOrderRemindersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListOrderRemindersQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheRemindersOfTheOrderLatestFirst()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var first = _harness.AddReminder(order, 1, "2026-11-20");
        var third = _harness.AddReminder(order, 3, "2026-12-01");
        var second = _harness.AddReminder(order, 2, "2026-11-27");

        var rows = await _harness.Send(new ListOrderRemindersQuery(order.Id));

        Assert.Equal(new[] { third.Id, second.Id, first.Id }, rows.Select(r => r.Id));
        Assert.Equal(new[] { 3, 2, 1 }, rows.Select(r => r.Level));
    }

    [Fact]
    public async Task Handle_ListsTheRemindersOfTheSameMomentByIdentifierDescending()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var first = _harness.AddReminder(order, 1);
        var second = _harness.AddReminder(order, 2);

        var rows = await _harness.Send(new ListOrderRemindersQuery(order.Id));

        Assert.Equal(new[] { first.Id, second.Id }.OrderDescending(), rows.Select(r => r.Id));
    }

    [Fact]
    public async Task Handle_MapsTheOverdueLinesAndTheSenderOfAReminder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var lineId = Guid.NewGuid();
        var reminder = new PurchaseOrderReminder(order.Id, 1, "email", PurchaseOrderReminder.ManualTrigger, 4, "[\"" + lineId + "\"]", "REM-1");
        reminder.AssignTenant(_harness.Tenant);
        reminder.Record(_harness.Now, _harness.ActingUser);
        _harness.Repository<PurchaseOrderReminder>().Items.Add(reminder);

        var row = Assert.Single(await _harness.Send(new ListOrderRemindersQuery(order.Id)));

        Assert.Equal(new[] { lineId }, row.OverdueLineIds);
        Assert.Equal(("manual", 4, _harness.ActingUser), (row.Trigger, row.DaysOverdue, row.SentBy));
    }

    [Fact]
    public async Task Handle_IgnoresTheRemindersOfOtherOrders()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddReminder(other);

        var rows = await _harness.Send(new ListOrderRemindersQuery(order.Id));

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListOrderRemindersQuery(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ListOrderRemindersQuery, IReadOnlyList<PurchaseOrderReminderDto>>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
