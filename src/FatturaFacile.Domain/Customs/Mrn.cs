// <copyright file="Mrn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// The movement reference number. The Union form has 18 characters; Swiss systems issue up to 21, so any 18 to 21 letters
/// and digits are accepted (Laravel "Mrn").
/// </summary>
public static partial class Mrn
{
    private const int SimulatedSuffixLength = 14;

    [GeneratedRegex("^[A-Z0-9]{18,21}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pattern { get; }

    /// <summary>Trims a number and writes it in capitals.</summary>
    /// <param name="mrn">The number.</param>
    /// <returns>The normalized number.</returns>
    public static string Normalize(string mrn)
    {
        ArgumentNullException.ThrowIfNull(mrn);
        return mrn.Trim().ToUpperInvariant();
    }

    /// <summary>Tells whether a number has the shape of an MRN.</summary>
    /// <param name="mrn">The number.</param>
    /// <returns><see langword="true"/> for 18 to 21 letters and digits.</returns>
    public static bool IsValid(string mrn) => Pattern.IsMatch(Normalize(mrn));

    /// <summary>A well-formed Union number for a sandbox answer, never one customs issued.</summary>
    /// <param name="country">The two country letters.</param>
    /// <param name="year">The year of the answer.</param>
    /// <returns>The number.</returns>
    public static string Simulated(string country, int year)
    {
        ArgumentNullException.ThrowIfNull(country);
        return (year % 100).ToString("00", CultureInfo.InvariantCulture) + country.ToUpperInvariant() + RandomNumberGenerator.GetHexString(SimulatedSuffixLength);
    }
}
