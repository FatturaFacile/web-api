// <copyright file="PipelineStage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A stage of the hiring pipeline of the company.</summary>
public sealed class PipelineStage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, unique within the company.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the position in the pipeline.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the outcome the stage closes an application with (see <see cref="PipelineOutcomes"/>), or null for a stage in progress.</summary>
    public string? Outcome { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
