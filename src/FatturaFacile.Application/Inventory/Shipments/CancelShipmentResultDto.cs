// <copyright file="CancelShipmentResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// The answer of a cancellation.
/// </summary>
/// <param name="CarrierNotified">Whether the carrier was told (false when the shipment was voided in the application only).</param>
/// <param name="Shipment">The cancelled shipment.</param>
public sealed record CancelShipmentResultDto(bool CarrierNotified, ShipmentDto Shipment);
