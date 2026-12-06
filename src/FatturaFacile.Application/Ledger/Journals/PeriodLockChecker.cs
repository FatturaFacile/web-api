// <copyright file="PeriodLockChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Tells whether a fiscal period refuses the postings of a subledger (Laravel "FiscalPeriod::isLockedFor"): a closed, hard-locked or
/// fiduciary-locked period refuses everything, any other period refuses the subledgers it has a lock for.
/// </summary>
/// <param name="locks">The period lock repository.</param>
public sealed class PeriodLockChecker(IRepository<PeriodLock> locks)
{
    /// <summary>
    /// The subledger module of the general ledger.
    /// </summary>
    public const string GeneralLedger = "GL";

    /// <summary>
    /// Determines whether the period is locked for a subledger module.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="subledger">The subledger module, as "GL".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the postings are refused.</returns>
    public Task<bool> IsLockedAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        ArgumentException.ThrowIfNullOrWhiteSpace(subledger);
        return IsLockedCoreAsync(period, subledger.ToUpperInvariant(), cancellationToken);
    }

    private async Task<bool> IsLockedCoreAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken)
    {
        if (period.IsClosed
            || period.IsFiduciaryLocked
            || string.Equals(period.Status, FiscalPeriodStatuses.HardLocked, StringComparison.Ordinal))
        {
            return true;
        }

        var periodId = period.Id;
        var rows = await locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false);
        return rows.Any(l => l.IsLocked && string.Equals(l.SubledgerModule, subledger, StringComparison.Ordinal));
    }
}
