// <copyright file="PeriodLockingPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger.Periods;

/// <summary>
/// Soft close, lock, reopen and year-end close: order of the states, permissions, audit and preconditions.
/// </summary>
public sealed class PeriodLockingPolicyTests
{
    private const string Reason = "Late supplier invoice";

    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Lock_NeedsASoftClosedPeriodAndItsSubledgersClosed()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var early = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.LockPeriodAsync(period.Id, null, CancellationToken.None));
        _ = await _harness.Closing.SoftClosePeriodAsync(period.Id, CancellationToken.None);
        _harness.YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(["AR"]);
        var blocked = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.LockPeriodAsync(period.Id, null, CancellationToken.None));
        _harness.YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var closed = await _harness.Closing.LockPeriodAsync(period.Id, null, CancellationToken.None);

        Assert.Equal(PeriodErrors.InvalidTransition, early.Code);
        Assert.Equal(PeriodErrors.SubledgerOpen, blocked.Code);
        Assert.True(closed.IsClosed);
        Assert.Equal(FiscalCalendarRules.SubledgerModules.Count, _harness.PeriodLocks.Items.Count);
    }

    [Fact]
    public async Task Lock_ASubledgerLocksOnlyThatModule()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var result = await _harness.Closing.LockPeriodAsync(period.Id, " ar ", CancellationToken.None);
        var unknown = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Closing.LockPeriodAsync(period.Id, "XX", CancellationToken.None));

        Assert.Equal(FiscalPeriodStatuses.Open, result.Status);
        Assert.Equal("AR", Assert.Single(_harness.PeriodLocks.Items).SubledgerModule);
        Assert.Contains("subledger", unknown.Errors.Keys);
    }

    [Fact]
    public async Task Reopen_WritesActorReasonAndStatusesToTheAuditChain()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1, closed: true);
        AppendAuditEntry? entry = null;
        _harness.AuditLedger
            .Setup(a => a.AppendAsync(It.IsAny<AppendAuditEntry>(), It.IsAny<CancellationToken>()))
            .Callback<AppendAuditEntry, CancellationToken>((e, _) => entry = e)
            .Returns(Task.CompletedTask);

        var reopened = await _harness.Closing.ReopenPeriodAsync(period.Id, "  " + Reason + "  ", CancellationToken.None);

        Assert.Equal(FiscalPeriodStatuses.Open, reopened.Status);
        Assert.NotNull(entry);
        _harness.AuditLedger.Verify(a => a.AppendAsync(It.IsAny<AppendAuditEntry>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null, PeriodErrors.ReasonRequired)]
    [InlineData("   ", PeriodErrors.ReasonRequired)]
    [InlineData("no", PeriodErrors.ReasonLength)]
    public async Task Reopen_NeedsAReason(string? reason, string code)
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1, closed: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Closing.ReopenPeriodAsync(period.Id, reason, CancellationToken.None));

        Assert.Equal(code, error.Code);
        Assert.True(period.IsClosed);
    }

    [Theory]
    [InlineData(PermissionCatalog.PeriodReopen)]
    public async Task Reopen_NeedsItsPermission(string permission)
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1, closed: true);
        _ = _harness.Permissions.Revoked.Add(permission);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Closing.ReopenPeriodAsync(period.Id, Reason, CancellationToken.None));
    }

    [Fact]
    public async Task SoftCloseAndLock_NeedTheLockPermission()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _ = _harness.Permissions.Revoked.Add(PermissionCatalog.PeriodLock);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Closing.SoftClosePeriodAsync(period.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Closing.LockPeriodAsync(period.Id, null, CancellationToken.None));
        Assert.Equal(FiscalPeriodStatuses.Open, period.Status);
    }

    [Fact]
    public async Task Reopen_ASoftClosedPeriodIsRefused()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        period.SoftClose();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenPeriodAsync(period.Id, Reason, CancellationToken.None));

        Assert.Equal(PeriodErrors.InvalidTransition, error.Code);
    }

    [Fact]
    public async Task Reopen_IsRefusedOnceTheNextYearHasPostingsBeyondOpening()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(2026), 12, closed: true);
        var january = _harness.AddPeriod(_harness.AddCalendarYear(2027), 1);
        AddPosted(january, JournalTypes.Opening);

        _ = await _harness.Closing.ReopenPeriodAsync(period.Id, Reason, CancellationToken.None);
        period.Close();
        AddPosted(january, JournalTypes.Standard);
        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenPeriodAsync(period.Id, Reason, CancellationToken.None));

        Assert.Equal(PeriodErrors.NextYearPosted, error.Code);
    }

    [Fact]
    public async Task YearEnd_ASecondRunReturnsTheFirstOneAndClosesNothingAgain()
    {
        var year = _harness.AddCalendarYear(closed: true);

        var first = await _harness.Closing.RunYearEndCloseAsync(year.Id, CancellationToken.None);
        var second = await _harness.Closing.RunYearEndCloseAsync(year.Id, CancellationToken.None);

        Assert.Same(first, second);
        Assert.True(year.IsClosed);
        Assert.Single(_harness.ClosingRuns.Items);
        _harness.YearEnd.Verify(g => g.CloseAsync(It.IsAny<FatturaFacile.Application.Ledger.Closing.YearEndClosingRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task YearEnd_IsBlockedByOpenSubledgersAndAMissingRevaluation()
    {
        var year = _harness.AddCalendarYear(closed: true);
        _harness.YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(["INVENTORY"]);

        var subledger = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.RunYearEndCloseAsync(year.Id, CancellationToken.None));
        _harness.YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _harness.YearEndPreconditions
            .Setup(p => p.IsRevaluationPendingAsync(year.EndDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var revaluation = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.RunYearEndCloseAsync(year.Id, CancellationToken.None));

        Assert.Equal((PeriodErrors.SubledgerOpen, PeriodErrors.RevaluationRequired), (subledger.Code, revaluation.Code));
        Assert.False(year.IsClosed);
    }

    [Fact]
    public async Task YearEnd_TheReversalIsRefusedOnceTheNextYearHasPostings()
    {
        var year = _harness.AddCalendarYear(closed: true);
        _ = await _harness.Closing.RunYearEndCloseAsync(year.Id, CancellationToken.None);
        var next = _harness.FiscalYears.Items.Single(y => y.Id != year.Id);
        var nextId = next.Id;
        AddPosted(_harness.FiscalPeriods.Items.First(p => p.FiscalYearId == nextId), JournalTypes.Standard);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenFiscalYearAsync(year.Id, Reason, CancellationToken.None));

        Assert.Equal(PeriodErrors.ReversalBlocked, error.Code);
        Assert.True(year.IsClosed);
    }

    private void AddPosted(FiscalPeriod period, string journalType)
    {
        var entry = new JournalEntry(period.Id, "JE-" + journalType, period.StartDate, period.StartDate, "Entry", JournalTypes.StatutoryLedger, journalType);
        entry.Post(_harness.Now, by: null);
        _harness.JournalEntries.Items.Add(entry);
    }
}
