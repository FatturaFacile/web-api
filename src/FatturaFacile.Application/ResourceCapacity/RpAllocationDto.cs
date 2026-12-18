// <copyright file="RpAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A booking of an employee, with the names of what it points at.</summary>
public sealed record RpAllocationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the work breakdown node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the work breakdown node title.</summary>
    public string? WbsNodeTitle { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee name.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the role.</summary>
    public Guid? RoleId { get; init; }

    /// <summary>Gets the booking type, SoftTentative or HardCommitted.</summary>
    public string BookingType { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the hours booked on every working day.</summary>
    public decimal AllocatedHoursPerDay { get; init; }

    /// <summary>Gets the hours booked over the period.</summary>
    public decimal TotalAllocatedHours { get; init; }

    /// <summary>Gets a value indicating whether the hours are billable.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets the opportunity.</summary>
    public Guid? CrmOpportunityId { get; init; }

    /// <summary>Gets the opportunity name; the opportunities of the CRM are not migrated yet, so it is always null.</summary>
    public string? CrmOpportunityName { get; init; }

    /// <summary>Gets a value indicating whether a week of the booking is overloaded.</summary>
    public bool IsOverloaded { get; init; }

    /// <summary>Gets the highest weekly load, in percent.</summary>
    public decimal PeakLoadPercent { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
