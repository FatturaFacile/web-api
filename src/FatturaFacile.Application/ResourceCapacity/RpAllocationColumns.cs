// <copyright file="RpAllocationColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the allocations.</summary>
public static class RpAllocationColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpResourceAllocation> Map { get; } = new GridColumnMap<RpResourceAllocation>()
        .Add("employee_id", x => x.EmployeeId)
        .Add("project_id", x => x.ProjectId)
        .Add("booking_type", x => x.BookingType)
        .Add("start_date", x => x.StartDate)
        .Add("end_date", x => x.EndDate)
        .Add("allocated_hours_per_day", x => x.AllocatedHoursPerDay)
        .Add("is_billable", x => x.IsBillable)
        .Add("is_overloaded", x => x.IsOverloaded)
        .Add("created_at", x => x.CreatedAt);
}
