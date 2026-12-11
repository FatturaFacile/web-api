// <copyright file="GetStockBalanceAsOfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Gets what the bins of a warehouse held at a past moment (the legacy "StockQuantController::asOf").
/// </summary>
public sealed record GetStockBalanceAsOfQuery : IQuery<IReadOnlyList<StockBalanceAsOfDto>>
{
    /// <summary>
    /// Gets the warehouse (required).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the moment (required, not in the future).
    /// </summary>
    public Optional<DateTime?> At { get; init; }

    /// <summary>
    /// Gets the item to keep, if any.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }
}
