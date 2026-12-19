// <copyright file="GoalProgressBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>
/// Keeps the progress of the goals. The progress of a goal comes from its key results, or from its child goals, or from the last
/// check-in when it has neither; it rolls up to the parent goals.
/// </summary>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GoalProgressBook(IRepository<Goal> goals, IRepository<GoalKeyResult> keyResults, IUnitOfWork unitOfWork)
{
    private static readonly string[] CountedStatuses = [GoalStatuses.Draft, GoalStatuses.Active, GoalStatuses.Completed];

    /// <summary>Recomputes the progress of a goal and of its ancestors and saves them. The changes of the goal and of its key results must be saved before.</summary>
    /// <param name="goal">The goal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecalculateAsync(Goal goal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(goal);
        return RecalculateCoreAsync(goal, cancellationToken);
    }

    private async Task RecalculateCoreAsync(Goal goal, CancellationToken cancellationToken)
    {
        var visited = new HashSet<Guid>();
        var current = (Goal?)goal;
        while (current is not null && visited.Add(current.Id))
        {
            var id = current.Id;
            var results = await keyResults.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false);
            if (results.Count > 0)
            {
                current.Progress = GoalRules.Average([.. results.Select(x => x.Progress)]) ?? current.Progress;
            }
            else
            {
                var children = await goals.ListAsync(x => x.ParentGoalId == id && CountedStatuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
                current.Progress = GoalRules.WeightedAverage([.. children.Select(x => (x.Weight, x.Progress))]) ?? current.Progress;
            }

            goals.Update(current);
            var parentId = current.ParentGoalId;
            current = parentId is { } parent ? await goals.GetByIdAsync(parent, cancellationToken).ConfigureAwait(false) : null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
