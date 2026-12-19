// <copyright file="ExpenseJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The fiscal jurisdictions of the expense management module.</summary>
public static class ExpenseJurisdictions
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets the jurisdiction of a country: Switzerland for CH, Italy for every other country.</summary>
    /// <param name="country">The ISO 3166-1 alpha-2 country of the company.</param>
    /// <returns>The jurisdiction.</returns>
    public static string OfCountry(string? country) =>
        string.Equals(country?.Trim(), Switzerland, StringComparison.OrdinalIgnoreCase) ? Switzerland : Italy;
}
