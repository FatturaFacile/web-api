// <copyright file="CancelShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Voids a shipment (the legacy "CarrierIntegrationController::cancel"): with the carrier when its API allows it, otherwise in the
/// application only, and only while the shipment is still booked. Delivered, returned and cancelled shipments are refused.
/// </summary>
/// <param name="Id">The shipment.</param>
public sealed record CancelShipmentCommand(Guid Id) : ICommand<CancelShipmentResultDto>, ITransactionalRequest;
