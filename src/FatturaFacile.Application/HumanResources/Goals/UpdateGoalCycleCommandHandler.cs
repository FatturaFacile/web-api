// <copyright file="UpdateGoalCycleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="UpdateGoalCycleCommand"/>: the dates are checked together, as the cycle will have them.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGoalCycleCommandHandler(GoalCycleGuard guard, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGoalCycleCommand, GoalCycleDto>
{
    /// <inheritdoc/>
    public Task<GoalCycleDto> Handle(UpdateGoalCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalCycleDto> HandleCoreAsync(UpdateGoalCycleCommand request, CancellationToken cancellationToken)
    {
        var cycle = await guard.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var start = request.StartsOn.Or(fallback: null) ?? cycle.StartsOn;
        var end = request.EndsOn.Or(fallback: null) ?? cycle.EndsOn;
        if (end < start)
        {
            throw GoalErrors.CycleDatesInvalid();
        }

        cycle.Name = request.Name.Or(fallback: null)?.Trim() ?? cycle.Name;
        cycle.StartsOn = start;
        cycle.EndsOn = end;
        cycle.Status = request.Status.Or(fallback: null) ?? cycle.Status;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GoalViews.CycleOf(cycle);
    }
}
