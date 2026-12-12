// <copyright file="Shipment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A parcel booked with a shipping carrier (table "shipments") with its tracking number and label. A shipment that is delivered or
/// cancelled is final: late news from the carrier is stored as tracking events but leaves the shipment as it is.
/// </summary>
/// <param name="shippingCarrierId">The carrier.</param>
/// <param name="shipmentNumber">The number of the shipment.</param>
/// <param name="recipientJson">The recipient as JSON text.</param>
public sealed class Shipment(Guid shippingCarrierId, string shipmentNumber, string recipientJson) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a shipment that was booked.
    /// </summary>
    public const string Booked = "booked";

    /// <summary>
    /// The status of a shipment the carrier picked up.
    /// </summary>
    public const string PickedUp = "picked_up";

    /// <summary>
    /// The status of a shipment on its way.
    /// </summary>
    public const string InTransit = "in_transit";

    /// <summary>
    /// The status of a shipment out for delivery.
    /// </summary>
    public const string OutForDelivery = "out_for_delivery";

    /// <summary>
    /// The status of a delivered shipment.
    /// </summary>
    public const string Delivered = "delivered";

    /// <summary>
    /// The status of a shipment whose delivery failed.
    /// </summary>
    public const string Failed = "failed";

    /// <summary>
    /// The status of a shipment sent back.
    /// </summary>
    public const string Returned = "returned";

    /// <summary>
    /// The status of a cancelled shipment.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The maximum length of a shipment number.
    /// </summary>
    public const int NumberMaxLength = 50;

    /// <summary>
    /// The statuses.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = [Booked, PickedUp, InTransit, OutForDelivery, Delivered, Failed, Returned, Cancelled];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the carrier.
    /// </summary>
    public Guid ShippingCarrierId { get; } = shippingCarrierId;

    /// <summary>
    /// Gets the packing list the parcel comes from, if any.
    /// </summary>
    public Guid? StockPackingListId { get; private set; }

    /// <summary>
    /// Gets the delivery note the parcel goes with, if any.
    /// </summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets the number of the shipment.
    /// </summary>
    public string ShipmentNumber { get; } = shipmentNumber;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Booked;

    /// <summary>
    /// Gets the tracking number the carrier gave, if any.
    /// </summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>
    /// Gets the reference the carrier gave, if any.
    /// </summary>
    public string? CarrierReference { get; private set; }

    /// <summary>
    /// Gets the recipient as JSON text.
    /// </summary>
    public string RecipientJson { get; } = recipientJson;

    /// <summary>
    /// Gets the number of packages.
    /// </summary>
    public int PackagesCount { get; private set; } = 1;

    /// <summary>
    /// Gets the gross weight in kilograms, if known.
    /// </summary>
    public decimal? GrossWeightKg { get; private set; }

    /// <summary>
    /// Gets the format of the label ("html", "pdf", "png" or "zpl"), if any.
    /// </summary>
    public string? LabelFormat { get; private set; }

    /// <summary>
    /// Gets the content of the label (text, or base64 for a binary format), if any.
    /// </summary>
    public string? LabelContent { get; private set; }

    /// <summary>
    /// Gets when the shipment was delivered, if it was (UTC).
    /// </summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the status of the shipment is final.
    /// </summary>
    public bool IsFinal => string.Equals(Status, Delivered, StringComparison.Ordinal) || string.Equals(Status, Cancelled, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the documents, the packages and the weight of the parcel.
    /// </summary>
    /// <param name="packingListId">The packing list.</param>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="packagesCount">The number of packages.</param>
    /// <param name="grossWeightKg">The gross weight.</param>
    public void Pack(Guid? packingListId, Guid? deliveryNoteId, int packagesCount, decimal? grossWeightKg)
    {
        StockPackingListId = packingListId;
        DeliveryNoteId = deliveryNoteId;
        PackagesCount = packagesCount;
        GrossWeightKg = grossWeightKg;
    }

    /// <summary>
    /// Stores what the carrier answered to the booking.
    /// </summary>
    /// <param name="trackingNumber">The tracking number.</param>
    /// <param name="carrierReference">The reference of the carrier.</param>
    /// <param name="labelFormat">The format of the label.</param>
    /// <param name="labelContent">The content of the label.</param>
    public void Book(string trackingNumber, string? carrierReference, string labelFormat, string labelContent)
    {
        TrackingNumber = trackingNumber;
        CarrierReference = carrierReference;
        LabelFormat = labelFormat;
        LabelContent = labelContent;
    }

    /// <summary>
    /// Moves the shipment to a status, unless its status is final.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <param name="occurredAt">When the status happened.</param>
    /// <returns><see langword="true"/> when the status changed.</returns>
    public bool MoveTo(string status, DateTime occurredAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        if (IsFinal)
        {
            return false;
        }

        Status = status;
        DeliveredAt = string.Equals(status, Delivered, StringComparison.Ordinal) ? occurredAt : null;
        return true;
    }
}
