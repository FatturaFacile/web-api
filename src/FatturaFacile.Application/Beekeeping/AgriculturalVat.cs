// <copyright file="AgriculturalVat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The VAT of apiculture sales: Italian art. 34 DPR 633/72 regimes and the Swiss reduced or standard rate.
/// </summary>
public static class AgriculturalVat
{
    private static readonly string[] ItalianRegimes = ["special_agricultural", "exemption", "ordinary"];

    /// <summary>The regime of a country when the tenant saved none.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The regime.</returns>
    public static string DefaultRegime(string country) =>
        string.Equals(country, "CH", StringComparison.Ordinal) ? "standard" : "special_agricultural";

    /// <summary>Determines whether a regime exists in a country.</summary>
    /// <param name="country">The country.</param>
    /// <param name="regime">The regime.</param>
    /// <returns><see langword="true"/> when the regime applies to the country.</returns>
    public static bool IsAllowedRegime(string country, string regime) =>
        string.Equals(country, "CH", StringComparison.Ordinal)
            ? string.Equals(regime, "standard", StringComparison.Ordinal)
            : ItalianRegimes.Contains(regime, StringComparer.Ordinal);

    /// <summary>Computes the VAT of a sale.</summary>
    /// <param name="profile">The tax profile of the sale country.</param>
    /// <param name="kind">The product kind.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="channel">The sale channel.</param>
    /// <returns>The quote.</returns>
    public static TaxQuoteDto Quote(TaxProfileDto profile, string kind, decimal net, string channel)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(kind);
        var (rate, deductible, notes) = string.Equals(profile.Country, "CH", StringComparison.Ordinal)
            ? Swiss(kind)
            : Italian(profile, kind, net);
        var rounded = Math.Round(net, 2, MidpointRounding.AwayFromZero);
        var vat = Math.Round(rounded * rate / 100m, 2, MidpointRounding.AwayFromZero);

        return new TaxQuoteDto(profile.Country, profile.Regime, kind, channel, rate, rounded, vat, rounded + vat, deductible, notes);
    }

    private static (decimal Rate, bool Deductible, IReadOnlyList<string> Notes) Swiss(string kind) =>
        BeekeepingParameters.SwissReducedKinds.Contains(kind, StringComparer.Ordinal)
            ? (BeekeepingParameters.SwissReducedRate, true, ["ch_reduced_rate"])
            : (BeekeepingParameters.SwissStandardRate, true, ["ch_standard_rate"]);

    private static (decimal Rate, bool Deductible, IReadOnlyList<string> Notes) Italian(TaxProfileDto profile, string kind, decimal net)
    {
        var ordinary = BeekeepingParameters.ItalianOrdinaryRates.TryGetValue(kind, out var listed)
            ? listed
            : BeekeepingParameters.ItalianOrdinaryRates["non_food"];

        // Non-food items never fall under the agricultural regimes.
        if (string.Equals(kind, "non_food", StringComparison.Ordinal) || string.Equals(profile.Regime, "ordinary", StringComparison.Ordinal))
        {
            return (ordinary, true, ["it_ordinary_rate"]);
        }

        if (string.Equals(profile.Regime, "exemption", StringComparison.Ordinal))
        {
            return profile.AnnualTurnover + net > BeekeepingParameters.ItalianExemptionThreshold
                ? (0m, false, ["it_exempt_art34_c6", "it_exemption_threshold_exceeded"])
                : (0m, false, ["it_exempt_art34_c6"]);
        }

        var rate = profile.CompensationOverrides.TryGetValue(kind, out var overridden)
            ? overridden
            : BeekeepingParameters.ItalianCompensationRates.GetValueOrDefault(kind, ordinary);
        return (rate, false, ["it_special_agricultural"]);
    }
}
