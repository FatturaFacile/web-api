// <copyright file="CreateCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="CreateCrossDockOrderCommand"/>.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="rules">The business rules.</param>
/// <param name="adr">The ADR guard.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrossDockOrderCommandHandler(
    IRepository<CrossDockOrder> orders,
    IRepository<CrossDockLine> lines,
    CrossDockNumbering numbering,
    CrossDockRules rules,
    CrossDockAdrGuard adr,
    CrossDockReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(CreateCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(CreateCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        await rules.EnsureDoorsAsync(warehouseId, command.InboundDoorId.Value, command.OutboundDoorId.Value, cancellationToken).ConfigureAwait(false);
        var header = new CrossDockHeader(
            command.InboundReference.Value!,
            command.OutboundReference.Value!,
            command.InboundDoorId.Value,
            command.OutboundDoorId.Value,
            command.PlannedInboundAt.Value,
            command.PlannedOutboundAt.Value,
            command.Notes.Value);
        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var order = new CrossDockOrder(warehouseId, number, header);
        order.AssignTenant(tenants.TenantId);
        var rows = CrossDockRules.BuildLines(order.Id, command.Lines.Value!);
        await adr.ApplyAsync(order, rows, enforce: true, cancellationToken).ConfigureAwait(false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            row.AssignTenant(tenants.TenantId);
            await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
