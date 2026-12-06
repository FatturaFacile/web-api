// <copyright file="SupportedCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The countries a tenant can be registered in (Laravel "SupportedCountry" enum).
/// </summary>
public static class SupportedCountries
{
    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 codes, in the order Laravel declares them.
    /// </summary>
    public static IReadOnlyList<string> Codes { get; } = ["IT", "CH", "FR", "ES", "DE", "US"];

    /// <summary>
    /// Determines whether a code is supported (case-sensitive, like Laravel "Rule::enum").
    /// </summary>
    /// <param name="code">The country code.</param>
    /// <returns><see langword="true"/> when the code is one of <see cref="Codes"/>.</returns>
    public static bool IsSupported(string? code) => code is not null && Codes.Contains(code, StringComparer.Ordinal);

    /// <summary>
    /// Gets the currency a tenant of the country uses by default.
    /// </summary>
    /// <param name="code">The country code.</param>
    /// <returns>"CHF" for Switzerland, "USD" for the United States, "EUR" otherwise.</returns>
    public static string DefaultCurrency(string? code) => code switch
    {
        "CH" => "CHF",
        "US" => "USD",
        _ => "EUR",
    };
}
