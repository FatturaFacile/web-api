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

    /// <summary>The predecessor task must belong to the same project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PredecessorOtherProject() => new("prj_predecessor_other_project", "predecessor_task_id", "The predecessor task must belong to the same project.");

    /// <summary>A task cannot precede itself.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DependencySelf() => new("prj_dependency_self", "predecessor_task_id", "A task cannot precede itself.");

    /// <summary>This dependency already exists.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DependencyExists() => new("prj_dependency_exists", "predecessor_task_id", "This dependency already exists.");

    /// <summary>The dependency would close a cycle.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DependencyCycle() => new("prj_dependency_cycle", "predecessor_task_id", "The dependency would close a cycle.");

    /// <summary>The task dependencies contain a cycle.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ScheduleCycle() => new("prj_schedule_cycle", "The task dependencies contain a cycle.");

    /// <summary>The person is not a member of the company.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AssigneeNotMember() => new("prj_assignee_not_member", "user_id", "The person is not a member of the company.");

    /// <summary>Dependency not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DependencyNotFound() => new("prj_dependency_not_found", "Dependency not found.", parameters: null);

    /// <summary>Assignment not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AssignmentNotFound() => new("prj_assignment_not_found", "Assignment not found.", parameters: null);

    /// <summary>Milestone not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException MilestoneNotFound() => new("prj_milestone_not_found", "Milestone not found.", parameters: null);

    /// <summary>A billed milestone cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException MilestoneBilled() => new("prj_milestone_billed", "A billed milestone cannot be changed.");

    /// <summary>The milestone is already completed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException MilestoneAlreadyCompleted() => new("prj_milestone_completed", "The milestone is already completed.");

    /// <summary>WBS node not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WbsNodeNotFound() => new("prj_wbs_node_not_found", "WBS node not found.", parameters: null);

    /// <summary>The parent node does not belong to the project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsParentNotInProject() => new("prj_wbs_parent_not_in_project", "parent_node_id", "The parent node does not belong to the project.");

    /// <summary>The node does not belong to the project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsMovedNodeNotInProject() => new("prj_wbs_node_not_in_project", "node_id", "The node does not belong to the project.");

    /// <summary>A milestone cannot have children.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsMilestoneParent(string field) => new("prj_wbs_milestone_parent", field, "A milestone cannot have children.");

    /// <summary>A node with dependencies cannot take children.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException WbsParentHasDependencies() => new("prj_wbs_parent_has_dependencies", "A node with dependencies cannot take children.");

    /// <summary>A node cannot be moved below itself.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsMoveBelowItself() => new("prj_wbs_move_below_itself", "parent_node_id", "A node cannot be moved below itself.");

    /// <summary>The end precedes the start.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsEndBeforeStart() => new("prj_wbs_end_before_start", "end_date", "The end precedes the start.");

    /// <summary>The WBS dependencies contain a cycle.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsCycle() => new("prj_wbs_cycle", "dependencies", "The WBS dependencies contain a cycle.");

    /// <summary>Hours or costs are recorded below this node.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException WbsNodeHasActuals() => new("prj_wbs_node_has_actuals", "Hours or costs are recorded below this node.");

    /// <summary>The person is not a member of the company.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsAssigneeNotMember() => new("prj_wbs_assignee_not_member", "assigned_user_id", "The person is not a member of the company.");

    /// <summary>The WBS link does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WbsDependencyNotFound() => new("prj_wbs_dependency_not_found", "Dependency not found.", parameters: null);

    /// <summary>The WBS link already exists.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsDependencyExists() => new("prj_wbs_dependency_exists", "successor_node_id", "This dependency already exists.");

    /// <summary>The end of a link is not a leaf of the project.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WbsDependencyNeedsLeaf(string field) => new("prj_wbs_dependency_needs_leaf", field, "Dependencies link only nodes of the project without children.");

    /// <summary>There is nothing to baseline.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BaselineNeedsNodes() => new("prj_baseline_needs_nodes", "baseline", "A baseline needs at least one WBS node.");

    /// <summary>The baseline does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BaselineNotFound() => new("prj_baseline_not_found", "Baseline not found.", parameters: null);

    /// <summary>The template does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("prj_template_not_found", "Template not found.", parameters: null);

    /// <summary>The template cannot be used.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TemplateInvalid() => new("prj_template_invalid", "template_id", "The selected template id is invalid.");

    /// <summary>The template code is taken.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TemplateCodeUsed() => new("prj_template_code_used", "code", "Another template already uses this code.");

    /// <summary>The source project has no WBS.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TemplateNeedsNodes() => new("prj_template_needs_nodes", "source_project_id", "The project has no WBS to capture.");

    /// <summary>The person is not a member of the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ResourcePersonNotFound() => new("prj_resource_person_not_found", "Person not found.", parameters: null);

    private static Dictionary<string, object?> Values(string status) => new(StringComparer.Ordinal) { ["status"] = status };
}
