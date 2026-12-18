// <copyright file="RpTargetColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the utilization targets.</summary>
public static class RpTargetColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpUtilizationTarget> Map { get; } = new GridColumnMap<RpUtilizationTarget>()
        .Add("department_id", x => x.DepartmentId)
        .Add("cost_center_id", x => x.CostCenterId)
        .Add("target_percent", x => x.TargetPercent)
        .Add("created_at", x => x.CreatedAt);
}
