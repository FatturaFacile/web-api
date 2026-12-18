// <copyright file="RpUtilizationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A line of the billable utilization report: committed and forecast billable share against the target.</summary>
public sealed record RpUtilizationLineDto
{
    /// <summary>Gets the employee, department or cost center of the line; null for the total and for the unassigned line.</summary>
    public Guid? KeyId { get; init; }

    /// <summary>Gets the name of the line.</summary>
    public string KeyName { get; init; } = string.Empty;

    /// <summary>Gets the net available hours.</summary>
    public decimal NetAvailableHours { get; init; }

    /// <summary>Gets the billable hours of committed bookings.</summary>
    public decimal BillableCommittedHours { get; init; }

    /// <summary>Gets the billable hours, tentative ones included.</summary>
    public decimal BillableBookedHours { get; init; }

    /// <summary>Gets the non billable hours.</summary>
    public decimal InternalBookedHours { get; init; }

    /// <summary>Gets the hours of tentative bookings.</summary>
    public decimal TentativeBookedHours { get; init; }

    /// <summary>Gets the committed billable share of the net hours, in percent.</summary>
    public decimal ActualBillablePercent { get; init; }

    /// <summary>Gets the committed and tentative billable share of the net hours, in percent.</summary>
    public decimal ForecastBillablePercent { get; init; }

    /// <summary>Gets the target, in percent.</summary>
    public decimal TargetPercent { get; init; }

    /// <summary>Gets the actual share minus the target.</summary>
    public decimal GapPercent { get; init; }

    /// <summary>Gets the status: on_target, below_target or above_target.</summary>
    public string Status { get; init; } = string.Empty;
}
