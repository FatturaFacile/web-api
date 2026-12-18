// <copyright file="AttApprovalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The work queue of the personnel office for a month.</summary>
public sealed record AttApprovalsDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the correction requests that wait for a decision, with the punches of their day.</summary>
    public IReadOnlyList<AttApprovalCorrectionDto> Corrections { get; init; } = [];

    /// <summary>Gets the days that wait for a decision or carry a labour law finding.</summary>
    public IReadOnlyList<AttTimesheetDto> Anomalies { get; init; } = [];

    /// <summary>Gets the month of every employee with the overtime to approve.</summary>
    public IReadOnlyList<AttApprovalOvertimeDto> Overtime { get; init; } = [];
}
