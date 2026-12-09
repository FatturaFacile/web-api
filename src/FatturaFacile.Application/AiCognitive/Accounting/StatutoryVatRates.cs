// <copyright file="StatutoryVatRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// The statutory VAT rates that may appear on a document of a country (Laravel "AccountingCopilotService::vatRates").
/// </summary>
public static class StatutoryVatRates
{
    private static readonly decimal[] Swiss = [8.1m, 3.8m, 2.6m, 0m];

    private static readonly decimal[] Italian = [22m, 10m, 5m, 4m, 0m];

    /// <summary>Gets the rates of a country.</summary>
    /// <param name="country">The ISO 3166 alpha-2 code.</param>
    /// <returns>The Swiss rates for "CH", the Italian rates otherwise.</returns>
    public static IReadOnlyList<decimal> For(string? country) =>
        string.Equals(country?.Trim(), "CH", StringComparison.OrdinalIgnoreCase) ? Swiss : Italian;

    /// <summary>Determines whether a rate is statutory.</summary>
    /// <param name="rate">The rate in percent.</param>
    /// <param name="country">The country.</param>
    /// <returns>True when the rate is one of the statutory rates.</returns>
    public static bool IsStatutory(decimal rate, string? country) => For(country).Any(r => Math.Abs(rate - r) < 0.001m);
}
