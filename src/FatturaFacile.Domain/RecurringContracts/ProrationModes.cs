// <copyright file="ProrationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// How a partial billing period is prorated.
/// </summary>
public static class ProrationModes
{
    /// <summary>The value "none".</summary>
    public const string None = "none";

    /// <summary>The value "daily_exact".</summary>
    public const string DailyExact = "daily_exact";

    /// <summary>The value "thirty_day_month".</summary>
    public const string ThirtyDayMonth = "thirty_day_month";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [None, DailyExact, ThirtyDayMonth];
}
