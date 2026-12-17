// <copyright file="ListCostsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="ListCostsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="entries">The entries.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCostsQueryHandler(
    ProjectBook projects,
    IRepository<PrjCostEntry> entries,
    IRepository<PrjCostAllocation> allocations,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListCostsQuery, GridResult<CostEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CostEntryDto>> Handle(ListCostsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CostEntryDto>> HandleCoreAsync(ListCostsQuery request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = entries.Query().Where(e => e.ProjectId == project.Id);
        if (request.CostCategory is { } category)
        {
            query = query.Where(e => e.CostCategory == category);
        }

        if (request.TaskId is { } task)
        {
            query = query.Where(e => e.TaskId == task);
        }

        if (request.ApprovalStatus is { } status)
        {
            query = query.Where(e => e.ApprovalStatus == status);
        }

        var ordered = query.OrderByDescending(e => e.IncurredDate).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, CostingListings.Costs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(e => e.Id).ToList() ?? [];
        var shares = await allocations.ListAsync(a => ids.Contains(a.CostEntryId), cancellationToken).ConfigureAwait(false);
        return result.Map(e => mapper.Map<CostEntryDto>(e) with
        {
            Allocations = mapper.Map<List<CostAllocationDto>>(shares.Where(a => a.CostEntryId == e.Id).ToList()),
        });
    }
}
