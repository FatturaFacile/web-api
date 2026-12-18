// <copyright file="LmGanttAbsenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>One absence of an employee in a department calendar.</summary>
public sealed record LmGanttAbsenceDto
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the request number.</summary>
    public string RequestNumber { get; init; } = string.Empty;

    /// <summary>Gets the leave type code.</summary>
    public string? LeaveType { get; init; }

    /// <summary>Gets the first day.</summary>
    public string StartDate { get; init; } = string.Empty;

    /// <summary>Gets the last day.</summary>
    public string EndDate { get; init; } = string.Empty;

    /// <summary>Gets the part of the day.</summary>
    public string? HalfDayOrHourlyDuration { get; init; }

    /// <summary>Gets the days.</summary>
    public decimal RequestedDays { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal RequestedHours { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
