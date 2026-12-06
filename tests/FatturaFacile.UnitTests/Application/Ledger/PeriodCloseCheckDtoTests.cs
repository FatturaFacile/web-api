// <copyright file="PeriodCloseCheckDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Closing;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PeriodCloseCheckDtoTests
{
    [Fact]
    public void From_RejectsNullFindings() =>
        Assert.Throws<ArgumentNullException>(() => PeriodCloseCheckDto.From(null!));

    [Fact]
    public void From_ListsTheSixChecksInOrderAndAllPassWithoutFindings()
    {
        var checks = PeriodCloseCheckDto.From(PeriodCloseFindings.None);

        Assert.Equal(["no_drafts", "no_pending_approvals", "recurring_journals_posted", "automatic_reversals_posted", "entries_balanced", "subledgers_reconciled"], checks.Select(c => c.Code));
        Assert.All(checks, c => Assert.True(c.Passed));
        Assert.All(checks, c => Assert.Equal(0, c.Count));
        Assert.All(checks, c => Assert.False(c.StopsClosing));
        Assert.Equal([true, true, true, true, true, false], checks.Select(c => c.Blocking));
    }

    [Fact]
    public void From_FailsEachCheckForItsOwnFinding()
    {
        var checks = PeriodCloseCheckDto.From(new PeriodCloseFindings(Drafts: 1, PendingApprovals: 2, RecurringDue: 3, ReversalsDue: 4, UnbalancedEntries: 5, ControlDifferences: 6));

        Assert.Equal([1, 2, 3, 4, 5, 6], checks.Select(c => c.Count));
        Assert.All(checks, c => Assert.False(c.Passed));
        Assert.Equal([true, true, true, true, true, false], checks.Select(c => c.StopsClosing));
    }

    [Fact]
    public void Serialization_LeavesOutTheDerivedFlag()
    {
        var check = PeriodCloseCheckDto.From(PeriodCloseFindings.None)[0];

        var json = JsonSerializer.Serialize(check);

        Assert.DoesNotContain("StopsClosing", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Blocking", json, StringComparison.Ordinal);
    }

    [Fact]
    public void None_IsAllZero() =>
        Assert.Equal(new PeriodCloseFindings(0, 0, 0, 0, 0, 0), PeriodCloseFindings.None);
}
