// <copyright file="OverdueOrderCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OverdueOrderCalculatorTests
{
    private static readonly DateOnly Today = TestDays.Of("2026-12-10");

    [Fact]
    public void DefaultIntervalDays_IsSeven() => Assert.Equal(7, OverdueOrderCalculator.DefaultIntervalDays);

    [Fact]
    public void OpenStatuses_ListsTheStatusesThatStillExpectGoods() => Assert.Equal([PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived], OverdueOrderCalculator.OpenStatuses);

    [Fact]
    public void Find_UsesThePromisedDateOfTheLineFirst()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-09", promised: "2026-12-09");
        var line = NewLine(order, 1, expected: "2026-12-09", promised: "2026-12-05", confirmed: "2026-12-09");

        var findings = OverdueOrderCalculator.Find([order], [line], Today);

        Assert.Equal(5, Assert.Single(findings).DaysOverdue);
    }

    [Fact]
    public void Find_UsesTheConfirmedDateWhenTheLineHasNoPromisedDate()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-09", promised: "2026-12-09");
        var line = NewLine(order, 1, expected: "2026-12-09", confirmed: "2026-12-04");

        var findings = OverdueOrderCalculator.Find([order], [line], Today);

        Assert.Equal(6, Assert.Single(findings).DaysOverdue);
    }

    [Fact]
    public void Find_UsesTheExpectedDateOfTheLineWhenThereIsNoPromisedOrConfirmedDate()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-09", promised: "2026-12-09");
        var line = NewLine(order, 1, expected: "2026-12-03");

        var findings = OverdueOrderCalculator.Find([order], [line], Today);

        Assert.Equal(7, Assert.Single(findings).DaysOverdue);
    }

    [Fact]
    public void Find_UsesThePromisedDateOfTheOrderWhenTheLineHasNoDate()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-09", promised: "2026-12-02");
        var line = NewLine(order, 1);

        var findings = OverdueOrderCalculator.Find([order], [line], Today);

        Assert.Equal(8, Assert.Single(findings).DaysOverdue);
    }

    [Fact]
    public void Find_UsesTheExpectedDateOfTheOrderLast()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-01");
        var line = NewLine(order, 1);

        var findings = OverdueOrderCalculator.Find([order], [line], Today);

        Assert.Equal(9, Assert.Single(findings).DaysOverdue);
    }

    [Fact]
    public void Find_IgnoresALineWithoutAnyDate()
    {
        var order = NewOrder("2026-11-01");
        var line = NewLine(order, 1);

        Assert.Empty(OverdueOrderCalculator.Find([order], [line], Today));
    }

    [Fact]
    public void Find_IgnoresAClosedLine()
    {
        var order = NewOrder("2026-11-01");
        var line = NewLine(order, 1, expected: "2026-12-01", closed: true);

        Assert.Empty(OverdueOrderCalculator.Find([order], [line], Today));
    }

    [Fact]
    public void Find_IgnoresALineThatIsDueTodayOrLater()
    {
        var order = NewOrder("2026-11-01");
        var dueToday = NewLine(order, 1, expected: "2026-12-10");
        var dueLater = NewLine(order, 2, expected: "2026-12-11");

        Assert.Empty(OverdueOrderCalculator.Find([order], [dueToday, dueLater], Today));
    }

    [Fact]
    public void Find_ReportsTheLongestDelayAndTheLateLinesInLineOrder()
    {
        var order = NewOrder("2026-11-01");
        var shortLate = NewLine(order, 2, expected: "2026-12-08");
        var onTime = NewLine(order, 3, expected: "2026-12-20");
        var longLate = NewLine(order, 1, expected: "2026-12-02");
        var closed = NewLine(order, 4, expected: "2026-11-01", closed: true);

        var finding = Assert.Single(OverdueOrderCalculator.Find([order], [shortLate, onTime, longLate, closed], Today));

        Assert.Equal(8, finding.DaysOverdue);
        Assert.Equal([longLate.Id, shortLate.Id], finding.LineIds);
        Assert.Same(order, finding.Order);
    }

    [Fact]
    public void Find_SkipsAnOrderWithoutLines()
    {
        var order = NewOrder("2026-11-01", expected: "2026-12-01");

        Assert.Empty(OverdueOrderCalculator.Find([order], [], Today));
    }

    [Fact]
    public void Find_IgnoresTheLinesOfOtherOrders()
    {
        var order = NewOrder("2026-11-01");
        var other = NewOrder("2026-11-02");
        var foreign = NewLine(other, 1, expected: "2026-12-01");

        Assert.Empty(OverdueOrderCalculator.Find([order], [foreign], Today));
    }

    [Fact]
    public void Find_SortsByTheLongestDelayFirstAndKeepsTiesInOrderDateOrder()
    {
        var late = NewOrder("2026-12-01");
        var tieNewer = NewOrder("2026-12-05");
        var tieOlder = NewOrder("2026-11-01");
        var worst = NewOrder("2026-11-15");
        var lines = new[]
        {
            NewLine(late, 1, expected: "2026-12-07"),
            NewLine(tieNewer, 1, expected: "2026-12-07"),
            NewLine(tieOlder, 1, expected: "2026-12-07"),
            NewLine(worst, 1, expected: "2026-12-02"),
        };

        var findings = OverdueOrderCalculator.Find([late, tieNewer, tieOlder, worst], lines, Today);

        Assert.Equal([worst.Id, tieOlder.Id, late.Id, tieNewer.Id], findings.Select(f => f.Order.Id));
        Assert.Equal([8, 3, 3, 3], findings.Select(f => f.DaysOverdue));
    }

    [Fact]
    public void Find_FlagsAnOrderThatWasNeverRemindedAsDue()
    {
        var order = NewOrder("2026-11-01");
        var line = NewLine(order, 1, expected: "2026-12-01");

        var finding = Assert.Single(OverdueOrderCalculator.Find([order], [line], Today));

        Assert.True(finding.NextReminderDue);
    }

    [Fact]
    public void Find_FlagsAReminderDueOnceTheIntervalElapsed()
    {
        var order = NewOrder("2026-11-01");
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.LastReminderAt), new DateTime(2026, 12, 3, 22, 0, 0, DateTimeKind.Utc));
        var line = NewLine(order, 1, expected: "2026-12-01");

        var finding = Assert.Single(OverdueOrderCalculator.Find([order], [line], Today));

        Assert.True(finding.NextReminderDue);
    }

    [Fact]
    public void Find_DoesNotFlagAReminderBeforeTheIntervalElapsed()
    {
        var order = NewOrder("2026-11-01");
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.LastReminderAt), new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc));
        var line = NewLine(order, 1, expected: "2026-12-01");

        var finding = Assert.Single(OverdueOrderCalculator.Find([order], [line], Today));

        Assert.False(finding.NextReminderDue);
    }

    [Fact]
    public void Find_HonoursACustomInterval()
    {
        var due = NewOrder("2026-11-01");
        ProcurementHarness.SetProperty(due, nameof(PurchaseOrder.LastReminderAt), new DateTime(2026, 12, 7, 8, 0, 0, DateTimeKind.Utc));
        var notYet = NewOrder("2026-11-02");
        ProcurementHarness.SetProperty(notYet, nameof(PurchaseOrder.LastReminderAt), new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc));
        var lines = new[] { NewLine(due, 1, expected: "2026-12-01"), NewLine(notYet, 1, expected: "2026-12-01") };

        var findings = OverdueOrderCalculator.Find([due, notYet], lines, Today, intervalDays: 3);

        Assert.Equal([true, false], findings.Select(f => f.NextReminderDue));
    }

    [Fact]
    public void Find_RejectsNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => OverdueOrderCalculator.Find(null!, [], Today));
        _ = Assert.Throws<ArgumentNullException>(() => OverdueOrderCalculator.Find([], null!, Today));
    }

    private static PurchaseOrder NewOrder(string date, string? expected = null, string? promised = null)
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-" + date, TestDays.Of(date), "EUR");
        if (expected is not null)
        {
            order.SetDeliveryDueDate(TestDays.Of(expected));
        }

        if (promised is not null)
        {
            ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.PromisedDeliveryDate), TestDays.Of(promised));
        }

        return order;
    }

    private static PurchaseOrderLine NewLine(PurchaseOrder order, int number, string? expected = null, string? promised = null, string? confirmed = null, bool closed = false)
    {
        var line = new PurchaseOrderLine(order.Id, number, "Line " + number.ToString(System.Globalization.CultureInfo.InvariantCulture), 1m);
        if (expected is not null)
        {
            line.SetExpectedDelivery(TestDays.Of(expected));
        }

        if (promised is not null)
        {
            ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.PromisedDeliveryDate), TestDays.Of(promised));
        }

        if (confirmed is not null)
        {
            ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.ConfirmedDeliveryDate), TestDays.Of(confirmed));
        }

        if (closed)
        {
            ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.IsClosed), true);
        }

        return line;
    }
}
