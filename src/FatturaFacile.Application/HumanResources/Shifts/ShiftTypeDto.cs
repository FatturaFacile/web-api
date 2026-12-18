// <copyright file="ShiftTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A kind of shift.</summary>
public sealed record ShiftTypeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code, unique within the company.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the category (working, absence or on_call).</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the local start time ("HH:mm:ss").</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the local end time ("HH:mm:ss"); an end at or before the start falls on the next day.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the unpaid break, in minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets a value indicating whether the type stands for a paid absence.</summary>
    public bool IsPaidAbsence { get; init; }

    /// <summary>Gets the colour of the board.</summary>
    public string? Color { get; init; }

    /// <summary>Gets a value indicating whether the type can be planned.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the type is a shared default that the companies cannot change.</summary>
    public bool IsShared { get; init; }
}
