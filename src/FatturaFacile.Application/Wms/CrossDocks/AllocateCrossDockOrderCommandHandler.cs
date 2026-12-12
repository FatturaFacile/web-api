// <copyright file="AllocateCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="AllocateCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="lines">The lines.</param>
/// <param name="adr">The ADR guard.</param>
public sealed class AllocateCrossDockOrderCommandHandler(CrossDockScope scope, IRepository<CrossDockLine> lines, CrossDockAdrGuard adr)
    : IRequestHandler<AllocateCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(AllocateCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(AllocateCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, WmsCrossDockStatuses.Open, cancellationToken).ConfigureAwait(false);
        var rows = await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var sent = command.Lines.Value!;
        var byId = rows.ToDictionary(l => l.Id);
        var changed = new HashSet<CrossDockLine>();
        for (var index = 0; index < sent.Count; index++)
        {
            if (!byId.TryGetValue(sent[index].LineId.Value!.Value, out var line))
            {
                throw CrossDockErrors.LineNotFound(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"lines.{index}.line_id"));
            }

            var quantity = InventoryMath.Quantity(sent[index].Quantity.Value!.Value);
            var received = string.Equals(order.Status, WmsCrossDockStatuses.Received, StringComparison.Ordinal);
            var available = received ? line.ReceivedQuantity : line.InboundQuantity;
            if (quantity > available)
            {
                throw CrossDockErrors.OutboundOverAvailable(available);
            }

            line.Allocate(quantity);
            _ = changed.Add(line);
        }

        foreach (var line in changed)
        {
            lines.Update(line);
        }

        await adr.ApplyAsync(order, rows, enforce: true, cancellationToken).ConfigureAwait(false);
        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
