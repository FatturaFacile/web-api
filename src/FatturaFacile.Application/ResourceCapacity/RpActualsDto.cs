// <copyright file="RpActualsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The hours booked on an allocation against the hours the timesheets recorded on its project and node inside its dates.</summary>
public sealed record RpActualsDto
{
    /// <summary>Gets the allocation.</summary>
    public Guid AllocationId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the work breakdown node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the booking type.</summary>
    public string BookingType { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the hours worked.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the billable hours worked.</summary>
    public decimal ActualBillableHours { get; init; }

    /// <summary>Gets the approved hours worked.</summary>
    public decimal ActualApprovedHours { get; init; }

    /// <summary>Gets the hours worked minus the planned hours.</summary>
    public decimal VarianceHours { get; init; }

    /// <summary>Gets the planned hours still to work.</summary>
    public decimal RemainingHours { get; init; }

    /// <summary>Gets the share of the planned hours worked, in percent.</summary>
    public decimal ConsumedPercent { get; init; }

    /// <summary>Gets the hours that should have been worked by today at the planned pace.</summary>
    public decimal ExpectedHoursToDate { get; init; }

    /// <summary>Gets a value indicating whether fewer hours were worked than expected by today.</summary>
    public bool BehindSchedule { get; init; }

    /// <summary>Gets a value indicating whether more hours were worked than planned.</summary>
    public bool OverBudget { get; init; }

    /// <summary>Gets the day the figures refer to.</summary>
    public DateOnly AsOf { get; init; }
}
