// <copyright file="GoodsReceiptTrackingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// The lot, serial number and expiry of a part of a received line, as a request sends them.
/// </summary>
public sealed record GoodsReceiptTrackingInput
{
    /// <summary>Gets the lot number (at most 80 characters).</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the serial number (at most 120 characters).</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the expiration date.</summary>
    public Optional<DateOnly?> ExpirationDate { get; init; }

    /// <summary>Gets the manufacturing date.</summary>
    public Optional<DateOnly?> ManufacturingDate { get; init; }

    /// <summary>Gets the quantity (required, greater than 0, at most 999999999).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the storage location of this part.</summary>
    public Optional<Guid?> StorageLocationId { get; init; }
}
