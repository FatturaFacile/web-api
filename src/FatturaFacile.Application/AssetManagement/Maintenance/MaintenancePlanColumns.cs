// <copyright file="MaintenancePlanColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The grid columns of the maintenance plans.</summary>
public static class MaintenancePlanColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<MaintenancePlan> Map { get; } = new GridColumnMap<MaintenancePlan>()
        .Add("id", p => p.Id)
        .Add("plan_code", p => p.PlanCode)
        .Add("name", p => p.Name)
        .Add("maintenance_type", p => p.MaintenanceType)
        .Add("trigger_type", p => p.TriggerType)
        .Add("frequency_days", p => p.FrequencyDays)
        .Add("next_due_date", p => p.NextDueDate)
        .Add("last_executed_date", p => p.LastExecutedDate)
        .Add("is_active", p => p.IsActive)
        .Add("activity", p => p.IsActive ? "active" : "inactive");
}
