// <copyright file="CreateShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Assembles a shipment from staged load units.
/// </summary>
public sealed record CreateShipmentCommand : ICommand<ShipmentDto>, ITransactionalRequest
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the carrier service.</summary>
    public Optional<Guid?> CarrierServiceId { get; init; }

    /// <summary>Gets the dock door.</summary>
    public Optional<Guid?> DockDoorId { get; init; }

    /// <summary>Gets the load unit ids.</summary>
    public Optional<IReadOnlyList<string>?> LoadUnitIds { get; init; }

    /// <summary>Gets the recipient name.</summary>
    public Optional<string?> RecipientName { get; init; }

    /// <summary>Gets the recipient street address.</summary>
    public Optional<string?> RecipientAddress { get; init; }

    /// <summary>Gets the recipient postal code.</summary>
    public Optional<string?> RecipientPostalCode { get; init; }

    /// <summary>Gets the recipient city.</summary>
    public Optional<string?> RecipientCity { get; init; }

    /// <summary>Gets the recipient phone.</summary>
    public Optional<string?> RecipientPhone { get; init; }

    /// <summary>Gets the destination country.</summary>
    public Optional<string?> DestinationCountry { get; init; }

    /// <summary>Gets the rate zone.</summary>
    public Optional<string?> RateZone { get; init; }

    /// <summary>Gets the planned time.</summary>
    public Optional<DateTime?> PlannedAt { get; init; }
}
