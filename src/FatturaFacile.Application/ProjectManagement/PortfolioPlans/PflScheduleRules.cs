// <copyright file="PflScheduleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validation of WBS nodes and links.</summary>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="dependencies">The links between nodes.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class PflScheduleRules(
    IRepository<PflProject> projects,
    IRepository<PflWbsNode> nodes,
    IRepository<PflDependency> dependencies,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    private const int MaxDays = 100_000;

    private const int MaxLag = 365;

    private const decimal MaxValue = 999_999_999_999m;

    /// <summary>Checks the shape of the node fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="required">The presence of the title and the node type.</param>
    public static void CheckNode(ICollection<ValidationFailure> failures, PflWbsNodeFields fields, Presence required)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "title", fields.Title, required, 255);
        ContractRules.OneOf(failures, "node_type", fields.NodeType, required, PflVocabulary.NodeTypes);
        ContractRules.OneOf(failures, "kanban_status", fields.KanbanStatus, Presence.RequiredWhenSent, PflVocabulary.KanbanStatuses);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 10_000);
        ContractRules.Text(failures, "assigned_role", fields.AssignedRole, Presence.Optional, 100);
        Range(failures, "sort_order", fields.SortOrder, 0, MaxDays);
        Range(failures, "duration_days", fields.DurationDays, 0, MaxDays);
        ContractRules.Amount(failures, "planned_hours", fields.PlannedHours, Presence.RequiredWhenSent, 0m, MaxValue);
        ContractRules.Amount(failures, "actual_hours", fields.ActualHours, Presence.RequiredWhenSent, 0m, MaxValue);
        ContractRules.Amount(failures, "planned_cost", fields.PlannedCost, Presence.RequiredWhenSent, 0m, MaxValue);
        ContractRules.Amount(failures, "actual_cost", fields.ActualCost, Presence.RequiredWhenSent, 0m, MaxValue);
        ContractRules.Amount(failures, "planned_revenue", fields.PlannedRevenue, Presence.RequiredWhenSent, 0m, MaxValue);
        ContractRules.Amount(failures, "percent_complete", fields.PercentComplete, Presence.RequiredWhenSent, 0m, 100m);
    }

    /// <summary>Checks the position fields of a move.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="sortOrder">The new position.</param>
    public static void CheckPosition(ICollection<ValidationFailure> failures, Optional<int?> sortOrder) =>
        Range(failures, "sort_order", sortOrder, 0, MaxDays);

    /// <summary>Checks the type and lag of a link.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="type">The link type.</param>
    /// <param name="lag">The lag in days.</param>
    public static void CheckLink(ICollection<ValidationFailure> failures, Optional<string?> type, Optional<int?> lag)
    {
        ContractRules.OneOf(failures, "dependency_type", type, Presence.RequiredWhenSent, PflVocabulary.DependencyTypes);
        Range(failures, "lag_days", lag, -MaxLag, MaxLag);
    }

    /// <summary>Checks the parent and the assignee a node refers to.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="projectId">The project.</param>
    /// <param name="nodeId">The node being changed, or null for a new node.</param>
    /// <param name="parentId">The sent parent.</param>
    /// <param name="assigneeId">The sent assignee.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckNodeReferencesAsync(
        ICollection<ValidationFailure> failures,
        Guid projectId,
        Guid? nodeId,
        Guid? parentId,
        Guid? assigneeId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckNodeReferencesCoreAsync(failures, projectId, nodeId, parentId, assigneeId, cancellationToken);
    }

    /// <summary>Checks that both ends of a new link are nodes of the project and are not linked yet.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckEndsAsync(ICollection<ValidationFailure> failures, CreatePflDependencyCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckEndsCoreAsync(failures, command, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private static void Range(ICollection<ValidationFailure> failures, string field, Optional<int?> value, int min, int max)
    {
        if (ContractRules.Filled(failures, field, value, Presence.RequiredWhenSent) && (value.Value < min || value.Value > max))
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }

    private async Task CheckNodeReferencesCoreAsync(
        ICollection<ValidationFailure> failures,
        Guid projectId,
        Guid? nodeId,
        Guid? parentId,
        Guid? assigneeId,
        CancellationToken cancellationToken)
    {
        await RequireProjectAsync(projectId, cancellationToken).ConfigureAwait(false);
        if (parentId is { } parent)
        {
            var found = await nodes.ListAsync(n => n.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
            if (found.All(n => n.Id != parent))
            {
                Invalid(failures, "parent_node_id");
            }
            else if (nodeId is { } own && PflWbsTree.Subtree(found, own).Contains(parent))
            {
                ContractRules.Add(failures, "parent_node_id", "A node cannot be moved under itself or one of its descendants.");
            }
        }

        if (assigneeId is { } assignee
            && (tenants.TenantId is not { } tenantId
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == assignee, cancellationToken).ConfigureAwait(false)))
        {
            Invalid(failures, "assignee_id");
        }
    }

    private async Task CheckEndsCoreAsync(ICollection<ValidationFailure> failures, CreatePflDependencyCommand command, CancellationToken cancellationToken)
    {
        var projectId = command.ProjectId;
        await RequireProjectAsync(projectId, cancellationToken).ConfigureAwait(false);
        var predecessor = command.PredecessorNodeId.Value;
        var successor = command.SuccessorNodeId.Value;
        if (predecessor is { } first && !await nodes.AnyAsync(n => n.Id == first && n.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "predecessor_node_id");
        }

        if (successor is { } second && !await nodes.AnyAsync(n => n.Id == second && n.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "successor_node_id");
        }

        if (predecessor is not { } from || successor is not { } to)
        {
            return;
        }

        if (from == to)
        {
            ContractRules.Add(failures, "successor_node_id", "The successor node id and predecessor node id must be different.");
        }
        else if (await dependencies.AnyAsync(d => d.ProjectId == projectId && d.PredecessorNodeId == from && d.SuccessorNodeId == to, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "successor_node_id", "These two nodes are already linked.");
        }
    }

    private async Task RequireProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (!await projects.AnyAsync(p => p.Id == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw PflErrors.ProjectNotFound();
        }
    }
}
