// <copyright file="AbsencePlanEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A day of absence of an employee.</summary>
public sealed record AbsencePlanEntryDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the day.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the leave category or shift type code.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the absence is paid.</summary>
    public bool IsPaid { get; init; }

    /// <summary>Gets the source (leave or shift).</summary>
    public string Source { get; init; } = string.Empty;
}
