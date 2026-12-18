// <copyright file="AttManualEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A punch entered by the personnel office with the timesheet of its day.</summary>
public sealed record AttManualEntryDto
{
    /// <summary>Gets the punch.</summary>
    public AttClockEventDto Event { get; init; } = new();

    /// <summary>Gets the computed day.</summary>
    public AttTimesheetDto? Timesheet { get; init; }
}
