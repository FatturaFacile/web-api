// <copyright file="CreateInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Opens a physical count of a warehouse (optionally of one zone or some bins) with one line per stock quant it covers, holding its
/// system quantity. With "freezes_stock" it is a physical inventory freeze of the counted area.
/// </summary>
public sealed record CreateInventoryCountCommand : ICommand<InventoryCountSessionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the kind of count: "full_physical", "cycle_count_abc", "spot_check" or "zone_sweep" (required).
    /// </summary>
    public Optional<string?> CountType { get; init; }

    /// <summary>
    /// Gets the day of the count (required).
    /// </summary>
    public Optional<DateTime?> ScheduledDate { get; init; }

    /// <summary>
    /// Gets the zone to limit the count to.
    /// </summary>
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the counted area is frozen.
    /// </summary>
    public Optional<bool?> FreezesStock { get; init; }

    /// <summary>
    /// Gets the bins to limit the count to (at most 5000, each one of the tenant).
    /// </summary>
    public Optional<IReadOnlyList<string>?> BinIds { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sheet hides the system quantities (default: the policy of the tenant).
    /// </summary>
    public Optional<bool?> IsBlind { get; init; }

    /// <summary>
    /// Gets the user the count is assigned to.
    /// </summary>
    public Optional<Guid?> AssignedTo { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the moment the stock is valued at, for a retroactive count (not in the future).
    /// </summary>
    public Optional<DateTime?> EffectiveAt { get; init; }

    /// <summary>
    /// Gets the items to count (every item in scope when absent). Not part of the request body: a cycle count plan sets it.
    /// </summary>
    public Optional<IReadOnlyList<Guid>?> StockItemIds { get; init; }

    /// <summary>
    /// Gets the cycle count plan the session belongs to. Not part of the request body: a cycle count plan sets it.
    /// </summary>
    public Optional<Guid?> CycleCountPlanId { get; init; }
}
