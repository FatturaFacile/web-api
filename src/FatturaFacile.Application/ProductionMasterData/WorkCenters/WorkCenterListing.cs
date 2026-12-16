// <copyright file="WorkCenterListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>The grid columns.</summary>
public static class WorkCenterListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ManufacturingWorkCenter> Columns { get; } = new GridColumnMap<ManufacturingWorkCenter>()
        .Add("id", x => x.Id)
        .Add("work_center_code", x => x.WorkCenterCode)
        .Add("name", x => x.Name)
        .Add("department_code", x => x.DepartmentCode)
        .Add("status", x => x.Status)
        .Add("capacity_hours_per_day", x => x.CapacityHoursPerDay)
        .Add("created_at", x => x.CreatedAt);
}
