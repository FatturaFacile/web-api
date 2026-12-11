// <copyright file="ExecutePutawayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Movements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Puts stock away (the legacy "PutawayController::putAway"): moves it from a receiving or staging bin to its storage bin.
/// </summary>
public sealed record ExecutePutawayCommand : ICommand<StockMovementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the bin the stock is taken from.
    /// </summary>
    public Optional<Guid?> SourceBinId { get; init; }

    /// <summary>
    /// Gets the bin the stock goes to; the best suggestion when missing.
    /// </summary>
    public Optional<Guid?> DestinationBinId { get; init; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the lot.
    /// </summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the warehouse, which a putaway does not take (the source bin tells it).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the temperature control, which a putaway does not take.
    /// </summary>
    public Optional<string?> TemperatureControl { get; init; }

    /// <summary>
    /// Gets the packaging unit, which a putaway does not take.
    /// </summary>
    public Optional<string?> PackagingUnit { get; init; }

    /// <summary>
    /// Gets the ABC class, which a putaway does not take.
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the most suggestions, which a putaway does not use.
    /// </summary>
    public Optional<int?> Limit { get; init; }
}
