// <copyright file="CaptureValuationSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Stores, or refreshes, today's valuation of an item in a warehouse (the legacy "StockValuationController::captureSnapshot").
/// </summary>
public sealed record CaptureValuationSnapshotCommand : ICommand<StockValuationSnapshotDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the item.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the method; when omitted the method of the item applies.
    /// </summary>
    public Optional<string?> ValuationMethod { get; init; }
}
