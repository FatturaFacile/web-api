// <copyright file="DropshipTransportInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The transport details printed on the custom transport document of a dropshipment.
/// </summary>
public sealed record DropshipTransportInput
{
    /// <summary>
    /// Gets the carrier.
    /// </summary>
    public string? Carrier { get; init; }

    /// <summary>
    /// Gets the tracking number.
    /// </summary>
    public string? TrackingNumber { get; init; }

    /// <summary>
    /// Gets the number of packages.
    /// </summary>
    public int? Packages { get; init; }

    /// <summary>
    /// Gets the gross weight.
    /// </summary>
    public decimal? GrossWeight { get; init; }

    /// <summary>
    /// Gets who arranges the transport.
    /// </summary>
    public string? TransportBy { get; init; }

    /// <summary>
    /// Gets the shipment date.
    /// </summary>
    public DateOnly? ShipmentDate { get; init; }
}
