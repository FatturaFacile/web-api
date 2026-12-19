// <copyright file="ListGoalCyclesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="ListGoalCyclesQuery"/>.</summary>
/// <param name="cycles">The goal cycles.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListGoalCyclesQueryHandler(IRepository<GoalCycle> cycles, IGridQuery gridQuery) : IRequestHandler<ListGoalCyclesQuery, GridResult<GoalCycleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GoalCycleDto>> Handle(ListGoalCyclesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GoalCycleDto>> HandleCoreAsync(ListGoalCyclesQuery request, CancellationToken cancellationToken)
    {
        var query = cycles.Query().OrderByDescending(x => x.StartsOn).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, GoalListing.Cycles, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(GoalViews.CycleOf);
    }
}
