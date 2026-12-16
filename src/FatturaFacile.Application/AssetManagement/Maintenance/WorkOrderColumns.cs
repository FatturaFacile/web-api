// <copyright file="WorkOrderColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The grid columns of the work orders.</summary>
public static class WorkOrderColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<MaintenanceWorkOrder> Map { get; } = new GridColumnMap<MaintenanceWorkOrder>()
        .Add("id", o => o.Id)
        .Add("work_order_number", o => o.WorkOrderNumber)
        .Add("maintenance_type", o => o.MaintenanceType)
        .Add("priority", o => o.Priority)
        .Add("status", o => o.Status)
        .Add("scheduled_date", o => o.ScheduledDate)
        .Add("completed_at", o => o.CompletedAt)
        .Add("total_cost", o => o.TotalCost)
        .Add("downtime_hours", o => o.DowntimeHours);
}
