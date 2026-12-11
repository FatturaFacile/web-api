// <copyright file="ReopenInventoryPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Handles <see cref="ReopenInventoryPeriodCommand"/> (the legacy "InventoryPeriodClosingService::reopen"): only a closed period can be
/// reopened, and only the latest closed period of its warehouse (the later ones were closed on top of it). The ledger journal of the
/// closing stays; the next closing posts only the difference.
/// </summary>
/// <param name="access">Who may reopen periods.</param>
/// <param name="closings">The closings.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="clock">The clock.</param>
public sealed class ReopenInventoryPeriodCommandHandler(
    InventoryPeriodAccess access,
    IRepository<InventoryPeriodClosing> closings,
    IRepository<Warehouse> warehouses,
    IDateTimeProvider clock)
    : IRequestHandler<ReopenInventoryPeriodCommand, InventoryPeriodClosingDto>
{
    /// <inheritdoc/>
    public Task<InventoryPeriodClosingDto> Handle(ReopenInventoryPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryPeriodClosingDto> HandleCoreAsync(ReopenInventoryPeriodCommand command, CancellationToken cancellationToken)
    {
        var closing = await closings.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryPeriodClosing), command.Id);
        await access.EnsureReopenAsync(cancellationToken).ConfigureAwait(false);
        if (!closing.IsClosed)
        {
            throw InventoryErrors.PeriodIsNotClosed(closing.Period);
        }

        var warehouseId = closing.WarehouseId;
        var end = closing.PeriodEnd;
        var later = (await closings.ListAsync(c => c.WarehouseId == warehouseId && c.Status == InventoryPeriodClosing.Closed && c.PeriodEnd > end, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.PeriodEnd)
            .FirstOrDefault();
        if (later is not null)
        {
            throw InventoryErrors.LaterPeriodIsClosed(later.Period, closing.Period);
        }

        closing.Reopen(access.UserId, clock.UtcNow, command.Reason.Value!);
        closings.Update(closing);
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        return InventoryPeriodClosingDto.From(closing, warehouse, lines: null);
    }
}
