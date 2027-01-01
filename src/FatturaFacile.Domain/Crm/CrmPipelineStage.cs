// <copyright file="CrmPipelineStage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A stage of a pipeline (table "crm_opportunity_stages").</summary>
public sealed class CrmPipelineStage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the pipeline id.</summary>
    public Guid? PipelineId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the translations.</summary>
    public string? Translations { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; } = 10;

    /// <summary>Gets or sets the default probability.</summary>
    public decimal DefaultProbability { get; set; }

    /// <summary>Gets or sets the forecast category.</summary>
    public string ForecastCategory { get; set; } = CrmForecastCategories.Pipeline;

    /// <summary>Gets or sets a value indicating whether the record has the "is won" flag.</summary>
    public bool IsWon { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is lost" flag.</summary>
    public bool IsLost { get; set; }

    /// <summary>Gets or sets the stale days.</summary>
    public int StaleDays { get; set; } = 30;

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
