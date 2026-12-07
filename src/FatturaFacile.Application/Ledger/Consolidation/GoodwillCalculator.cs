// <copyright file="GoodwillCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Computes the goodwill of an acquisition: the cost less the acquired share of the net assets at fair value (the net assets at the date,
/// plus the fair value adjustments, less the deferred tax on them and the provision for the future charges). A positive goodwill is amortised
/// on a straight line when the group chooses that method (the first year pro rata or in full, by the rule of the group), and impaired by the
/// impairments of each fiscal year, never below zero. Amounts are in the group currency, translated at the rate of the acquisition input.
/// </summary>
public static class GoodwillCalculator
{
    /// <summary>
    /// Computes the goodwill of an acquisition up to a period.
    /// </summary>
    /// <param name="group">The group, with its goodwill policies.</param>
    /// <param name="input">The acquisition with its adjustments, impairments and rate.</param>
    /// <param name="periodEnd">The last day of the period; its year is the last year of the schedule.</param>
    /// <returns>The goodwill and its schedule.</returns>
    public static GoodwillResult Compute(ConsolidationGroup group, AcquisitionInput input, DateOnly periodEnd)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(input);
        var acquisition = input.Acquisition;
        var adjustmentNet = input.Adjustments.Sum(a => string.Equals(a.AccountType, ConsolidationVocabulary.AdjustmentAsset, StringComparison.Ordinal) ? a.Amount : -a.Amount);
        var deferredTax = acquisition.RecogniseDeferredTax && acquisition.DeferredTaxRate is { } rate ? adjustmentNet * rate / 100m : 0m;
        var fairNetAssets = acquisition.NetAssetsAtAcquisition + adjustmentNet - deferredTax - (acquisition.ExpectedFutureCharges ?? 0m);
        var share = fairNetAssets * (acquisition.AcquiredPercentage ?? 100m) / 100m;
        var shareInGroup = ConsolidationNumbers.Amount(share * input.Rate);
        var cost = acquisition.Cost is { } paid ? ConsolidationNumbers.Amount(paid * input.Rate) : shareInGroup;
        var goodwill = ConsolidationNumbers.Amount(cost - shareInGroup);
        return new GoodwillResult(
            acquisition,
            ConsolidationNumbers.Amount(fairNetAssets * input.Rate),
            shareInGroup,
            cost,
            goodwill,
            goodwill > 0m ? Schedule(group, input, goodwill, periodEnd) : []);
    }

    private static List<GoodwillScheduleRow> Schedule(ConsolidationGroup group, AcquisitionInput input, decimal goodwill, DateOnly periodEnd)
    {
        var date = input.Acquisition.AcquisitionDate;
        var straightLine = string.Equals(group.GoodwillMethod, ConsolidationVocabulary.GoodwillStraightLine, StringComparison.Ordinal);
        var annual = straightLine && group.GoodwillAmortisationYears is { } years ? goodwill / years : 0m;
        var prorated = string.Equals(group.FairValueFirstYearRule, ConsolidationVocabulary.ProRata, StringComparison.Ordinal);
        var rows = new List<GoodwillScheduleRow>();
        var opening = goodwill;
        for (var year = date.Year; year <= periodEnd.Year; year++)
        {
            var fraction = year == date.Year && prorated ? FirstYearFraction(date) : 1m;
            var impairment = Math.Min(opening, ConsolidationNumbers.Amount(input.Impairments.Where(i => i.FiscalYear == year).Sum(i => i.Amount) * input.Rate));
            var amortisation = Math.Min(ConsolidationNumbers.Amount(annual * fraction), opening - impairment);
            var closing = opening - amortisation - impairment;
            rows.Add(new GoodwillScheduleRow(year, opening, amortisation, impairment, closing));
            opening = closing;
        }

        return rows;
    }

    private static decimal FirstYearFraction(DateOnly date)
    {
        var daysInYear = DateTime.IsLeapYear(date.Year) ? 366m : 365m;
        return (new DateOnly(date.Year, 12, 31).DayNumber - date.DayNumber + 1m) / daysInYear;
    }
}
