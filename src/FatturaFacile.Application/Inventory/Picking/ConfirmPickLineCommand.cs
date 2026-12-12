// <copyright file="ConfirmPickLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Confirms a stop of a pick list with the quantity really picked.
/// </summary>
/// <param name="PickListId">The pick list.</param>
/// <param name="LineId">The stop to confirm.</param>
public sealed record ConfirmPickLineCommand(Guid PickListId, Guid LineId) : ICommand<StockPickLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the quantity picked.
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the bin the goods are taken to; they leave stock when empty.
    /// </summary>
    public Optional<Guid?> DestinationBinId { get; init; }

    /// <summary>
    /// Gets the sales channel of the sale, which selects the shelf-life rule of the channel.
    /// </summary>
    public Optional<string?> SalesChannel { get; init; }

    /// <summary>
    /// Gets the exception a manager authorises to a shelf-life or FEFO rule, if the body carried one.
    /// </summary>
    public ShelfLifeOverrideRequest? Override { get; init; }

    /// <summary>
    /// Gets the address of the caller, written to the override log.
    /// </summary>
    public string? IpAddress { get; init; }
}
