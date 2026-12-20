// <copyright file="IntrastatCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The member states of the European Union whose trade with Italy is declared.</summary>
public static class IntrastatCountries
{
    /// <summary>Gets the ISO 3166-1 alpha-2 codes of the member states other than Italy.</summary>
    public static IReadOnlySet<string> Partners { get; } = new HashSet<string>(
        ["AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "LV", "LT", "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE"],
        StringComparer.Ordinal);

    /// <summary>Determines whether a country is a partner of Italy for INTRASTAT.</summary>
    /// <param name="country">The ISO code of the country.</param>
    /// <returns><see langword="true"/> for another member state of the European Union.</returns>
    public static bool IsPartner(string? country) => country is not null && Partners.Contains(country.ToUpperInvariant());
}
