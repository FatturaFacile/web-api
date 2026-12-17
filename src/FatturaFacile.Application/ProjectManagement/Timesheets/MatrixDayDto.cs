// <copyright file="MatrixDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A day of the grid.</summary>
public sealed record MatrixDayDto
{
    /// <summary>Gets the date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the weekday, 1 for Monday.</summary>
    public int Weekday { get; init; }

    /// <summary>Gets a value indicating whether the day is a public holiday.</summary>
    public bool IsHoliday { get; init; }
}
