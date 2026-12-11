// <copyright file="SuggestPutawayQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Asks where incoming stock should be stored (the legacy "PutawayController::suggest"); nothing moves.
/// </summary>
public sealed record SuggestPutawayQuery : IQuery<IReadOnlyList<PutawaySuggestionDto>>
{
    /// <summary>
    /// The number of suggestions returned when the request names none.
    /// </summary>
    public const int DefaultLimit = 5;

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the lot of the stock.
    /// </summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>
    /// Gets the quantity to store.
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the most suggestions to return.
    /// </summary>
    public Optional<int?> Limit { get; init; }

    /// <summary>
    /// Gets the temperature control the stock needs.
    /// </summary>
    public Optional<string?> TemperatureControl { get; init; }

    /// <summary>
    /// Gets the packaging unit of the stock.
    /// </summary>
    public Optional<string?> PackagingUnit { get; init; }

    /// <summary>
    /// Gets the ABC class of the stock.
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the source bin, which a suggestion does not take.
    /// </summary>
    public Optional<Guid?> SourceBinId { get; init; }

    /// <summary>
    /// Gets the destination bin, which a suggestion does not take.
    /// </summary>
    public Optional<Guid?> DestinationBinId { get; init; }
}
