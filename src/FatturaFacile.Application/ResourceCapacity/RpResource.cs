// <copyright file="RpResource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>What the planner needs to know about an employee with an active contract.</summary>
public sealed record RpResource
{
    /// <summary>Gets the employee.</summary>
    public required Guid EmployeeId { get; init; }

    /// <summary>Gets the full name.</summary>
    public required string FullName { get; init; }

    /// <summary>Gets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; init; }

    /// <summary>Gets the weekdays worked (ISO, 1 is Monday).</summary>
    public IReadOnlyList<int> WorkWeekdays { get; init; } = [];

    /// <summary>Gets the full time equivalent ratio.</summary>
    public decimal FteRatio { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public decimal HourlyCost { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the department name.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the cost center name.</summary>
    public string? CostCenterName { get; init; }

    /// <summary>Gets the working location.</summary>
    public required RpWorkLocation Location { get; init; }
}
