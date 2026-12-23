// <copyright file="EuMemberStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>The 27 EU Member States (ISO 3166-1 alpha-2) and the country scopes of the decision matrix.</summary>
public static class EuMemberStates
{
    /// <summary>Gets the Member States.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT", "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE",
    ];

    /// <summary>Determines whether a country is a Member State.</summary>
    /// <param name="country">The ISO code.</param>
    /// <returns><see langword="true"/> for a Member State.</returns>
    public static bool Contains(string country) => All.Contains(country, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Tests a country scope of the decision matrix: "*" any; "EU" a Member State (for a destination, one other than the seller's country);
    /// "NON_EU" a country outside the EU-27 and not Switzerland; otherwise the exact ISO code.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <param name="country">The ISO code to test.</param>
    /// <param name="sellerCountry">The country of the seller, for the destination test.</param>
    /// <returns><see langword="true"/> when the country is in the scope.</returns>
    public static bool Matches(string scope, string country, string? sellerCountry = null)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(country);
        return scope switch
        {
            "*" => true,
            "EU" => Contains(country) && !string.Equals(country, sellerCountry, StringComparison.OrdinalIgnoreCase),
            "NON_EU" => !Contains(country) && !string.Equals(country, "CH", StringComparison.OrdinalIgnoreCase),
            _ => string.Equals(scope, country, StringComparison.OrdinalIgnoreCase),
        };
    }
}
