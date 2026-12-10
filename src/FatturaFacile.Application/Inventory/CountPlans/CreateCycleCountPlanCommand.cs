// <copyright file="CreateCycleCountPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Creates a cycle count plan (owner or admin): it counts the items of an ABC class (or all items) of a warehouse every interval. The
/// first run is due at once unless "next_run_on" is given.
/// </summary>
public sealed record CreateCycleCountPlanCommand : ICommand<CycleCountPlanDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the zone to limit the plan to.
    /// </summary>
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <summary>
    /// Gets the name (required, at most 150 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the ABC class to count: "A", "B" or "C".
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the days between two runs (required, 1 to 3660).
    /// </summary>
    public Optional<int?> IntervalDays { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sessions of the plan freeze the counted stock.
    /// </summary>
    public Optional<bool?> FreezesStock { get; init; }

    /// <summary>
    /// Gets a value indicating whether the plan runs (default: yes).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the day the first run is due (default: today).
    /// </summary>
    public Optional<DateOnly?> NextRunOn { get; init; }
}
