// <copyright file="RmaEngineCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The fiscal regime of the legal entity that sold the goods (Laravel enum "FiscalCountry"): Italy or Switzerland.
/// </summary>
public static class RmaEngineCountries
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets every fiscal country.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];

    /// <summary>
    /// Maps a jurisdiction to a fiscal country: Switzerland for "CH", Italy for anything else.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction of a sale or the country of a company.</param>
    /// <returns>The fiscal country.</returns>
    public static string FromJurisdiction(string? jurisdiction) =>
        string.Equals(jurisdiction?.Trim(), Switzerland, StringComparison.OrdinalIgnoreCase) ? Switzerland : Italy;
}
