// <copyright file="AttendanceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Clocked against logged hours.</summary>
public sealed record AttendanceRowDto
{
    /// <summary>Gets the date, or the week of a total.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the clocked hours.</summary>
    public decimal AttendanceHours { get; init; }

    /// <summary>Gets the logged hours.</summary>
    public decimal LoggedHours { get; init; }

    /// <summary>Gets the clocked hours less the logged hours.</summary>
    public decimal Delta { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;
}
