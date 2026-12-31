// <copyright file="PeriodClosingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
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
/// <param name="permissions">The period permissions.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="preconditions">What has to be finished before a close.</param>
/// <param name="nextYearActivity">The reader of the postings of the next year.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one way to close and reopen.")]
public sealed class PeriodClosingService(
    FiscalCalendarRepositories repos,
    PeriodCloseChecklistService checklist,
    IYearEndJournalGateway journals,
    FiscalYearOpener opener,
    ClosingActor actor,
    IUnitOfWork unitOfWork,
    IPeriodPermissions permissions,
    PeriodAuditTrail audit,
    IYearEndPreconditions preconditions,
    NextYearActivityReader nextYearActivity)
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
    /// Closes a period in one step (open or soft closed to closed), locking every subledger. A closed period is left as it is.
    /// </summary>
    /// <param name="periodId">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">A blocking check or task is open.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user lacks "finance.period.lock".</exception>
    public async Task<FiscalPeriod> ClosePeriodAsync(Guid periodId, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.PeriodLock, cancellationToken).ConfigureAwait(false);
        var period = await PeriodAsync(periodId, cancellationToken).ConfigureAwait(false);
        if (period.IsClosed)
        {
            return period;
        }

        await CloseAsync(period, cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Soft closes an open period: from then on only the holders of "finance.period.lock" post to it.
    /// </summary>
    /// <param name="periodId">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The soft closed period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The period is not open.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user lacks "finance.period.lock".</exception>
    public async Task<FiscalPeriod> SoftClosePeriodAsync(Guid periodId, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.PeriodLock, cancellationToken).ConfigureAwait(false);
        var period = await PeriodAsync(periodId, cancellationToken).ConfigureAwait(false);
        if (period.IsSoftClosed)
        {
            return period;
        }

        var previous = period.Status;
        if (!PeriodStatusMachine.CanTransition(previous, FiscalPeriodStatuses.SoftClosed))
        {
            throw PeriodErrors.Transition(period.PeriodName, previous);
        }

        period.SoftClose();
        await audit.RecordAsync("period.soft_close", PeriodAuditTrail.PeriodResource, period.Id, previous, period.Status, reason: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Locks one subledger of a period or, without subledger, closes a soft closed period whose controlled subledgers are closed.
    /// </summary>
    /// <param name="periodId">The period.</param>
    /// <param name="subledger">The subledger module, or <see langword="null"/> to close the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period after the lock.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The period is not soft closed, or a subledger or check is open.</exception>
    /// <exception cref="Exceptions.RequestValidationException">The subledger is not known.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user lacks "finance.period.lock".</exception>
    public async Task<FiscalPeriod> LockPeriodAsync(Guid periodId, string? subledger, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.PeriodLock, cancellationToken).ConfigureAwait(false);
        var period = await PeriodAsync(periodId, cancellationToken).ConfigureAwait(false);
        var module = subledger?.Trim().ToUpperInvariant();
        if (module is not null && !FiscalCalendarRules.SubledgerModules.Contains(module, StringComparer.Ordinal))
        {
            throw PeriodErrors.UnknownSubledger();
        }

        if (period.IsClosed)
        {
            return period;
        }

        if (module is not null)
        {
            await LockModulesAsync(period.Id, [module], cancellationToken).ConfigureAwait(false);
            period.RegisterLockChange();
            await audit.RecordAsync("period.subledger_lock", PeriodAuditTrail.PeriodResource, period.Id, period.Status, period.Status, module, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return period;
        }

        if (!period.IsSoftClosed)
        {
            throw PeriodErrors.Transition(period.PeriodName, period.Status);
        }

        var open = await preconditions.OpenSubledgersAsync([period], cancellationToken).ConfigureAwait(false);
        if (open.Count > 0)
        {
            throw PeriodErrors.OpenSubledgers(open);
        }

        await CloseAsync(period, cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Reopens a closed period and its subledgers. The reason, the actor and the instant go to the audit ledger. An open period is
    /// left as it is.
    /// </summary>
    /// <param name="periodId">The period.</param>
    /// <param name="reason">The mandatory reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The year is closed, or the next year has postings.</exception>
    /// <exception cref="Exceptions.RequestValidationException">The reason is missing or out of range.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user lacks "finance.period.reopen".</exception>
    public async Task<FiscalPeriod> ReopenPeriodAsync(Guid periodId, string? reason, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.PeriodReopen, cancellationToken).ConfigureAwait(false);
        var period = await PeriodAsync(periodId, cancellationToken).ConfigureAwait(false);
        var year = await repos.Years.GetByIdAsync(period.FiscalYearId, cancellationToken).ConfigureAwait(false);
        if (year is { IsClosed: true })
        {
            throw FiscalCalendarErrors.PeriodYearIsClosed(period.PeriodName, year.YearCode);
        }

        var why = RequireReason(reason);
        var previous = period.Status;
        if (string.Equals(previous, FiscalPeriodStatuses.Open, StringComparison.Ordinal))
        {
            return period;
        }

        if (period.IsSoftClosed || string.Equals(previous, FiscalPeriodStatuses.HardLocked, StringComparison.Ordinal))
        {
            throw PeriodErrors.Transition(period.PeriodName, previous);
        }

        if (year is not null && await nextYearActivity.HasPostingsBeyondOpeningAsync(year, cancellationToken).ConfigureAwait(false))
        {
            throw PeriodErrors.NextYearHasPostings();
        }

        period.Reopen();
        await UnlockAsync(periodId, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("period.reopen", PeriodAuditTrail.PeriodResource, period.Id, previous, period.Status, why, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>
    /// Runs the year-end close once: a year that is closed already only gets its missing carry-forward, and its closing run is
    /// returned.
    /// </summary>
    /// <param name="yearId">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing run of the year.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">Periods, subledgers or the revaluation are still open.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user lacks "finance.year.close".</exception>
    public async Task<FinancialClosingRun> RunYearEndCloseAsync(Guid yearId, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (!year.IsClosed)
        {
            return await CloseFiscalYearAsync(yearId, cancellationToken).ConfigureAwait(false);
        }

        var ids = (await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
        var run = await LatestRunAsync(ids, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.AlreadyClosed(year.YearCode);
        _ = await CarryForwardAsync(yearId, cancellationToken).ConfigureAwait(false);
        return run;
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
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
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

        var regular = yearPeriods.Where(p => !p.IsSpecial).ToList();
        var openSubledgers = await preconditions.OpenSubledgersAsync(regular, cancellationToken).ConfigureAwait(false);
        if (openSubledgers.Count > 0)
        {
            throw PeriodErrors.OpenSubledgers(openSubledgers);
        }

        if (await preconditions.IsRevaluationPendingAsync(year.EndDate, cancellationToken).ConfigureAwait(false))
        {
            throw PeriodErrors.RevaluationMissing();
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

        // The adjustment period took the closing entry: nothing more may be posted into the closed year
        if (closingPeriod.IsSpecial && await repos.Periods.GetByIdAsync(closingPeriodId, cancellationToken).ConfigureAwait(false) is { IsClosed: false } adjustment)
        {
            adjustment.Close();
            await LockModulesAsync(adjustment.Id, FiscalCalendarRules.SubledgerModules, cancellationToken).ConfigureAwait(false);
        }

        await audit.RecordAsync("year.close", PeriodAuditTrail.YearResource, year.Id, FiscalYearStatuses.Open, year.Status, reason: null, cancellationToken).ConfigureAwait(false);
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
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
        var year = await repos.Years.GetByIdAsync(yearId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        if (year.IsApprovedAtAgm)
        {
            throw FiscalCalendarErrors.ApprovedAtAgm(year.YearCode);
        }

        if (!year.IsClosed)
        {
            throw FiscalCalendarErrors.NotClosed(year.YearCode);
        }

        if (await nextYearActivity.HasPostingsBeyondOpeningAsync(year, cancellationToken).ConfigureAwait(false))
        {
            throw PeriodErrors.YearEndCannotBeReversed();
        }

        var by = actor.Id;
        var closingPeriods = await repos.Periods.ListAsync(
            p => p.FiscalYearId == yearId && (p.PeriodNumber == FiscalCalendarRules.LastRegularPeriodNumber || p.PeriodNumber == FiscalCalendarRules.AdjustmentPeriodNumber),
            cancellationToken).ConfigureAwait(false);
        var periodIds = closingPeriods.Select(p => p.Id).ToList();
        foreach (var id in periodIds)
        {
            var closingPeriod = await PeriodAsync(id, cancellationToken).ConfigureAwait(false);
            closingPeriod.Reopen();
            await UnlockAsync(id, cancellationToken).ConfigureAwait(false);
        }

        // Saved before the reversals are posted, which read the periods and their locks from the database
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var run = await LatestRunAsync(periodIds, cancellationToken).ConfigureAwait(false);

        await journals.ReverseAsync(new YearEndReversalRequest(year, run?.ClosingJournalId, reason, by), cancellationToken).ConfigureAwait(false);
        if (run is not null)
        {
            run.MarkReversed();
            repos.Runs.Update(run);
        }

        year.Reopen(actor.UtcNow, by, reason);
        await audit.RecordAsync("year.close_reverse", PeriodAuditTrail.YearResource, year.Id, FiscalYearStatuses.Closed, year.Status, reason, cancellationToken).ConfigureAwait(false);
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
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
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
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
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

    private static string RequireReason(string? reason)
    {
        var why = reason?.Trim() ?? string.Empty;
        return why.Length switch
        {
            0 => throw PeriodErrors.MissingReason(),
            < FiscalCalendarRules.ReopenReasonMinLength or > FiscalCalendarRules.ReopenReasonMaxLength =>
                throw PeriodErrors.BadReason(FiscalCalendarRules.ReopenReasonMinLength, FiscalCalendarRules.ReopenReasonMaxLength),
            _ => why,
        };
    }

    private async Task<FiscalPeriod?> FirstPeriodCoreAsync(Guid yearId, CancellationToken cancellationToken)
    {
        var list = await repos.Periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        return list.OrderBy(p => p.StartDate).ThenBy(p => p.PeriodNumber).FirstOrDefault();
    }

    private async Task<FiscalPeriod> PeriodAsync(Guid periodId, CancellationToken cancellationToken) =>
        await repos.Periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();

    private async Task CloseAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        var issues = await checklist.BlockingIssuesAsync(period, cancellationToken).ConfigureAwait(false);
        if (issues.Count > 0)
        {
            throw FiscalCalendarErrors.CloseBlocked(period.PeriodName, issues);
        }

        var previous = period.Status;
        period.Close();
        await LockModulesAsync(period.Id, FiscalCalendarRules.SubledgerModules, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("period.lock", PeriodAuditTrail.PeriodResource, period.Id, previous, period.Status, reason: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task LockModulesAsync(Guid periodId, IEnumerable<string> modules, CancellationToken cancellationToken)
    {
        var by = actor.Id;
        var at = actor.UtcNow;
        var existing = await repos.Locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false);
        foreach (var module in modules)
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
    }

    private async Task<FinancialClosingRun?> LatestRunAsync(List<Guid> periodIds, CancellationToken cancellationToken) =>
        (await repos.Runs.ListAsync(
            r => periodIds.Contains(r.FiscalPeriodId) && r.ClosingType == FinancialClosingRun.YearEndType && r.Status == FinancialClosingRun.CompletedStatus,
            cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.ExecutedAt).FirstOrDefault();

    private async Task UnlockAsync(Guid periodId, CancellationToken cancellationToken)
    {
        foreach (var periodLock in await repos.Locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false))
        {
            periodLock.Unlock();
            repos.Locks.Update(periodLock);
        }
    }
}
