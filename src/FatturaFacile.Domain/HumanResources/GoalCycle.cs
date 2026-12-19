// <copyright file="GoalCycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A period in which the goals of the company, of its teams and of its employees are set and followed.</summary>
public sealed class GoalCycle : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the status (see <see cref="GoalCycleStatuses"/>).</summary>
    public string Status { get; set; } = GoalCycleStatuses.Draft;

    /// <summary>Gets or sets the instant the cycle was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
