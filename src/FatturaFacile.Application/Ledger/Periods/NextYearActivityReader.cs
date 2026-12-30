// <copyright file="NextYearActivityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Tells whether the fiscal year after a given one already has postings other than its opening entries.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="entries">The journal repository.</param>
public sealed class NextYearActivityReader(IRepository<FiscalYear> years, IRepository<FiscalPeriod> periods, IRepository<JournalEntry> entries)
{
    private static readonly string[] BookedStatuses = [JournalStatuses.Posted, JournalStatuses.Reversed];

    private static readonly string?[] OpeningSources =
    [
        JournalTypes.OpeningBalanceSource,
        JournalTypes.OpeningBalanceSource + "_" + JournalTypes.TaxLedger,
        JournalTypes.OpeningBalanceSource + "_" + JournalTypes.IfrsLedger,
    ];

    /// <summary>
    /// Looks for postings in the next fiscal year of the same ledger.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the next year has postings beyond the opening entries.</returns>
    public Task<bool> HasPostingsBeyondOpeningAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return HasPostingsCoreAsync(year, cancellationToken);
    }

    private async Task<bool> HasPostingsCoreAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        var nextStart = year.EndDate.AddDays(1);
        var ledger = year.LedgerType;
        var next = (await years.ListAsync(y => y.StartDate == nextStart && y.LedgerType == ledger, cancellationToken).ConfigureAwait(false))
            .Select(y => y.Id)
            .ToList();
        if (next.Count == 0)
        {
            return false;
        }

        var ids = (await periods.ListAsync(p => next.Contains(p.FiscalYearId), cancellationToken).ConfigureAwait(false))
            .Select(p => p.Id)
            .ToList();
        return await entries.AnyAsync(
            e => ids.Contains(e.FiscalPeriodId)
                && BookedStatuses.Contains(e.Status)
                && e.JournalType != JournalTypes.Opening
                && !OpeningSources.Contains(e.SourceDocumentType),
            cancellationToken).ConfigureAwait(false);
    }
}
