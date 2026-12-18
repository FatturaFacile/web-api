// <copyright file="RpSnapshotColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the capacity snapshots.</summary>
public static class RpSnapshotColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpCapacitySnapshot> Map { get; } = new GridColumnMap<RpCapacitySnapshot>()
        .Add("employee_id", x => x.EmployeeId)
        .Add("week_start_date", x => x.WeekStartDate)
        .Add("net_available_hours", x => x.NetAvailableHours)
        .Add("utilization_rate_percent", x => x.UtilizationRatePercent)
        .Add("department_id", x => x.DepartmentId)
        .Add("cost_center_id", x => x.CostCenterId);
}
