// <copyright file="TaxAllocationMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>How a service period is allocated across a rate change.</summary>
public static class TaxAllocationMethods
{
    /// <summary>The "day_count" value.</summary>
    public const string DayCount = "day_count";

    /// <summary>The "month_30" value.</summary>
    public const string Month30 = "month_30";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [DayCount, Month30];
}
