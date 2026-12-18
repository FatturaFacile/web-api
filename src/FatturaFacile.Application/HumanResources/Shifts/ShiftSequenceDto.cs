// <copyright file="ShiftSequenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A shift sequence with its assignments.</summary>
public sealed record ShiftSequenceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the pattern.</summary>
    public string Pattern { get; init; } = string.Empty;

    /// <summary>Gets the steps: shift type identifiers, null for a free day.</summary>
    public IReadOnlyList<Guid?> Steps { get; init; } = [];

    /// <summary>Gets a value indicating whether public holidays stay free.</summary>
    public bool SkipHolidays { get; init; }

    /// <summary>Gets a value indicating whether the sequence is generated.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the assignments.</summary>
    public IReadOnlyList<ShiftSequenceAssignmentDto> Assignments { get; init; } = [];
}
