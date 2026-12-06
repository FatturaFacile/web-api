// <copyright file="PurchaseOrderResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The purchase order an invoice was tied to and how.
/// </summary>
/// <param name="Order">The order, or <see langword="null"/> when none could be found.</param>
/// <param name="Source">How it was found: "explicit", "linked", "xml", "ebill", "ocr", "fallback" or "none".</param>
/// <param name="Value">The order number.</param>
public sealed record PurchaseOrderResolution(PurchaseOrder? Order, string Source, string? Value)
{
    /// <summary>
    /// The source of an invoice with no purchase order.
    /// </summary>
    public const string NoSource = "none";

    /// <summary>
    /// Gets the resolution of an invoice that no purchase order could be found for.
    /// </summary>
    public static PurchaseOrderResolution None { get; } = new(Order: null, NoSource, Value: null);

    /// <summary>
    /// Builds the resolution of an order that was found.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="source">How it was found.</param>
    /// <param name="value">The reference that matched; the number of the order when omitted.</param>
    /// <returns>The resolution.</returns>
    public static PurchaseOrderResolution Found(PurchaseOrder order, string source, string? value = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        return new PurchaseOrderResolution(order, source, value ?? order.PoNumber ?? order.OrderNumber);
    }
}
