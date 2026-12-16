// <copyright file="FiscalDepreciationRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// An official fiscal depreciation rate (Swiss AFC/ESTV Merkblatt A 1995, Italian D.M. 31/12/1988), the Laravel table
/// "eam_fiscal_depreciation_rates". Rows without a tenant are the read-only reference tables; a company can add rows of its own.
/// </summary>
public sealed class FiscalDepreciationRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for the reference tables.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction, CH or IT.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime code.</summary>
    public string RegimeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the sector code.</summary>
    public string SectorCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the sector name.</summary>
    public string SectorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the category code.</summary>
    public string CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the category name.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Gets or sets the declining balance rate in percent.</summary>
    public decimal? DecliningRatePercent { get; set; }

    /// <summary>Gets or sets the straight line rate in percent.</summary>
    public decimal? LinearRatePercent { get; set; }

    /// <summary>Gets or sets a value indicating whether the first year takes half the rate.</summary>
    public bool FirstYearHalfRate { get; set; }

    /// <summary>Gets or sets a value indicating whether the asset can be expensed at once under the threshold.</summary>
    public bool ImmediateExpensingAllowed { get; set; }

    /// <summary>Gets or sets the threshold of the immediate expensing.</summary>
    public decimal? ImmediateExpensingThreshold { get; set; }

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets the translations of the category name, a JSON object keyed by locale.</summary>
    public string? TranslationsJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the row can be chosen.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
