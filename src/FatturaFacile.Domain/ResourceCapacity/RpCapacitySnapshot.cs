// <copyright file="RpCapacitySnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>The capacity and the bookings of an employee in one week (Monday start).</summary>
public sealed class RpCapacitySnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the Monday of the week.</summary>
    public DateOnly WeekStartDate { get; set; }

    /// <summary>Gets or sets the contractual hours.</summary>
    public decimal ContractualHours { get; set; }

    /// <summary>Gets or sets the hours lost to holidays and leave.</summary>
    public decimal LeaveAndHolidayHours { get; set; }

    /// <summary>Gets or sets the net available hours.</summary>
    public decimal NetAvailableHours { get; set; }

    /// <summary>Gets or sets the billable hours, tentative ones included.</summary>
    public decimal BillableBookedHours { get; set; }

    /// <summary>Gets or sets the billable hours of committed bookings.</summary>
    public decimal BillableCommittedHours { get; set; }

    /// <summary>Gets or sets the non billable hours.</summary>
    public decimal InternalBookedHours { get; set; }

    /// <summary>Gets or sets the hours of tentative bookings.</summary>
    public decimal TentativeBookedHours { get; set; }

    /// <summary>Gets or sets the booked share of the net hours, in percent.</summary>
    public decimal UtilizationRatePercent { get; set; }

    /// <summary>Gets or sets the department of the employee that week.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the cost center of the employee that week.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the moment the snapshot was computed.</summary>
    public DateTime ComputedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
