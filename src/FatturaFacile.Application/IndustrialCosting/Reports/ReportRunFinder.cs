// <copyright file="ReportRunFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>Picks the run a report is about: the given one, else the latest of the period, a closed one first.</summary>
/// <param name="runs">The runs.</param>
/// <param name="executor">The query executor.</param>
public sealed class ReportRunFinder(IRepository<IndustrialAllocationRun> runs, IQueryExecutor executor)
{
    /// <summary>Finds the run.</summary>
    /// <param name="runId">The run, or <see langword="null"/>.</param>
    /// <param name="year">The year filter when no run is named.</param>
    /// <param name="month">The month filter when no run is named.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such run.</exception>
    public async Task<IndustrialAllocationRun> FindAsync(Guid? runId, int? year, int? month, CancellationToken cancellationToken)
    {
        var selection = runs.Query();
        if (runId is { } id)
        {
            selection = selection.Where(r => r.Id == id);
        }
        else
        {
            if (year is { } y)
            {
                selection = selection.Where(r => r.PeriodYear == y);
            }

            if (month is { } m)
            {
                selection = selection.Where(r => r.PeriodMonth == m);
            }
        }

        var latest = selection
            .OrderBy(r => r.Status == AllocationRunStatuses.Closed || r.Status == AllocationRunStatuses.Exported ? 0 : 1)
            .ThenByDescending(r => r.Id)
            .Take(1);
        var found = await executor.ToListAsync(latest, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw IndustrialCostingErrors.RunNotFound();
    }
}
