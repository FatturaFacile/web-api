// <copyright file="GetGoalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="GetGoalQuery"/>.</summary>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="checkIns">The check-ins.</param>
public sealed class GetGoalQueryHandler(IRepository<Goal> goals, IRepository<GoalKeyResult> keyResults, IRepository<GoalCheckIn> checkIns) : IRequestHandler<GetGoalQuery, GoalDetailDto>
{
    /// <inheritdoc/>
    public Task<GoalDetailDto> Handle(GetGoalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalDetailDto> HandleCoreAsync(GetGoalQuery request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        var id = goal.Id;
        var own = await keyResults.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false);
        var history = await checkIns.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false);
        var children = await goals.ListAsync(x => x.ParentGoalId == id, cancellationToken).ConfigureAwait(false);
        var parent = goal.ParentGoalId is { } parentId ? await goals.GetByIdAsync(parentId, cancellationToken).ConfigureAwait(false) : null;
        var relatedIds = new List<Guid>();
        relatedIds.AddRange(children.Select(x => x.Id));
        if (parent is not null)
        {
            relatedIds.Add(parent.Id);
        }

        var relatedResults = (await keyResults.ListAsync(x => relatedIds.Contains(x.GoalId), cancellationToken).ConfigureAwait(false)).ToLookup(x => x.GoalId);
        var parentView = parent is null ? null : GoalViews.GoalOf(parent, relatedResults[parent.Id]);
        var childViews = children.OrderBy(x => x.Level, StringComparer.Ordinal).ThenBy(x => x.Title, StringComparer.Ordinal).Select(x => GoalViews.GoalOf(x, relatedResults[x.Id]));
        return GoalViews.DetailOf(goal, own, history, parentView, childViews);
    }
}
