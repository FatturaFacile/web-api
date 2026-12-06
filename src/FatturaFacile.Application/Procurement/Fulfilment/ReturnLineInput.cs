// <copyright file="ReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a purchase return request (Laravel "ProcessPurchaseReturnRequest").
/// </summary>
public sealed record ReturnLineInput
{
    /// <summary>
    /// Gets the order line (required when no receipt line is named).
    /// </summary>
    public Guid? PurchaseOrderLineId { get; init; }

    /// <summary>
    /// Gets the receipt line the goods are taken from (the latest receipt of the order line when empty).
    /// </summary>
    public Guid? PurchaseReceiptLineId { get; init; }

    /// <summary>
    /// Gets the quantity sent back (greater than zero, at most four decimals).
    /// </summary>
    public decimal? QuantityReturned { get; init; }

    /// <summary>
    /// Gets the unit price, which is validated and ignored (the order price applies).
    /// </summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// Gets the reason of the return of the line (at most 255 characters).
    /// </summary>
    public string? Reason { get; init; }
}
