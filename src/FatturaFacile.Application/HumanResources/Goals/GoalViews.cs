// <copyright file="GoalViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The shapes in which goals are shown.</summary>
public static class GoalViews
{
    /// <summary>Shows a goal cycle.</summary>
    /// <param name="cycle">The cycle.</param>
    /// <returns>The cycle as the API shows it.</returns>
    public static GoalCycleDto CycleOf(GoalCycle cycle)
    {
        ArgumentNullException.ThrowIfNull(cycle);
        return new GoalCycleDto
        {
            Id = cycle.Id,
            Name = cycle.Name,
            StartsOn = cycle.StartsOn,
            EndsOn = cycle.EndsOn,
            Status = cycle.Status,
            ClosedAt = cycle.ClosedAt,
        };
    }

    /// <summary>Shows a key result.</summary>
    /// <param name="keyResult">The key result.</param>
    /// <returns>The key result as the API shows it.</returns>
    public static GoalKeyResultDto KeyResultOf(GoalKeyResult keyResult)
    {
        ArgumentNullException.ThrowIfNull(keyResult);
        return new GoalKeyResultDto
        {
            Id = keyResult.Id,
            GoalId = keyResult.GoalId,
            Metric = keyResult.Metric,
            Unit = keyResult.Unit,
            StartValue = keyResult.StartValue,
            TargetValue = keyResult.TargetValue,
            CurrentValue = keyResult.CurrentValue,
            Progress = keyResult.Progress,
            SortOrder = keyResult.SortOrder,
        };
    }

    /// <summary>Shows a check-in.</summary>
    /// <param name="checkIn">The check-in.</param>
    /// <returns>The check-in as the API shows it.</returns>
    public static GoalCheckInDto CheckInOf(GoalCheckIn checkIn)
    {
        ArgumentNullException.ThrowIfNull(checkIn);
        return new GoalCheckInDto
        {
            Id = checkIn.Id,
            GoalId = checkIn.GoalId,
            KeyResultId = checkIn.KeyResultId,
            Value = checkIn.Value,
            Progress = checkIn.Progress,
            Comment = checkIn.Comment,
            CheckedInBy = checkIn.CheckedInBy,
            CheckedInAt = checkIn.CheckedInAt,
        };
    }

    /// <summary>Shows a goal with its key results.</summary>
    /// <param name="goal">The goal.</param>
    /// <param name="keyResults">The key results of the goal.</param>
    /// <returns>The goal as the API shows it.</returns>
    public static GoalDto GoalOf(Goal goal, IEnumerable<GoalKeyResult> keyResults)
    {
        ArgumentNullException.ThrowIfNull(goal);
        ArgumentNullException.ThrowIfNull(keyResults);
        return new GoalDto
        {
            Id = goal.Id,
            GoalCycleId = goal.GoalCycleId,
            ParentGoalId = goal.ParentGoalId,
            Level = goal.Level,
            EmployeeId = goal.EmployeeId,
            TeamId = goal.TeamId,
            Title = goal.Title,
            Description = goal.Description,
            Weight = goal.Weight,
            DueOn = goal.DueOn,
            Status = goal.Status,
            Progress = goal.Progress,
            KeyResults = [.. keyResults.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).Select(KeyResultOf)],
        };
    }

    /// <summary>Shows a goal with its key results, check-ins, parent and child goals.</summary>
    /// <param name="goal">The goal.</param>
    /// <param name="keyResults">The key results of the goal.</param>
    /// <param name="checkIns">The check-ins of the goal.</param>
    /// <param name="parent">The parent goal, when there is one.</param>
    /// <param name="children">The child goals.</param>
    /// <returns>The goal as the API shows it.</returns>
    public static GoalDetailDto DetailOf(Goal goal, IEnumerable<GoalKeyResult> keyResults, IEnumerable<GoalCheckIn> checkIns, GoalDto? parent, IEnumerable<GoalDto> children)
    {
        ArgumentNullException.ThrowIfNull(checkIns);
        ArgumentNullException.ThrowIfNull(children);
        var basis = GoalOf(goal, keyResults);
        return new GoalDetailDto
        {
            Id = basis.Id,
            GoalCycleId = basis.GoalCycleId,
            ParentGoalId = basis.ParentGoalId,
            Level = basis.Level,
            EmployeeId = basis.EmployeeId,
            TeamId = basis.TeamId,
            Title = basis.Title,
            Description = basis.Description,
            Weight = basis.Weight,
            DueOn = basis.DueOn,
            Status = basis.Status,
            Progress = basis.Progress,
            KeyResults = basis.KeyResults,
            CheckIns = [.. checkIns.OrderByDescending(x => x.CheckedInAt).ThenByDescending(x => x.Id).Select(CheckInOf)],
            Parent = parent,
            Children = [.. children],
        };
    }
}
