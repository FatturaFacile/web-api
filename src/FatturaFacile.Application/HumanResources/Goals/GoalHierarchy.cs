// <copyright file="GoalHierarchy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Checks the place of a goal in the cascade: its parent is of the same cycle, of a higher level and not one of its descendants.</summary>
/// <param name="goals">The goals.</param>
public sealed class GoalHierarchy(IRepository<Goal> goals)
{
    /// <summary>Checks the parent a goal is given.</summary>
    /// <param name="cycleId">The cycle of the goal.</param>
    /// <param name="level">The level of the goal.</param>
    /// <param name="parentId">The parent, or null for a top goal.</param>
    /// <param name="goalId">The goal that is moved, null for a new goal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureParentAsync(Guid cycleId, string level, Guid? parentId, Guid? goalId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(level);
        return parentId is null ? Task.CompletedTask : EnsureParentCoreAsync(cycleId, level, parentId.Value, goalId, cancellationToken);
    }

    private async Task EnsureParentCoreAsync(Guid cycleId, string level, Guid parentId, Guid? goalId, CancellationToken cancellationToken)
    {
        var parent = await goals.GetByIdAsync(parentId, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        if (parent.GoalCycleId != cycleId)
        {
            throw GoalErrors.ParentOtherCycle();
        }

        if (GoalLevels.Rank(parent.Level) >= GoalLevels.Rank(level))
        {
            throw GoalErrors.ParentLevelInvalid();
        }

        var visited = new HashSet<Guid>();
        var ancestor = (Goal?)parent;
        while (goalId is not null && ancestor is not null && visited.Add(ancestor.Id))
        {
            if (ancestor.Id == goalId)
            {
                throw GoalErrors.ParentLoop();
            }

            ancestor = ancestor.ParentGoalId is { } next ? await goals.GetByIdAsync(next, cancellationToken).ConfigureAwait(false) : null;
        }
    }
}
