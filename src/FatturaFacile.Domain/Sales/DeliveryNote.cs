// <copyright file="DeliveryNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales delivery note, "DDT" (table "delivery_notes"). The number comes from the gapless series of the tenant; the
/// status follows <see cref="DeliveryNoteStatus.Machine"/> and the shipping status tells where the goods are. Stock
/// movements, the logistics columns (carrier master data, transfers, signatures) and the print template belong to
/// modules that are not ported yet.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="ddtNumber">The number taken from the delivery note series.</param>
/// <param name="date">The document date.</param>
public sealed class DeliveryNote(Guid contactId, string ddtNumber, DateOnly date) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_delivery_note_status_transition";

    /// <summary>
    /// The code of an attempt to dispatch a note that already left.
    /// </summary>
    public const string AlreadyDispatchedCode = "delivery_note_already_dispatched";

    /// <summary>
    /// The code of an attempt to confirm the delivery of a note whose goods did not leave.
    /// </summary>
    public const string NotDispatchedCode = "delivery_note_not_dispatched";

    /// <summary>
    /// The maximum length of the number, the transport reason, the goods appearance, the shipping terms and the tracking
    /// number.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// The maximum length of the shipping address a request may send.
    /// </summary>
    public const int ShippingAddressMaxLength = 1000;

    /// <summary>
    /// The transport reason of a note created without one.
    /// </summary>
    public const string DefaultTransportReason = "Vendita";

    /// <summary>
    /// The goods appearance of a note created without one.
    /// </summary>
    public const string DefaultGoodsAppearance = "A vista";

    /// <summary>
    /// The type of the notes that ship goods sold to a customer.
    /// </summary>
    public const string OutboundSale = "outbound_sale";

    /// <summary>
    /// The type of a consignment delivery or return note.
    /// </summary>
    public const string Consignment = "consignment";

    /// <summary>
    /// The party that transports the goods is the sender.
    /// </summary>
    public const string TransportBySender = "sender";

    /// <summary>
    /// The party that transports the goods is the recipient.
    /// </summary>
    public const string TransportByRecipient = "recipient";

    /// <summary>
    /// The party that transports the goods is a carrier.
    /// </summary>
    public const string TransportByCarrier = "carrier";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the print language of the document.</summary>
    public string? Locale { get; private set; }

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the sales order the note ships, when any (a note created from a quote has none).
    /// </summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>
    /// Gets the number taken from the delivery note series.
    /// </summary>
    public string DdtNumber { get; } = CatalogText.Required(ddtNumber, ShortTextMaxLength, nameof(ddtNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; } = date;

    /// <summary>
    /// Gets the transport reason printed on the note.
    /// </summary>
    public string TransportReason { get; private set; } = DefaultTransportReason;

    /// <summary>
    /// Gets the appearance of the goods printed on the note.
    /// </summary>
    public string GoodsAppearance { get; private set; } = DefaultGoodsAppearance;

    /// <summary>
    /// Gets the number of packages.
    /// </summary>
    public int PackagesCount { get; private set; } = 1;

    /// <summary>
    /// Gets the gross weight in kilograms.
    /// </summary>
    public decimal? GrossWeightKg { get; private set; }

    /// <summary>
    /// Gets the net weight in kilograms.
    /// </summary>
    public decimal? NetWeightKg { get; private set; }

    /// <summary>
    /// Gets the carrier name.
    /// </summary>
    public string? CarrierName { get; private set; }

    /// <summary>
    /// Gets the license plate of the carrier vehicle.
    /// </summary>
    public string? CarrierLicensePlate { get; private set; }

    /// <summary>
    /// Gets the departure time of the goods.
    /// </summary>
    public DateTime? DepartureTime { get; private set; }

    /// <summary>
    /// Gets the notes printed on the note.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the shipping address.
    /// </summary>
    public string? ShippingAddress { get; private set; }

    /// <summary>
    /// Gets the courier.
    /// </summary>
    public string? Courier { get; private set; }

    /// <summary>
    /// Gets the tracking number of the shipment.
    /// </summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>
    /// Gets the shipping terms.
    /// </summary>
    public string? ShippingTerms { get; private set; }

    /// <summary>
    /// Gets who transports the goods: sender, recipient or carrier.
    /// </summary>
    public string? TransportBy { get; private set; }

    /// <summary>
    /// Gets the warehouse the goods leave (the warehouses are not ported, so there is no foreign key).
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the note prints the prices of its lines.
    /// </summary>
    public bool ShowPrices { get; private set; }

    /// <summary>
    /// Gets the document status (see <see cref="DeliveryNoteStatus"/>).
    /// </summary>
    public string Status { get; private set; } = DeliveryNoteStatus.Draft;

    /// <summary>
    /// Gets where the goods are (see <see cref="DeliveryShippingStatus"/>).
    /// </summary>
    public string ShippingStatus { get; private set; } = DeliveryShippingStatus.Draft;

    /// <summary>
    /// Gets the time the goods left.
    /// </summary>
    public DateTime? ShippedAt { get; private set; }

    /// <summary>
    /// Gets the time the customer received the goods.
    /// </summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>
    /// Gets the type of the note.
    /// </summary>
    public string Type { get; private set; } = OutboundSale;

    /// <summary>
    /// Gets a value indicating whether the goods left with the note (it was issued, and maybe invoiced since).
    /// </summary>
    public bool IsIssued => !string.Equals(Status, DeliveryNoteStatus.Draft, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a value names a party that can transport the goods.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for sender, recipient and carrier.</returns>
    public static bool IsTransportParty(string value) =>
        string.Equals(value, TransportBySender, StringComparison.Ordinal)
        || string.Equals(value, TransportByRecipient, StringComparison.Ordinal)
        || string.Equals(value, TransportByCarrier, StringComparison.Ordinal);

    /// <summary>
    /// Marks the note as moving goods without transfer of ownership (consignment dispatch or return): such a note is never billed.
    /// </summary>
    public void MarkAsConsignment() => Type = Consignment;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the print language of the document.</summary>
    /// <param name="locale">The locale code.</param>
    public void SetLocale(string? locale) => Locale = CatalogText.Optional(locale, 10, nameof(locale));

    /// <summary>
    /// Links the note to the order it ships.
    /// </summary>
    /// <param name="salesOrderId">The sales order.</param>
    public void LinkOrder(Guid salesOrderId) => SalesOrderId = salesOrderId;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Sets whether the note prints the prices.
    /// </summary>
    /// <param name="showPrices">Whether the prices are printed.</param>
    public void SetShowPrices(bool showPrices) => ShowPrices = showPrices;

    /// <summary>
    /// Sets the transport reason, the goods appearance and the packages; a value not given keeps the current one.
    /// </summary>
    /// <param name="transportReason">The transport reason, or <see langword="null"/> to keep it.</param>
    /// <param name="goodsAppearance">The goods appearance, or <see langword="null"/> to keep it.</param>
    /// <param name="packagesCount">The number of packages (at least one), or <see langword="null"/> to keep it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The packages count is below one.</exception>
    public void SetTransportDetails(string? transportReason, string? goodsAppearance, int? packagesCount)
    {
        TransportReason = CatalogText.Optional(transportReason, ShortTextMaxLength, nameof(transportReason)) ?? TransportReason;
        GoodsAppearance = CatalogText.Optional(goodsAppearance, ShortTextMaxLength, nameof(goodsAppearance)) ?? GoodsAppearance;
        if (packagesCount is { } packages)
        {
            PackagesCount = packages >= 1
                ? packages
                : throw new ArgumentOutOfRangeException(nameof(packagesCount), packages, "The packages count must be at least one.");
        }
    }

    /// <summary>
    /// Sets the weights of the goods.
    /// </summary>
    /// <param name="grossWeightKg">The gross weight, or <see langword="null"/>.</param>
    /// <param name="netWeightKg">The net weight, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">A weight is negative.</exception>
    public void SetWeights(decimal? grossWeightKg, decimal? netWeightKg)
    {
        if (grossWeightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(grossWeightKg), grossWeightKg, "The weight cannot be negative.");
        }

        if (netWeightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(netWeightKg), netWeightKg, "The weight cannot be negative.");
        }

        GrossWeightKg = grossWeightKg;
        NetWeightKg = netWeightKg;
    }

    /// <summary>
    /// Sets the carrier and the shipment tracking.
    /// </summary>
    /// <param name="carrierName">The carrier name, or <see langword="null"/>.</param>
    /// <param name="licensePlate">The license plate, or <see langword="null"/>.</param>
    /// <param name="courier">The courier, or <see langword="null"/>.</param>
    /// <param name="trackingNumber">The tracking number, or <see langword="null"/>.</param>
    public void SetCarrier(string? carrierName, string? licensePlate, string? courier, string? trackingNumber)
    {
        CarrierName = CatalogText.Optional(carrierName, ShortTextMaxLength, nameof(carrierName));
        CarrierLicensePlate = CatalogText.Optional(licensePlate, ShortTextMaxLength, nameof(licensePlate));
        Courier = CatalogText.Optional(courier, ShortTextMaxLength, nameof(courier));
        TrackingNumber = CatalogText.Optional(trackingNumber, ShortTextMaxLength, nameof(trackingNumber));
    }

    /// <summary>
    /// Sets the shipping data of the note.
    /// </summary>
    /// <param name="departureTime">The departure time, or <see langword="null"/>.</param>
    /// <param name="shippingTerms">The shipping terms, or <see langword="null"/>.</param>
    /// <param name="transportBy">Who transports the goods, or <see langword="null"/>.</param>
    /// <param name="shippingAddress">The shipping address, or <see langword="null"/>.</param>
    /// <param name="warehouseId">The warehouse the goods leave, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The transport party is not sender, recipient or carrier.</exception>
    public void SetShipping(DateTime? departureTime, string? shippingTerms, string? transportBy, string? shippingAddress, Guid? warehouseId)
    {
        if (transportBy is not null && !IsTransportParty(transportBy))
        {
            throw new ArgumentOutOfRangeException(nameof(transportBy), transportBy, "The transport party is not valid.");
        }

        DepartureTime = departureTime;
        ShippingTerms = CatalogText.Optional(shippingTerms, ShortTextMaxLength, nameof(shippingTerms));
        TransportBy = transportBy;
        ShippingAddress = CatalogText.Optional(shippingAddress, ShippingAddressMaxLength, nameof(shippingAddress));
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Moves the note to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!DeliveryNoteStatus.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"A delivery note cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }

        Status = status;
    }

    /// <summary>
    /// Issues the note because the goods leave: the status becomes issued and the shipping status dispatched. A note
    /// leaves once.
    /// </summary>
    /// <param name="shippedAt">The time the goods left.</param>
    /// <param name="departureTime">The departure time kept when the note has none yet.</param>
    /// <exception cref="BusinessRuleViolationException">The note was already dispatched or invoiced.</exception>
    public void Issue(DateTime shippedAt, DateTime departureTime)
    {
        if (IsIssued)
        {
            throw new BusinessRuleViolationException(AlreadyDispatchedCode, "This delivery note has already been dispatched.");
        }

        ChangeStatus(DeliveryNoteStatus.Issued);
        ShippingStatus = DeliveryShippingStatus.Dispatched;
        ShippedAt = shippedAt;
        DepartureTime ??= departureTime;
    }

    /// <summary>
    /// Records that the customer received the goods: the shipping status becomes delivered. Confirming a note that was
    /// already delivered keeps the first delivery time.
    /// </summary>
    /// <param name="at">The time the goods were received.</param>
    /// <exception cref="BusinessRuleViolationException">The goods did not leave with the note yet.</exception>
    public void ConfirmDelivery(DateTime at)
    {
        if (!string.Equals(ShippingStatus, DeliveryShippingStatus.Dispatched, StringComparison.Ordinal)
            && !string.Equals(ShippingStatus, DeliveryShippingStatus.Delivered, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(NotDispatchedCode, "This delivery note has not been dispatched.");
        }

        ShippingStatus = DeliveryShippingStatus.Delivered;
        DeliveredAt ??= at;
    }
}
