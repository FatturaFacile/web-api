// <copyright file="GetShipmentLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Gets the label of a shipment in the format of its carrier (the legacy "ShippingController::label").
/// </summary>
/// <param name="Id">The shipment.</param>
public sealed record GetShipmentLabelQuery(Guid Id) : IQuery<ShipmentLabelDto>;
