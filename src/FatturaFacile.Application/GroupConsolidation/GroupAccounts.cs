// <copyright file="GroupAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The group accounts and tags the consolidation books on.</summary>
public static class GroupAccounts
{
    /// <summary>Goods in transit.</summary>
    public const string GoodsInTransit = "1210";

    /// <summary>Cash and cash equivalents.</summary>
    public const string Cash = "1000";

    /// <summary>Dividends distributed.</summary>
    public const string Dividends = "3400";

    /// <summary>Inventory.</summary>
    public const string Inventory = "1200";

    /// <summary>Deferred tax assets.</summary>
    public const string DeferredTaxAssets = "1300";

    /// <summary>Fixed assets.</summary>
    public const string FixedAssets = "1400";

    /// <summary>Accumulated depreciation.</summary>
    public const string AccumulatedDepreciation = "1410";

    /// <summary>Fair value step-up.</summary>
    public const string FairValueStepUp = "1520";

    /// <summary>Investments in subsidiaries.</summary>
    public const string InvestmentSubsidiaries = "1600";

    /// <summary>Investments carried at equity.</summary>
    public const string InvestmentAssociates = "1610";

    /// <summary>Goodwill.</summary>
    public const string Goodwill = "1700";

    /// <summary>Accumulated goodwill amortization.</summary>
    public const string AccumulatedGoodwillAmortization = "1710";

    /// <summary>Other assets.</summary>
    public const string OtherAssets = "1800";

    /// <summary>Deferred tax liabilities.</summary>
    public const string DeferredTaxLiabilities = "2200";

    /// <summary>Other liabilities.</summary>
    public const string OtherLiabilities = "2400";

    /// <summary>Share capital.</summary>
    public const string ShareCapital = "3000";

    /// <summary>Reserves.</summary>
    public const string Reserves = "3100";

    /// <summary>Retained earnings.</summary>
    public const string RetainedEarnings = "3200";

    /// <summary>Translation reserve.</summary>
    public const string Cta = "3300";

    /// <summary>Consolidation reserve.</summary>
    public const string ConsolidationReserve = "3500";

    /// <summary>Equity of the non-controlling interests.</summary>
    public const string NciEquity = "3900";

    /// <summary>Revenue.</summary>
    public const string Revenue = "4000";

    /// <summary>Result of the entities carried at equity.</summary>
    public const string EquityMethodIncome = "4300";

    /// <summary>Release of the consolidation reserve.</summary>
    public const string ConsolidationReserveRelease = "4910";

    /// <summary>Intragroup gain.</summary>
    public const string IntragroupGain = "4920";

    /// <summary>Cost of sales.</summary>
    public const string CostOfSales = "5000";

    /// <summary>Depreciation.</summary>
    public const string Depreciation = "5100";

    /// <summary>Operating costs.</summary>
    public const string OperatingCosts = "5200";

    /// <summary>Goodwill amortization.</summary>
    public const string GoodwillAmortization = "5400";

    /// <summary>Goodwill impairment.</summary>
    public const string GoodwillImpairment = "5410";

    /// <summary>Deferred tax result.</summary>
    public const string DeferredTaxResult = "5510";

    /// <summary>Result of the non-controlling interests.</summary>
    public const string NciResultAllocation = "5900";

    /// <summary>Unresolved elimination differences.</summary>
    public const string EliminationDifference = "6900";

    /// <summary>The tag of the memo rows of goods or money in transit.</summary>
    public const string InTransitTag = "ic_in_transit";
}
