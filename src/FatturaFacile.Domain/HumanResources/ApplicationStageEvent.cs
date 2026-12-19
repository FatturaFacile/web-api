// <copyright file="ApplicationStageEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The entry of an application in a stage of the pipeline.</summary>
public sealed class ApplicationStageEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the application.</summary>
    public Guid JobApplicationId { get; set; }

    /// <summary>Gets or sets the stage.</summary>
    public Guid PipelineStageId { get; set; }

    /// <summary>Gets or sets the user who moved the application.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the instant the application entered the stage.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
