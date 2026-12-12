// <copyright file="UpdateCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Changes a planned cross-dock order ("PUT /api/v1/wms/cross-dock-orders/{id}"); the lines sent replace the existing ones.
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record UpdateCrossDockOrderCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest, ICrossDockBody
{
    /// <inheritdoc/>
    public Optional<string?> InboundReference { get; init; }

    /// <inheritdoc/>
    public Optional<string?> OutboundReference { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> InboundDoorId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> OutboundDoorId { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> PlannedInboundAt { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> PlannedOutboundAt { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<CrossDockLineInput>?> Lines { get; init; }
}
