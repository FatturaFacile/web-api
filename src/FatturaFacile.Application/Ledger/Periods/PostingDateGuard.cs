// <copyright file="PostingDateGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Open periods take postings; soft closed periods take them from the holders of "finance.period.lock"; closed, hard locked and
/// fiduciary locked periods, and locked subledgers, take none.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="locks">The period lock checker.</param>
/// <param name="permissions">The period permissions.</param>
public sealed class PostingDateGuard(IRepository<FiscalPeriod> periods, PeriodLockChecker locks, IPeriodPermissions permissions) : IPostingDateGuard
{
    /// <summary>
    /// Picks the periods of a ledger, or the statutory ones when the ledger has no periods of its own.
    /// </summary>
    /// <param name="found">The periods of all ledgers.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <returns>The periods that apply, by number.</returns>
    public static IReadOnlyList<FiscalPeriod> ForLedger(IEnumerable<FiscalPeriod> found, string ledgerType)
    {
        ArgumentNullException.ThrowIfNull(found);
        var all = found.OrderBy(p => p.PeriodNumber).ToList();
        var own = all.Where(p => string.Equals(p.LedgerType, ledgerType, StringComparison.Ordinal)).ToList();
        return own.Count > 0 ? own : [.. all.Where(p => string.Equals(p.LedgerType, JournalTypes.StatutoryLedger, StringComparison.Ordinal))];
    }

    /// <inheritdoc/>
    public Task EnsureCanPostAsync(DateOnly date, string ledgerType, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ledgerType);
        return EnsureCanPostCoreAsync(date, ledgerType, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> AcceptsAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        ArgumentException.ThrowIfNullOrWhiteSpace(subledger);
        return AcceptsCoreAsync(period, subledger, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> TryReserveAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        ArgumentException.ThrowIfNullOrWhiteSpace(subledger);
        return TryReserveCoreAsync(period, subledger, cancellationToken);
    }

    private async Task EnsureCanPostCoreAsync(DateOnly date, string ledgerType, CancellationToken cancellationToken)
    {
        var applicable = ForLedger(
            await periods.ListAsync(p => p.StartDate <= date && p.EndDate >= date, cancellationToken).ConfigureAwait(false),
            ledgerType);
        if (applicable.Count == 0)
        {
            return;
        }

        foreach (var period in applicable)
        {
            if (await AcceptsCoreAsync(period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
            {
                return;
            }
        }

        throw PeriodErrors.PostingRefused(applicable[0].PeriodName, date);
    }

    private async Task<bool> AcceptsCoreAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        var privileged = period.IsSoftClosed
            && await permissions.HasAsync(PermissionCatalog.PeriodLock, cancellationToken).ConfigureAwait(false);
        return PeriodStatusMachine.AcceptsPostings(period.Status, privileged)
            && !await locks.IsLockedAsync(period, subledger, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> TryReserveCoreAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        // The tracked row carries the version that was read; the change of the counter makes the save compare it
        var tracked = await periods.GetByIdAsync(period.Id, cancellationToken).ConfigureAwait(false) ?? period;
        if (!await AcceptsCoreAsync(tracked, subledger, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        tracked.RecordPosting();
        return true;
    }
}
