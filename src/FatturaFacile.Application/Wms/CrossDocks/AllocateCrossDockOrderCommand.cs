// <copyright file="AllocateCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Matches quantities to the outbound side ("POST /api/v1/wms/cross-dock-orders/{id}/allocate").
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record AllocateCrossDockOrderCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the outbound quantity per line.</summary>
    public Optional<IReadOnlyList<CrossDockQuantityInput>?> Lines { get; init; }
}
