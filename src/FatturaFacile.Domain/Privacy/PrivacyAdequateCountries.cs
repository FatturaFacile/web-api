// <copyright file="PrivacyAdequateCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The countries recognised as providing adequate data protection by the Swiss Federal Council (Annex 1 DPOOP), and the
/// safeguards recorded for a transfer.
/// </summary>
public static class PrivacyAdequateCountries
{
    /// <summary>
    /// The safeguard recorded for a transfer to an adequate country.
    /// </summary>
    public const string AdequacyDecision = "adequacy_decision";

    /// <summary>
    /// The safeguard recorded for a transfer to any other country: standard contractual clauses recognised by the FDPIC.
    /// </summary>
    public const string StandardContractualClauses = "scc_fdpic";

    /// <summary>
    /// Gets the ISO codes of the adequate countries.
    /// </summary>
    public static IReadOnlySet<string> Codes { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "CH", "LI", "AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU",
        "IS", "IE", "IT", "LV", "LT", "LU", "MT", "NL", "NO", "PL", "PT", "RO", "SK", "SI", "ES",
        "SE", "GB", "AD", "AR", "CA", "FO", "GG", "IL", "IM", "JE", "NZ", "UY", "KR", "JP",
    };

    /// <summary>
    /// Determines whether a country is adequate.
    /// </summary>
    /// <param name="countryCode">The ISO code, upper case.</param>
    /// <returns><see langword="true"/> when the country is adequate.</returns>
    public static bool IsAdequate(string countryCode) => Codes.Contains(countryCode);
}
