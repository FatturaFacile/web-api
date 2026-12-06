// <copyright file="IbanChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// IBAN checks: the ISO 13616 mod-97 checksum and the Swiss QR-IBAN rule (Laravel "QrBillGeneratorService").
/// </summary>
public static partial class IbanChecks
{
    /// <summary>
    /// The lowest institution identifier (QR-IID) of a QR-IBAN.
    /// </summary>
    public const int MinQrIid = 30000;

    /// <summary>
    /// The highest institution identifier (QR-IID) of a QR-IBAN.
    /// </summary>
    public const int MaxQrIid = 31999;

    private const int MinLength = 15;
    private const int MaxLength = 34;

    [GeneratedRegex(@"^(?:CH|LI)[0-9]{2}(?<iid>3[01][0-9]{3})[0-9A-Z]{12}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex QrIbanPattern { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WhitespacePattern { get; }

    /// <summary>
    /// Removes every whitespace character and upper-cases the IBAN.
    /// </summary>
    /// <param name="iban">The IBAN as typed.</param>
    /// <returns>The compact upper-case IBAN.</returns>
    public static string Normalize(string? iban) =>
        iban is null ? string.Empty : WhitespacePattern.Replace(iban, string.Empty).ToUpperInvariant();

    /// <summary>
    /// Determines whether an IBAN has a valid length, alphabet and mod-97 checksum.
    /// </summary>
    /// <param name="iban">The IBAN, with or without spaces.</param>
    /// <returns><see langword="true"/> when the IBAN is formally valid.</returns>
    public static bool IsChecksumValid(string? iban)
    {
        var clean = Normalize(iban);
        return clean.Length is >= MinLength and <= MaxLength
            && clean.All(char.IsAsciiLetterOrDigit)
            && Mod97(string.Concat(clean.AsSpan(4), clean.AsSpan(0, 4))) == 1;
    }

    /// <summary>
    /// Determines whether an IBAN is a QR-IBAN: Swiss or Liechtenstein, institution identifier between 30000 and 31999,
    /// valid checksum.
    /// </summary>
    /// <param name="iban">The IBAN, with or without spaces.</param>
    /// <returns><see langword="true"/> for a valid QR-IBAN.</returns>
    public static bool IsValidQrIban(string? iban)
    {
        var clean = Normalize(iban);
        var match = QrIbanPattern.Match(clean);
        if (!match.Success)
        {
            return false;
        }

        var iid = int.Parse(match.Groups["iid"].Value, System.Globalization.CultureInfo.InvariantCulture);
        return iid is >= MinQrIid and <= MaxQrIid && IsChecksumValid(clean);
    }

    private static int Mod97(string rearranged)
    {
        var remainder = 0;
        foreach (var character in rearranged)
        {
            var value = char.IsAsciiDigit(character) ? character - '0' : character - 'A' + 10;
            remainder = value > 9 ? ((remainder * 100) + value) % 97 : ((remainder * 10) + value) % 97;
        }

        return remainder;
    }
}
