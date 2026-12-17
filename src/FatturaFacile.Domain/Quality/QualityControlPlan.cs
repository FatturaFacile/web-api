// <copyright file="QualityControlPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A versioned control plan: what is checked, at which stage and on how many units.</summary>
public sealed class QualityControlPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, shared by the versions of a plan.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the version, starting at 1.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets or sets the checked product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the checked product category.</summary>
    public Guid? ProductCategoryId { get; set; }

    /// <summary>Gets or sets the trigger stage.</summary>
    public string TriggerStage { get; set; } = string.Empty;

    /// <summary>Gets or sets the sampling method.</summary>
    public string SamplingMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets N of the periodic sampling.</summary>
    public int? SamplingEveryN { get; set; }

    /// <summary>Gets or sets the AQL of the ISO 2859-1 sampling.</summary>
    public decimal? Aql { get; set; }

    /// <summary>Gets or sets the inspection level.</summary>
    public string InspectionLevel { get; set; } = "II";

    /// <summary>Gets or sets a value indicating whether the plan opens new inspections.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether its inspections block the release.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>Gets or sets the instructions for the inspector.</summary>
    public string? Instructions { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
