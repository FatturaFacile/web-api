// <copyright file="ReceiveCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="ReceiveCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="lines">The lines.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveCrossDockOrderCommandHandler(CrossDockScope scope, IRepository<CrossDockLine> lines, IDateTimeProvider clock)
    : IRequestHandler<ReceiveCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(ReceiveCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(ReceiveCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, [WmsCrossDockStatuses.Planned], cancellationToken).ConfigureAwait(false);
        var rows = await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var sent = command.Lines.Value;
        // Without lines the whole inbound quantity is received.
        var quantities = rows.ToDictionary(l => l.Id, l => sent is null ? l.InboundQuantity : 0m);
        for (var index = 0; sent is not null && index < sent.Count; index++)
        {
            var lineId = sent[index].LineId.Value!.Value;
            if (rows.All(l => l.Id != lineId))
            {
                throw CrossDockErrors.LineNotFound(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"lines.{index}.line_id"));
            }

            quantities[lineId] = InventoryMath.Quantity(sent[index].Quantity.Value!.Value);
        }

        foreach (var line in rows)
        {
            var quantity = quantities.GetValueOrDefault(line.Id);
            if (quantity > line.InboundQuantity)
            {
                throw CrossDockErrors.ReceivedOverInbound(line.InboundQuantity);
            }

            if (quantity < line.OutboundQuantity)
            {
                throw CrossDockErrors.ReceivedBelowOutbound(line.OutboundQuantity);
            }

            line.Receive(quantity);
            lines.Update(line);
        }

        order.Receive(clock.UtcNow);
        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
