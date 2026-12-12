// <copyright file="CrossDockLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// A line of a cross-dock order.
/// </summary>
public sealed record CrossDockLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order.</summary>
    public Guid CrossDockOrderId { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; init; }

    /// <summary>Gets the quantity expected.</summary>
    public decimal InboundQuantity { get; init; }

    /// <summary>Gets the quantity that arrived.</summary>
    public decimal ReceivedQuantity { get; init; }

    /// <summary>Gets the quantity matched to the outbound side.</summary>
    public decimal OutboundQuantity { get; init; }

    /// <summary>Gets the item summary.</summary>
    public CrossDockStockItemDto? StockItem { get; init; }
}
