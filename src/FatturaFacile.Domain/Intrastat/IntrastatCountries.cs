// <copyright file="IntrastatCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The member states of Tabella A of the INTRA instructions, with the number of characters of their VAT codes.</summary>
public static class IntrastatCountries
{
    /// <summary>The code of Northern Ireland, a partner for goods only.</summary>
    public const string NorthernIreland = "XI";

    private const string Italy = "IT";

    /// <summary>Gets the allowed lengths of the VAT code (without the country prefix) of each member state; Greece is "EL".</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<int>> VatLengths { get; } =
        new Dictionary<string, IReadOnlyList<int>>(StringComparer.OrdinalIgnoreCase)
        {
            ["AT"] = [9],
            ["BE"] = [10],
            ["BG"] = [9, 10],
            ["CY"] = [9],
            ["HR"] = [11],
            ["DK"] = [8],
            ["EE"] = [9],
            ["FI"] = [8],
            ["FR"] = [11],
            ["DE"] = [9],
            ["EL"] = [9],
            ["IE"] = [8],
            ["XI"] = [5, 9, 12],
            ["IT"] = [11],
            ["LV"] = [11],
            ["LT"] = [9, 12],
            ["LU"] = [8],
            ["MT"] = [8],
            ["NL"] = [12],
            ["PL"] = [10],
            ["PT"] = [9],
            ["CZ"] = [8, 9, 10],
            ["SK"] = [10],
            ["RO"] = [2, 3, 4, 5, 6, 7, 8, 9, 10],
            ["SI"] = [8],
            ["ES"] = [9],
            ["SE"] = [12],
            ["HU"] = [8],
        };

    /// <summary>Gets the code Tabella A uses for an ISO 3166-1 alpha-2 country code.</summary>
    /// <param name="country">The ISO code.</param>
    /// <returns>The code in upper case, "EL" for Greece.</returns>
    public static string? ToMemberState(string? country)
    {
        var code = country?.Trim().ToUpperInvariant();
        return string.Equals(code, "GR", StringComparison.Ordinal) ? "EL" : code;
    }

    /// <summary>Determines whether a code of Tabella A is a possible partner of an intra-community operation.</summary>
    /// <param name="country">The code.</param>
    /// <returns><see langword="true"/> for a member state other than Italy.</returns>
    public static bool IsPartner(string? country) =>
        country is not null && !string.Equals(country, Italy, StringComparison.OrdinalIgnoreCase) && VatLengths.ContainsKey(country);

    /// <summary>Determines whether a VAT code has the length and characters of a member state.</summary>
    /// <param name="country">The code of the member state.</param>
    /// <param name="vatCode">The VAT code without country prefix.</param>
    /// <returns><see langword="true"/> when it fits.</returns>
    public static bool IsValidVatCode(string country, string vatCode)
    {
        ArgumentNullException.ThrowIfNull(country);
        ArgumentNullException.ThrowIfNull(vatCode);
        return VatLengths.TryGetValue(country, out var lengths) && lengths.Contains(vatCode.Length) && vatCode.All(char.IsAsciiLetterOrDigit);
    }
}
