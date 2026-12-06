// <copyright file="FiscalPeriodResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Finds the fiscal period a document belongs to (Laravel "FiscalPeriodResolver"): the open period that contains its date. There is no
/// fallback to another period, because that would book the document in the wrong month.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="locks">The period lock checker.</param>
public sealed class FiscalPeriodResolver(IRepository<FiscalPeriod> periods, PeriodLockChecker locks)
{
    /// <summary>
    /// Finds the open period of a date.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No period contains the date, or the period is closed.</exception>
    public Task<FiscalPeriod> ForDateAsync(DateOnly date, CancellationToken cancellationToken) =>
        ForDateAsync(date, PeriodLockChecker.GeneralLedger, cancellationToken);

    /// <summary>
    /// Finds the open period of a date that accepts the postings of a subledger.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="subledger">The subledger module.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No period contains the date, or the period is closed.</exception>
    public async Task<FiscalPeriod> ForDateAsync(DateOnly date, string subledger, CancellationToken cancellationToken)
    {
        var found = (await periods.ListAsync(p => p.StartDate <= date && p.EndDate >= date, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.PeriodNumber)
            .ToList();
        if (found.Count == 0)
        {
            throw JournalErrors.NoPeriodForDate(date);
        }

        foreach (var period in found)
        {
            if (string.Equals(period.Status, FiscalPeriodStatuses.Open, StringComparison.Ordinal)
                && !await locks.IsLockedAsync(period, subledger, cancellationToken).ConfigureAwait(false))
            {
                return period;
            }
        }

        throw JournalErrors.PeriodClosed(found[0].PeriodName, date);
    }
}
