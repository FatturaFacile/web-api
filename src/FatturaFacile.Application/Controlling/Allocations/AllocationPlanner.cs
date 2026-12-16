// <copyright file="AllocationPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Loads the rules and the actuals of a month and computes what a run would post.</summary>
/// <param name="rules">The rules.</param>
/// <param name="entries">The postings.</param>
/// <param name="executor">The query executor.</param>
public sealed class AllocationPlanner(IRepository<CostAllocationRule> rules, IRepository<ControllingLedgerEntry> entries, IQueryExecutor executor)
{
    /// <summary>Computes the transfers of a month.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="month">The fiscal month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    public async Task<AllocationPreviewDto> PlanAsync(int year, int month, CancellationToken cancellationToken)
    {
        var active = await executor.ToListAsync(
            rules.Query().Where(r => r.IsActive).OrderBy(r => r.StepOrder).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id),
            cancellationToken).ConfigureAwait(false);
        var postings = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.FiscalYear == year && e.FiscalMonth == month && e.SourceType != ControllingContract.AllocationSource)
                .Select(e => new AllocationPosting(e.CostCenterId, e.JobId, e.NatureType, e.Amount, e.Quantity)),
            cancellationToken).ConfigureAwait(false);
        return AllocationCalculator.Compute(active, postings);
    }
}
