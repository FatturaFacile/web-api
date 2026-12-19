// <copyright file="RosterSwapSideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>One shift of a swap before and after it changes hands.</summary>
public sealed record RosterSwapSideDto
{
    /// <summary>Gets the shift.</summary>
    public Guid AssignmentId { get; init; }

    /// <summary>Gets the employee who has the shift now.</summary>
    public Guid? CurrentEmployeeId { get; init; }

    /// <summary>Gets the employee who would take it.</summary>
    public Guid NewEmployeeId { get; init; }

    /// <summary>Gets the shift in the hands of the current employee.</summary>
    public RosterSwapSnapshotDto Current { get; init; } = new();

    /// <summary>Gets the shift in the hands of the new employee.</summary>
    public RosterSwapSnapshotDto After { get; init; } = new();

    /// <summary>Gets a value indicating whether the new employee would break a blocking rule.</summary>
    public bool HasBlocking { get; init; }
}
