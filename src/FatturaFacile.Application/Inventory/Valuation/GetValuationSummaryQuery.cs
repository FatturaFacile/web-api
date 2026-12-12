// <copyright file="GetValuationSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Values the stock on hand now (the legacy "StockValuationController::summary").
/// </summary>
public sealed record GetValuationSummaryQuery : IQuery<ValuationSummaryDto>
{
    /// <summary>
    /// Gets the warehouse to limit the summary to.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the method that values every item instead of its own (any accepted spelling).
    /// </summary>
    public Optional<string?> ValuationMethod { get; init; }
}
