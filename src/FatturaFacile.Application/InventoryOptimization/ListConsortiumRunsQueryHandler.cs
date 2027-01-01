// <copyright file="ListConsortiumRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortium runs query handler.</summary>
/// <param name="runs">The runs.</param>
/// <param name="views">The views.</param>
public sealed class ListConsortiumRunsQueryHandler(IRepository<ConsortiumRun> runs, ConsortiumViews views)
    : IRequestHandler<ListConsortiumRunsQuery, GridPagedResult<ConsortiumRunDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<ConsortiumRunDto>> Handle(ListConsortiumRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ConsortiumRunDto>> HandleCoreAsync(ListConsortiumRunsQuery request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        var rows = await runs.ListAsync(r => r.ConsortiumId == consortium.Id, cancellationToken).ConfigureAwait(false);
        var mapped = rows.OrderByDescending(r => r.RunDate).ThenByDescending(r => r.CreatedAt).Select(r => ConsortiumViews.Run(r, lines: null)).ToList();
        return OptimizationPaging.Of<ConsortiumRunDto>(mapped, request.Page, request.PerPage);
    }
}
