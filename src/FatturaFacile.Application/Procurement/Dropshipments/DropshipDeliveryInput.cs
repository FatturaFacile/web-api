// <copyright file="DropshipDeliveryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The delivery notice of the supplier of a dropshipment.
/// </summary>
public sealed record DropshipDeliveryInput
{
    /// <summary>
    /// Gets the moment of the delivery; now when empty.
    /// </summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>
    /// Gets the reference of the proof of delivery.
    /// </summary>
    public string? DeliveryProofReference { get; init; }

    /// <summary>
    /// Gets the reference of the shipment of the supplier.
    /// </summary>
    public string? SupplierShipmentReference { get; init; }

    /// <summary>
    /// Gets the delivered lines; the open quantity of every line when empty.
    /// </summary>
    public IReadOnlyList<DropshipDeliveryLineInput>? Lines { get; init; }
}
