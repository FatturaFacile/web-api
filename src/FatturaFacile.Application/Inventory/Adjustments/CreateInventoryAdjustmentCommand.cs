// <copyright file="CreateInventoryAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Creates a stock adjustment. An adjustment worth more than the approval threshold waits for a manager; the others are
/// approved and posted at once.
/// </summary>
public sealed record CreateInventoryAdjustmentCommand : ICommand<InventoryAdjustmentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the reason: "cycle_count_variance", "damage_loss", "obsolete_write_off", "found_stock" or "scrap" (required).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines (required, at least one).
    /// </summary>
    public Optional<IReadOnlyList<AdjustmentLineInput>?> Lines { get; init; }
}
