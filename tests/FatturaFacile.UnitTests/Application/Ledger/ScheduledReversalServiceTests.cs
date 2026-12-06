// <copyright file="ScheduledReversalServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ScheduledReversalServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task ProcessDueAsync_ReversesTheJournalsWhoseDateHasCome()
    {
        var due = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 4, 1) }, actor: null, CancellationToken.None);
        var later = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 6, 1) }, actor: null, CancellationToken.None);

        var result = await _harness.Reversals.ProcessDueAsync(new DateOnly(2026, 4, 1), CancellationToken.None);

        var reversalId = Assert.Single(result.Reversed);
        Assert.Empty(result.Failed);
        Assert.Equal(JournalStatuses.Reversed, due.Entry.Status);
        Assert.Equal(JournalStatuses.Posted, later.Entry.Status);
        Assert.Equal(reversalId, due.Entry.ReversalJournalEntryId);
        Assert.Contains(ScheduledReversalService.Reason, _harness.Entries.Items.Single(e => e.Id == reversalId).Description, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProcessDueAsync_ReportsAReversalThatCannotBePostedAndGoesOn()
    {
        var locked = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 4, 1) }, actor: null, CancellationToken.None);
        var open = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = new DateOnly(2026, 5, 2) }, actor: null, CancellationToken.None);
        var april = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 4);
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(april.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        var result = await _harness.Reversals.ProcessDueAsync(new DateOnly(2026, 6, 1), CancellationToken.None);

        Assert.Equal(locked.Entry.Id, Assert.Single(result.Failed).JournalEntryId);
        Assert.Single(result.Reversed);
        Assert.Equal(JournalStatuses.Reversed, open.Entry.Status);
    }

    [Fact]
    public async Task ProcessDueAsync_NothingDueDoesNothing()
    {
        _ = await _harness.PostAsync(March);

        var result = await _harness.Reversals.ProcessDueAsync(March, CancellationToken.None);

        Assert.Empty(result.Reversed);
        Assert.Empty(result.Failed);
    }
}
