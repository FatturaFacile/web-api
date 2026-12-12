// <copyright file="ShipCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="ShipCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="adr">The ADR guard.</param>
/// <param name="clock">The clock.</param>
public sealed class ShipCrossDockOrderCommandHandler(CrossDockScope scope, CrossDockAdrGuard adr, IDateTimeProvider clock)
    : IRequestHandler<ShipCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(ShipCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(ShipCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, [WmsCrossDockStatuses.Received], cancellationToken).ConfigureAwait(false);
        var rows = await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false);
        if (rows.All(l => l.OutboundQuantity <= 0m))
        {
            throw CrossDockErrors.NothingMatched();
        }

        await adr.ApplyAsync(order, rows, enforce: true, cancellationToken).ConfigureAwait(false);
        order.Ship(clock.UtcNow);
        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
