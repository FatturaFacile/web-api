// <copyright file="ReceiptLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a goods receipt request (Laravel "ProcessGoodsReceiptRequest").
/// </summary>
public sealed record ReceiptLineInput
{
    /// <summary>
    /// Gets the order line the goods were received for.
    /// </summary>
    public Guid? PurchaseOrderLineId { get; init; }

    /// <summary>
    /// Gets the quantity that arrived (greater than zero, at most four decimals).
    /// </summary>
    public decimal? QuantityReceived { get; init; }

    /// <summary>
    /// Gets the quantity accepted (the received less the rejected quantity when empty).
    /// </summary>
    public decimal? QuantityAccepted { get; init; }

    /// <summary>
    /// Gets the quantity rejected (zero when empty).
    /// </summary>
    public decimal? QuantityRejected { get; init; }

    /// <summary>
    /// Gets the serial numbers (at most 100 characters each, distinct).
    /// </summary>
    public IReadOnlyList<string>? SerialNumbers { get; init; }

    /// <summary>
    /// Gets the bin of the warehouse the goods go to.
    /// </summary>
    public Guid? WarehouseBinId { get; init; }

    /// <summary>
    /// Gets the lot number (at most 100 characters).
    /// </summary>
    public string? LotNumber { get; init; }

    /// <summary>
    /// Gets a single serial number, used when no list is given (at most 100 characters).
    /// </summary>
    public string? SerialNumber { get; init; }

    /// <summary>
    /// Gets the warehouse location.
    /// </summary>
    public Guid? WarehouseLocationId { get; init; }

    /// <summary>
    /// Gets the reason the goods were rejected (at most 500 characters).
    /// </summary>
    public string? RejectionReason { get; init; }
}
