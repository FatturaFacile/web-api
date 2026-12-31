// <copyright file="SwissForeignArtistCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Non-resident artists, athletes and speakers in Switzerland (Art. 91-92 LIFD): source tax on the compensation less the acquisition
/// expenses, at the rate of the bracket of the daily amount; AVS follows Art. 85 OAVS.
/// </summary>
public sealed class SwissForeignArtistCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.SwissForeignArtist;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        decimal expenses;
        if (input.AcquisitionExpenses is > 0m)
        {
            expenses = Math.Min(input.AcquisitionExpenses.Value, input.Gross);
            result.Notes.Add("source_tax_documented_expenses");
        }
        else
        {
            expenses = CompensationMath.Percent(input.Gross, Parameters.FlatExpensePercent(input.ActivityType ?? RecipientActivityTypes.Artist));
            result.Notes.Add("source_tax_flat_expenses");
        }

        result.AcquisitionExpenses = expenses;
        result.FlatRateDeduction = expenses;
        result.TaxableBase = input.Gross - expenses;
        var daily = Math.Truncate(result.TaxableBase * 100m / Math.Max(1, input.PerformanceDays)) / 100m;
        result.WithholdingRate = CompensationMath.RateFor(daily, Parameters.SourceTaxBrackets);
        result.SourceTax = CompensationMath.Percent(result.TaxableBase, result.WithholdingRate);
        AvsContribution.Apply(input, result);
        result.NonTaxable = 0m;
    }
}
