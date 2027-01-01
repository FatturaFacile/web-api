// <copyright file="CrmPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A sales pipeline per business line or market (table "crm_pipelines").</summary>
public sealed class CrmPipeline : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the business line.</summary>
    public string? BusinessLine { get; set; }

    /// <summary>Gets or sets the market.</summary>
    public string? Market { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the translations.</summary>
    public string? Translations { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether the record has the "is default" flag.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
