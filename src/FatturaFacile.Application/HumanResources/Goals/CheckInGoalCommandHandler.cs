// <copyright file="CheckInGoalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="CheckInGoalCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="checkIns">The check-ins.</param>
/// <param name="book">The progress book.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CheckInGoalCommandHandler(
    GoalCycleGuard guard,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    IRepository<GoalCheckIn> checkIns,
    GoalProgressBook book,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<CheckInGoalCommand, GoalCheckInDto>
{
    /// <inheritdoc/>
    public Task<GoalCheckInDto> Handle(CheckInGoalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalCheckInDto> HandleCoreAsync(CheckInGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(request.GoalId, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.GoalNotFound();
        _ = await guard.RequireOpenAsync(goal.GoalCycleId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(goal.Status, GoalStatuses.Completed, StringComparison.Ordinal) || string.Equals(goal.Status, GoalStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw GoalErrors.GoalNotOpen();
        }

        var keyResultId = request.KeyResultId.Or(fallback: null);
        decimal? value = null;
        if (keyResultId is { } id)
        {
            var keyResult = await keyResults.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (keyResult is null || keyResult.GoalId != goal.Id)
            {
                throw GoalErrors.KeyResultNotFound();
            }

            value = request.Value.Value!.Value;
            keyResult.CurrentValue = value.Value;
            keyResult.Progress = GoalRules.KeyResultProgress(keyResult.StartValue, keyResult.TargetValue, keyResult.CurrentValue);
        }
        else
        {
            var goalId = goal.Id;
            if (await keyResults.AnyAsync(x => x.GoalId == goalId, cancellationToken).ConfigureAwait(false)
                || await goals.AnyAsync(x => x.ParentGoalId == goalId, cancellationToken).ConfigureAwait(false))
            {
                throw GoalErrors.ProgressIsDerived();
            }

            goal.Progress = GoalRules.Clamp(request.Progress.Value!.Value);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await book.RecalculateAsync(goal, cancellationToken).ConfigureAwait(false);
        var checkIn = new GoalCheckIn
        {
            GoalId = goal.Id,
            KeyResultId = keyResultId,
            Value = value,
            Progress = goal.Progress,
            Comment = request.Comment.Or(fallback: null),
            CheckedInBy = currentUser.UserId,
            CheckedInAt = clock.GetUtcNow().UtcDateTime,
        };
        await checkIns.AddAsync(checkIn, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GoalViews.CheckInOf(checkIn);
    }
}
