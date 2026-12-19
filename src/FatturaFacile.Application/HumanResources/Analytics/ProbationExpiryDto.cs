// <copyright file="ProbationExpiryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>An employee whose probation period is about to end.</summary>
public sealed record ProbationExpiryDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the day the probation period ends.</summary>
    public DateOnly? ProbationEndDate { get; init; }

    /// <summary>Gets the days from today.</summary>
    public int DaysRemaining { get; init; }
}
