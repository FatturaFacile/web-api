// <copyright file="YearEndClosingWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The 4-stage year-end workflow of a fiscal year in one ledger book (Laravel "YearEndClosingWorkflowService"), each stage recorded
/// once and run in order: 1 period lock (every open period of the year is closed), 2 net result (the profit or loss of the book is
/// computed and recorded), 3 closing (revenue and expense accounts are closed against retained earnings; for the statutory book this
/// is the fiscal year closing, which marks the year closed) and 4 opening (the balances are carried forward as the opening entry of
/// the next year). A stage already completed is not run again: asking for it returns the recorded result, so a repeated request is
/// safe and never posts a second entry. Callers run it inside a transaction.
/// </summary>
/// <param name="repos">The fiscal calendar repositories.</param>
/// <param name="closing">The period closing service.</param>
/// <param name="journals">The year-end journal gateway.</param>
/// <param name="opener">The fiscal year opener.</param>
/// <param name="actor">The user to record and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class YearEndClosingWorkflow(
    FiscalCalendarRepositories repos,
    PeriodClosingService closing,
    IYearEndJournalGateway journals,
    FiscalYearOpener opener,
    ClosingActor actor,
    IUnitOfWork unitOfWork)
{
    private const string AmountFormat = "0.0000";

    /// <summary>
    /// Reads the status of the workflow of a year in a book.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="book">The ledger book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    public async Task<YearEndWorkflowStatusDto> StatusAsync(Guid yearId, LedgerBook book, CancellationToken cancellationToken)
    {
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        return await StatusOfAsync(year, book, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs a stage of the workflow, or returns it when it is completed already.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="book">The ledger book.</param>
    /// <param name="stage">The stage number, from 1 to 4.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the stage was completed before, and the stage.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The stage or the year does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">An earlier stage is not completed yet.</exception>
    public async Task<YearEndStageRunDto> ExecuteAsync(Guid yearId, LedgerBook book, int stage, CancellationToken cancellationToken)
    {
        if (stage < 1 || stage > FiscalCalendarRules.YearEndStages.Count)
        {
            throw FiscalCalendarErrors.StageMissing();
        }

        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        var completed = (await RecordedAsync(year.Id, book, cancellationToken).ConfigureAwait(false)).Keys.ToHashSet();
        if (completed.Contains(stage))
        {
            return new YearEndStageRunDto(AlreadyCompleted: true, await StageOfAsync(year, book, stage, cancellationToken).ConfigureAwait(false));
        }

        for (var previous = 1; previous < stage; previous++)
        {
            if (!completed.Contains(previous))
            {
                throw FiscalCalendarErrors.OutOfOrder(year.YearCode, stage, previous);
            }
        }

        var by = actor.Id;
        var (journal, summary) = await RunStageAsync(year, book, stage, cancellationToken).ConfigureAwait(false);

        await repos.Stages.AddAsync(
            new YearEndClosingStage(year.Id, book.ToApiName(), stage, journal?.Id, JsonSerializer.Serialize(summary), by, actor.UtcNow),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new YearEndStageRunDto(AlreadyCompleted: false, await StageOfAsync(year, book, stage, cancellationToken).ConfigureAwait(false));
    }

    private async Task<(YearEndJournal? Journal, Dictionary<string, object?> Summary)> RunStageAsync(FiscalYear year, LedgerBook book, int stage, CancellationToken cancellationToken) =>
        stage switch
        {
            1 => (null, await LockPeriodsAsync(year, cancellationToken).ConfigureAwait(false)),
            2 => (null, await NetResultAsync(year, book, cancellationToken).ConfigureAwait(false)),
            3 => await CloseAsync(year, book, cancellationToken).ConfigureAwait(false),
            _ => await OpenAsync(year, book, cancellationToken).ConfigureAwait(false),
        };

    private async Task<YearEndWorkflowStatusDto> StatusOfAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        var recorded = await RecordedAsync(year.Id, book, cancellationToken).ConfigureAwait(false);
        List<YearEndStageDto> list = [];
        int? next = null;
        for (var number = 1; number <= FiscalCalendarRules.YearEndStages.Count; number++)
        {
            var key = FiscalCalendarRules.YearEndStages[number - 1];
            if (recorded.TryGetValue(number, out var record))
            {
                list.Add(new YearEndStageDto(
                    number,
                    key,
                    YearEndStageDto.Completed,
                    record.JournalEntryId,
                    record.SummaryJson is null ? null : JsonSerializer.Deserialize<JsonElement>(record.SummaryJson),
                    record.ExecutedBy,
                    LedgerDateFormat.Instant(record.ExecutedAt)));
                continue;
            }

            var isNext = next is null;
            next ??= number;
            list.Add(new YearEndStageDto(number, key, isNext ? YearEndStageDto.Ready : YearEndStageDto.Blocked, JournalEntryId: null, Summary: null, ExecutedBy: null, ExecutedAt: null));
        }

        return new YearEndWorkflowStatusDto(year.Id, year.YearCode, year.Status, book.ToCode(), book.ToApiName(), list, next, next is null);
    }

    private async Task<YearEndStageDto> StageOfAsync(FiscalYear year, LedgerBook book, int stage, CancellationToken cancellationToken) =>
        (await StatusOfAsync(year, book, cancellationToken).ConfigureAwait(false)).Stages[stage - 1];

    private async Task<Dictionary<int, YearEndClosingStage>> RecordedAsync(Guid yearId, LedgerBook book, CancellationToken cancellationToken)
    {
        var ledgerType = book.ToApiName();
        var list = await repos.Stages.ListAsync(s => s.FiscalYearId == yearId && s.LedgerType == ledgerType, cancellationToken).ConfigureAwait(false);
        return list.GroupBy(s => s.Stage).ToDictionary(g => g.Key, g => g.First());
    }

    private async Task<Dictionary<string, object?>> LockPeriodsAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        var yearId = year.Id;
        var yearPeriods = await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        var closed = 0;
        foreach (var period in yearPeriods.Where(p => !p.IsClosed).OrderBy(p => p.PeriodNumber))
        {
            _ = await closing.ClosePeriodAsync(period.Id, cancellationToken).ConfigureAwait(false);
            closed++;
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal) { ["periods_closed"] = closed, ["periods_total"] = yearPeriods.Count };
    }

    private async Task<Dictionary<string, object?>> NetResultAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        var net = await journals.NetResultAsync(year, book, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["net_result"] = net.ToString(AmountFormat, CultureInfo.InvariantCulture),
            ["result"] = net >= 0m ? "profit" : "loss",
        };
    }

    private async Task<(YearEndJournal? Journal, Dictionary<string, object?> Summary)> CloseAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        YearEndJournal? entry;
        if (book == LedgerBook.Statutory)
        {
            if (!year.IsClosed)
            {
                _ = await closing.CloseFiscalYearAsync(year.Id, cancellationToken).ConfigureAwait(false);
            }

            entry = await journals.FindClosingAsync(year, book, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            entry = await CloseBookAsync(year, book, cancellationToken).ConfigureAwait(false);
        }

        var net = await journals.NetResultAsync(year, book, cancellationToken).ConfigureAwait(false);
        return (entry, new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["net_result"] = net.ToString(AmountFormat, CultureInfo.InvariantCulture),
            ["entry_number"] = entry?.EntryNumber,
            ["lines"] = entry?.LineCount ?? 0,
        });
    }

    private async Task<YearEndJournal?> CloseBookAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        var existing = await journals.FindClosingAsync(year, book, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var yearId = year.Id;
        var yearPeriods = await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        var openPeriods = yearPeriods.Count(p => p.PeriodNumber <= FiscalCalendarRules.LastRegularPeriodNumber && !p.IsClosed);
        if (openPeriods > 0)
        {
            throw FiscalCalendarErrors.PeriodsStillOpen(year.YearCode, openPeriods);
        }

        var closingPeriod = PeriodClosingService.ClosingPeriodOf(yearPeriods);
        var result = await journals.CloseAsync(new YearEndClosingRequest(year, closingPeriod, book, Revision: 0, actor.Id), cancellationToken).ConfigureAwait(false);
        return result.Journal;
    }

    private async Task<(YearEndJournal? Journal, Dictionary<string, object?> Summary)> OpenAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        YearEndJournal? entry;
        if (book == LedgerBook.Statutory)
        {
            entry = await closing.CarryForwardAsync(year.Id, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var next = await opener.NextYearAsync(year, cancellationToken).ConfigureAwait(false);
            var first = next is null ? null : await closing.FirstPeriodOfAsync(next, cancellationToken).ConfigureAwait(false);
            entry = await journals.OpenAsync(new YearEndOpeningRequest(year, next, first, book, actor.Id), cancellationToken).ConfigureAwait(false);
        }

        return (entry, new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["entry_number"] = entry?.EntryNumber,
            ["opening_date"] = entry is null ? null : LedgerDateFormat.Day(entry.PostingDate),
            ["lines"] = entry?.LineCount ?? 0,
        });
    }
}
