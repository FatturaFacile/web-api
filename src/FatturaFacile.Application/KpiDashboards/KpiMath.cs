// <copyright file="KpiMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Rounding and ratios of the indicators.</summary>
public static class KpiMath
{
    /// <summary>Rounds to two decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>A percentage, without one when the whole is not positive.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage.</returns>
    public static decimal? Percent(decimal part, decimal whole) => whole > 0m ? Round(part / whole * 100m) : null;

    /// <summary>The month label of a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The label as yyyy-MM.</returns>
    public static string Month(DateOnly day) => day.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>The first day of every month of a range.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The months.</returns>
    public static IEnumerable<DateOnly> Months(DateOnly from, DateOnly to)
    {
        for (var month = new DateOnly(from.Year, from.Month, 1); month <= to; month = month.AddMonths(1))
        {
            yield return month;
        }
    }
}
