// <copyright file="AttDailyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The breakdown of one working day.</summary>
public sealed record AttDailyDto
{
    /// <summary>Gets the day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto Employee { get; init; } = new();

    /// <summary>Gets the rules of the employee.</summary>
    public AttProfileDto Profile { get; init; } = new();

    /// <summary>Gets the computed day.</summary>
    public AttTimesheetDto? Timesheet { get; init; }

    /// <summary>Gets the punches.</summary>
    public IReadOnlyList<AttClockEventDto> Events { get; init; } = [];

    /// <summary>Gets the correction requests.</summary>
    public IReadOnlyList<AttCorrectionDto> Corrections { get; init; } = [];

    /// <summary>Gets the history.</summary>
    public IReadOnlyList<AttAuditLogDto> AuditLogs { get; init; } = [];
}
