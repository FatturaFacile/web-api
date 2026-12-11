// <copyright file="CreateReorderRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Creates a reorder rule for an item in a warehouse (the legacy "ReplenishmentController::store").
/// </summary>
public sealed record CreateReorderRuleCommand : ICommand<ReorderRuleDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (required).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the item (required).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the minimum stock level (required).
    /// </summary>
    public Optional<decimal?> MinStockLevel { get; init; }

    /// <summary>
    /// Gets the reorder point (required).
    /// </summary>
    public Optional<decimal?> ReorderPoint { get; init; }

    /// <summary>
    /// Gets the maximum stock level (required).
    /// </summary>
    public Optional<decimal?> MaxStockLevel { get; init; }

    /// <summary>
    /// Gets the economic order quantity (required, above zero).
    /// </summary>
    public Optional<decimal?> EconomicOrderQuantity { get; init; }

    /// <summary>
    /// Gets the lead time in days; 7 when missing.
    /// </summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>
    /// Gets the preferred supplier.
    /// </summary>
    public Optional<Guid?> PreferredSupplierId { get; init; }

    /// <summary>
    /// Gets a value indicating whether a requisition is triggered automatically; true when missing.
    /// </summary>
    public Optional<bool?> AutoTriggerRequisition { get; init; }
}
