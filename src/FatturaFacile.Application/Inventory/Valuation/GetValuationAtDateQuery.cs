// <copyright file="GetValuationAtDateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Gets the stock valuation at the end of a day (the legacy "StockValuationController::atDate").
/// </summary>
public sealed record GetValuationAtDateQuery : IQuery<ValuationReportDto>
{
    /// <summary>
    /// Gets the day, today or in the past.
    /// </summary>
    public Optional<DateTime?> Date { get; init; }

    /// <summary>
    /// Gets the warehouse to limit the report to.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the method that values every item instead of its own ("fifo", "moving_average" or "standard_cost").
    /// </summary>
    public Optional<string?> ValuationMethod { get; init; }
}
