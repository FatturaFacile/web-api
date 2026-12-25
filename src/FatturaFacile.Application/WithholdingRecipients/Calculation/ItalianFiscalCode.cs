// <copyright file="ItalianFiscalCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Reads the birth date from an Italian personal Codice Fiscale; the day is increased by 40 for women.</summary>
public static partial class ItalianFiscalCode
{
    private const string Months = "ABCDEHLMPRST";

    [GeneratedRegex("^[A-Z]{6}[0-9]{2}[ABCDEHLMPRST][0-9]{2}[A-Z][0-9]{3}[A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pattern { get; }

    /// <summary>Gets the birth date; the century makes the person at least 14 years old on the reference day and as young as possible.</summary>
    /// <param name="taxCode">The code.</param>
    /// <param name="reference">The reference day.</param>
    /// <returns>The birth date, or <see langword="null"/> when the code is not a personal one.</returns>
    public static DateOnly? BirthDate(string? taxCode, DateOnly reference)
    {
        var value = (taxCode ?? string.Empty).Trim().ToUpperInvariant();
        if (!Pattern.IsMatch(value))
        {
            return null;
        }

        var year = int.Parse(value.AsSpan(6, 2), NumberStyles.None, CultureInfo.InvariantCulture);
        var month = Months.IndexOf(value[8], StringComparison.Ordinal) + 1;
        var day = int.Parse(value.AsSpan(9, 2), NumberStyles.None, CultureInfo.InvariantCulture);
        day = day > 40 ? day - 40 : day;
        var century = reference.Year - (reference.Year % 100);
        foreach (var candidate in (int[])[century + year, century - 100 + year])
        {
            if (day >= 1 && day <= DateTime.DaysInMonth(candidate, month) && new DateOnly(candidate, month, day) <= reference.AddYears(-14))
            {
                return new DateOnly(candidate, month, day);
            }
        }

        return null;
    }
}
