// <copyright file="TaxIdentifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Canonical forms of the tax identifiers of the supported countries (Italian partita IVA, Swiss UID, German, French,
/// Spanish and US numbers), used to recognise a company that already exists.
/// </summary>
public static partial class TaxIdentifier
{
    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Separators { get; }

    [GeneratedRegex(@"(?:MWST|TVA|IVA)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissSuffix { get; }

    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Italian { get; }

    [GeneratedRegex(@"^CHE\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Swiss { get; }

    [GeneratedRegex(@"^\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NineDigits { get; }

    [GeneratedRegex(@"^[0-9A-Z]{2}\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex French { get; }

    [GeneratedRegex(@"^[0-9A-Z]\d{7}[0-9A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Spanish { get; }

    /// <summary>
    /// Normalizes a tax identifier to its canonical form.
    /// </summary>
    /// <param name="value">The identifier as typed.</param>
    /// <param name="country">The ISO 3166-1 alpha-2 country.</param>
    /// <returns>The canonical form, or <see langword="null"/> when the value is not a valid identifier of the country.</returns>
    public static string? Normalize(string? value, string country)
    {
        ArgumentNullException.ThrowIfNull(country);
        var compact = Separators.Replace((value ?? string.Empty).ToUpperInvariant(), string.Empty);
        return country switch
        {
            "IT" => Match(Italian, compact.StartsWith("IT", StringComparison.Ordinal) ? compact[2..] : compact),
            "CH" => Match(Swiss, SwissSuffix.Replace(compact, string.Empty)),
            _ => NormalizeForeign(compact, country),
        };
    }

    /// <summary>
    /// Formats a canonical Swiss UID as "CHE-123.456.789".
    /// </summary>
    /// <param name="canonical">The canonical UID ("CHE" followed by nine digits).</param>
    /// <returns>The formatted UID.</returns>
    public static string FormatUid(string canonical)
    {
        ArgumentNullException.ThrowIfNull(canonical);
        var digits = canonical[3..];
        return $"CHE-{digits[..3]}.{digits[3..6]}.{digits[6..9]}";
    }

    /// <summary>
    /// Finds the first of the tenants that carries the canonical identifier.
    /// </summary>
    /// <param name="tenants">The candidate tenants, oldest first.</param>
    /// <param name="canonical">The canonical identifier.</param>
    /// <param name="country">The country of the identifier.</param>
    /// <returns>The tenant, or <see langword="null"/>.</returns>
    public static Tenant? FindTenant(IEnumerable<Tenant> tenants, string canonical, string country)
    {
        ArgumentNullException.ThrowIfNull(tenants);
        ArgumentNullException.ThrowIfNull(canonical);
        ArgumentNullException.ThrowIfNull(country);
        if (country is not ("IT" or "CH"))
        {
            return tenants.FirstOrDefault(t => string.Equals(t.Country, country, StringComparison.Ordinal)
                && string.Equals(Normalize(t.VatNumber, country), canonical, StringComparison.Ordinal));
        }

        var scope = canonical.StartsWith("CHE", StringComparison.Ordinal) ? "CH" : "IT";
        return tenants.FirstOrDefault(t => string.Equals(Normalize(t.VatNumber, scope), canonical, StringComparison.Ordinal)
            || string.Equals(Normalize(t.UidNumber, scope), canonical, StringComparison.Ordinal));
    }

    private static string? NormalizeForeign(string compact, string country)
    {
        var unprefixed = compact.StartsWith(country, StringComparison.Ordinal) ? compact[2..] : compact;
        return country switch
        {
            "DE" => Match(NineDigits, unprefixed),
            "FR" => Match(French, unprefixed),
            "ES" => Match(Spanish, unprefixed),
            "US" => Match(NineDigits, compact),
            _ => null,
        };
    }

    private static string? Match(Regex pattern, string value) => pattern.IsMatch(value) ? value : null;
}
