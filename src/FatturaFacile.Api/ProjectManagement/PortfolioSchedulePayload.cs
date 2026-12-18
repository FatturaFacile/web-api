// <copyright file="PortfolioSchedulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the request bodies of WBS nodes and links, keeping absent and null apart.</summary>
public static class PortfolioSchedulePayload
{
    /// <summary>Reads a new node.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePflWbsNodeCommand> NodeAsync(Guid projectId, JsonElement body, IValidator<CreatePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreatePflWbsNodeCommand)Read(reader, body, new CreatePflWbsNodeCommand { ProjectId = projectId });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a node.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePflWbsNodeCommand> NodeChangeAsync(Guid projectId, Guid nodeId, JsonElement body, IValidator<UpdatePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdatePflWbsNodeCommand)Read(reader, body, new UpdatePflWbsNodeCommand { ProjectId = projectId, NodeId = nodeId });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a move.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MovePflWbsNodeCommand> MoveAsync(Guid projectId, Guid nodeId, JsonElement body, IValidator<MovePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MovePflWbsNodeCommand
        {
            ProjectId = projectId,
            NodeId = nodeId,
            ParentNodeId = reader.ReadGuid(body, "parent_node_id"),
            SortOrder = reader.ReadInt(body, "sort_order"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new link.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePflDependencyCommand> LinkAsync(Guid projectId, JsonElement body, IValidator<CreatePflDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePflDependencyCommand
        {
            ProjectId = projectId,
            PredecessorNodeId = reader.ReadGuid(body, "predecessor_node_id"),
            SuccessorNodeId = reader.ReadGuid(body, "successor_node_id"),
            DependencyType = reader.ReadString(body, "dependency_type"),
            LagDays = reader.ReadInt(body, "lag_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a link.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="dependencyId">The link.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePflDependencyCommand> LinkChangeAsync(Guid projectId, Guid dependencyId, JsonElement body, IValidator<UpdatePflDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePflDependencyCommand
        {
            ProjectId = projectId,
            DependencyId = dependencyId,
            DependencyType = reader.ReadString(body, "dependency_type"),
            LagDays = reader.ReadInt(body, "lag_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PflWbsNodeFields Read(JsonFieldReader reader, JsonElement body, PflWbsNodeFields target) => target with
    {
        ParentNodeId = reader.ReadGuid(body, "parent_node_id"),
        SortOrder = reader.ReadInt(body, "sort_order"),
        Title = reader.ReadString(body, "title"),
        Description = reader.ReadString(body, "description"),
        AssignedRole = reader.ReadString(body, "assigned_role"),
        AssigneeId = reader.ReadGuid(body, "assignee_id"),
        NodeType = reader.ReadString(body, "node_type"),
        DurationDays = reader.ReadInt(body, "duration_days"),
        PlannedHours = reader.ReadDecimal(body, "planned_hours"),
        ActualHours = reader.ReadDecimal(body, "actual_hours"),
        PlannedCost = reader.ReadDecimal(body, "planned_cost"),
        ActualCost = reader.ReadDecimal(body, "actual_cost"),
        PlannedRevenue = reader.ReadDecimal(body, "planned_revenue"),
        StartDate = reader.ReadDateOnly(body, "start_date"),
        EndDate = reader.ReadDateOnly(body, "end_date"),
        PercentComplete = reader.ReadDecimal(body, "percent_complete"),
        KanbanStatus = reader.ReadString(body, "kanban_status"),
    };
}
