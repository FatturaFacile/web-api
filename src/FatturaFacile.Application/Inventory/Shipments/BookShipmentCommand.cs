// <copyright file="BookShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Books a shipment with the driver of a carrier and stores its tracking number and label (the legacy "ShippingController::storeShipment").
/// </summary>
public sealed record BookShipmentCommand : ICommand<ShipmentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the carrier.
    /// </summary>
    public Optional<Guid?> ShippingCarrierId { get; init; }

    /// <summary>
    /// Gets the packing list the parcel comes from.
    /// </summary>
    public Optional<Guid?> StockPackingListId { get; init; }

    /// <summary>
    /// Gets the delivery note the parcel goes with.
    /// </summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>
    /// Gets the label format asked for.
    /// </summary>
    public Optional<string?> LabelFormat { get; init; }

    /// <summary>
    /// Gets the service asked for.
    /// </summary>
    public Optional<string?> ServiceCode { get; init; }

    /// <summary>
    /// Gets the number of packages.
    /// </summary>
    public Optional<int?> PackagesCount { get; init; }

    /// <summary>
    /// Gets the gross weight in kilograms.
    /// </summary>
    public Optional<decimal?> GrossWeightKg { get; init; }

    /// <summary>
    /// Gets the recipient.
    /// </summary>
    public Optional<CarrierRecipient?> Recipient { get; init; }
}
