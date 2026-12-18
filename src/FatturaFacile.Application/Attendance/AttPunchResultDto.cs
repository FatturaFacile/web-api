// <copyright file="AttPunchResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;

namespace FatturaFacile.Application.Attendance;

/// <summary>The result of a punch.</summary>
public sealed record AttPunchResultDto
{
    /// <summary>Gets the clock event.</summary>
    public ClockEventDto Event { get; init; } = new();

    /// <summary>Gets the attendance detail.</summary>
    public AttClockDetailDto Attendance { get; init; } = new();

    /// <summary>Gets or initializes a value indicating whether the punch repeated one that was already recorded.</summary>
    public bool Duplicate { get; init; }

    /// <summary>Gets the totals of the day.</summary>
    public AttDayTotalsDto Day { get; init; } = new();
}
