// <copyright file="UpdateGoalKeyResultCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="UpdateGoalKeyResultCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="book">The progress book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGoalKeyResultCommandHandler(
    GoalCycleGuard guard,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    GoalProgressBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateGoalKeyResultCommand, GoalKeyResultDto>
{
    /// <inheritdoc/>
    public Task<GoalKeyResultDto> Handle(UpdateGoalKeyResultCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalKeyResultDto> HandleCoreAsync(UpdateGoalKeyResultCommand request, CancellationToken cancellationToken)
    {
        var keyResult = await keyResults.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.KeyResultNotFound();
        var goal = await goals.GetByIdAsync(keyResult.GoalId, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        _ = await guard.RequireOpenAsync(goal.GoalCycleId, cancellationToken).ConfigureAwait(false);
        GoalKeyResultWriter.Apply(keyResult, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await book.RecalculateAsync(goal, cancellationToken).ConfigureAwait(false);
        return GoalViews.KeyResultOf(keyResult);
    }
}
