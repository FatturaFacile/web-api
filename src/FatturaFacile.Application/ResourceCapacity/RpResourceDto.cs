// <copyright file="RpResourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>An employee with an active contract, as offered to the planner.</summary>
public sealed record RpResourceDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the department name.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the cost center name.</summary>
    public string? CostCenterName { get; init; }

    /// <summary>Gets the contractual weekly hours.</summary>
    public decimal WeeklyContractHours { get; init; }

    /// <summary>Gets the full time equivalent ratio.</summary>
    public decimal FteRatio { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public decimal HourlyCost { get; init; }

    /// <summary>Gets the working country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the canton or province.</summary>
    public string? Region { get; init; }
}
