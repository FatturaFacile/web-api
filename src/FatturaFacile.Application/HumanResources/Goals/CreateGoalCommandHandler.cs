// <copyright file="CreateGoalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="CreateGoalCommand"/>: the goal is checked against its cycle and its parent, then its progress is worked out from its key results.</summary>
/// <param name="guard">The cycle guard.</param>
/// <param name="hierarchy">The cascade rules.</param>
/// <param name="goals">The goals.</param>
/// <param name="keyResults">The key results.</param>
/// <param name="book">The progress book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGoalCommandHandler(
    GoalCycleGuard guard,
    GoalHierarchy hierarchy,
    IRepository<Goal> goals,
    IRepository<GoalKeyResult> keyResults,
    GoalProgressBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateGoalCommand, GoalDto>
{
    /// <inheritdoc/>
    public Task<GoalDto> Handle(CreateGoalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalDto> HandleCoreAsync(CreateGoalCommand request, CancellationToken cancellationToken)
    {
        var cycle = await guard.RequireOpenAsync(request.GoalCycleId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var level = request.Level.Value!;
        var parentId = request.ParentGoalId.Or(fallback: null);
        await hierarchy.EnsureParentAsync(cycle.Id, level, parentId, goalId: null, cancellationToken).ConfigureAwait(false);
        var goal = new Goal
        {
            GoalCycleId = cycle.Id,
            ParentGoalId = parentId,
            Level = level,
            EmployeeId = string.Equals(level, GoalLevels.Employee, StringComparison.Ordinal) ? request.EmployeeId.Value : null,
            TeamId = string.Equals(level, GoalLevels.Team, StringComparison.Ordinal) ? request.TeamId.Value : null,
            Title = request.Title.Value!.Trim(),
            Description = request.Description.Or(fallback: null),
            Weight = request.Weight.Or(fallback: null) ?? 1m,
            DueOn = request.DueOn.Or(fallback: null),
            Status = request.Status.Or(fallback: null) ?? GoalStatuses.Active,
        };
        await goals.AddAsync(goal, cancellationToken).ConfigureAwait(false);
        var created = new List<GoalKeyResult>();
        var inputs = request.KeyResults ?? [];
        for (var index = 0; index < inputs.Count; index++)
        {
            var keyResult = GoalKeyResultWriter.Build(goal.Id, inputs[index], index);
            await keyResults.AddAsync(keyResult, cancellationToken).ConfigureAwait(false);
            created.Add(keyResult);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await book.RecalculateAsync(goal, cancellationToken).ConfigureAwait(false);
        return GoalViews.GoalOf(goal, created);
    }
}
