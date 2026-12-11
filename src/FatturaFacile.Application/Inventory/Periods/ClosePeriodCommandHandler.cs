// <copyright file="ClosePeriodCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ClosePeriodCommand"/> (the legacy "InventoryPeriodClosingController::store"): closes the named warehouse, or every
/// active, non virtual warehouse that is not closed yet for the period. The first failure aborts the run.
/// </summary>
/// <param name="access">Who may close periods.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="closings">The closings.</param>
/// <param name="closer">The closing of one warehouse.</param>
/// <param name="clock">The clock.</param>
public sealed class ClosePeriodCommandHandler(
    InventoryPeriodAccess access,
    IRepository<Warehouse> warehouses,
    IRepository<InventoryPeriodClosing> closings,
    InventoryPeriodCloser closer,
    IDateTimeProvider clock)
    : IRequestHandler<ClosePeriodCommand, IReadOnlyList<InventoryPeriodClosingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InventoryPeriodClosingDto>> Handle(ClosePeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InventoryPeriodClosingDto>> HandleCoreAsync(ClosePeriodCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureCloseAsync(cancellationToken).ConfigureAwait(false);
        var period = command.Period.Value!;
        var (_, end) = InventoryPeriodRules.Bounds(period);
        if (end > DateOnly.FromDateTime(clock.UtcNow))
        {
            throw InventoryErrors.PeriodStillRunning(period);
        }

        var targets = new List<Warehouse>();
        if (command.WarehouseId.Value is { } warehouseId)
        {
            targets.Add(await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId));
        }
        else
        {
            var already = (await closings.ListAsync(c => c.Period == period && c.Status == InventoryPeriodClosing.Closed, cancellationToken).ConfigureAwait(false)).Select(c => c.WarehouseId).ToArray();
            var open = await warehouses.ListAsync(w => w.IsActive && !w.IsVirtual && !already.Contains(w.Id), cancellationToken).ConfigureAwait(false);
            targets.AddRange(open.OrderBy(w => w.Code, StringComparer.Ordinal).ThenBy(w => w.Id));
        }

        var made = new List<InventoryPeriodClosingDto>();
        foreach (var warehouse in targets)
        {
            var closing = await closer.CloseAsync(warehouse, period, access.UserId, cancellationToken).ConfigureAwait(false);
            made.Add(InventoryPeriodClosingDto.From(closing, warehouse, lines: null));
        }

        return made;
    }
}
