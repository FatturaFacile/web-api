// <copyright file="ShiftSequencePatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How a sequence turns its steps into days.</summary>
public static class ShiftSequencePatterns
{
    /// <summary>The steps are run through from the start of the assignment, one a day.</summary>
    public const string Rotation = "rotation";

    /// <summary>One step per weekday (Monday first); Sundays stay free.</summary>
    public const string WeeklyWithoutSunday = "weekly_without_sunday";

    /// <summary>One step per weekday (Monday first); Saturdays and Sundays stay free.</summary>
    public const string WeeklyWithoutWeekend = "weekly_without_weekend";

    /// <summary>The shifts are placed by hand: the sequence generates nothing.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every pattern.</summary>
    public static IReadOnlyList<string> All { get; } = [Rotation, WeeklyWithoutSunday, WeeklyWithoutWeekend, Manual];
}
