// <copyright file="ListGoalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="ListGoalsQuery"/>.</summary>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListGoalsQueryHandler(IRepository<Goal> goals, IRepository<GoalKeyResult> keyResults, IGridQuery gridQuery) : IRequestHandler<ListGoalsQuery, GridResult<GoalDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GoalDto>> Handle(ListGoalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GoalDto>> HandleCoreAsync(ListGoalsQuery request, CancellationToken cancellationToken)
    {
        var query = goals.Query();
        if (request.GoalCycleId is { } cycleId)
        {
            query = query.Where(x => x.GoalCycleId == cycleId);
        }

        if (request.Level is { } level)
        {
            query = query.Where(x => x.Level == level);
        }

        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        if (request.TeamId is { } teamId)
        {
            query = query.Where(x => x.TeamId == teamId);
        }

        if (request.ParentGoalId is { } parentId)
        {
            query = query.Where(x => x.ParentGoalId == parentId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        var ordered = query.OrderBy(x => x.Level).ThenBy(x => x.Title).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, GoalListing.Goals, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(x => x.Id).ToList() ?? [];
        IReadOnlyList<GoalKeyResult> found = [];
        if (ids.Count > 0)
        {
            found = await keyResults.ListAsync(x => ids.Contains(x.GoalId), cancellationToken).ConfigureAwait(false);
        }

        var byGoal = found.ToLookup(x => x.GoalId);
        return result.Map(goal => GoalViews.GoalOf(goal, byGoal[goal.Id]));
    }
}
