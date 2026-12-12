// <copyright file="AddShipmentTrackingEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Records a status of a shipment by hand, for the carriers that have no API (the legacy "ShippingController::addTrackingEvent").
/// </summary>
/// <param name="Id">The shipment.</param>
public sealed record AddShipmentTrackingEventCommand(Guid Id) : ICommand<ShipmentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the status.
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets when the status happened; now when it is not sent.
    /// </summary>
    public Optional<DateTime?> OccurredAt { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the location.
    /// </summary>
    public Optional<string?> Location { get; init; }
}
