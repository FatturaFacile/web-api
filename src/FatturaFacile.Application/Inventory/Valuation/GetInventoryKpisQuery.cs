// <copyright file="GetInventoryKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Computes the inventory KPIs of a period (the legacy "StockValuationController::kpis").
/// </summary>
public sealed record GetInventoryKpisQuery : IQuery<InventoryKpisDto>
{
    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public Optional<DateTime?> From { get; init; }

    /// <summary>
    /// Gets the last day of the period (today or in the past, not before the first day).
    /// </summary>
    public Optional<DateTime?> To { get; init; }

    /// <summary>
    /// Gets the warehouse to limit the KPIs to.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the number of days without consumption that makes stock dead (1 to 3650).
    /// </summary>
    public Optional<int?> DeadStockDays { get; init; }
}
