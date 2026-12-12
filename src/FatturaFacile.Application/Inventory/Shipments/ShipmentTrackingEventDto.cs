// <copyright file="ShipmentTrackingEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// A status of the tracking of a shipment.
/// </summary>
/// <param name="Status">The status.</param>
/// <param name="Description">The description.</param>
/// <param name="Location">The location.</param>
/// <param name="OccurredAt">When it happened.</param>
/// <param name="Source">Where it comes from ("manual", "system" or "carrier").</param>
public sealed record ShipmentTrackingEventDto(string Status, string? Description, string? Location, DateTime OccurredAt, string Source);
