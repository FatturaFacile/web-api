// <copyright file="SeparateVatActivityArt36.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>A separate VAT activity of art. 36 DPR 633/72 (table "separate_vat_activities_art36").</summary>
public sealed class SeparateVatActivityArt36 : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string ActivityCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the ATECO code.</summary>
    public string? AtecoCode { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime, one of <see cref="Art36RegimeTypes"/>.</summary>
    public string RegimeType { get; set; } = Art36RegimeTypes.Mandatory;

    /// <summary>Gets or sets the pro-rata percentage of the deduction.</summary>
    public decimal ProRataDeductionPct { get; set; } = 100m;

    /// <summary>Gets or sets a value indicating whether this is the main activity.</summary>
    public bool IsMainActivity { get; set; }

    /// <summary>Gets or sets a value indicating whether the activity is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
