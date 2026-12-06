// <copyright file="OverdueOrderFinderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OverdueOrderFinderTests : IDisposable
{
    private const string Late = "2026-11-25";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task FindAllAsync_IsEmptyWithoutOrders()
    {
        var findings = await Finder().FindAllAsync(CancellationToken.None);

        Assert.Empty(findings);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public async Task FindAllAsync_FindsTheLateOrdersInAnOpenStatus(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order, expected: Late);

        var finding = Assert.Single(await Finder().FindAllAsync(CancellationToken.None));

        Assert.Equal((order.Id, 6, true), (finding.Order.Id, finding.DaysOverdue, finding.NextReminderDue));
        Assert.Equal([line.Id], finding.LineIds);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task FindAllAsync_SkipsOrdersThatAreNotInAnOpenStatus(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order, expected: Late);

        Assert.Empty(await Finder().FindAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task FindAllAsync_SkipsOrdersThatAreNotLateOrHaveOnlyClosedLines()
    {
        var onTime = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(onTime, expected: "2026-12-10");
        var closed = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _harness.AddFulfilmentLine(closed, expected: Late).RecordReceived(10m, 10m, closed: true);
        var late = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(late, expected: Late);

        var findings = await Finder().FindAllAsync(CancellationToken.None);

        Assert.Equal([late.Id], findings.Select(f => f.Order.Id));
    }

    [Fact]
    public async Task FindAllAsync_ListsTheLongestDelayFirst()
    {
        var shorter = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(shorter, expected: "2026-11-29");
        var longer = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Confirmed);
        _ = _harness.AddFulfilmentLine(longer, expected: "2026-11-10");

        var findings = await Finder().FindAllAsync(CancellationToken.None);

        Assert.Equal([longer.Id, shorter.Id], findings.Select(f => f.Order.Id));
        Assert.Equal([21, 2], findings.Select(f => f.DaysOverdue));
    }

    [Fact]
    public async Task FindAllAsync_ReadsTheDayOfTheTenantCalendar()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-12-05");

        var before = await Finder().FindAllAsync(CancellationToken.None);
        _harness.Today = TestDays.Of("2026-12-06");
        var after = await Finder().FindAllAsync(CancellationToken.None);

        Assert.Empty(before);
        Assert.Equal(1, Assert.Single(after).DaysOverdue);
    }

    [Fact]
    public async Task FindAllAsync_FlagsWhetherTheNextReminderIsDue()
    {
        var recent = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(recent, expected: Late);
        _ = recent.RecordReminder(_harness.Now.AddDays(-3));
        var stale = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(stale, expected: Late);
        _ = stale.RecordReminder(_harness.Now.AddDays(-8));

        var findings = await Finder().FindAllAsync(CancellationToken.None);

        Assert.False(findings.Single(f => f.Order.Id == recent.Id).NextReminderDue);
        Assert.True(findings.Single(f => f.Order.Id == stale.Id).NextReminderDue);
    }

    [Fact]
    public async Task FindOneAsync_FindsOnlyTheRequestedOrder()
    {
        var first = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(first, expected: Late);
        var second = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(second, expected: Late);

        var finding = await Finder().FindOneAsync(second.Id, CancellationToken.None);

        Assert.Equal(second.Id, finding!.Order.Id);
    }

    [Fact]
    public async Task FindOneAsync_IsNullForAnOrderThatIsNotLate()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order, expected: "2026-12-10");

        Assert.Null(await Finder().FindOneAsync(order.Id, CancellationToken.None));
    }

    [Fact]
    public async Task FindOneAsync_IsNullForAnUnknownOrder() =>
        Assert.Null(await Finder().FindOneAsync(Guid.NewGuid(), CancellationToken.None));

    private OverdueOrderFinder Finder() => _harness.Service<OverdueOrderFinder>();
}
