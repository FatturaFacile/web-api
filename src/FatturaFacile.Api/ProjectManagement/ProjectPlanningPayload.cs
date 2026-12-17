// <copyright file="ProjectPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Milestones;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the request bodies of the planning of a project: links, assignments, milestones and WBS nodes.</summary>
public static class ProjectPlanningPayload
{
    /// <summary>Reads a new link between tasks.</summary>
    /// <param name="taskId">The successor.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddTaskDependencyCommand> DependencyAsync(Guid taskId, JsonElement body, IValidator<AddTaskDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddTaskDependencyCommand
        {
            TaskId = taskId,
            PredecessorTaskId = reader.ReadGuid(body, "predecessor_task_id"),
            DependencyType = reader.ReadString(body, "dependency_type"),
            LagDays = reader.ReadInt(body, "lag_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an assignment.</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignTaskCommand> AssignmentAsync(Guid taskId, JsonElement body, IValidator<AssignTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignTaskCommand
        {
            TaskId = taskId,
            UserId = reader.ReadGuid(body, "user_id"),
            AllocatedHours = reader.ReadDecimal(body, "allocated_hours"),
            RoleDescription = reader.ReadString(body, "role_description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new milestone.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateMilestoneCommand> MilestoneCreationAsync(Guid projectId, JsonElement body, IValidator<CreateMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMilestoneCommand
        {
            ProjectId = projectId,
            Name = reader.ReadString(body, "name"),
            MilestoneDate = reader.ReadDateOnly(body, "milestone_date"),
            PhaseId = reader.ReadGuid(body, "project_phase_id"),
            BillingAmount = reader.ReadDecimal(body, "billing_amount"),
            BillingPercentage = reader.ReadDecimal(body, "billing_percentage"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a milestone.</summary>
    /// <param name="id">The milestone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateMilestoneCommand> MilestoneChangeAsync(Guid id, JsonElement body, IValidator<UpdateMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateMilestoneCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            MilestoneDate = reader.ReadDateOnly(body, "milestone_date"),
            PhaseId = reader.ReadGuid(body, "project_phase_id"),
            BillingAmount = reader.ReadDecimal(body, "billing_amount"),
            BillingPercentage = reader.ReadDecimal(body, "billing_percentage"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new WBS node.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWbsNodeCommand> NodeCreationAsync(Guid projectId, JsonElement body, IValidator<CreateWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Node(new CreateWbsNodeCommand { ProjectId = projectId }, reader, body);
        return reader.EnsureTypesAsync((CreateWbsNodeCommand)command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a WBS node.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWbsNodeCommand> NodeChangeAsync(Guid projectId, Guid nodeId, JsonElement body, IValidator<UpdateWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Node(new UpdateWbsNodeCommand { ProjectId = projectId, NodeId = nodeId }, reader, body);
        return reader.EnsureTypesAsync((UpdateWbsNodeCommand)command, validator, cancellationToken);
    }

    /// <summary>Reads the moves of a reorder.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReorderWbsNodesCommand> ReorderAsync(Guid projectId, JsonElement body, IValidator<ReorderWbsNodesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rows = reader.ReadArray(body, "nodes").Value ?? [];
        List<WbsMove> moves =
        [
            .. rows.Select((row, index) => new WbsMove(
                reader.ReadGuid(row, "id", Key(index, "id")).Value,
                reader.ReadGuid(row, "parent_node_id", Key(index, "parent_node_id")),
                reader.ReadInt(row, "sort_order", Key(index, "sort_order")).Value)),
        ];
        return reader.EnsureTypesAsync(new ReorderWbsNodesCommand(projectId, moves), validator, cancellationToken);
    }

    private static string Key(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.{field}");

    private static WbsNodeFields Node(WbsNodeFields command, JsonFieldReader reader, JsonElement body)
    {
        var type = reader.ReadString(body, "node_type");
        return command with
        {
            Title = reader.ReadString(body, "title"),
            ParentNodeId = reader.ReadGuid(body, "parent_node_id"),
            SortOrder = reader.ReadInt(body, "sort_order"),
            NodeType = type.HasValue ? new Optional<string?>(NodeType(type.Value)) : type,
            Status = reader.ReadString(body, "status"),
            RequiredRole = reader.ReadString(body, "required_role"),
            PlannedHours = reader.ReadDecimal(body, "planned_hours"),
            ActualHours = reader.ReadDecimal(body, "actual_hours"),
            PlannedCost = reader.ReadDecimal(body, "planned_cost"),
            ActualCost = reader.ReadDecimal(body, "actual_cost"),
            PlannedRevenue = reader.ReadDecimal(body, "planned_revenue"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            PercentComplete = reader.ReadDecimal(body, "percent_complete"),
            AssignedUserId = reader.ReadGuid(body, "assigned_user_id"),
            CostCenterCode = reader.ReadString(body, "cost_center_code"),
            DeliverableNotes = reader.ReadString(body, "deliverable_notes"),
            IsBillableMilestone = reader.ReadBoolean(body, "is_billable_milestone"),
            BillingAmount = reader.ReadDecimal(body, "billing_amount"),
            BillingPercent = reader.ReadDecimal(body, "billing_percent"),
        };
    }

    /// <summary>Accepts the contract names of the node types ("WorkPackage") too.</summary>
    /// <param name="sent">The sent value.</param>
    /// <returns>The stored value.</returns>
    private static string? NodeType(string? sent) =>
        sent?.Replace("_", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal).ToUpperInvariant() switch
        {
            "PHASE" => "phase",
            "DELIVERABLE" => "deliverable",
            "WORKPACKAGE" => "work_package",
            "MILESTONE" => "milestone",
            _ => sent,
        };
}
