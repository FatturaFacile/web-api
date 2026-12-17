// <copyright file="CmmsDueState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Whether a plan is due.</summary>
/// <param name="ByTime">Whether the date, less the advance notice, has come.</param>
/// <param name="ByUsage">Whether the meter reached the threshold.</param>
/// <param name="Overdue">Whether the tolerance is over or the meter passed the threshold.</param>
public sealed record CmmsDueState(bool ByTime, bool ByUsage, bool Overdue)
{
    /// <summary>Gets a value indicating whether the plan is due.</summary>
    public bool Due => ByTime || ByUsage;

    /// <summary>Evaluates a plan.</summary>
    /// <param name="trigger">The CMMS trigger.</param>
    /// <param name="nextDate">The next due date.</param>
    /// <param name="nextReading">The next due reading.</param>
    /// <param name="reading">The current reading.</param>
    /// <param name="today">Today.</param>
    /// <param name="noticeDays">The days of advance notice.</param>
    /// <param name="toleranceDays">The days of tolerance.</param>
    /// <returns>The state.</returns>
    public static CmmsDueState Of(string trigger, DateOnly? nextDate, decimal? nextReading, decimal reading, DateOnly today, int noticeDays, int toleranceDays)
    {
        var timed = !string.Equals(trigger, "usage", StringComparison.Ordinal) && nextDate is not null;
        var byTime = timed && today >= nextDate!.Value.AddDays(-Math.Max(0, noticeDays));
        var byUsage = !string.Equals(trigger, "time", StringComparison.Ordinal) && nextReading is { } next && reading >= next;
        var overdue = byUsage || (timed && today > nextDate!.Value.AddDays(Math.Max(0, toleranceDays)));
        return new CmmsDueState(byTime, byUsage, overdue);
    }
}
