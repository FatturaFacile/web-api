// <copyright file="FxValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// One mark-to-market valuation of a derivative with the split into effective and ineffective portion (audit history and fair value
/// hierarchy), the Laravel table "fxh_valuations".
/// </summary>
public sealed class FxValuation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>Gets or sets the day of the valuation.</summary>
    public DateOnly ValuationDate { get; set; }

    /// <summary>Gets or sets the spot rate used.</summary>
    public decimal SpotRate { get; set; }

    /// <summary>Gets or sets the forward rate of the maturity.</summary>
    public decimal ForwardRate { get; set; }

    /// <summary>Gets or sets the discount factor of the maturity.</summary>
    public decimal DiscountFactor { get; set; }

    /// <summary>Gets or sets the fair value in the sell currency.</summary>
    public decimal FairValueSellCurrency { get; set; }

    /// <summary>Gets or sets the fair value in the reporting currency.</summary>
    public decimal FairValue { get; set; }

    /// <summary>Gets or sets the carrying amount the books show.</summary>
    public decimal CarryingAmount { get; set; }

    /// <summary>Gets or sets the fair value of the hypothetical derivative.</summary>
    public decimal HypotheticalFairValue { get; set; }

    /// <summary>Gets or sets the effective portion.</summary>
    public decimal EffectivePortion { get; set; }

    /// <summary>Gets or sets the ineffective portion.</summary>
    public decimal IneffectivePortion { get; set; }

    /// <summary>Gets or sets the dollar-offset ratio in percent.</summary>
    public decimal? OffsetRatio { get; set; }

    /// <summary>Gets or sets a value indicating whether the ratio lies inside the 80 to 125 percent corridor.</summary>
    public bool? WithinCorridor { get; set; }

    /// <summary>Gets or sets a value indicating whether the forward comes from observable market points.</summary>
    public bool MarketObservable { get; set; } = true;

    /// <summary>Gets or sets the fair value hierarchy level, one of <see cref="FxHierarchyLevels"/>.</summary>
    public string HierarchyLevel { get; set; } = FxHierarchyLevels.Level2;

    /// <summary>Gets or sets the reporting currency.</summary>
    public string ReportingCurrency { get; set; } = FxHedgingDefaults.DefaultReportingCurrency;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
