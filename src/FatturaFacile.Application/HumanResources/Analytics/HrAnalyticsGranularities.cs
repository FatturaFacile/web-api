// <copyright file="HrAnalyticsGranularities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The sizes of the periods of an analysis.</summary>
public static class HrAnalyticsGranularities
{
    /// <summary>One month.</summary>
    public const string Month = "month";

    /// <summary>One quarter.</summary>
    public const string Quarter = "quarter";

    /// <summary>One year.</summary>
    public const string Year = "year";

    /// <summary>Gets every size.</summary>
    public static IReadOnlyList<string> All { get; } = [Month, Quarter, Year];
}
