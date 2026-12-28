// <copyright file="VatNumberFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The offline format check of VAT and Swiss UID numbers; no registry is contacted.</summary>
public static partial class VatNumberFormat
{
    [GeneratedRegex("^(?:IT)?[0-9]{11}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Italy { get; }

    [GeneratedRegex("^CHE[0-9]{9}(?:MWST|TVA|IVA)?$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Switzerland { get; }

    [GeneratedRegex("^(?:DE)?[0-9]{9}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Germany { get; }

    [GeneratedRegex("^(?:FR)?[A-Z0-9]{2}[0-9]{9}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex France { get; }

    [GeneratedRegex("^(?:AT)?U[0-9]{8}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Austria { get; }

    [GeneratedRegex("^(?:ES)?[A-Z0-9][0-9]{7}[A-Z0-9]$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Spain { get; }

    [GeneratedRegex("^(?:NL)?[0-9]{9}B[0-9]{2}$", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex Netherlands { get; }

    /// <summary>Upper-cases a number and drops everything that is not a letter or a digit.</summary>
    /// <param name="number">The number as typed.</param>
    /// <returns>The normalised number.</returns>
    public static string Normalize(string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        return string.Concat(number.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit));
    }

    /// <summary>Tells whether a normalised number has the format of the country.</summary>
    /// <param name="country">The upper-case country code.</param>
    /// <param name="number">The normalised number.</param>
    /// <returns>Whether the format matches.</returns>
    public static bool Matches(string country, string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        return country switch
        {
            "IT" => Italy.IsMatch(number),
            "CH" => Switzerland.IsMatch(number),
            "DE" => Germany.IsMatch(number),
            "FR" => France.IsMatch(number),
            "AT" => Austria.IsMatch(number),
            "ES" => Spain.IsMatch(number),
            "NL" => Netherlands.IsMatch(number),
            _ => number.Length is >= 8 and <= 15,
        };
    }
}
