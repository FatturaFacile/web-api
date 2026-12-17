// <copyright file="AttendanceWeekDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The comparison of one week.</summary>
public sealed record AttendanceWeekDto
{
    /// <summary>Gets the ISO week.</summary>
    public string WeekIso { get; init; } = string.Empty;

    /// <summary>Gets the clocked hours.</summary>
    public decimal AttendanceHours { get; init; }

    /// <summary>Gets the logged hours.</summary>
    public decimal LoggedHours { get; init; }

    /// <summary>Gets the clocked hours less the logged hours.</summary>
    public decimal Delta { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the working time warnings.</summary>
    public IReadOnlyList<string> Flags { get; init; } = [];
}
