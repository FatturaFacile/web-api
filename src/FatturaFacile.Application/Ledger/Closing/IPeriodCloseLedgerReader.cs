// <copyright file="IPeriodCloseLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Reads the journals of a fiscal period for its close checklist; implemented by <see cref="Journals.JournalPeriodCloseReader"/> over the journal
/// tables.
/// </summary>
public interface IPeriodCloseLedgerReader
{
    /// <summary>
    /// Counts the items of the period that the checklist checks.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings.</returns>
    public Task<PeriodCloseFindings> ReadAsync(FiscalPeriod period, CancellationToken cancellationToken);
}
