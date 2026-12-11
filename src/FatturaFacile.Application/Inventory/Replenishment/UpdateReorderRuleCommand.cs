// <copyright file="UpdateReorderRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Changes a reorder rule (the legacy "ReplenishmentController::update"): a field that is not sent stays as it is, and the item of a
/// rule cannot change.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record UpdateReorderRuleCommand(Guid Id) : ICommand<ReorderRuleDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the item, which must not be sent.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the minimum stock level.
    /// </summary>
    public Optional<decimal?> MinStockLevel { get; init; }

    /// <summary>
    /// Gets the reorder point.
    /// </summary>
    public Optional<decimal?> ReorderPoint { get; init; }

    /// <summary>
    /// Gets the maximum stock level.
    /// </summary>
    public Optional<decimal?> MaxStockLevel { get; init; }

    /// <summary>
    /// Gets the economic order quantity.
    /// </summary>
    public Optional<decimal?> EconomicOrderQuantity { get; init; }

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>
    /// Gets the preferred supplier; null clears it.
    /// </summary>
    public Optional<Guid?> PreferredSupplierId { get; init; }

    /// <summary>
    /// Gets a value indicating whether a requisition is triggered automatically.
    /// </summary>
    public Optional<bool?> AutoTriggerRequisition { get; init; }
}
