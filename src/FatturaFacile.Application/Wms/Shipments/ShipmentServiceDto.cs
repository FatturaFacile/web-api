// <copyright file="ShipmentServiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The carrier service of a shipment.
/// </summary>
public sealed record ShipmentServiceDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the carrier.</summary>
    public WmsRefDto? Carrier { get; init; }
}
