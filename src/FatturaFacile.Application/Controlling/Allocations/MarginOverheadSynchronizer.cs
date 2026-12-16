// <copyright file="MarginOverheadSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Keeps the overheads of the margin facts of a month in line with the postings of its allocation runs.</summary>
/// <param name="facts">The margin facts.</param>
/// <param name="entries">The postings.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarginOverheadSynchronizer(
    IRepository<SalesMarginFact> facts,
    IRepository<ControllingLedgerEntry> entries,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork)
{
    /// <summary>Recomputes the overheads of the facts of a month. The postings of the run must already be saved.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="month">The fiscal month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the facts are saved.</returns>
    public async Task SynchronizeAsync(int year, int month, CancellationToken cancellationToken)
    {
        var sold = await facts.ListAsync(f => f.FiscalYear == year && f.FiscalMonth == month, cancellationToken).ConfigureAwait(false);
        if (sold.Count == 0)
        {
            return;
        }

        var overheads = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.FiscalYear == year && e.FiscalMonth == month && e.SourceType == ControllingContract.AllocationSource)
                .Select(e => new AllocationPosting(e.CostCenterId, e.JobId, e.NatureType, e.Amount, e.Quantity)),
            cancellationToken).ConfigureAwait(false);
        var list = sold.ToList();
        OverheadDistribution.Apply(list, overheads);
        list.ForEach(facts.Update);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
