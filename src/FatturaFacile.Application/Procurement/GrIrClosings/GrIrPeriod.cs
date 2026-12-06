// <copyright file="GrIrPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The month of a GR/IR closing, written as "yyyy-MM".
/// </summary>
public static class GrIrPeriod
{
    private const string Format = "yyyy-MM-dd";

    /// <summary>
    /// Reads a period and returns its last day.
    /// </summary>
    /// <param name="period">The period, as "yyyy-MM".</param>
    /// <param name="end">The last day of the month, when the period is valid.</param>
    /// <returns><see langword="true"/> when the text is a valid period.</returns>
    public static bool TryEnd(string? period, out DateOnly end)
    {
        end = default;
        if (period is null || period.Length != 7 || !DateOnly.TryParseExact(period + "-01", Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var first))
        {
            return false;
        }

        end = first.AddMonths(1).AddDays(-1);
        return true;
    }

    /// <summary>
    /// Returns the key of the month of a day: "yyyy-MM".
    /// </summary>
    /// <param name="end">A day of the month.</param>
    /// <returns>The key.</returns>
    public static string Key(DateOnly end) => end.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
