// <copyright file="CancelShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Cancels a shipment that is neither on a manifest nor dispatched.
/// </summary>
/// <param name="ShipmentId">The shipment.</param>
public sealed record CancelShipmentCommand(Guid ShipmentId) : ICommand<ShipmentDto>, ITransactionalRequest;
