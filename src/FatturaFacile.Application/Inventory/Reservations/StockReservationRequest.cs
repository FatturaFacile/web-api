// <copyright file="StockReservationRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// What a reservation asks for: the quantity of an item, optionally from one lot or one bin, held for a document.
/// </summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="ReservedForType">The table of the document the stock is held for.</param>
/// <param name="ReservedForId">The document.</param>
public sealed record StockReservationRequest(decimal Quantity, string ReservedForType, Guid ReservedForId)
{
    /// <summary>
    /// Gets the lot to take, or <see langword="null"/> for any lot.
    /// </summary>
    public Guid? LotId { get; init; }

    /// <summary>
    /// Gets the bin to take the stock from, or <see langword="null"/> for any bin.
    /// </summary>
    public Guid? BinId { get; init; }

    /// <summary>
    /// Gets the moment the reservation lapses, or <see langword="null"/> for none.
    /// </summary>
    public DateTime? ExpiresAt { get; init; }
}
