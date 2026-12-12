// <copyright file="DispatchShipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Dispatches a shipment: the goods leave the warehouse.
/// </summary>
/// <param name="ShipmentId">The shipment.</param>
public sealed record DispatchShipmentCommand(Guid ShipmentId) : ICommand<ShipmentDto>, ITransactionalRequest;
