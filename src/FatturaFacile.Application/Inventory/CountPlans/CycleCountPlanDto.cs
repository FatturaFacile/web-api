// <copyright file="CycleCountPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// A cycle count plan (the legacy "CycleCountController::plan" array).
/// </summary>
/// <param name="Id">The plan.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Name">The name.</param>
/// <param name="AbcClass">The ABC class the plan counts, or <see langword="null"/> for every item.</param>
/// <param name="IntervalDays">The days between two runs.</param>
/// <param name="WarehouseZoneId">The zone the plan is limited to.</param>
/// <param name="Cadence">"monthly", "quarterly", "semi_annual", "annual" or "custom".</param>
/// <param name="FreezesStock">Whether the sessions of the plan freeze the counted stock.</param>
/// <param name="IsActive">Whether the plan runs.</param>
/// <param name="LastRunAt">When the plan last ran.</param>
/// <param name="NextRunOn">The day the next run is due ("yyyy-MM-dd").</param>
public sealed record CycleCountPlanDto(
    Guid Id,
    Guid WarehouseId,
    string Name,
    string? AbcClass,
    int IntervalDays,
    Guid? WarehouseZoneId,
    string Cadence,
    bool FreezesStock,
    bool IsActive,
    DateTime? LastRunAt,
    string? NextRunOn)
{
    /// <summary>
    /// Maps a plan.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The DTO.</returns>
    public static CycleCountPlanDto From(CycleCountPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return new CycleCountPlanDto(
            plan.Id,
            plan.WarehouseId,
            plan.Name,
            plan.AbcClass,
            plan.IntervalDays,
            plan.WarehouseZoneId,
            CadenceOf(plan.IntervalDays),
            plan.FreezesStock,
            plan.IsActive,
            plan.LastRunAt,
            plan.NextRunOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Names the cadence of an interval.
    /// </summary>
    /// <param name="days">The interval in days.</param>
    /// <returns>"monthly", "quarterly", "semi_annual" or "annual" for the conventional intervals, "custom" otherwise.</returns>
    public static string CadenceOf(int days) => days switch
    {
        30 => "monthly",
        90 => "quarterly",
        180 => "semi_annual",
        365 => "annual",
        _ => "custom",
    };
}
