// <copyright file="PrjErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>The rule violations of the projects module.</summary>
public static class PrjErrors
{
    /// <summary>The project does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProjectNotFound() => new("prj_project_not_found", "Project not found.", parameters: null);

    /// <summary>The task does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException TaskNotFound() => new("prj_task_not_found", "Task not found.", parameters: null);

    /// <summary>The number is taken.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NumberUsed() => new("prj_number_used", "project_number", "Another project already uses this number.");

    /// <summary>The transition is not allowed from the current status.</summary>
    /// <param name="action">The transition.</param>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException CannotTransition(string action, string status) =>
        new($"prj_cannot_{action}", $"The project is {status} and cannot be moved with '{action}'.", Values(status));

    /// <summary>The status endpoint cannot move the project to the target.</summary>
    /// <param name="status">The current status.</param>
    /// <param name="target">The target status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException CannotChangeStatus(string status, string target) =>
        new(
            "prj_cannot_change_status",
            $"The project is {status} and cannot become {target}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["target"] = target });

    /// <summary>The project is closed or cancelled.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException ProjectClosed(string status) => new("prj_project_closed", $"The project is {status} and cannot be changed.", Values(status));

    /// <summary>The contract value moves only through change orders once the project started.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ContractValueLocked() =>
        new("prj_contract_value_locked", "contract_value", "The contract value of a started project changes through change orders.");

    /// <summary>The end precedes the start.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EndBeforeStart() => new("prj_end_before_start", "planned_end_date", "The planned end precedes the planned start.");

    /// <summary>The phase belongs to another project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PhaseNotInProject() => new("prj_phase_not_in_project", "project_phase_id", "The phase does not belong to the project.");

    /// <summary>The milestone belongs to another project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MilestoneNotInProject() =>
        new("prj_milestone_not_in_project", "project_milestone_id", "The milestone does not belong to the project.");

    /// <summary>The parent task is not a valid parent.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ParentTaskInvalid() =>
        new("prj_parent_task_invalid", "parent_task_id", "The parent task must be another task of the project outside the subtree.");

    /// <summary>A task with subtasks cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException TaskHasSubtasks() => new("prj_task_has_subtasks", "The task has subtasks and cannot be deleted.");

    private static Dictionary<string, object?> Values(string status) => new(StringComparer.Ordinal) { ["status"] = status };
}
