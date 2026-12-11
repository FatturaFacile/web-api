// <copyright file="UpdateCycleCountPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Changes a cycle count plan (owner or admin): only the fields that are present change.
/// </summary>
/// <param name="Id">The plan.</param>
public sealed record UpdateCycleCountPlanCommand(Guid Id) : ICommand<CycleCountPlanDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (one of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the zone to limit the plan to (null removes the limit).
    /// </summary>
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <summary>
    /// Gets the name (at most 150 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the ABC class to count: "A", "B" or "C" (null counts every item).
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the days between two runs (1 to 3660).
    /// </summary>
    public Optional<int?> IntervalDays { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sessions of the plan freeze the counted stock.
    /// </summary>
    public Optional<bool?> FreezesStock { get; init; }

    /// <summary>
    /// Gets a value indicating whether the plan runs.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the day the next run is due (null: due at once).
    /// </summary>
    public Optional<DateOnly?> NextRunOn { get; init; }
}
