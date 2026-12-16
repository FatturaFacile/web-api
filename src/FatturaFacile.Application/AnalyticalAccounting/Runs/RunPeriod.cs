// <copyright file="RunPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The first and the last day of the month of a run.</summary>
public static class RunPeriod
{
    /// <summary>Gets the days a "yyyy-MM" period spans.</summary>
    /// <param name="periodKey">The period.</param>
    /// <returns>The first and the last day of the month.</returns>
    public static (DateOnly Start, DateOnly End) Bounds(string periodKey)
    {
        ArgumentNullException.ThrowIfNull(periodKey);
        var start = DateOnly.ParseExact(periodKey + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return (start, start.AddMonths(1).AddDays(-1));
    }
}
