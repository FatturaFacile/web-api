// <copyright file="QmcInspectionPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A revision of an inspection plan (table "qmc_inspection_plans").</summary>
public sealed class QmcInspectionPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code shared by the revisions.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the revision number.</summary>
    public int Revision { get; set; } = 1;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QmcVocabulary.Draft;

    /// <summary>Gets or sets the scope.</summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>Gets or sets the product.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the product category.</summary>
    public string? ItemCategory { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid? ProductionOrderId { get; set; }

    /// <summary>Gets or sets the production order reference.</summary>
    public string? ProductionOrderReference { get; set; }

    /// <summary>Gets or sets the covered standards as a JSON object of flags.</summary>
    public string? Standards { get; set; }

    /// <summary>Gets or sets the sampling method.</summary>
    public string SamplingMethod { get; set; } = "full";

    /// <summary>Gets or sets the acceptance quality limit level.</summary>
    public string? AqlLevel { get; set; }

    /// <summary>Gets or sets the fixed sample size.</summary>
    public int? SampleSize { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether the plan is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the revision this one replaced.</summary>
    public Guid? PreviousRevisionId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
