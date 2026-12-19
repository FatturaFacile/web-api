// <copyright file="UpdateGoalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="UpdateGoalCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="hierarchy">The cascade rules.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="book">The progress book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGoalCommandHandler(
    GoalCycleGuard guard,
    GoalHierarchy hierarchy,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    GoalProgressBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateGoalCommand, GoalDto>
{
    /// <inheritdoc/>
    public Task<GoalDto> Handle(UpdateGoalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalDto> HandleCoreAsync(UpdateGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        var cycle = await guard.RequireOpenAsync(goal.GoalCycleId, cancellationToken).ConfigureAwait(false);
        if (request.ParentGoalId.HasValue && request.ParentGoalId.Value != goal.ParentGoalId)
        {
            await hierarchy.EnsureParentAsync(cycle.Id, goal.Level, request.ParentGoalId.Value, goal.Id, cancellationToken).ConfigureAwait(false);
            goal.ParentGoalId = request.ParentGoalId.Value;
        }

        goal.Title = request.Title.Or(fallback: null)?.Trim() ?? goal.Title;
        goal.Description = request.Description.Or(goal.Description);
        goal.Weight = request.Weight.Or(fallback: null) ?? goal.Weight;
        goal.DueOn = request.DueOn.Or(goal.DueOn);
        goal.Status = request.Status.Or(fallback: null) ?? goal.Status;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await book.RecalculateAsync(goal, cancellationToken).ConfigureAwait(false);
        var id = goal.Id;
        return GoalViews.GoalOf(goal, await keyResults.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false));
    }
}
