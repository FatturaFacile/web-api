// <copyright file="GoalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The errors of the goals and OKR.</summary>
public static class GoalErrors
{
    /// <summary>The goal cycle does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CycleNotFound() => new("hr_goal_cycle_not_found", "Goal cycle not found.", parameters: null);

    /// <summary>The goal does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException GoalNotFound() => new("hr_goal_not_found", "Goal not found.", parameters: null);

    /// <summary>The key result does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException KeyResultNotFound() => new("hr_goal_key_result_not_found", "Key result not found.", parameters: null);

    /// <summary>The cycle would end before it starts.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CycleDatesInvalid() =>
        new("hr_goal_cycle_dates_invalid", "ends_on", "The end of the cycle cannot be before its start.");

    /// <summary>The cycle is closed, its goals are frozen.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CycleClosed() =>
        new("hr_goal_cycle_closed", "The goal cycle is closed: its goals can no longer be changed.");

    /// <summary>The goal is completed or cancelled and takes no more check-ins.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException GoalNotOpen() =>
        new("hr_goal_not_open", "The goal is completed or cancelled and takes no more check-ins.");

    /// <summary>The progress of the goal comes from its key results or child goals.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ProgressIsDerived() =>
        new("hr_goal_progress_is_derived", "progress", "The progress of this goal comes from its key results or child goals: check in on those.");

    /// <summary>The parent goal belongs to another cycle.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ParentOtherCycle() =>
        new("hr_goal_parent_other_cycle", "parent_goal_id", "The parent goal belongs to another cycle.");

    /// <summary>The parent goal is not of a higher level.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ParentLevelInvalid() =>
        new("hr_goal_parent_level_invalid", "parent_goal_id", "The parent goal must be of a higher level (company, then team, then employee).");

    /// <summary>The goal would descend from itself.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ParentLoop() =>
        new("hr_goal_parent_loop", "parent_goal_id", "A goal cannot descend from itself.");
}
