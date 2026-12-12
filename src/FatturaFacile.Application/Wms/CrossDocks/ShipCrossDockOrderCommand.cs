// <copyright file="ShipCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Ships a received order ("POST /api/v1/wms/cross-dock-orders/{id}/ship").
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record ShipCrossDockOrderCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest;
