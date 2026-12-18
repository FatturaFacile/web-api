// <copyright file="RpSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The capacity and the bookings of an employee in one week.</summary>
public sealed record RpSnapshotDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the Monday of the week.</summary>
    public DateOnly WeekStartDate { get; init; }

    /// <summary>Gets the contractual hours.</summary>
    public decimal ContractualHours { get; init; }

    /// <summary>Gets the hours lost to holidays and leave.</summary>
    public decimal LeaveAndHolidayHours { get; init; }

    /// <summary>Gets the net available hours.</summary>
    public decimal NetAvailableHours { get; init; }

    /// <summary>Gets the billable hours, tentative ones included.</summary>
    public decimal BillableBookedHours { get; init; }

    /// <summary>Gets the billable hours of committed bookings.</summary>
    public decimal BillableCommittedHours { get; init; }

    /// <summary>Gets the non billable hours.</summary>
    public decimal InternalBookedHours { get; init; }

    /// <summary>Gets the hours of tentative bookings.</summary>
    public decimal TentativeBookedHours { get; init; }

    /// <summary>Gets the booked share of the net hours, in percent.</summary>
    public decimal UtilizationRatePercent { get; init; }

    /// <summary>Gets the department of the employee that week.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the cost center of the employee that week.</summary>
    public Guid? CostCenterId { get; init; }
}
