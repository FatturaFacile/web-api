// <copyright file="CycleCountPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A cycle count plan (the legacy "cycle_count_plans"): counts the items of an ABC class (or all items) of a warehouse every
/// interval, optionally freezing the counted stock.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="name">The name.</param>
/// <param name="intervalDays">The days between two runs.</param>
public sealed class CycleCountPlan(Guid warehouseId, string name, int intervalDays) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// The longest interval, in days.
    /// </summary>
    public const int MaxIntervalDays = 3660;

    /// <summary>
    /// The ABC classes a plan can be limited to.
    /// </summary>
    public static readonly IReadOnlyList<string> AbcClasses = ["A", "B", "C"];

    private CycleCountPlan()
        : this(Guid.Empty, string.Empty, intervalDays: 1)
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; private set; } = warehouseId;

    /// <summary>
    /// Gets the zone the plan is limited to.
    /// </summary>
    public Guid? WarehouseZoneId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Gets the ABC class the plan counts, or <see langword="null"/> for every item.
    /// </summary>
    public string? AbcClass { get; private set; }

    /// <summary>
    /// Gets the days between two runs.
    /// </summary>
    public int IntervalDays { get; private set; } = intervalDays;

    /// <summary>
    /// Gets a value indicating whether the sessions of the plan freeze the counted stock.
    /// </summary>
    public bool FreezesStock { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the plan runs.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets when the plan last ran.
    /// </summary>
    public DateTime? LastRunAt { get; private set; }

    /// <summary>
    /// Gets the day the next run is due.
    /// </summary>
    public DateOnly? NextRunOn { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the warehouse, the name and the interval of the plan.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="newName">The name.</param>
    /// <param name="newIntervalDays">The days between two runs.</param>
    public void Revise(Guid warehouseId, string newName, int newIntervalDays)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);
        WarehouseId = warehouseId;
        Name = newName;
        IntervalDays = newIntervalDays;
    }

    /// <summary>
    /// Sets the scope and behaviour of the plan.
    /// </summary>
    /// <param name="zoneId">The zone to limit the plan to.</param>
    /// <param name="abcClass">The ABC class to count.</param>
    /// <param name="freezesStock">Whether its sessions freeze the stock.</param>
    /// <param name="isActive">Whether the plan runs.</param>
    /// <param name="nextRunOn">The day the first run is due.</param>
    public void Configure(Guid? zoneId, string? abcClass, bool freezesStock, bool isActive, DateOnly? nextRunOn)
    {
        WarehouseZoneId = zoneId;
        AbcClass = abcClass;
        FreezesStock = freezesStock;
        IsActive = isActive;
        NextRunOn = nextRunOn;
    }

    /// <summary>
    /// Records that the plan ran and when the next run is due.
    /// </summary>
    /// <param name="at">When the plan ran.</param>
    /// <param name="nextRunOn">The day the next run is due.</param>
    public void RecordRun(DateTime at, DateOnly nextRunOn)
    {
        LastRunAt = at;
        NextRunOn = nextRunOn;
    }
}
