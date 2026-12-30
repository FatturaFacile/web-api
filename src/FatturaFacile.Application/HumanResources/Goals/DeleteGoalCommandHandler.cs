// <copyright file="DeleteGoalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="DeleteGoalCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="book">The progress book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGoalCommandHandler(
    GoalCycleGuard guard,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    GoalProgressBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteGoalCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteGoalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        _ = await guard.RequireOpenAsync(goal.GoalCycleId, cancellationToken).ConfigureAwait(false);
        var id = goal.Id;
        foreach (var child in await goals.ListAsync(x => x.ParentGoalId == id, cancellationToken).ConfigureAwait(false))
        {
            child.ParentGoalId = null;
            goals.Update(child);
        }

        foreach (var keyResult in await keyResults.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false))
        {
            keyResults.Remove(keyResult);
        }

        goals.Remove(goal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (goal.ParentGoalId is { } parentId && await goals.GetByIdAsync(parentId, cancellationToken).ConfigureAwait(false) is { } parent)
        {
            await book.RecalculateAsync(parent, cancellationToken).ConfigureAwait(false);
        }

        return Unit.Value;
    }
}
