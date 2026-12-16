// <copyright file="AssetBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// One of the parallel depreciation books of an asset (statutory, tax, IFRS, management), the Laravel table "eam_asset_books". The
/// statutory book mirrors the asset master record; the others carry their own parameters and values.
/// </summary>
public sealed class AssetBook : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the ledger type (see <see cref="AssetLedgers"/>).</summary>
    public string LedgerType { get; set; } = AssetLedgers.Statutory;

    /// <summary>Gets or sets the depreciation method.</summary>
    public string DepreciationMethod { get; set; } = "straight_line";

    /// <summary>Gets or sets the useful life in months.</summary>
    public int UsefulLifeMonths { get; set; } = 60;

    /// <summary>Gets or sets the yearly rate in percent, when the book has its own.</summary>
    public decimal? RatePercent { get; set; }

    /// <summary>Gets or sets the declining balance factor.</summary>
    public decimal? DecliningBalanceFactor { get; set; }

    /// <summary>Gets or sets the first period convention.</summary>
    public string? ProRataConvention { get; set; }

    /// <summary>Gets or sets the date the depreciation starts.</summary>
    public DateOnly? DepreciationStartDate { get; set; }

    /// <summary>Gets or sets the cost basis.</summary>
    public decimal Cost { get; set; }

    /// <summary>Gets or sets the salvage value.</summary>
    public decimal SalvageValue { get; set; }

    /// <summary>Gets or sets the depreciable base.</summary>
    public decimal DepreciableBase { get; set; }

    /// <summary>Gets or sets the accumulated depreciation.</summary>
    public decimal AccumulatedDepreciation { get; set; }

    /// <summary>Gets or sets the net book value.</summary>
    public decimal NetBookValue { get; set; }

    /// <summary>Gets or sets the units the asset is expected to produce in its life.</summary>
    public decimal TotalExpectedUnits { get; set; }

    /// <summary>Gets or sets the units consumed so far.</summary>
    public decimal ConsumedUnits { get; set; }

    /// <summary>Gets or sets the code of the last depreciated period.</summary>
    public string? LastPeriodCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the book is fully depreciated.</summary>
    public bool IsFullyDepreciated { get; set; }

    /// <summary>Gets or sets a value indicating whether the book is posted to the general ledger.</summary>
    public bool PostsToGl { get; set; }

    /// <summary>Gets or sets the fiscal regime (civil_linear, ch_afc_degressive, ch_afc_linear, ch_afc_immediate, it_dm_1988).</summary>
    public string? FiscalRegime { get; set; }

    /// <summary>Gets or sets the fiscal rate the book follows.</summary>
    public Guid? FiscalRateId { get; set; }

    /// <summary>Gets or sets a value indicating whether a declining balance switches to straight line when that charges more.</summary>
    public bool SwitchToStraightLine { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the whole cost is expensed at once.</summary>
    public bool ImmediateExpensing { get; set; }

    /// <summary>Gets or sets a value indicating whether the first year takes half of the yearly rate.</summary>
    public bool FirstYearHalfRate { get; set; }

    /// <summary>Gets or sets the memorandum value the book is never depreciated below (CHF 1.00 in Switzerland).</summary>
    public decimal? ProMemoriaValue { get; set; }

    /// <summary>Gets or sets the total of the impairment losses of the book.</summary>
    public decimal ImpairmentLossTotal { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
