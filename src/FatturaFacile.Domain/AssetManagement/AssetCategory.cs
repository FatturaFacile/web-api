// <copyright file="AssetCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// An asset category: the depreciation presets, the fiscal parameters the company configures and the ledger accounts of its
/// assets. The Laravel table "eam_asset_categories".
/// </summary>
public sealed class AssetCategory : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning company, or <see langword="null"/> when the category is shared.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the parent category.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the asset type (see <see cref="AssetLookups.AssetTypes"/>).</summary>
    public string AssetType { get; set; } = "tangible";

    /// <summary>Gets or sets the depreciation method (see <see cref="AssetLookups.DepreciationMethods"/>).</summary>
    public string DepreciationMethod { get; set; } = "straight_line";

    /// <summary>Gets or sets the useful life in years.</summary>
    public int UsefulLifeYears { get; set; } = 5;

    /// <summary>Gets or sets the useful life in months.</summary>
    public int UsefulLifeMonths { get; set; } = 60;

    /// <summary>Gets or sets the statutory yearly rate in percent.</summary>
    public decimal StatutoryRatePercent { get; set; }

    /// <summary>Gets or sets the salvage value in percent of the cost.</summary>
    public decimal SalvageValuePercent { get; set; }

    /// <summary>Gets or sets the first year convention (see <see cref="AssetLookups.ProRataConventions"/>).</summary>
    public string ProRataConvention { get; set; } = "monthly";

    /// <summary>Gets or sets the declining balance factor.</summary>
    public decimal? DecliningBalanceFactor { get; set; }

    /// <summary>Gets or sets the fiscal depreciation method.</summary>
    public string? FiscalDepreciationMethod { get; set; }

    /// <summary>Gets or sets the fiscal yearly rate in percent.</summary>
    public decimal? FiscalRatePercent { get; set; }

    /// <summary>Gets or sets the fiscal useful life in years.</summary>
    public int? FiscalUsefulLifeYears { get; set; }

    /// <summary>Gets or sets the fiscal first year convention.</summary>
    public string? FiscalProRataConvention { get; set; }

    /// <summary>Gets or sets the source of the fiscal rate (the rates are not shipped with the module).</summary>
    public string? RateReference { get; set; }

    /// <summary>Gets or sets the code of the asset account.</summary>
    public string GlAssetAccountCode { get; set; } = "1600";

    /// <summary>Gets or sets the code of the accumulated depreciation account.</summary>
    public string GlAccumulatedDepreciationCode { get; set; } = "1650";

    /// <summary>Gets or sets the code of the depreciation expense account.</summary>
    public string GlDepreciationExpenseCode { get; set; } = "6400";

    /// <summary>Gets or sets the code of the impairment account.</summary>
    public string GlImpairmentAccountCode { get; set; } = "6450";

    /// <summary>Gets or sets the code of the revaluation reserve account.</summary>
    public string GlRevaluationReserveCode { get; set; } = "3300";

    /// <summary>Gets or sets the code of the disposal gain or loss account.</summary>
    public string GlDisposalGainLossCode { get; set; } = "7500";

    /// <summary>Gets or sets the code of the disposal loss account.</summary>
    public string? GlDisposalLossCode { get; set; }

    /// <summary>Gets or sets the code of the disposal proceeds account.</summary>
    public string? GlDisposalProceedsCode { get; set; }

    /// <summary>Gets or sets the code of the clearing account.</summary>
    public string GlClearingAccountCode { get; set; } = "2150";

    /// <summary>Gets or sets a value indicating whether the assets of the category depreciate.</summary>
    public bool IsDepreciable { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the category can be chosen.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the translations of the name, a JSON object keyed by locale.</summary>
    public string? TranslationsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
