// <copyright file="ToolCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>The countries the price calculators work with; "CH" also stands for Liechtenstein.</summary>
public static class ToolCountries
{
    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets the country codes in the order they are offered.</summary>
    public static IReadOnlyList<string> All { get; } = [Switzerland, "IT", "DE", "FR", "AT"];

    /// <summary>Gets the currency of a country.</summary>
    /// <param name="country">The country code.</param>
    /// <returns>"CHF" for Switzerland, otherwise "EUR".</returns>
    public static string CurrencyOf(string? country) => string.Equals(country, Switzerland, StringComparison.Ordinal) ? "CHF" : "EUR";
}
