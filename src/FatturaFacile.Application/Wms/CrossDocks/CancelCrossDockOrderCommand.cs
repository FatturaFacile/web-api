// <copyright file="CancelCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Cancels a planned or received order ("POST /api/v1/wms/cross-dock-orders/{id}/cancel").
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record CancelCrossDockOrderCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest;
