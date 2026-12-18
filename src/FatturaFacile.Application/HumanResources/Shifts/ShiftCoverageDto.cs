// <copyright file="ShiftCoverageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The staffing of a day against a need.</summary>
public sealed record ShiftCoverageDto
{
    /// <summary>Gets the day.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid DepartmentId { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Guid ShiftTypeId { get; init; }

    /// <summary>Gets the people needed.</summary>
    public int Required { get; init; }

    /// <summary>Gets the people planned.</summary>
    public int Assigned { get; init; }

    /// <summary>Gets the people missing.</summary>
    public int Gap { get; init; }
}
