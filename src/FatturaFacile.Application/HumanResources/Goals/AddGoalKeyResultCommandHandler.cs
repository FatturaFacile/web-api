// <copyright file="AddGoalKeyResultCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="AddGoalKeyResultCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="book">The progress book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddGoalKeyResultCommandHandler(
    GoalCycleGuard guard,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    GoalProgressBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<AddGoalKeyResultCommand, GoalKeyResultDto>
{
    /// <inheritdoc/>
    public Task<GoalKeyResultDto> Handle(AddGoalKeyResultCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalKeyResultDto> HandleCoreAsync(AddGoalKeyResultCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(request.GoalId, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        _ = await guard.RequireOpenAsync(goal.GoalCycleId, cancellationToken).ConfigureAwait(false);
        var id = goal.Id;
        var existing = await keyResults.ListAsync(x => x.GoalId == id, cancellationToken).ConfigureAwait(false);
        var keyResult = GoalKeyResultWriter.Build(id, request, existing.Count == 0 ? 0 : existing.Max(x => x.SortOrder) + 1);
        await keyResults.AddAsync(keyResult, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await book.RecalculateAsync(goal, cancellationToken).ConfigureAwait(false);
        return GoalViews.KeyResultOf(keyResult);
    }
}
