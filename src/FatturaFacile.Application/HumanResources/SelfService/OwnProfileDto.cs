// <copyright file="OwnProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>The organisational data of the own employee record.</summary>
public sealed record OwnProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the work e-mail address.</summary>
    public string WorkEmail { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the position.</summary>
    public Guid? PositionId { get; init; }

    /// <summary>Gets the manager.</summary>
    public Guid? ManagerId { get; init; }

    /// <summary>Gets the employment status.</summary>
    public string EmploymentStatus { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the hiring date.</summary>
    public DateOnly HireDate { get; init; }

    /// <summary>Gets the full-time equivalent ratio.</summary>
    public decimal FteRatio { get; init; }
}
