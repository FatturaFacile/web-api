// <copyright file="OutboundShipmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A shipment that is not dispatched yet.
/// </summary>
/// <param name="Id">The shipment.</param>
/// <param name="ShipmentNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="PlannedAt">When it is planned to leave.</param>
/// <param name="ParcelsCount">The number of parcels.</param>
/// <param name="PalletsCount">The number of pallets.</param>
public sealed record OutboundShipmentDto(Guid Id, string ShipmentNumber, string Status, DateTime? PlannedAt, int ParcelsCount, int PalletsCount);
