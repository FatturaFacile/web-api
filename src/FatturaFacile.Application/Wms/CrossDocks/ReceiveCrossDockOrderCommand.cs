// <copyright file="ReceiveCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Records the inbound goods of a planned order ("POST /api/v1/wms/cross-dock-orders/{id}/receive"); without lines the whole
/// inbound quantity is received.
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record ReceiveCrossDockOrderCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the received quantity per line.</summary>
    public Optional<IReadOnlyList<CrossDockQuantityInput>?> Lines { get; init; }
}
