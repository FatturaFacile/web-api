// <copyright file="PeriodClosingServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PeriodClosingServiceTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task ClosePeriodAsync_RejectsAnUnknownPeriod()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.ClosePeriodAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, error.Code);
    }

    [Fact]
    public async Task ClosePeriodAsync_ReturnsAClosedPeriodAsItIs()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1, closed: true);
        _harness.PeriodReader.Setup(r => r.ReadAsync(period, It.IsAny<CancellationToken>())).ReturnsAsync(PeriodCloseFindings.None with { Drafts = 5 });

        var result = await _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None);

        Assert.Same(period, result);
        Assert.Empty(_harness.PeriodLocks.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ClosePeriodAsync_IsRefusedWhileTheChecklistHasBlockingItems()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.PeriodReader.Setup(r => r.ReadAsync(period, It.IsAny<CancellationToken>())).ReturnsAsync(PeriodCloseFindings.None with { Drafts = 2 });

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodCloseBlocked, error.Code);
        Assert.Contains("Draft journals not yet posted (2).", error.Message, StringComparison.Ordinal);
        Assert.False(period.IsClosed);
        Assert.Empty(_harness.PeriodLocks.Items);
    }

    [Fact]
    public async Task ClosePeriodAsync_IsRefusedWhileABlockingTaskIsOpen()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "Sign off", description: null, isBlocking: true));

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None));

        Assert.Contains("Blocking close tasks still open (1).", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ClosePeriodAsync_ClosesThePeriodAndLocksTheSevenSubledgers()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var result = await _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None);

        Assert.True(result.IsClosed);
        Assert.Equal(FiscalCalendarRules.SubledgerModules, _harness.PeriodLocks.Items.Select(l => l.SubledgerModule));
        Assert.All(_harness.PeriodLocks.Items, l => Assert.Equal((period.Id, true, _harness.UserId, _harness.Now), (l.FiscalPeriodId, l.IsLocked, l.LockedBy, l.LockedAt)));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ClosePeriodAsync_LocksAgainTheSubledgersThatWereUnlocked()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var unlocked = new PeriodLock(period.Id, "GL", Guid.NewGuid(), _harness.Now.AddDays(-5));
        unlocked.Unlock();
        _harness.PeriodLocks.Items.Add(unlocked);

        _ = await _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None);

        Assert.Equal(7, _harness.PeriodLocks.Items.Count);
        Assert.True(unlocked.IsLocked);
        Assert.Equal((_harness.UserId, _harness.Now), (unlocked.LockedBy, unlocked.LockedAt));
    }

    [Fact]
    public async Task ReopenPeriodAsync_RejectsAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.ReopenPeriodAsync(Guid.NewGuid(), "Late supplier invoice", CancellationToken.None));

    [Fact]
    public async Task ReopenPeriodAsync_IsRefusedWhenTheYearIsClosed()
    {
        var year = _harness.AddCalendarYear();
        var period = _harness.FiscalPeriods.Items[0];
        year.Close(_harness.Now, _harness.UserId);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenPeriodAsync(period.Id, "Late supplier invoice", CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodYearClosed, error.Code);
        Assert.Equal("FY2026", error.Parameters["year"]);
    }

    [Fact]
    public async Task ReopenPeriodAsync_OpensThePeriodAndUnlocksItsSubledgers()
    {
        _ = _harness.AddCalendarYear();
        var period = _harness.FiscalPeriods.Items[0];
        _ = await _harness.Closing.ClosePeriodAsync(period.Id, CancellationToken.None);

        var result = await _harness.Closing.ReopenPeriodAsync(period.Id, "Late supplier invoice", CancellationToken.None);

        Assert.False(result.IsClosed);
        Assert.All(_harness.PeriodLocks.Items, l => Assert.False(l.IsLocked));
    }

    [Fact]
    public async Task ReopenPeriodAsync_OpensAPeriodWhoseYearIsMissing()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        period.Close();
        _harness.FiscalPeriods.Items.Add(period);

        var result = await _harness.Closing.ReopenPeriodAsync(period.Id, "Late supplier invoice", CancellationToken.None);

        Assert.False(result.IsClosed);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.CloseFiscalYearAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_RejectsAClosedYear()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now, _harness.UserId);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearAlreadyClosed, error.Code);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_RejectsAYearWithOpenPeriodsUpToTwelve()
    {
        var year = _harness.AddCalendarYear(closed: true);
        _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 5).Reopen();
        _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 6).Reopen();
        _ = _harness.AddPeriod(year, 13);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearPeriodsOpen, error.Code);
        Assert.Equal(2, error.Parameters["count"]);
        Assert.False(year.IsClosed);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_RejectsAYearWithoutAPeriodToReceiveTheClosingEntries()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        _harness.FiscalYears.Items.Add(year);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.ClosingPeriodNotFound, error.Code);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_ClosesTheYearAndRecordsTheRunInPeriodTwelve()
    {
        var year = _harness.AddCalendarYear(closed: true);
        var december = _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 12);
        var journal = new YearEndJournal(Guid.NewGuid(), "YE-CLOSE-FY2026", 3, new DateOnly(2026, 12, 31));
        _harness.YearEnd
            .Setup(g => g.CloseAsync(It.IsAny<YearEndClosingRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new YearEndClosingResult(journal, -250.5m));

        var run = await _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None);

        Assert.True(year.IsClosed);
        Assert.True(year.IsLocked);
        Assert.Equal((_harness.Now, _harness.UserId), (year.ClosedAt, year.ClosedBy));
        Assert.Equal((december.Id, journal.Id, -250.5m, _harness.UserId, _harness.Now), (run.FiscalPeriodId, run.ClosingJournalId, run.NetIncomeAmount, run.ExecutedBy, run.ExecutedAt));
        Assert.Equal(FinancialClosingRun.CompletedStatus, run.Status);
        Assert.Equal(journal.Id, run.RetainedEarningsJournalId);
        Assert.Same(run, Assert.Single(_harness.ClosingRuns.Items));
        _harness.YearEnd.Verify(
            g => g.CloseAsync(It.Is<YearEndClosingRequest>(r => r.Year == year && r.ClosingPeriod == december && r.Book == LedgerBook.Statutory && r.Revision == 0), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_AYearWithoutAResultLinksNoRetainedEarningsEntry()
    {
        var year = _harness.AddCalendarYear(closed: true);
        var journal = new YearEndJournal(Guid.NewGuid(), "YE-CLOSE-FY2026", 2, new DateOnly(2026, 12, 31));
        _harness.YearEnd
            .Setup(g => g.CloseAsync(It.IsAny<YearEndClosingRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new YearEndClosingResult(journal, 0m));

        var run = await _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None);

        Assert.Equal(journal.Id, run.ClosingJournalId);
        Assert.Null(run.RetainedEarningsJournalId);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_PrefersTheAdjustmentPeriodAndCountsEarlierClosingsInTheRevision()
    {
        var year = _harness.AddCalendarYear(closed: true);
        var adjustment = _harness.AddPeriod(year, 13);
        _harness.ClosingRuns.Items.Add(new FinancialClosingRun(adjustment.Id, closingJournalId: null, 0m, Guid.NewGuid(), _harness.Now));
        _harness.ClosingRuns.Items.Add(new FinancialClosingRun(adjustment.Id, closingJournalId: null, 0m, Guid.NewGuid(), _harness.Now));

        var run = await _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None);

        Assert.Equal(adjustment.Id, run.FiscalPeriodId);
        Assert.Null(run.ClosingJournalId);
        _harness.YearEnd.Verify(g => g.CloseAsync(It.Is<YearEndClosingRequest>(r => r.ClosingPeriod == adjustment && r.Revision == 2), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CloseFiscalYearAsync_CarriesTheBalancesForwardToTheNextCalendarYear()
    {
        var year = _harness.AddCalendarYear(closed: true);
        var opening = new YearEndJournal(Guid.NewGuid(), "OPEN-FY2027", 4, new DateOnly(2027, 1, 1));
        _harness.YearEnd
            .Setup(g => g.OpenAsync(It.IsAny<YearEndOpeningRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(opening);

        _ = await _harness.Closing.CloseFiscalYearAsync(year.Id, CancellationToken.None);

        var next = _harness.FiscalYears.Items.Single(y => string.Equals(y.YearCode, "FY2027", StringComparison.Ordinal));
        _harness.YearEnd.Verify(
            g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.Year == year && r.NextYear == next && r.FirstPeriod!.FiscalYearId == next.Id && r.Book == LedgerBook.Statutory), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.ReopenFiscalYearAsync(Guid.NewGuid(), "Audit", CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_IsRefusedAfterTheAgmApproval()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now, _harness.UserId);
        year.ApproveAtAgm(_harness.Now, _harness.UserId, resolutionReference: null);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenFiscalYearAsync(year.Id, "Audit", CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearApprovedAtAgm, error.Code);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_IsRefusedForAnOpenYear()
    {
        var year = _harness.AddCalendarYear();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ReopenFiscalYearAsync(year.Id, "Audit", CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotClosed, error.Code);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_OpensTheLastPeriodsReversesTheClosingAndRecordsTheReason()
    {
        var year = _harness.AddCalendarYear(closed: true);
        var adjustment = _harness.AddPeriod(year, 13, closed: true);
        var december = _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 12);
        var november = _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 11);
        var novemberLock = new PeriodLock(november.Id, "GL", Guid.NewGuid(), _harness.Now);
        var decemberLock = new PeriodLock(december.Id, "GL", Guid.NewGuid(), _harness.Now);
        _harness.PeriodLocks.Items.Add(novemberLock);
        _harness.PeriodLocks.Items.Add(decemberLock);

        var journalId = Guid.NewGuid();
        var run = new FinancialClosingRun(adjustment.Id, journalId, 10m, Guid.NewGuid(), _harness.Now);
        _harness.ClosingRuns.Items.Add(run);
        year.Close(_harness.Now.AddDays(-1), Guid.NewGuid());

        var result = await _harness.Closing.ReopenFiscalYearAsync(year.Id, "Audit adjustments", CancellationToken.None);

        Assert.Same(year, result);
        Assert.Equal((false, false), (year.IsClosed, year.IsLocked));
        Assert.Equal(("Audit adjustments", _harness.UserId, _harness.Now), (year.ReopenReason, year.ReopenedBy, year.ReopenedAt));
        Assert.False(adjustment.IsClosed);
        Assert.False(december.IsClosed);
        Assert.True(november.IsClosed);
        Assert.True(novemberLock.IsLocked);
        Assert.False(decemberLock.IsLocked);
        Assert.Equal(FinancialClosingRun.ReversedStatus, run.Status);
        _harness.YearEnd.Verify(g => g.ReverseAsync(It.Is<YearEndReversalRequest>(r => r.Year == year && r.ClosingJournalId == journalId && r.Reason == "Audit adjustments" && r.Actor == _harness.UserId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_ReversesTheOpeningEntriesEvenWithoutAClosingRun()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now, _harness.UserId);

        _ = await _harness.Closing.ReopenFiscalYearAsync(year.Id, "Audit", CancellationToken.None);

        _harness.YearEnd.Verify(g => g.ReverseAsync(It.Is<YearEndReversalRequest>(r => r.ClosingJournalId == null), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReopenFiscalYearAsync_ReversesTheLatestCompletedRunOnly()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now, _harness.UserId);
        var december = _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 12);
        var old = new FinancialClosingRun(december.Id, Guid.NewGuid(), 1m, Guid.NewGuid(), _harness.Now.AddDays(-10));
        var reversed = new FinancialClosingRun(december.Id, Guid.NewGuid(), 2m, Guid.NewGuid(), _harness.Now.AddDays(-1));
        reversed.MarkReversed();
        var latest = new FinancialClosingRun(december.Id, Guid.NewGuid(), 3m, Guid.NewGuid(), _harness.Now.AddDays(-2));
        _harness.ClosingRuns.Items.Add(old);
        _harness.ClosingRuns.Items.Add(reversed);
        _harness.ClosingRuns.Items.Add(latest);

        _ = await _harness.Closing.ReopenFiscalYearAsync(year.Id, "Audit", CancellationToken.None);

        Assert.Equal(FinancialClosingRun.CompletedStatus, old.Status);
        Assert.Equal(FinancialClosingRun.ReversedStatus, latest.Status);
        _harness.YearEnd.Verify(g => g.ReverseAsync(It.Is<YearEndReversalRequest>(r => r.ClosingJournalId == latest.ClosingJournalId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApproveAtAgmAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.ApproveAtAgmAsync(Guid.NewGuid(), resolutionReference: null, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task ApproveAtAgmAsync_IsRefusedUntilTheYearIsClosed()
    {
        var year = _harness.AddCalendarYear();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.ApproveAtAgmAsync(year.Id, resolutionReference: null, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotClosedForAgm, error.Code);
    }

    [Fact]
    public async Task ApproveAtAgmAsync_RecordsTheApproval()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now.AddDays(-1), Guid.NewGuid());

        var result = await _harness.Closing.ApproveAtAgmAsync(year.Id, "AGM-2027", CancellationToken.None);

        Assert.Same(year, result);
        Assert.Equal((_harness.Now, _harness.UserId, "AGM-2027", true), (year.AgmApprovedAt, year.AgmApprovedBy, year.AgmResolutionReference, year.IsLocked));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApproveAtAgmAsync_ReturnsAnApprovedYearAsItIs()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now.AddDays(-3), Guid.NewGuid());
        year.ApproveAtAgm(_harness.Now.AddDays(-2), Guid.NewGuid(), "FIRST");

        var result = await _harness.Closing.ApproveAtAgmAsync(year.Id, "SECOND", CancellationToken.None);

        Assert.Equal("FIRST", result.AgmResolutionReference);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CarryForwardAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Closing.CarryForwardAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task CarryForwardAsync_IsRefusedUntilTheYearIsClosed()
    {
        var year = _harness.AddCalendarYear();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Closing.CarryForwardAsync(year.Id, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotClosedForCarryForward, error.Code);
    }

    [Fact]
    public async Task CarryForwardAsync_ReturnsTheOpeningEntryOfTheGateway()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now, _harness.UserId);
        var next = _harness.AddCalendarYear(2027);
        var opening = new YearEndJournal(Guid.NewGuid(), "OPEN-FY2027", 2, new DateOnly(2027, 1, 1));
        _harness.YearEnd.Setup(g => g.OpenAsync(It.IsAny<YearEndOpeningRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(opening);

        var result = await _harness.Closing.CarryForwardAsync(year.Id, CancellationToken.None);

        Assert.Same(opening, result);
        _harness.YearEnd.Verify(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.NextYear == next && r.FirstPeriod!.PeriodNumber == 1 && r.Actor == _harness.UserId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CarryForwardAsync_SendsNoNextYearWhenThereIsNoneAndItCannotBeOpened()
    {
        var year = new FiscalYear("FY2026/27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        year.Close(_harness.Now, _harness.UserId);
        _harness.FiscalYears.Items.Add(year);

        var result = await _harness.Closing.CarryForwardAsync(year.Id, CancellationToken.None);

        Assert.Null(result);
        _harness.YearEnd.Verify(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.NextYear == null && r.FirstPeriod == null), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CarryForwardAsync_SendsNoFirstPeriodWhenTheNextYearHasNone()
    {
        var year = new FiscalYear("FY2026/27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        year.Close(_harness.Now, _harness.UserId);
        var next = new FiscalYear("FY2027/28", new DateOnly(2027, 4, 1), new DateOnly(2028, 3, 31));
        _harness.FiscalYears.Items.Add(year);
        _harness.FiscalYears.Items.Add(next);

        _ = await _harness.Closing.CarryForwardAsync(year.Id, CancellationToken.None);

        _harness.YearEnd.Verify(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.NextYear == next && r.FirstPeriod == null), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void ClosingPeriodOf_PrefersTheAdjustmentPeriod()
    {
        var year = _harness.AddCalendarYear();
        var adjustment = _harness.AddPeriod(year, 13);

        Assert.Same(adjustment, PeriodClosingService.ClosingPeriodOf(_harness.FiscalPeriods.Items));
    }

    [Fact]
    public void ClosingPeriodOf_FallsBackToPeriodTwelve()
    {
        _ = _harness.AddCalendarYear();

        Assert.Equal(12, PeriodClosingService.ClosingPeriodOf(_harness.FiscalPeriods.Items).PeriodNumber);
    }

    [Fact]
    public void ClosingPeriodOf_FailsWithoutPeriodTwelveOrThirteen()
    {
        var year = _harness.AddCalendarYear();
        var early = _harness.FiscalPeriods.Items.Where(p => p.PeriodNumber < 12).ToList();

        Assert.Equal(year.Id, early[0].FiscalYearId);
        Assert.Throws<EntityNotFoundException>(() => PeriodClosingService.ClosingPeriodOf(early));
        Assert.Throws<ArgumentNullException>(() => PeriodClosingService.ClosingPeriodOf(null!));
    }

    [Fact]
    public async Task FirstPeriodOfAsync_IsThePeriodThatStartsFirst()
    {
        var year = _harness.AddCalendarYear();
        _ = _harness.AddPeriod(year, 13);

        var first = await _harness.Closing.FirstPeriodOfAsync(year, CancellationToken.None);

        Assert.Equal(1, first!.PeriodNumber);
    }

    [Fact]
    public async Task FirstPeriodOfAsync_IsNullForAYearWithoutPeriodsAndRejectsNull()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Null(await _harness.Closing.FirstPeriodOfAsync(year, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Closing.FirstPeriodOfAsync(null!, CancellationToken.None));
    }
}
