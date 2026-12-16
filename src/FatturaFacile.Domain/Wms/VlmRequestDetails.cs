// <copyright file="VlmRequestDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The goods and the origin of a request to a lift.
/// </summary>
public sealed record VlmRequestDetails
{
    /// <summary>Gets the position inside the tray.</summary>
    public string? PositionCode { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid? StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the pick task the request serves.</summary>
    public Guid? PickingTaskId { get; init; }

    /// <summary>Gets the pick stop the request serves.</summary>
    public Guid? PickingTaskLineId { get; init; }

    /// <summary>Gets what the gateway needs to know about the goods (SKU, lot), a JSON object.</summary>
    public string? PayloadJson { get; init; }

    /// <summary>Gets the user who made the request.</summary>
    public Guid? RequestedBy { get; init; }
}
