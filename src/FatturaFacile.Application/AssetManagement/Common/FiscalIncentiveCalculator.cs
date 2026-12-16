// <copyright file="FiscalIncentiveCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>
/// The Italian incentives of an instrumental asset (Laravel "FiscalIncentiveCalculator"): the extra deduction of the super and hyper
/// depreciation and the tax credit of Transizione 4.0 and 5.0 spread over its annual installments. The percentages are statutory
/// defaults a company can override per asset: check them against the law in force for the year of the investment.
/// </summary>
public static class FiscalIncentiveCalculator
{
    private const decimal Hundred = 100m;

    /// <summary>Computes the tax credit or the extra deduction base of an asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="today">Today, the year the benefit starts from when the asset has no date.</param>
    /// <returns>The summary.</returns>
    public static IncentiveSummary Summarize(ManagedAsset asset, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(asset);
        var regime = asset.IncentiveRegime;
        if (!AssetLookups.IncentiveRegimes.Contains(regime, StringComparer.Ordinal) || string.Equals(regime, "none", StringComparison.Ordinal))
        {
            return new IncentiveSummary();
        }

        var (defaultRate, defaultYears, extraDeduction) = FiscalIncentives.Defaults(regime);
        var rate = asset.IncentiveRatePercent is > 0m ? asset.IncentiveRatePercent.Value : defaultRate;
        var years = Math.Max(1, asset.IncentiveInstallmentYears is > 0 ? asset.IncentiveInstallmentYears.Value : defaultYears);
        var cost = asset.CapitalizedCost > 0m ? AssetFormat.Round2(asset.CapitalizedCost) : AssetFormat.Round2(asset.AcquisitionCost);
        var benefit = AssetFormat.Round2(cost * rate / Hundred);
        var interconnection = asset.IncentiveInterconnectionDate ?? asset.InServiceDate ?? asset.CapitalizationDate ?? asset.AcquisitionDate;
        var summary = new IncentiveSummary
        {
            Regime = regime,
            Eligible = true,
            InterconnectionDate = interconnection,
            RatePercent = AssetFormat.Rate(rate, 4),
            InstallmentYears = years,
        };
        if (extraDeduction)
        {
            return summary with { Mode = "extra_deduction", ExtraDeductionBase = AssetFormat.Money(benefit) };
        }

        var startYear = interconnection?.Year ?? today.Year;
        var baseInstallment = AssetFormat.Round2(benefit / years);
        var allocated = 0m;
        Dictionary<string, string> installments = [with(StringComparer.Ordinal)];
        for (var index = 0; index < years; index++)
        {
            var amount = index == years - 1 ? AssetFormat.Round2(benefit - allocated) : baseInstallment;
            allocated += index == years - 1 ? 0m : baseInstallment;
            installments[(startYear + index).ToString(CultureInfo.InvariantCulture)] = AssetFormat.Money(amount);
        }

        return summary with { Mode = "tax_credit", TaxCreditTotal = AssetFormat.Money(benefit), AnnualInstallments = installments };
    }

    /// <summary>The extra deduction of a period for the super and hyper depreciation, proportional to the fiscal charge.</summary>
    /// <param name="summary">The incentive summary of the asset.</param>
    /// <param name="fiscalDepreciation">The fiscal charge of the period.</param>
    /// <returns>The extra deduction.</returns>
    public static decimal ExtraDeductionForCharge(IncentiveSummary summary, decimal fiscalDepreciation)
    {
        ArgumentNullException.ThrowIfNull(summary);
        var deductionBase = decimal.Parse(summary.ExtraDeductionBase, CultureInfo.InvariantCulture);
        var applies = string.Equals(summary.Mode, "extra_deduction", StringComparison.Ordinal) && fiscalDepreciation > 0m && deductionBase > 0m;
        return applies ? AssetFormat.Round2(fiscalDepreciation * decimal.Parse(summary.RatePercent, CultureInfo.InvariantCulture) / Hundred) : 0m;
    }
}
