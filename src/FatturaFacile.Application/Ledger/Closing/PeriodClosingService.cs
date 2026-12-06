// <copyright file="PeriodClosingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Month-end and year-end closing of the ledger (Laravel "PeriodClosingService"): the period locks per subledger, the close
/// checklist gate, the year-end closing entry of the income statement and the opening entry of the next year. The entries are
/// posted through <see cref="IYearEndJournalGateway"/>; the audit ledger and the domain events of Laravel are not ported yet.
/// Callers run it inside a transaction.
/// </summary>
/// <param name="repos">The fiscal calendar repositories.</param>
/// <param name="checklist">The close checklist.</param>
/// <param name="journals">The year-end journal gateway.</param>
/// <param name="opener">The fiscal year opener.</param>
/// <param name="actor">The user to record and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PeriodClosingService(
    FiscalCalendarRepositories repos,
    PeriodCloseChecklistService checklist,
    IYearEndJournalGateway journals,
    FiscalYearOpener opener,
    ClosingActor actor,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Picks the period that receives the closing entries of a year: the adjustment period 13, or period 12 without it.
    /// </summary>
    /// <param name="yearPeriods">The periods of the year.</param>
    /// <returns>The closing period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year has neither period 13 nor period 12.</exception>
    public static FiscalPeriod ClosingPeriodOf(IEnumerable<FiscalPeriod> yearPeriods)
    {
        ArgumentNullException.ThrowIfNull(yearPeriods);
        var list = yearPeriods.ToList();
        return list.FirstOrDefault(p => p.PeriodNumber == FiscalCalendarRules.AdjustmentPeriodNumber)
            ?? list.FirstOrDefault(p => p.PeriodNumber == FiscalCalendarRules.LastRegularPeriodNumber)
            ?? throw FiscalCalendarErrors.ClosingPeriodMissing();
    }

    /// <summary>
    /// Closes a period and locks every subledger of it; a closed period is returned as it is.
    /// </summary>
    /// <param name="periodId">The period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The checklist has blocking items.</exception>
    public async Task<FiscalPeriod> ClosePeriodAsync(Guid periodId, CancellationToken cancellationToken)
    {
        var period = await repos.Periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        if (period.IsClosed)
        {
            return period;
        }

        var issues = await checklist.BlockingIssuesAsync(period, cancellationToken).ConfigureAwait(false);
        if (issues.Count > 0)
        {
            throw FiscalCalendarErrors.CloseBlocked(period.PeriodName, issues);
        }

        var by = actor.Id;
        var at = actor.UtcNow;
        period.Close();
        var existing = await repos.Locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false);
        foreach (var module in FiscalCalendarRules.SubledgerModules)
        {
            var current = existing.FirstOrDefault(l => string.Equals(l.SubledgerModule, module, StringComparison.Ordinal));
            if (current is null)
            {
                await repos.Locks.AddAsync(new PeriodLock(periodId, module, by, at), cancellationToken).ConfigureAwait(false);
            }
            else
            {
                current.Lock(by, at);
                repos.Locks.Update(current);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Opens a period again and unlocks its subledgers.
    /// </summary>
    /// <param name="periodId">The period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year of the period is closed.</exception>
    public async Task<FiscalPeriod> ReopenPeriodAsync(Guid periodId, CancellationToken cancellationToken)
    {
        var period = await repos.Periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        var year = await repos.Years.GetByIdAsync(period.FiscalYearId, cancellationToken).ConfigureAwait(false);
        if (year is { IsClosed: true })
        {
            throw FiscalCalendarErrors.PeriodYearIsClosed(period.PeriodName, year.YearCode);
        }

        period.Reopen();
        await UnlockAsync(periodId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Closes a fiscal year: every period up to 12 must be closed; the result of the income statement moves to retained earnings
    /// with a closing entry in period 13 (or 12), the year is closed and locked, and the balances are carried forward to the next
    /// year.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing run.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year or its closing period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year is closed already or has open repos.Periods.</exception>
    public async Task<FinancialClosingRun> CloseFiscalYearAsync(Guid yearId, CancellationToken cancellationToken)
    {
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (year.IsClosed)
        {
            throw FiscalCalendarErrors.AlreadyClosed(year.YearCode);
        }

        var yearPeriods = await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        var openPeriods = yearPeriods.Count(p => p.PeriodNumber <= FiscalCalendarRules.LastRegularPeriodNumber && !p.IsClosed);
        if (openPeriods > 0)
        {
            throw FiscalCalendarErrors.PeriodsStillOpen(year.YearCode, openPeriods);
        }

        var closingPeriod = ClosingPeriodOf(yearPeriods);
        var closingPeriodId = closingPeriod.Id;
        var priorCloses = await repos.Runs.CountAsync(r => r.FiscalPeriodId == closingPeriodId && r.ClosingType == FinancialClosingRun.YearEndType, cancellationToken).ConfigureAwait(false);
        var by = actor.Id;
        var closing = await journals.CloseAsync(new YearEndClosingRequest(year, closingPeriod, LedgerBook.Statutory, priorCloses, by), cancellationToken).ConfigureAwait(false);

        year.Close(actor.UtcNow, by);
        var run = new FinancialClosingRun(closingPeriodId, closing.Journal?.Id, closing.NetIncome, by, actor.UtcNow);
        if (closing.NetIncome != 0m)
        {
            run.LinkRetainedEarnings(closing.Journal?.Id);
        }

        await repos.Runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = await CarryForwardAsync(yearId, cancellationToken).ConfigureAwait(false);
        return run;
    }

    /// <summary>
    /// Reopens a closed fiscal year before the general assembly approves it (CO Art. 958c / 698): the closing entry and the
    /// opening entries of the next year are reversed and the last periods are opened again for the adjustments of the audit.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened year.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year is approved at the AGM or is not closed.</exception>
    public async Task<FiscalYear> ReopenFiscalYearAsync(Guid yearId, string reason, CancellationToken cancellationToken)
    {
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (year.IsApprovedAtAgm)
        {
            throw FiscalCalendarErrors.ApprovedAtAgm(year.YearCode);
        }

        if (!year.IsClosed)
        {
            throw FiscalCalendarErrors.NotClosed(year.YearCode);
        }

        var by = actor.Id;
        var closingPeriods = await repos.Periods.ListAsync(
            p => p.FiscalYearId == yearId && (p.PeriodNumber == FiscalCalendarRules.LastRegularPeriodNumber || p.PeriodNumber == FiscalCalendarRules.AdjustmentPeriodNumber),
            cancellationToken).ConfigureAwait(false);
        foreach (var closingPeriod in closingPeriods)
        {
            closingPeriod.Reopen();
            repos.Periods.Update(closingPeriod);
            await UnlockAsync(closingPeriod.Id, cancellationToken).ConfigureAwait(false);
        }

        var periodIds = closingPeriods.Select(p => p.Id).ToList();
        var run = (await repos.Runs.ListAsync(
            r => periodIds.Contains(r.FiscalPeriodId) && r.ClosingType == FinancialClosingRun.YearEndType && r.Status == FinancialClosingRun.CompletedStatus,
            cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.ExecutedAt).FirstOrDefault();

        await journals.ReverseAsync(new YearEndReversalRequest(year, run?.ClosingJournalId, reason, by), cancellationToken).ConfigureAwait(false);
        if (run is not null)
        {
            run.MarkReversed();
            repos.Runs.Update(run);
        }

        year.Reopen(actor.UtcNow, by, reason);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return year;
    }

    /// <summary>
    /// Records the approval of the annual financial statements at the general assembly (CO Art. 958c / 698), which locks the year
    /// against reopening for good. A year already approved is returned as it is.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="resolutionReference">The reference of the resolution, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved year.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year is not closed.</exception>
    public async Task<FiscalYear> ApproveAtAgmAsync(Guid yearId, string? resolutionReference, CancellationToken cancellationToken)
    {
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (!year.IsClosed)
        {
            throw FiscalCalendarErrors.NotClosedForAgm(year.YearCode);
        }

        if (year.IsApprovedAtAgm)
        {
            return year;
        }

        year.ApproveAtAgm(actor.UtcNow, actor.Id, resolutionReference);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return year;
    }

    /// <summary>
    /// Carries the balances of a closed year forward as the opening entry of the next one. A calendar year opens the next year when
    /// it is missing, any other year needs the next year in place first and then nothing is posted. Repeating it returns the same
    /// entry.
    /// </summary>
    /// <param name="yearId">The fiscal year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The opening entry, or <see langword="null"/> when there is no next year or nothing to carry forward.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year is not closed.</exception>
    public async Task<YearEndJournal?> CarryForwardAsync(Guid yearId, CancellationToken cancellationToken)
    {
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (!year.IsClosed)
        {
            throw FiscalCalendarErrors.NotClosedForCarryForward(year.YearCode);
        }

        var next = await opener.NextYearAsync(year, cancellationToken).ConfigureAwait(false);
        var first = next is null ? null : await FirstPeriodOfAsync(next, cancellationToken).ConfigureAwait(false);
        return await journals.OpenAsync(new YearEndOpeningRequest(year, next, first, LedgerBook.Statutory, actor.Id), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Finds the first period of a year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period that starts first, or <see langword="null"/> when the year has none.</returns>
    public Task<FiscalPeriod?> FirstPeriodOfAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return FirstPeriodCoreAsync(year.Id, cancellationToken);
    }

    private async Task<FiscalPeriod?> FirstPeriodCoreAsync(Guid yearId, CancellationToken cancellationToken)
    {
        var list = await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        return list.OrderBy(p => p.StartDate).ThenBy(p => p.PeriodNumber).FirstOrDefault();
    }

    private async Task UnlockAsync(Guid periodId, CancellationToken cancellationToken)
    {
        foreach (var periodLock in await repos.Locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false))
        {
            periodLock.Unlock();
            repos.Locks.Update(periodLock);
        }
    }
}
