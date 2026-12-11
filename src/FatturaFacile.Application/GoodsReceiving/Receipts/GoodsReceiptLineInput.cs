// <copyright file="GoodsReceiptLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// A received line as a request sends it.
/// </summary>
public sealed record GoodsReceiptLineInput
{
    /// <summary>Gets the purchase order line (required).</summary>
    public Optional<Guid?> PurchaseOrderLineId { get; init; }

    /// <summary>Gets the received quantity (required, greater than 0, at most 999999999).</summary>
    public Optional<decimal?> ReceivedQuantity { get; init; }

    /// <summary>Gets the rejected quantity (0 to 999999999, not above the received one).</summary>
    public Optional<decimal?> RejectedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the delivery closes the order line.</summary>
    public Optional<bool?> IsFinalDelivery { get; init; }

    /// <summary>Gets the storage location the goods go to.</summary>
    public Optional<Guid?> DestinationLocationId { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lots and serial numbers (at most 5000 entries).</summary>
    public Optional<IReadOnlyList<GoodsReceiptTrackingInput>?> Tracking { get; init; }
}
