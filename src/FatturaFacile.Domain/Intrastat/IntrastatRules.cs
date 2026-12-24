// <copyright file="IntrastatRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The limits of the INTRASTAT data.</summary>
public static class IntrastatRules
{
    /// <summary>The first year a declaration can be made for.</summary>
    public const int FirstSupportedYear = 2022;

    /// <summary>The last year a declaration can be made for.</summary>
    public const int LastSupportedYear = 2099;

    /// <summary>The highest reference number of a declaration.</summary>
    public const int MaxReferenceNumber = 999999;

    /// <summary>Determines whether the goods of a list carry statistical data: purchases always, sales only when monthly and asked for.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="periodicity">The periodicity.</param>
    /// <param name="includesStatisticalData">Whether the declaration asks for statistical data.</param>
    /// <param name="above20Million">Whether the annual flows are above 20 million euro.</param>
    /// <returns><see langword="true"/> when the statistical columns are filled.</returns>
    public static bool RequiresStatisticalData(string flow, string periodicity, bool includesStatisticalData, bool above20Million) =>
        string.Equals(flow, IntrastatFlows.Purchases, StringComparison.Ordinal)
        || (string.Equals(periodicity, IntrastatPeriodicities.Monthly, StringComparison.Ordinal) && (includesStatisticalData || above20Million));
}
