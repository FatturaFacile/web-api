// <copyright file="AllocationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>The columns of the rules and of the runs the grid can sort, filter and group by.</summary>
public static class AllocationListing
{
    /// <summary>Gets the columns of the rules.</summary>
    public static GridColumnMap<CostAllocationRule> Rules { get; } = new GridColumnMap<CostAllocationRule>()
        .Add("id", r => r.Id)
        .Add("name", r => r.Name)
        .Add("source_cost_center_id", r => r.SourceCostCenterId)
        .Add("driver_type", r => r.DriverType)
        .Add("step_order", r => r.StepOrder)
        .Add("is_active", r => r.IsActive);

    /// <summary>Gets the columns of the runs.</summary>
    public static GridColumnMap<CostAllocationRun> Runs { get; } = new GridColumnMap<CostAllocationRun>()
        .Add("id", r => r.Id)
        .Add("fiscal_year", r => r.FiscalYear)
        .Add("fiscal_month", r => r.FiscalMonth)
        .Add("status", r => r.Status)
        .Add("total_allocated_amount", r => r.TotalAllocatedAmount)
        .Add("executed_at", r => r.ExecutedAt);
}
