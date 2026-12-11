// <copyright file="AddStockLotComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Records that a lot was made from a component lot (the legacy "StockLotController@addComponent").
/// </summary>
/// <param name="Id">The lot that was made.</param>
public sealed record AddStockLotComponentCommand(Guid Id) : ICommand<StockLotLinkDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the component lot that was consumed.
    /// </summary>
    public Optional<Guid?> ComponentLotId { get; init; }

    /// <summary>
    /// Gets the quantity of the component that was consumed.
    /// </summary>
    public Optional<decimal?> QuantityConsumed { get; init; }

    /// <summary>
    /// Gets the production order that consumed it.
    /// </summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
