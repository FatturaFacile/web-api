// <copyright file="RefreshShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Asks the carrier of a shipment for news and stores what is new (the legacy "ShippingController::refresh"). A local carrier has none to
/// give and a cancelled shipment is left as it is.
/// </summary>
/// <param name="Id">The shipment.</param>
public sealed record RefreshShipmentCommand(Guid Id) : ICommand<ShipmentDto>, ITransactionalRequest;
