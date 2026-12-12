// <copyright file="UpdateCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="UpdateCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="lines">The lines.</param>
/// <param name="rules">The business rules.</param>
/// <param name="adr">The ADR guard.</param>
/// <param name="tenants">The active company.</param>
public sealed class UpdateCrossDockOrderCommandHandler(
    CrossDockScope scope,
    IRepository<CrossDockLine> lines,
    CrossDockRules rules,
    CrossDockAdrGuard adr,
    ITenantProvider tenants)
    : IRequestHandler<UpdateCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(UpdateCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(UpdateCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, [WmsCrossDockStatuses.Planned], cancellationToken).ConfigureAwait(false);
        var header = new CrossDockHeader(
            command.InboundReference.Value ?? order.InboundReference,
            command.OutboundReference.Value ?? order.OutboundReference,
            command.InboundDoorId.HasValue ? command.InboundDoorId.Value : order.InboundDoorId,
            command.OutboundDoorId.HasValue ? command.OutboundDoorId.Value : order.OutboundDoorId,
            command.PlannedInboundAt.HasValue ? command.PlannedInboundAt.Value : order.PlannedInboundAt,
            command.PlannedOutboundAt.HasValue ? command.PlannedOutboundAt.Value : order.PlannedOutboundAt,
            command.Notes.HasValue ? command.Notes.Value : order.Notes);
        await rules.EnsureDoorsAsync(
            order.WarehouseId,
            command.InboundDoorId.HasValue ? header.InboundDoorId : null,
            command.OutboundDoorId.HasValue ? header.OutboundDoorId : null,
            cancellationToken).ConfigureAwait(false);
        order.Change(header);
        if (command.Lines.Value is { } input)
        {
            var rows = CrossDockRules.BuildLines(order.Id, input);
            await adr.ApplyAsync(order, rows, enforce: true, cancellationToken).ConfigureAwait(false);
            foreach (var old in await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }

            foreach (var row in rows)
            {
                row.AssignTenant(tenants.TenantId);
                await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
        }

        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
