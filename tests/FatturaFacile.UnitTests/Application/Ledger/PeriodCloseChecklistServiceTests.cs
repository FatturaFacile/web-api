// <copyright file="PeriodCloseChecklistServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PeriodCloseChecklistServiceTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task ChecklistAsync_OfACleanPeriodCanBeClosed()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var checklist = await _harness.Checklist.ChecklistAsync(period, CancellationToken.None);

        Assert.True(checklist.CanClose);
        Assert.Equal((period.Id, period.PeriodName, "open"), (checklist.FiscalPeriodId, checklist.PeriodName, checklist.Status));
        Assert.Equal(6, checklist.Checks.Count);
        Assert.Empty(checklist.Tasks);
    }

    [Fact]
    public async Task ChecklistAsync_CannotBeClosedWithABlockingFinding()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.PeriodReader
            .Setup(r => r.ReadAsync(period, It.IsAny<CancellationToken>()))
            .ReturnsAsync(PeriodCloseFindings.None with { Drafts = 2 });

        var checklist = await _harness.Checklist.ChecklistAsync(period, CancellationToken.None);

        Assert.False(checklist.CanClose);
        Assert.Equal(2, checklist.Checks.Single(c => string.Equals(c.Code, "no_drafts", StringComparison.Ordinal)).Count);
    }

    [Fact]
    public async Task ChecklistAsync_CanBeClosedWithAnInformativeFinding()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.PeriodReader
            .Setup(r => r.ReadAsync(period, It.IsAny<CancellationToken>()))
            .ReturnsAsync(PeriodCloseFindings.None with { ControlDifferences = 1 });

        var checklist = await _harness.Checklist.ChecklistAsync(period, CancellationToken.None);

        Assert.True(checklist.CanClose);
        Assert.False(checklist.Checks.Single(c => string.Equals(c.Code, "subledgers_reconciled", StringComparison.Ordinal)).Passed);
    }

    [Fact]
    public async Task ChecklistAsync_ListsTheTasksOfThePeriodOldestFirstAndCannotBeClosedWithAnOpenBlockingOne()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var other = _harness.AddPeriod(_harness.FiscalYears.Items[0], 2);
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "First", description: null, isBlocking: true));
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "Second", description: null, isBlocking: false));
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(other.Id, "Elsewhere", description: null, isBlocking: true));

        var checklist = await _harness.Checklist.ChecklistAsync(period, CancellationToken.None);

        Assert.Equal(["First", "Second"], checklist.Tasks.Select(t => t.Title).Order(StringComparer.Ordinal));
        Assert.False(checklist.CanClose);
    }

    [Theory]
    [InlineData(PeriodCloseTaskStatuses.Done)]
    [InlineData(PeriodCloseTaskStatuses.Waived)]
    public async Task ChecklistAsync_CanBeClosedOnceTheBlockingTaskIsDoneOrWaived(string status)
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var task = new PeriodCloseTask(period.Id, "T", description: null, isBlocking: true);
        task.SetStatus(status, "ok", Guid.NewGuid(), _harness.Now);
        _harness.CloseTasks.Items.Add(task);

        var checklist = await _harness.Checklist.ChecklistAsync(period, CancellationToken.None);

        Assert.True(checklist.CanClose);
    }

    [Fact]
    public async Task ChecklistAsync_RejectsANullPeriod() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Checklist.ChecklistAsync(null!, CancellationToken.None));

    [Fact]
    public async Task BlockingIssuesAsync_IsEmptyForACleanPeriod()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var issues = await _harness.Checklist.BlockingIssuesAsync(period, CancellationToken.None);

        Assert.Empty(issues);
    }

    [Fact]
    public async Task BlockingIssuesAsync_ListsEachFailedBlockingCheckAndTheOpenTasksButNotTheInformativeOnes()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.PeriodReader
            .Setup(r => r.ReadAsync(period, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PeriodCloseFindings(Drafts: 2, PendingApprovals: 0, RecurringDue: 1, ReversalsDue: 0, UnbalancedEntries: 0, ControlDifferences: 2));
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "A", description: null, isBlocking: true));
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "B", description: null, isBlocking: true));
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "C", description: null, isBlocking: false));

        var issues = await _harness.Checklist.BlockingIssuesAsync(period, CancellationToken.None);

        Assert.Equal(
            ["Draft journals not yet posted (2).", "Recurring journals due and not yet posted (1).", "Blocking close tasks still open (2)."],
            issues);
    }

    [Fact]
    public async Task BlockingIssuesAsync_RejectsANullPeriod() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Checklist.BlockingIssuesAsync(null!, CancellationToken.None));
}
