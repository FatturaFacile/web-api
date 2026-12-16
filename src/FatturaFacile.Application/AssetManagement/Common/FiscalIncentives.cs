// <copyright file="FiscalIncentives.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>
/// The Italian incentives of an instrumental asset (Laravel "FiscalIncentiveCalculator"): the extra deduction of the super and
/// hyper depreciation, and the tax credit of Transizione 4.0 and 5.0. The percentages are the statutory defaults a company can
/// override per asset: check them against the law in force for the year of the investment.
/// </summary>
public static class FiscalIncentives
{
    /// <summary>Sets the rate, the years and the benefit of the asset from its regime.</summary>
    /// <param name="asset">The asset; it is left untouched when it has no incentive regime.</param>
    public static void Apply(ManagedAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        var regime = asset.IncentiveRegime;
        if (!AssetLookups.IncentiveRegimes.Contains(regime, StringComparer.Ordinal) || string.Equals(regime, "none", StringComparison.Ordinal))
        {
            return;
        }

        var (defaultRate, defaultYears, extraDeduction) = Defaults(regime);
        var rate = asset.IncentiveRatePercent is > 0m ? asset.IncentiveRatePercent.Value : defaultRate;
        var years = Math.Max(1, asset.IncentiveInstallmentYears is > 0 ? asset.IncentiveInstallmentYears.Value : defaultYears);
        var cost = asset.CapitalizedCost > 0m ? asset.CapitalizedCost : asset.AcquisitionCost;
        var benefit = AssetFormat.Round2(cost * rate / 100m);

        asset.IncentiveRatePercent = Math.Round(rate, 4, MidpointRounding.AwayFromZero);
        asset.IncentiveInstallmentYears = years;
        asset.IncentiveTaxCreditTotal = extraDeduction ? 0m : benefit;
        asset.IncentiveExtraDeductionBase = extraDeduction ? benefit : 0m;
    }

    /// <summary>The statutory defaults of a regime.</summary>
    /// <param name="regime">The incentive regime.</param>
    /// <returns>The default rate in percent, the years of the installments and whether the benefit is an extra deduction.</returns>
    internal static (decimal Rate, int Years, bool ExtraDeduction) Defaults(string regime) => regime switch
    {
        "super_ammortamento" => (30m, 1, true),
        "iper_ammortamento" => (150m, 1, true),
        "transition_4_0_tangible" => (20m, 3, false),
        "transition_4_0_intangible" => (15m, 3, false),
        _ => (35m, 1, false),
    };
}
