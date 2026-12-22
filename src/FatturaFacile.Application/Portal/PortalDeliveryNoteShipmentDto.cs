// <copyright file="PortalDeliveryNoteShipmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Shipment tracking summary on a portal delivery note.
/// </summary>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="TrackingUrl">The public carrier tracking URL, if known.</param>
public sealed record PortalDeliveryNoteShipmentDto(
    string? CarrierName,
    string? TrackingNumber,
    string? TrackingUrl);
