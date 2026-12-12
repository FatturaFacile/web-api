// <copyright file="GetShipmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Reads a shipment.
/// </summary>
/// <param name="ShipmentId">The shipment.</param>
public sealed record GetShipmentQuery(Guid ShipmentId) : IQuery<ShipmentDto>;
