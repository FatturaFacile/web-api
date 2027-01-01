// <copyright file="VendorRatingMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The arithmetic of the vendor rating (Laravel "VendorRatingEngine" and "RatingProfile").</summary>
public static class VendorRatingMath
{
    /// <summary>Gets the rules of a company without a stored profile: 40/30/15/15, 85/70/50, 12 months.</summary>
    public static VendorRatingRules Defaults { get; } = new(40m, 30m, 15m, 15m, 85m, 70m, 50m, 12);

    /// <summary>Reads the rules of a stored profile.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The rules; the defaults without a profile.</returns>
    public static VendorRatingRules Of(VendorRatingProfile? profile) => profile is null
        ? Defaults
        : new(profile.WeightDelivery, profile.WeightQuality, profile.WeightPrice, profile.WeightCompliance, profile.ThresholdA, profile.ThresholdB, profile.ThresholdC, profile.WindowMonths);

    /// <summary>Formats a score with two decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text, or empty.</returns>
    public static string? Text(decimal? value) => value is { } number ? Round(number).ToString("0.00", CultureInfo.InvariantCulture) : null;

    /// <summary>Rounds to two decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>The share of a total in percent.</summary>
    /// <param name="part">The part.</param>
    /// <param name="total">The total.</param>
    /// <returns>The percentage; empty without a total.</returns>
    public static decimal? Percent(decimal part, decimal total) => total > 0m ? Round(part * 100m / total) : null;

    /// <summary>The weight of a KPI.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="kpi">The KPI.</param>
    /// <returns>The weight.</returns>
    public static decimal Weight(VendorRatingRules rules, string kpi)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return kpi switch
        {
            VendorRatingVocabulary.Delivery => rules.Delivery,
            VendorRatingVocabulary.Quality => rules.Quality,
            VendorRatingVocabulary.Price => rules.Price,
            VendorRatingVocabulary.Compliance => rules.Compliance,
            _ => 0m,
        };
    }

    /// <summary>The tier of a score.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="score">The score.</param>
    /// <returns>The tier.</returns>
    public static string TierFor(VendorRatingRules rules, decimal score)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return score switch
        {
            _ when score >= rules.ThresholdA => VendorRatingVocabulary.TierA,
            _ when score >= rules.ThresholdB => VendorRatingVocabulary.TierB,
            _ when score >= rules.ThresholdC => VendorRatingVocabulary.TierC,
            _ => VendorRatingVocabulary.Blocked,
        };
    }

    /// <summary>The rank of a tier, higher is better.</summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The rank; -1 without a tier.</returns>
    public static int Rank(string? tier) => tier switch
    {
        VendorRatingVocabulary.TierA => 3,
        VendorRatingVocabulary.TierB => 2,
        VendorRatingVocabulary.TierC => 1,
        VendorRatingVocabulary.Blocked => 0,
        _ => -1,
    };

    /// <summary>Whether a change of tier has to be reported: it arrives at C or BLOCKED from a better tier or from none.</summary>
    /// <param name="previous">The tier before.</param>
    /// <param name="tier">The new tier.</param>
    /// <returns>Whether to notify.</returns>
    public static bool IsDowngrade(string? previous, string? tier)
    {
        var rank = Rank(tier);
        return rank >= 0 && rank <= Rank(VendorRatingVocabulary.TierC) && (Rank(previous) < 0 || Rank(previous) > rank);
    }

    /// <summary>The rules a profile breaks.</summary>
    /// <param name="rules">The rules.</param>
    /// <returns>The error codes with the field each one belongs to; empty when valid.</returns>
    public static IReadOnlyList<(string Code, string Field)> Violations(VendorRatingRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        List<(string Code, string Field)> errors = [];
        decimal[] weights = [rules.Delivery, rules.Quality, rules.Price, rules.Compliance];
        if (weights.Any(w => w is < 0m or > 100m))
        {
            errors.Add(("weight_out_of_range", "weights"));
        }

        if (weights.Sum() != 100m)
        {
            errors.Add(("weights_must_sum_to_100", "weights"));
        }

        if (!(rules.ThresholdC > 0m && rules.ThresholdB > rules.ThresholdC && rules.ThresholdA > rules.ThresholdB && rules.ThresholdA <= 100m))
        {
            errors.Add(("thresholds_must_descend", "thresholds"));
        }

        if (rules.WindowMonths is < 1 or > 60)
        {
            errors.Add(("window_out_of_range", "window_months"));
        }

        return errors;
    }

    /// <summary>
    /// Weighs the KPIs that have data, so a supplier is never penalised for a KPI without data. The compliance dossier
    /// alone never rates a supplier: one delivery, quality or price observation is needed.
    /// </summary>
    /// <param name="results">The KPIs.</param>
    /// <param name="rules">The rules.</param>
    /// <returns>The score and the breakdown.</returns>
    public static (decimal? Score, IReadOnlyList<VendorRatingKpiDto> Kpis) Combine(IReadOnlyList<VendorRatingKpiResult> results, VendorRatingRules rules)
    {
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(rules);
        var weighted = 0m;
        var total = 0m;
        foreach (var result in results)
        {
            if (result.Value is { } value)
            {
                var weight = Weight(rules, result.Key);
                weighted += value * weight;
                total += weight;
            }
        }

        var rated = total > 0m && results.Any(r => r.Value is not null && !string.Equals(r.Key, VendorRatingVocabulary.Compliance, StringComparison.Ordinal));
        IReadOnlyList<VendorRatingKpiDto> kpis =
        [
            .. results.Select(r => new VendorRatingKpiDto(
                r.Key,
                Text(r.Value),
                Text(Weight(rules, r.Key))!,
                rated && r.Value is not null ? Text(Weight(rules, r.Key) * 100m / total) : null,
                r.Value is not null,
                r.Sample)),
        ];
        return (rated ? Math.Clamp(Round(weighted / total), 0m, 100m) : null, kpis);
    }
}
