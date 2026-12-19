// <copyright file="CandidateStageEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>One step of the history of a candidate application along the recruiting stages.</summary>
public sealed class CandidateStageEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the candidate application.</summary>
    public Guid CandidateApplicationId { get; set; }

    /// <summary>Gets or sets the stage left, or null for the first entry.</summary>
    public string? FromStage { get; set; }

    /// <summary>Gets or sets the stage reached.</summary>
    public string ToStage { get; set; } = ApplicationStages.Applied;

    /// <summary>Gets or sets the user who moved the application.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>Gets or sets the note of the move.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
