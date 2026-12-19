// <copyright file="OffboardingEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The few fields of an employee shown beside an offboarding record.</summary>
public sealed record OffboardingEmployeeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the day the employment ends.</summary>
    public DateOnly? TerminationDate { get; init; }
}
