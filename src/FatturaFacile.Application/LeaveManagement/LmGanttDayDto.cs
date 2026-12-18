// <copyright file="LmGanttDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>One day of a department calendar.</summary>
public sealed record LmGanttDayDto
{
    /// <summary>Gets the day, yyyy-MM-dd.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the three letter weekday.</summary>
    public string Weekday { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the day is a Saturday or Sunday.</summary>
    public bool IsWeekend { get; init; }

    /// <summary>Gets the holiday of the day.</summary>
    public LmHolidayEntryDto? Holiday { get; init; }

    /// <summary>Gets the absences of the day.</summary>
    public int AbsentCount { get; init; }

    /// <summary>Gets the people present.</summary>
    public int PresentCount { get; init; }

    /// <summary>Gets the minimum required.</summary>
    public int RequiredMin { get; init; }

    /// <summary>Gets a value indicating whether the minimum is not met.</summary>
    public bool ThresholdBreached { get; init; }
}
