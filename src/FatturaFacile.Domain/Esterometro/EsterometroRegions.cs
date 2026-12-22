// <copyright file="EsterometroRegions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>The supplier regions of the classification rules, and the region of a country.</summary>
public static class EsterometroRegions
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>The other member states of the European Union.</summary>
    public const string EuropeanUnion = "EU";

    /// <summary>Every other country.</summary>
    public const string ExtraEu = "EXTRA_EU";

    /// <summary>San Marino.</summary>
    public const string SanMarino = "SM";

    /// <summary>A rule that matches every region.</summary>
    public const string Any = "ANY";

    private static readonly string[] EuCountries =
    [
        "AT", "BE", "BG", "CY", "CZ", "DE", "DK", "EE", "ES", "FI", "FR", "GR", "EL", "HR", "HU", "IE", "LT", "LU", "LV", "MT", "NL", "PL", "PT", "RO", "SE", "SI", "SK",
    ];

    /// <summary>Gets the regions a rule can name.</summary>
    public static IReadOnlyList<string> RuleRegions { get; } = [Italy, EuropeanUnion, ExtraEu, SanMarino, Any];

    /// <summary>Finds the region of a country.</summary>
    /// <param name="countryCode">The ISO 3166 code.</param>
    /// <returns>The region.</returns>
    public static string Resolve(string countryCode)
    {
        var country = (countryCode ?? string.Empty).Trim().ToUpperInvariant();
        return country switch
        {
            Italy => Italy,
            SanMarino => SanMarino,
            _ => EuCountries.Contains(country, StringComparer.Ordinal) ? EuropeanUnion : ExtraEu,
        };
    }
}
