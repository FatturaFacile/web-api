// <copyright file="AttMonthDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A day of the monthly timesheet.</summary>
public sealed record AttMonthDayDto
{
    /// <summary>Gets the day.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the ISO weekday.</summary>
    public int Weekday { get; init; }

    /// <summary>Gets or initializes a value indicating whether the day is a public holiday.</summary>
    public bool IsHoliday { get; init; }

    /// <summary>Gets or initializes a value indicating whether the day is on the weekend.</summary>
    public bool IsWeekend { get; init; }

    /// <summary>Gets or initializes a value indicating whether the employee is on approved leave.</summary>
    public bool IsAbsent { get; init; }

    /// <summary>Gets the scheduled minutes.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the computed day.</summary>
    public AttTimesheetDto? Timesheet { get; init; }

    /// <summary>Gets the punches.</summary>
    public IReadOnlyList<AttClockEventDto> Events { get; init; } = [];

    /// <summary>Gets the correction requests that wait.</summary>
    public IReadOnlyList<AttCorrectionDto> PendingCorrections { get; init; } = [];
}
