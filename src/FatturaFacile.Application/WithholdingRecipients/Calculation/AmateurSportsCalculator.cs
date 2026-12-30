// <copyright file="AmateurSportsCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Amateur sports work (D.Lgs. 36/2021), tiers on the cumulative income of the year: exempt up to EUR 5,000; INPS on a 50% base (until
/// 2027) up to EUR 15,000; above that also IRPEF on the amount over EUR 15,000.
/// </summary>
public sealed class AmateurSportsCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.AmateurSports;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        const decimal exempt = Parameters.SportsExemptThreshold;
        const decimal floor = Parameters.SportsIrpefThreshold;
        var before = input.PriorCompanyIncome + input.ThirdPartyIncome;
        var after = before + input.Gross;
        var inpsPortion = input.Gross - (Math.Min(after, exempt) - Math.Min(before, exempt));
        var overBefore = Math.Max(0m, before - floor);
        var overAfter = Math.Max(0m, after - floor);
        var irpefPortion = overAfter - overBefore;
        var fullBase = input.TaxYear > Parameters.SportsReductionUntilYear;
        result.InpsBase = CompensationMath.Percent(inpsPortion, fullBase ? 100m : Parameters.SportsReducedInpsBasePercent);
        if (result.InpsBase > 0m)
        {
            result.InpsTotal = CompensationMath.Percent(result.InpsBase, Parameters.InpsRate(input.PaymentDate.Year));
            result.InpsWorker = CompensationMath.Percent(result.InpsTotal, Parameters.InpsWorkerShare);
            result.InpsCompany = result.InpsTotal - result.InpsWorker;
            result.Notes.Add(fullBase ? "sports_inps_full_base" : "sports_inps_half_base");
        }

        result.TaxableBase = irpefPortion;
        result.Withholding = CompensationMath.Marginal(overAfter, Parameters.IrpefBrackets) - CompensationMath.Marginal(overBefore, Parameters.IrpefBrackets);
        result.WithholdingRate = irpefPortion > 0m ? CompensationMath.Round(result.Withholding * 100m / irpefPortion) : 0m;
        result.NonTaxable = input.Gross - irpefPortion;
        result.NonTaxableCode = result.NonTaxable > 0m ? Parameters.SportsNonTaxableCode : null;
        result.CuCausal = RecipientRegimes.DefaultCuCausal(Regime);
        if (irpefPortion > 0m)
        {
            result.Warnings.Add("sports_irpef_threshold_exceeded");
        }
        else if (inpsPortion > 0m)
        {
            result.Warnings.Add("sports_inps_threshold_exceeded");
        }

        result.Thresholds.Add(CompensationThreshold.Of("sports_5000", Math.Min(after, exempt), exempt));
        result.Thresholds.Add(CompensationThreshold.Of("sports_15000", Math.Min(after, floor), floor));
    }
}
