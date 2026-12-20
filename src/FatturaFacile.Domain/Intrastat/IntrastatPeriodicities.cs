// <copyright file="IntrastatPeriodicities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The periodicities of an INTRASTAT declaration.</summary>
public static class IntrastatPeriodicities
{
    /// <summary>A declaration for each month; the period is the month (1-12).</summary>
    public const string Monthly = "M";

    /// <summary>A declaration for each quarter; the period is the quarter (1-4).</summary>
    public const string Quarterly = "T";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly];

    /// <summary>Gets the highest period of a periodicity.</summary>
    /// <param name="periodicity">The periodicity.</param>
    /// <returns>12 for the monthly declarations, 4 for the quarterly ones.</returns>
    public static int MaxPeriod(string periodicity) => string.Equals(periodicity, Quarterly, StringComparison.Ordinal) ? 4 : 12;
}
