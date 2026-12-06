// <copyright file="NumberingSeriesRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// The rules shared by the numbering series validators.
/// </summary>
public static partial class NumberingSeriesRules
{
    /// <summary>
    /// The lowest fiscal year a series can be created for.
    /// </summary>
    public const int MinFiscalYear = 2000;

    /// <summary>
    /// The highest fiscal year a series can be created for.
    /// </summary>
    public const int MaxFiscalYear = 2100;

    [GeneratedRegex(@"^[A-Za-z0-9._/\-]{1,20}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex PrefixPattern { get; }

    /// <summary>
    /// Returns whether a prefix is made of letters, digits and the separators "." "_" "/" "-" only (1 to 20 characters).
    /// </summary>
    /// <param name="prefix">The prefix.</param>
    /// <returns><see langword="true"/> when the prefix is valid.</returns>
    public static bool IsValidPrefix(string? prefix) => prefix is not null && PrefixPattern.IsMatch(prefix);

    /// <summary>
    /// Reads a fiscal year sent in a query string.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <param name="year">The year when the value is an integer.</param>
    /// <returns><see langword="true"/> when the value is an integer.</returns>
    public static bool TryReadYear(string? value, out int year) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out year);
}
