// <copyright file="ListChangeOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="ListChangeOrdersQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChangeOrdersQueryHandler(
    ProjectBook projects,
    IRepository<PrjChangeOrder> orders,
    IRepository<PrjChangeOrderLine> lines,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListChangeOrdersQuery, GridResult<ChangeOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ChangeOrderDto>> Handle(ListChangeOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ChangeOrderDto>> HandleCoreAsync(ListChangeOrdersQuery request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = orders.Query().Where(o => o.ProjectId == project.Id);
        if (request.Status is { } status)
        {
            query = query.Where(o => o.Status == status);
        }

        var ordered = query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var result = await gridQuery.ExecuteAsync(ordered, CostingListings.ChangeOrders, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(o => o.Id).ToList() ?? [];
        var found = await lines.ListAsync(l => ids.Contains(l.ChangeOrderId), cancellationToken).ConfigureAwait(false);
        return result.Map(o => mapper.Map<ChangeOrderDto>(o) with
        {
            Lines = mapper.Map<List<ChangeOrderLineDto>>(found.Where(l => l.ChangeOrderId == o.Id).ToList()),
        });
    }
}
