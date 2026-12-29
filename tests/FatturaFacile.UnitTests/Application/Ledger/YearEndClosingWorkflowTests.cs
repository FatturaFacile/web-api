// <copyright file="YearEndClosingWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class YearEndClosingWorkflowTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task StatusAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Workflow.StatusAsync(Guid.NewGuid(), LedgerBook.Statutory, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task StatusAsync_OfAFreshYearHasTheFirstStageReadyAndTheOthersBlocked()
    {
        var year = _harness.AddCalendarYear();

        var status = await _harness.Workflow.StatusAsync(year.Id, LedgerBook.Statutory, CancellationToken.None);

        Assert.Equal((year.Id, "FY2026", "open", "01", "statutory", 1, false), (status.FiscalYearId, status.YearCode, status.YearStatus, status.Ledger, status.LedgerType, status.NextStage, status.IsComplete));
        Assert.Equal(["period_lock", "net_result", "closing", "opening"], status.Stages.Select(s => s.Key));
        Assert.Equal([1, 2, 3, 4], status.Stages.Select(s => s.Stage));
        Assert.Equal(["ready", "blocked", "blocked", "blocked"], status.Stages.Select(s => s.Status));
        Assert.All(status.Stages, s => Assert.Null(s.JournalEntryId));
        Assert.All(status.Stages, s => Assert.Null(s.Summary));
        Assert.All(status.Stages, s => Assert.Null(s.ExecutedAt));
    }

    [Theory]
    [InlineData(LedgerBook.Tax, "02", "tax")]
    [InlineData(LedgerBook.Ifrs, "03", "ifrs")]
    public async Task StatusAsync_NamesTheBook(LedgerBook book, string code, string type)
    {
        var year = _harness.AddCalendarYear();

        var status = await _harness.Workflow.StatusAsync(year.Id, book, CancellationToken.None);

        Assert.Equal((code, type), (status.Ledger, status.LedgerType));
    }

    [Fact]
    public async Task StatusAsync_ShowsTheCompletedStagesWithTheirRecordAndMovesTheReadyStageOn()
    {
        var year = _harness.AddCalendarYear();
        var journalId = Guid.NewGuid();
        var user = Guid.NewGuid();
        _harness.YearStages.Items.Add(new YearEndClosingStage(year.Id, "statutory", 1, journalEntryId: null, /*lang=json,strict*/ "{\"periods_closed\":12,\"periods_total\":12}", user, _harness.Now));
        _harness.YearStages.Items.Add(new YearEndClosingStage(year.Id, "statutory", 2, journalId, summaryJson: null, user, _harness.Now));

        var status = await _harness.Workflow.StatusAsync(year.Id, LedgerBook.Statutory, CancellationToken.None);

        Assert.Equal(["completed", "completed", "ready", "blocked"], status.Stages.Select(s => s.Status));
        Assert.Equal(3, status.NextStage);
        Assert.Equal(12, status.Stages[0].Summary!.Value.GetProperty("periods_closed").GetInt32());
        Assert.Equal((user, "2027-01-15T10:00:00+00:00"), (status.Stages[0].ExecutedBy, status.Stages[0].ExecutedAt));
        Assert.Equal(journalId, status.Stages[1].JournalEntryId);
        Assert.Null(status.Stages[1].Summary);
    }

    [Fact]
    public async Task StatusAsync_IsCompleteWhenAllFourStagesAreRecordedAndReadsOnlyTheBookAsked()
    {
        var year = _harness.AddCalendarYear();
        foreach (var stage in new[] { 1, 2, 3, 4 })
        {
            _harness.YearStages.Items.Add(new YearEndClosingStage(year.Id, "statutory", stage, journalEntryId: null, summaryJson: null, Guid.NewGuid(), _harness.Now));
        }

        var statutory = await _harness.Workflow.StatusAsync(year.Id, LedgerBook.Statutory, CancellationToken.None);
        var tax = await _harness.Workflow.StatusAsync(year.Id, LedgerBook.Tax, CancellationToken.None);

        Assert.True(statutory.IsComplete);
        Assert.Null(statutory.NextStage);
        Assert.Equal(["completed", "completed", "completed", "completed"], statutory.Stages.Select(s => s.Status));
        Assert.False(tax.IsComplete);
        Assert.Equal(1, tax.NextStage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(-1)]
    public async Task ExecuteAsync_RejectsAStageOutsideOneToFourBeforeLookingForTheYear(int stage)
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Workflow.ExecuteAsync(Guid.NewGuid(), LedgerBook.Statutory, stage, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.StageNotFound, error.Code);
    }

    [Fact]
    public async Task ExecuteAsync_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Workflow.ExecuteAsync(Guid.NewGuid(), LedgerBook.Statutory, 1, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsACompletedStageAsRecordedWithoutRunningItAgain()
    {
        var year = _harness.AddCalendarYear();
        _harness.YearStages.Items.Add(new YearEndClosingStage(year.Id, "statutory", 1, journalEntryId: null, /*lang=json,strict*/ "{\"periods_closed\":0}", Guid.NewGuid(), _harness.Now));

        var result = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 1, CancellationToken.None);

        Assert.True(result.AlreadyCompleted);
        Assert.Equal("completed", result.Stage.Status);
        Assert.Empty(_harness.YearStages.Added);
        Assert.All(_harness.FiscalPeriods.Items, p => Assert.False(p.IsClosed));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 1)]
    public async Task ExecuteAsync_RefusesAStageBeforeTheFirstEarlierOneIsCompleted(int stage, int missing)
    {
        var year = _harness.AddCalendarYear();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, stage, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.StageOutOfOrder, error.Code);
        Assert.Equal((stage, missing), (error.Parameters["stage"], error.Parameters["previous"]));
    }

    [Fact]
    public async Task ExecuteAsync_RefusesStageFourWhileStageThreeIsMissing()
    {
        var year = _harness.AddCalendarYear();
        Complete(year, LedgerBook.Statutory, 1, 2);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 4, CancellationToken.None));

        Assert.Equal(3, error.Parameters["previous"]);
    }

    [Fact]
    public async Task ExecuteAsync_StageOneClosesEveryOpenPeriodInOrder()
    {
        var year = _harness.AddCalendarYear();
        _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 1).Close();

        var result = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 1, CancellationToken.None);

        Assert.False(result.AlreadyCompleted);
        Assert.All(_harness.FiscalPeriods.Items, p => Assert.True(p.IsClosed));
        var recorded = Assert.Single(_harness.YearStages.Added);
        Assert.Equal((year.Id, "statutory", 1, "period_lock", _harness.UserId, _harness.Now), (recorded.FiscalYearId, recorded.LedgerType, recorded.Stage, recorded.StageKey, recorded.ExecutedBy, recorded.ExecutedAt));
        Assert.Null(recorded.JournalEntryId);
        Assert.Equal((11, 12), (Summary(recorded).GetProperty("periods_closed").GetInt32(), Summary(recorded).GetProperty("periods_total").GetInt32()));
        Assert.Equal(("completed", 2), (result.Stage.Status, (await _harness.Workflow.StatusAsync(year.Id, LedgerBook.Statutory, CancellationToken.None)).NextStage));
    }

    [Fact]
    public async Task ExecuteAsync_StageOneIsRefusedWhileAPeriodHasBlockingItemsAndRecordsNothing()
    {
        var year = _harness.AddCalendarYear();
        _harness.PeriodReader
            .Setup(r => r.ReadAsync(It.Is<FiscalPeriod>(p => p.PeriodNumber == 2), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PeriodCloseFindings.None with { Drafts = 1 });

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 1, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodCloseBlocked, error.Code);
        Assert.Empty(_harness.YearStages.Added);
    }

    [Theory]
    [InlineData(125.5, "125.5000", "profit")]
    [InlineData(-40, "-40.0000", "loss")]
    [InlineData(0, "0.0000", "profit")]
    public async Task ExecuteAsync_StageTwoRecordsTheNetResultOfTheBook(double net, string expected, string result)
    {
        var year = _harness.AddCalendarYear();
        Complete(year, LedgerBook.Tax, 1);
        _harness.YearEnd.Setup(g => g.NetResultAsync(year, LedgerBook.Tax, It.IsAny<CancellationToken>())).ReturnsAsync(Math.Round((decimal)net, 8, MidpointRounding.ToEven));

        var run = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Tax, 2, CancellationToken.None);

        Assert.False(run.AlreadyCompleted);
        var recorded = Assert.Single(_harness.YearStages.Added);
        Assert.Equal(("tax", "net_result"), (recorded.LedgerType, recorded.StageKey));
        Assert.Equal((expected, result), (Summary(recorded).GetProperty("net_result").GetString(), Summary(recorded).GetProperty("result").GetString()));
        Assert.Equal(expected, run.Stage.Summary!.Value.GetProperty("net_result").GetString());
    }

    [Fact]
    public async Task ExecuteAsync_StageThreeOfTheStatutoryBookClosesTheYearAndRecordsTheClosingEntry()
    {
        var year = _harness.AddCalendarYear(closed: true);
        Complete(year, LedgerBook.Statutory, 1, 2);
        var entry = new YearEndJournal(Guid.NewGuid(), "YE-CLOSE-FY2026", 5, new DateOnly(2026, 12, 31));
        _harness.YearEnd.Setup(g => g.FindClosingAsync(year, LedgerBook.Statutory, It.IsAny<CancellationToken>())).ReturnsAsync(entry);
        _harness.YearEnd.Setup(g => g.NetResultAsync(year, LedgerBook.Statutory, It.IsAny<CancellationToken>())).ReturnsAsync(10m);

        var run = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 3, CancellationToken.None);

        Assert.True(year.IsClosed);
        Assert.Single(_harness.ClosingRuns.Items);
        var recorded = _harness.YearStages.Added.Single();
        Assert.Equal(entry.Id, recorded.JournalEntryId);
        Assert.Equal(("10.0000", "YE-CLOSE-FY2026", 5), (Summary(recorded).GetProperty("net_result").GetString(), Summary(recorded).GetProperty("entry_number").GetString(), Summary(recorded).GetProperty("lines").GetInt32()));
        Assert.Equal(("completed", entry.Id), (run.Stage.Status, run.Stage.JournalEntryId));
    }

    [Fact]
    public async Task ExecuteAsync_StageThreeDoesNotCloseAYearThatIsClosedAlready()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);
        Complete(year, LedgerBook.Statutory, 1, 2);

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 3, CancellationToken.None);

        Assert.Empty(_harness.ClosingRuns.Items);
        var recorded = _harness.YearStages.Added.Single();
        Assert.Null(recorded.JournalEntryId);
        Assert.Equal(JsonValueKind.Null, Summary(recorded).GetProperty("entry_number").ValueKind);
        Assert.Equal(0, Summary(recorded).GetProperty("lines").GetInt32());
    }

    [Fact]
    public async Task ExecuteAsync_StageThreeOfAParallelBookReturnsTheEntryAlreadyPosted()
    {
        var year = _harness.AddCalendarYear();
        Complete(year, LedgerBook.Tax, 1, 2);
        var entry = new YearEndJournal(Guid.NewGuid(), "YE-CLOSE-FY2026-TAX", 2, new DateOnly(2026, 12, 31));
        _harness.YearEnd.Setup(g => g.FindClosingAsync(year, LedgerBook.Tax, It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Tax, 3, CancellationToken.None);

        _harness.YearEnd.Verify(g => g.CloseAsync(It.IsAny<YearEndClosingRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal(entry.Id, _harness.YearStages.Added.Single().JournalEntryId);
        Assert.False(year.IsClosed);
    }

    [Fact]
    public async Task ExecuteAsync_StageThreeOfAParallelBookIsRefusedWhilePeriodsAreOpen()
    {
        var year = _harness.AddCalendarYear();
        Complete(year, LedgerBook.Ifrs, 1, 2);
        _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3).Close();

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Ifrs, 3, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearPeriodsOpen, error.Code);
        Assert.Equal(11, error.Parameters["count"]);
    }

    [Fact]
    public async Task ExecuteAsync_StageThreeOfAParallelBookPostsTheClosingInPeriodTwelve()
    {
        var year = _harness.AddCalendarYear(closed: true);
        Complete(year, LedgerBook.Tax, 1, 2);
        var entry = new YearEndJournal(Guid.NewGuid(), "YE-CLOSE-FY2026-TAX", 2, new DateOnly(2026, 12, 31));
        _harness.YearEnd
            .Setup(g => g.CloseAsync(It.Is<YearEndClosingRequest>(r => r.Book == LedgerBook.Tax), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new YearEndClosingResult(entry, 5m));

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Tax, 3, CancellationToken.None);

        _harness.YearEnd.Verify(g => g.CloseAsync(It.Is<YearEndClosingRequest>(r => r.ClosingPeriod.PeriodNumber == 12 && r.Revision == 0 && r.Year == year), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal(entry.Id, _harness.YearStages.Added.Single().JournalEntryId);
    }

    [Fact]
    public async Task ExecuteAsync_StageFourOfTheStatutoryBookCarriesTheBalancesForward()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);
        Complete(year, LedgerBook.Statutory, 1, 2, 3);
        var opening = new YearEndJournal(Guid.NewGuid(), "OPEN-FY2027", 8, new DateOnly(2027, 1, 1));
        _harness.YearEnd.Setup(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.Book == LedgerBook.Statutory), It.IsAny<CancellationToken>())).ReturnsAsync(opening);

        var run = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 4, CancellationToken.None);

        var recorded = _harness.YearStages.Added.Single();
        Assert.Equal(opening.Id, recorded.JournalEntryId);
        Assert.Equal(("OPEN-FY2027", "2027-01-01", 8), (Summary(recorded).GetProperty("entry_number").GetString(), Summary(recorded).GetProperty("opening_date").GetString(), Summary(recorded).GetProperty("lines").GetInt32()));
        Assert.Equal("completed", run.Stage.Status);
    }

    [Fact]
    public async Task ExecuteAsync_StageFourOfTheStatutoryBookNeedsAClosedYear()
    {
        var year = _harness.AddCalendarYear();
        Complete(year, LedgerBook.Statutory, 1, 2, 3);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 4, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotClosedForCarryForward, error.Code);
    }

    [Fact]
    public async Task ExecuteAsync_StageFourWithNothingToCarryForwardRecordsEmptyFigures()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);
        Complete(year, LedgerBook.Statutory, 1, 2, 3);

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Statutory, 4, CancellationToken.None);

        var recorded = _harness.YearStages.Added.Single();
        Assert.Null(recorded.JournalEntryId);
        Assert.Equal(JsonValueKind.Null, Summary(recorded).GetProperty("entry_number").ValueKind);
        Assert.Equal(JsonValueKind.Null, Summary(recorded).GetProperty("opening_date").ValueKind);
        Assert.Equal(0, Summary(recorded).GetProperty("lines").GetInt32());
    }

    [Fact]
    public async Task ExecuteAsync_StageFourOfAParallelBookOpensTheNextYearInThatBook()
    {
        var year = _harness.AddCalendarYear(closed: true);
        Complete(year, LedgerBook.Ifrs, 1, 2, 3);
        var opening = new YearEndJournal(Guid.NewGuid(), "OPEN-FY2027-IFRS", 3, new DateOnly(2027, 1, 1));
        _harness.YearEnd.Setup(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.Book == LedgerBook.Ifrs), It.IsAny<CancellationToken>())).ReturnsAsync(opening);

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Ifrs, 4, CancellationToken.None);

        Assert.Equal(opening.Id, _harness.YearStages.Added.Single().JournalEntryId);
        _harness.YearEnd.Verify(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.Year == year && r.NextYear!.YearCode == "FY2027" && r.FirstPeriod!.PeriodNumber == 1), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_StageFourOfAParallelBookWithoutANextYearPostsNothing()
    {
        var year = new FiscalYear("FY2026/27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _harness.FiscalYears.Items.Add(year);
        Complete(year, LedgerBook.Tax, 1, 2, 3);

        _ = await _harness.Workflow.ExecuteAsync(year.Id, LedgerBook.Tax, 4, CancellationToken.None);

        _harness.YearEnd.Verify(g => g.OpenAsync(It.Is<YearEndOpeningRequest>(r => r.NextYear == null && r.FirstPeriod == null), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Null(_harness.YearStages.Added.Single().JournalEntryId);
    }

    private static JsonElement Summary(YearEndClosingStage stage) =>
        JsonElement.Parse(stage.SummaryJson!);

    private void Complete(FiscalYear year, LedgerBook book, params int[] stages)
    {
        foreach (var stage in stages)
        {
            _harness.YearStages.Items.Add(new YearEndClosingStage(year.Id, book.ToApiName(), stage, journalEntryId: null, summaryJson: null, Guid.NewGuid(), _harness.Now));
        }
    }
}
