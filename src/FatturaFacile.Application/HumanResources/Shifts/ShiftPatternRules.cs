// <copyright file="ShiftPatternRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>
/// How a sequence turns its steps into days. A rotation runs through its steps from the start of the assignment; a weekly pattern
/// takes one step per weekday (Monday first) and leaves the excluded days free; a manual sequence generates nothing.
/// </summary>
public static class ShiftPatternRules
{
    /// <summary>Gets the step of a day.</summary>
    /// <param name="pattern">The pattern (see <see cref="ShiftSequencePatterns"/>).</param>
    /// <param name="day">The day.</param>
    /// <param name="stepCount">The number of steps of the sequence.</param>
    /// <param name="elapsedDays">The days since the start of the assignment, offset included.</param>
    /// <returns>The index of the step, or null when the pattern leaves the day free.</returns>
    public static int? StepIndex(string pattern, DateOnly day, int stepCount, int elapsedDays)
    {
        if (stepCount <= 0)
        {
            return null;
        }

        var weekday = ((int)day.DayOfWeek + 6) % 7;
        return pattern switch
        {
            ShiftSequencePatterns.Rotation => elapsedDays % stepCount,
            ShiftSequencePatterns.WeeklyWithoutSunday => weekday == 6 ? null : weekday % stepCount,
            ShiftSequencePatterns.WeeklyWithoutWeekend => weekday >= 5 ? null : weekday % stepCount,
            _ => null,
        };
    }
}
