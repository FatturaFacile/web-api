// <copyright file="FiscalCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The countries with fiscal rules.</summary>
public static class FiscalCountries
{
    /// <summary>Gets the country codes.</summary>
    public static IReadOnlyList<string> All { get; } = ["IT", "CH"];

    /// <summary>The currency of a country.</summary>
    /// <param name="country">"IT" or "CH".</param>
    /// <returns>The ISO code.</returns>
    public static string CurrencyOf(string country) => string.Equals(country, "CH", StringComparison.Ordinal) ? "CHF" : "EUR";
}
