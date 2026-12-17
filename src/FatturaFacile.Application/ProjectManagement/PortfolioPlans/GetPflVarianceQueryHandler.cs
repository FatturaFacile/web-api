// <copyright file="GetPflVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="GetPflVarianceQuery"/>.</summary>
/// <param name="book">The project reader.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="baselines">The baselines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPflVarianceQueryHandler(
    PflProjectBook book,
    IRepository<PflWbsNode> nodes,
    IRepository<PflBaseline> baselines,
    IMapper mapper) : IRequestHandler<GetPflVarianceQuery, PflVarianceDto>
{
    /// <inheritdoc/>
    public Task<PflVarianceDto> Handle(GetPflVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflVarianceDto> HandleCoreAsync(GetPflVarianceQuery request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var baseline = await baselines.GetByIdAsync(request.BaselineId, cancellationToken).ConfigureAwait(false);
        if (baseline is null || baseline.ProjectId != project.Id)
        {
            throw PflErrors.BaselineNotFound();
        }

        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var rows = PflVariance.Rows(PflSnapshot.Parse(baseline.Snapshot), found);
        return new PflVarianceDto
        {
            Baseline = mapper.Map<PflBaselineDto>(baseline),
            Summary = new PflVarianceSummaryDto
            {
                TotalHoursVariance = rows.Sum(r => r.HoursVariance),
                TotalCostVariance = rows.Sum(r => r.CostVariance),
                NodesCompared = rows.Count,
            },
            Rows = rows,
        };
    }
}
