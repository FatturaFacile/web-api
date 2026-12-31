// <copyright file="YearOverYear.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Compares a year with the one before.</summary>
public static class YearOverYear
{
    /// <summary>The change in percent.</summary>
    /// <param name="current">The current amount.</param>
    /// <param name="previous">The previous amount.</param>
    /// <returns>The percentage, or <see langword="null"/> against zero.</returns>
    public static string? Change(decimal current, decimal previous) =>
        previous == 0m ? null : KpiAmounts.Text((current - previous) * 100m / previous);
}
