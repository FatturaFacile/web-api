// <copyright file="GoalCheckIn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>One update of a goal: the new value of a key result, or the progress of a goal that has none.</summary>
public sealed class GoalCheckIn : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the goal.</summary>
    public Guid GoalId { get; set; }

    /// <summary>Gets or sets the key result the check-in moves.</summary>
    public Guid? KeyResultId { get; set; }

    /// <summary>Gets or sets the new value of the key result.</summary>
    public decimal? Value { get; set; }

    /// <summary>Gets or sets the progress of the goal after the check-in.</summary>
    public decimal Progress { get; set; }

    /// <summary>Gets or sets the comment.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets the user who checked in.</summary>
    public Guid? CheckedInBy { get; set; }

    /// <summary>Gets or sets the instant of the check-in.</summary>
    public DateTime CheckedInAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
