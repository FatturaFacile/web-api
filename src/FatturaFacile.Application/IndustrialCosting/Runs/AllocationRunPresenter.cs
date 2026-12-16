// <copyright file="AllocationRunPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Builds the view of a run with the result of every center.</summary>
/// <param name="results">The results.</param>
/// <param name="centers">The centers.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AllocationRunPresenter(
    IRepository<CostCenterPeriodResult> results, IRepository<IndustrialCostCenter> centers, IQueryExecutor executor, IMapper mapper)
{
    /// <summary>Presents a run, the results in waterfall order.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<AllocationRunDto> PresentAsync(IndustrialAllocationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return BuildAsync(run, cancellationToken);
    }

    private async Task<AllocationRunDto> BuildAsync(IndustrialAllocationRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        var rows = await results.ListAsync(r => r.RunId == runId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(r => r.CostCenterId).ToList();

        // Deleted centers cannot have results, so every result finds its center.
        var found = await executor.ToListAsync(centers.Query().Where(c => ids.Contains(c.Id)), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(c => c.Id);
        var views = rows
            .OrderBy(r => byId[r.CostCenterId].AllocationOrder)
            .ThenBy(r => byId[r.CostCenterId].Code, StringComparer.Ordinal)
            .Select(r =>
            {
                var center = byId[r.CostCenterId];
                return mapper.Map<PeriodResultDto>(r) with { CostCenter = new RunCostCenterDto(center.Code, center.Name, center.Category) };
            })
            .ToList();
        return mapper.Map<AllocationRunDto>(run) with { Results = views };
    }
}
