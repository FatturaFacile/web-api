// <copyright file="RpResourceAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>Hours per day of an employee booked on a project (and work breakdown node) or held for an opportunity.</summary>
public sealed class RpResourceAllocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the work breakdown node (a task of the project).</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the booked employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the role the employee plays.</summary>
    public Guid? RoleId { get; set; }

    /// <summary>Gets or sets the booking type, see <see cref="RpBookingTypes"/>.</summary>
    public string BookingType { get; set; } = RpBookingTypes.SoftTentative;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the hours booked on every working day.</summary>
    public decimal AllocatedHoursPerDay { get; set; }

    /// <summary>Gets or sets the hours booked over the whole period.</summary>
    public decimal TotalAllocatedHours { get; set; }

    /// <summary>Gets or sets a value indicating whether the hours are billable.</summary>
    public bool IsBillable { get; set; } = true;

    /// <summary>Gets or sets the opportunity a tentative booking waits for.</summary>
    public Guid? CrmOpportunityId { get; set; }

    /// <summary>Gets or sets a value indicating whether a week of the booking is overloaded.</summary>
    public bool IsOverloaded { get; set; }

    /// <summary>Gets or sets the highest weekly load, in percent.</summary>
    public decimal PeakLoadPercent { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the moment a tentative booking was committed.</summary>
    public DateTime? ConvertedToHardAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
