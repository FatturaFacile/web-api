// <copyright file="WorkflowTransition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>An edge between two nodes of a workflow graph.</summary>
public sealed class WorkflowTransition : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the definition.</summary>
    public Guid WorkflowDefinitionId { get; set; }

    /// <summary>Gets or sets the source node.</summary>
    public Guid FromNodeId { get; set; }

    /// <summary>Gets or sets the target node.</summary>
    public Guid ToNodeId { get; set; }

    /// <summary>Gets or sets the outcome that runs the transition, one of <see cref="WorkflowActionTriggers"/>.</summary>
    public string ActionTrigger { get; set; } = string.Empty;

    /// <summary>Gets or sets the order among the transitions of the source node; the lowest first.</summary>
    public int Priority { get; set; } = 1;

    /// <summary>Gets or sets the structured condition rules, as JSON data.</summary>
    public string ConditionRulesJson { get; set; } = "[]";

    /// <summary>Gets or sets a free text condition of the designer. It is stored as text and never evaluated.</summary>
    public string? ConditionExpression { get; set; }

    /// <summary>Gets or sets the label of the edge.</summary>
    public string? Label { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
