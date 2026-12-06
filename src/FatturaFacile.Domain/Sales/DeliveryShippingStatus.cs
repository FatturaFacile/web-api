// <copyright file="DeliveryShippingStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The values of "delivery_notes.shipping_status": where the goods of a delivery note are.
/// </summary>
public static class DeliveryShippingStatus
{
    /// <summary>
    /// The goods did not leave yet.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The goods left with the note.
    /// </summary>
    public const string Dispatched = "dispatched";

    /// <summary>
    /// The customer received the goods.
    /// </summary>
    public const string Delivered = "delivered";
}
