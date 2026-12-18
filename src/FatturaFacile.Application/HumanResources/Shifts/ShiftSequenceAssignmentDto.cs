// <copyright file="ShiftSequenceAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>An employee following a shift sequence for a period.</summary>
public sealed record ShiftSequenceAssignmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the sequence.</summary>
    public Guid ShiftSequenceId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the days the rotation starts further on.</summary>
    public int OffsetDays { get; init; }
}
