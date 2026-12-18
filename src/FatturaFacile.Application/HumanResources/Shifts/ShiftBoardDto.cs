// <copyright file="ShiftBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The board of the plan: days, employees with their shifts, staffing coverage and the findings of the working time rules.</summary>
public sealed record ShiftBoardDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<ShiftBoardDayDto> Days { get; init; } = [];

    /// <summary>Gets the employees.</summary>
    public IReadOnlyList<ShiftBoardRowDto> Rows { get; init; } = [];

    /// <summary>Gets the staffing coverage against the needs.</summary>
    public IReadOnlyList<ShiftCoverageDto> Coverage { get; init; } = [];

    /// <summary>Gets the findings of the working time rules.</summary>
    public IReadOnlyList<ShiftViolationDto> Violations { get; init; } = [];
}
