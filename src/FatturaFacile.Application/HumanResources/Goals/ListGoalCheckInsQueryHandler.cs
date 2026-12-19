// <copyright file="ListGoalCheckInsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="ListGoalCheckInsQuery"/>.</summary>
/// <param name="goals">The goals.</param>
/// <param name="checkIns">The check-ins.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListGoalCheckInsQueryHandler(IRepository<Goal> goals, IRepository<GoalCheckIn> checkIns, IGridQuery gridQuery) : IRequestHandler<ListGoalCheckInsQuery, GridResult<GoalCheckInDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GoalCheckInDto>> Handle(ListGoalCheckInsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GoalCheckInDto>> HandleCoreAsync(ListGoalCheckInsQuery request, CancellationToken cancellationToken)
    {
        var goalId = request.GoalId;
        if (!await goals.AnyAsync(x => x.Id == goalId, cancellationToken).ConfigureAwait(false))
        {
            throw GoalErrors.GoalNotFound();
        }

        var query = checkIns.Query().Where(x => x.GoalId == goalId).OrderByDescending(x => x.CheckedInAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, GoalListing.CheckIns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(GoalViews.CheckInOf);
    }
}
