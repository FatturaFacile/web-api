// <copyright file="GoalKeyResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A measurable result of a goal: a metric that moves from a start value to a target value.</summary>
public sealed class GoalKeyResult : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the goal.</summary>
    public Guid GoalId { get; set; }

    /// <summary>Gets or sets the metric.</summary>
    public string Metric { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit of the metric.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the value the metric starts from.</summary>
    public decimal StartValue { get; set; }

    /// <summary>Gets or sets the value to reach.</summary>
    public decimal TargetValue { get; set; }

    /// <summary>Gets or sets the value now.</summary>
    public decimal CurrentValue { get; set; }

    /// <summary>Gets or sets the progress towards the target, from 0 to 100.</summary>
    public decimal Progress { get; set; }

    /// <summary>Gets or sets the position among the key results of the goal.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
