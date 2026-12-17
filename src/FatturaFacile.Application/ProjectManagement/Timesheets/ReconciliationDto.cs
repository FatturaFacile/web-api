// <copyright file="ReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Attendance against project hours over a range of days.</summary>
public sealed record ReconciliationDto
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the working time regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<AttendanceRowDto> Days { get; init; } = [];

    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<AttendanceWeekDto> Weeks { get; init; } = [];
}
