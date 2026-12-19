// <copyright file="CreateGoalCycleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="CreateGoalCycleCommand"/>.</summary>
/// <param name="cycles">The goal cycles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGoalCycleCommandHandler(IRepository<GoalCycle> cycles, IUnitOfWork unitOfWork) : IRequestHandler<CreateGoalCycleCommand, GoalCycleDto>
{
    /// <inheritdoc/>
    public Task<GoalCycleDto> Handle(CreateGoalCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalCycleDto> HandleCoreAsync(CreateGoalCycleCommand request, CancellationToken cancellationToken)
    {
        var cycle = new GoalCycle
        {
            Name = request.Name.Value!.Trim(),
            StartsOn = request.StartsOn.Value!.Value,
            EndsOn = request.EndsOn.Value!.Value,
            Status = request.Status.Or(fallback: null) ?? GoalCycleStatuses.Draft,
        };
        await cycles.AddAsync(cycle, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GoalViews.CycleOf(cycle);
    }
}
