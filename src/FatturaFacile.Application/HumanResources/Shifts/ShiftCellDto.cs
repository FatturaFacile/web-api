// <copyright file="ShiftCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A shift on the board or in the own plan of an employee.</summary>
public sealed record ShiftCellDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the local day of the shift.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Guid ShiftTypeId { get; init; }

    /// <summary>Gets the code of the shift type.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name of the shift type.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the category of the shift type.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the start, in local time with its offset.</summary>
    public string? StartsAt { get; init; }

    /// <summary>Gets the end, in local time with its offset.</summary>
    public string? EndsAt { get; init; }

    /// <summary>Gets the unpaid break, in minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the planned working minutes.</summary>
    public int PlannedMinutes { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets where the shift came from.</summary>
    public string Source { get; init; } = string.Empty;
}
