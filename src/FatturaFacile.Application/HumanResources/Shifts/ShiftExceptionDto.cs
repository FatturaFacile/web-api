// <copyright file="ShiftExceptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A day that departs from the sequences.</summary>
public sealed record ShiftExceptionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly ExceptionDate { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the shift type of the day; null leaves it free.</summary>
    public Guid? ShiftTypeId { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
