// <copyright file="OrderConfirmationLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a supplier confirmation request (Laravel "StorePurchaseOrderConfirmationRequest").
/// </summary>
public sealed record OrderConfirmationLineInput
{
    /// <summary>
    /// Gets the confirmed order line.
    /// </summary>
    public Guid? PurchaseOrderLineId { get; init; }

    /// <summary>
    /// Gets the confirmed quantity (the ordered quantity when empty).
    /// </summary>
    public decimal? ConfirmedQuantity { get; init; }

    /// <summary>
    /// Gets the confirmed unit price (the ordered price when empty).
    /// </summary>
    public decimal? ConfirmedUnitPrice { get; init; }

    /// <summary>
    /// Gets the confirmed delivery day, written in any common date format.
    /// </summary>
    public string? ConfirmedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the reason of the variance (at most 255 characters).
    /// </summary>
    public string? VarianceReason { get; init; }
}
