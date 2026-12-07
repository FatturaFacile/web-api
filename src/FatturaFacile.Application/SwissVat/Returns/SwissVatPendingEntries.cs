// <copyright file="SwissVatPendingEntries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Counts the reverse-charge entries of the period of a return that were detected and still await a decision (they block the
/// finalization).
/// </summary>
public static class SwissVatPendingEntries
{
    /// <summary>
    /// Counts the pending entries of the period of a return.
    /// </summary>
    /// <param name="entries">The reverse-charge entry repository.</param>
    /// <param name="swissReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of "detected" entries whose invoice falls in the period.</returns>
    public static Task<int> CountAsync(IRepository<SwissVatBezugsteuerEntry> entries, SwissVatReturn swissReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(swissReturn);
        var from = swissReturn.PeriodFrom;
        var to = swissReturn.PeriodTo;
        return entries.CountAsync(
            e => e.Status == SwissVatVocabulary.BezugsteuerDetected && e.InvoiceDate >= from && e.InvoiceDate <= to,
            cancellationToken);
    }
}
