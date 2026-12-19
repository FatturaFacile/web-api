// <copyright file="TravelJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The rate jurisdictions of the travel expense module.</summary>
public static class TravelJurisdictions
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];

    /// <summary>Gets the currency of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>CHF for Switzerland, EUR otherwise.</returns>
    public static string CurrencyOf(string jurisdiction) => string.Equals(jurisdiction, Switzerland, StringComparison.Ordinal) ? "CHF" : "EUR";
}
