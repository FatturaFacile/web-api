// <copyright file="GetEmployeeGoalProgressQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Handles <see cref="GetEmployeeGoalProgressQuery"/>: the figure a performance review can use as its goals score.</summary>
/// <param name="employees">The employees.</param>
/// <param name="goals">The goals.</param>
public sealed class GetEmployeeGoalProgressQueryHandler(IRepository<HrEmployeeRecord> employees, IRepository<Goal> goals) : IRequestHandler<GetEmployeeGoalProgressQuery, GoalProgressDto>
{
    /// <inheritdoc/>
    public Task<GoalProgressDto> Handle(GetEmployeeGoalProgressQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoalProgressDto> HandleCoreAsync(GetEmployeeGoalProgressQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId;
        if (!await employees.AnyAsync(x => x.Id == employeeId, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.EmployeeNotFound();
        }

        var cycleId = request.GoalCycleId;
        var scored = await goals.ListAsync(x => x.EmployeeId == employeeId && (x.Status == GoalStatuses.Active || x.Status == GoalStatuses.Completed), cancellationToken).ConfigureAwait(false);
        var found = scored.Where(x => cycleId is null || x.GoalCycleId == cycleId).ToList();
        return new GoalProgressDto
        {
            EmployeeId = employeeId,
            GoalCycleId = cycleId,
            Progress = GoalRules.WeightedAverage([.. found.Select(x => (x.Weight, x.Progress))]),
        };
    }
}
