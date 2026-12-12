// <copyright file="CreateCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Creates a cross-dock order ("POST /api/v1/wms/cross-dock-orders").
/// </summary>
public sealed record CreateCrossDockOrderCommand : ICommand<CrossDockOrderDto>, ITransactionalRequest, ICrossDockBody
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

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
