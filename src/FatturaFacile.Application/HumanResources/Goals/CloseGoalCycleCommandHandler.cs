// <copyright file="CloseGoalCycleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="CloseGoalCycleCommand"/>.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="goals">The goals.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CloseGoalCycleCommandHandler(GoalCycleGuard guard, IRepository<Goal> goals, IUnitOfWork unitOfWork, TimeProvider clock) : IRequestHandler<CloseGoalCycleCommand, GoalCycleDto>
{
    /// <inheritdoc/>
    public Task<GoalCycleDto> Handle(CloseGoalCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalCycleDto> HandleCoreAsync(CloseGoalCycleCommand request, CancellationToken cancellationToken)
    {
        var cycle = await guard.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = cycle.Id;
        var open = await goals.ListAsync(x => x.GoalCycleId == id && (x.Status == GoalStatuses.Draft || x.Status == GoalStatuses.Active), cancellationToken).ConfigureAwait(false);
        foreach (var goal in open)
        {
            if (string.Equals(goal.Status, GoalStatuses.Draft, StringComparison.Ordinal))
            {
                goal.Status = GoalStatuses.Cancelled;
            }
            else if (goal.Progress >= GoalRules.FullProgress)
            {
                goal.Status = GoalStatuses.Completed;
            }

            goals.Update(goal);
        }

        cycle.Status = GoalCycleStatuses.Closed;
        cycle.ClosedAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GoalViews.CycleOf(cycle);
    }
}
