// <copyright file="IbanDiagnosis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Iban;

/// <summary>
/// Checks an IBAN the way the Laravel "IbanValidator" does: the format, the country, the length of the country and the mod-97 checksum.
/// </summary>
public static partial class IbanDiagnosis
{
    /// <summary>The reason of an IBAN that is not made of a country, two check digits and letters or digits.</summary>
    public const string InvalidFormat = "invalid_format";

    /// <summary>The reason of an IBAN of a country that has no IBAN.</summary>
    public const string UnknownCountry = "unknown_country";

    /// <summary>The reason of an IBAN of the wrong length for its country.</summary>
    public const string InvalidLength = "invalid_length";

    /// <summary>The reason of an IBAN whose checksum fails.</summary>
    public const string InvalidChecksum = "invalid_checksum";

    private const int Alphabet = 55;
    private const int Modulus = 97;

    private static readonly FrozenDictionary<string, int> Lengths = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["AD"] = 24,
        ["AE"] = 23,
        ["AL"] = 28,
        ["AT"] = 20,
        ["AZ"] = 28,
        ["BA"] = 20,
        ["BE"] = 16,
        ["BG"] = 22,
        ["BH"] = 22,
        ["BR"] = 29,
        ["BY"] = 28,
        ["CH"] = 21,
        ["CR"] = 22,
        ["CY"] = 28,
        ["CZ"] = 24,
        ["DE"] = 22,
        ["DK"] = 18,
        ["DO"] = 28,
        ["EE"] = 20,
        ["EG"] = 29,
        ["ES"] = 24,
        ["FI"] = 18,
        ["FO"] = 18,
        ["FR"] = 27,
        ["GB"] = 22,
        ["GE"] = 22,
        ["GI"] = 23,
        ["GL"] = 18,
        ["GR"] = 27,
        ["GT"] = 28,
        ["HR"] = 21,
        ["HU"] = 28,
        ["IE"] = 22,
        ["IL"] = 23,
        ["IQ"] = 23,
        ["IS"] = 26,
        ["IT"] = 27,
        ["JO"] = 30,
        ["KW"] = 30,
        ["KZ"] = 20,
        ["LB"] = 28,
        ["LC"] = 32,
        ["LI"] = 21,
        ["LT"] = 20,
        ["LU"] = 20,
        ["LV"] = 21,
        ["LY"] = 25,
        ["MC"] = 27,
        ["MD"] = 24,
        ["ME"] = 22,
        ["MK"] = 19,
        ["MR"] = 27,
        ["MT"] = 31,
        ["MU"] = 30,
        ["NL"] = 18,
        ["NO"] = 15,
        ["PK"] = 24,
        ["PL"] = 28,
        ["PS"] = 29,
        ["PT"] = 25,
        ["QA"] = 29,
        ["RO"] = 24,
        ["RS"] = 22,
        ["SA"] = 24,
        ["SC"] = 31,
        ["SD"] = 18,
        ["SE"] = 24,
        ["SI"] = 19,
        ["SK"] = 24,
        ["SM"] = 27,
        ["ST"] = 25,
        ["SV"] = 28,
        ["TL"] = 23,
        ["TN"] = 24,
        ["TR"] = 26,
        ["UA"] = 29,
        ["VA"] = 22,
        ["VG"] = 24,
        ["XK"] = 20,
    }.ToFrozenDictionary(StringComparer.Ordinal);

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]+$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FormatPattern { get; }

    /// <summary>
    /// Removes the spaces and hyphens and upper-cases the IBAN.
    /// </summary>
    /// <param name="iban">The IBAN as typed.</param>
    /// <returns>The compact IBAN.</returns>
    public static string Normalize(string? iban) =>
        string.IsNullOrEmpty(iban) ? string.Empty : iban.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

    /// <summary>
    /// Determines whether an IBAN is formally valid.
    /// </summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns><see langword="true"/> when the IBAN passes every check.</returns>
    public static bool IsValid(string? iban) => Check(iban).IsValid;

    /// <summary>
    /// Checks an IBAN and says why it fails.
    /// </summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The verdict.</returns>
    public static IbanCheckDto Check(string? iban)
    {
        var normalized = Normalize(iban);
        var country = normalized.Length >= 2 ? normalized[..2] : string.Empty;
        var known = Lengths.TryGetValue(country, out var length);
        var reason = Reason(normalized, known, length);
        return new IbanCheckDto(normalized, reason is null, known ? country : null, reason);
    }

    private static string? Reason(string iban, bool knownCountry, int expectedLength) =>
        (FormatPattern.IsMatch(iban), knownCountry, iban.Length == expectedLength) switch
        {
            (false, _, _) => InvalidFormat,
            (_, false, _) => UnknownCountry,
            (_, _, false) => InvalidLength,
            _ => Remainder(iban) == 1 ? null : InvalidChecksum,
        };

    private static int Remainder(string iban)
    {
        var remainder = 0;
        foreach (var character in string.Concat(iban.AsSpan(4), iban.AsSpan(0, 4)))
        {
            var value = char.IsAsciiLetter(character) ? character - Alphabet : character - '0';
            remainder = (value >= 10 ? (remainder * 100) + value : (remainder * 10) + value) % Modulus;
        }

        return remainder;
    }
}
