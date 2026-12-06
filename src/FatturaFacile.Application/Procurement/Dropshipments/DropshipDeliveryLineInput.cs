// <copyright file="DropshipDeliveryLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// A line of a delivery notice: the quantity the supplier delivered of an order line.
/// </summary>
public sealed record DropshipDeliveryLineInput
{
    /// <summary>
    /// Gets the order line.
    /// </summary>
    public Guid? PurchaseOrderLineId { get; init; }

    /// <summary>
    /// Gets the delivered quantity.
    /// </summary>
    public decimal? QuantityDelivered { get; init; }
}
