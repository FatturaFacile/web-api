// <copyright file="ShiftBoardDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A day of the board.</summary>
public sealed record ShiftBoardDayDto
{
    /// <summary>Gets the day.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the kind of day (weekday, weekend or holiday).</summary>
    public string DayKind { get; init; } = string.Empty;

    /// <summary>Gets the name of the public holiday.</summary>
    public string? Holiday { get; init; }
}
