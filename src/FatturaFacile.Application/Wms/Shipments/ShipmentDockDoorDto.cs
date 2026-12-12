// <copyright file="ShipmentDockDoorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The dock door of a shipment.
/// </summary>
public sealed record ShipmentDockDoorDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;
}
