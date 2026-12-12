// <copyright file="GetShipmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Gets a shipment with its tracking history (the legacy "ShippingController::showShipment").
/// </summary>
/// <param name="Id">The shipment.</param>
public sealed record GetShipmentQuery(Guid Id) : IQuery<ShipmentDto>;
