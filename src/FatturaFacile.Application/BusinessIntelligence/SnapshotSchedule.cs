// <copyright file="SnapshotSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>When the next snapshot of a saved query is due.</summary>
public static class SnapshotSchedule
{
    /// <summary>Gets the day one period after today.</summary>
    /// <param name="frequency">daily, weekly, monthly or <see langword="null"/>.</param>
    /// <param name="today">The day of the company.</param>
    /// <returns>The due day, or <see langword="null"/> without a schedule.</returns>
    public static DateOnly? Next(string? frequency, DateOnly today) => frequency switch
    {
        "daily" => today.AddDays(1),
        "weekly" => today.AddDays(7),
        "monthly" => today.AddMonths(1),
        _ => null,
    };
}
