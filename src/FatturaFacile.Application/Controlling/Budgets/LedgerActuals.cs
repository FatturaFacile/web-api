// <copyright file="LedgerActuals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Reads the postings of a year of the analytical ledger and shapes them for the plans.</summary>
/// <param name="entries">The postings.</param>
public sealed class LedgerActuals(IRepository<ControllingLedgerEntry> entries)
{
    /// <summary>Gets the postings of a year, without the overhead allocation runs when asked.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="includeAllocations">Whether the postings of the allocation runs are read too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings.</returns>
    public Task<IReadOnlyList<ControllingLedgerEntry>> ReadAsync(int year, bool includeAllocations, CancellationToken cancellationToken) =>
        includeAllocations
            ? entries.ListAsync(e => e.FiscalYear == year, cancellationToken)
            : entries.ListAsync(e => e.FiscalYear == year && e.SourceType != ControllingContract.AllocationSource, cancellationToken);
}
