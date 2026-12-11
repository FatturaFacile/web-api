// <copyright file="InventoryPeriodCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Closes one warehouse for a period (the legacy "InventoryPeriodClosingService::close"): freezes the valuation of every item the warehouse
/// holds into the closing lines, then reconciles the ledger when it was the last open warehouse. A reopened period is closed again
/// with the next version and fresh lines.
/// </summary>
/// <param name="closings">The closings.</param>
/// <param name="lines">The closing lines.</param>
/// <param name="valuer">The valuation of a warehouse.</param>
/// <param name="reconciler">The ledger reconciliation.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class InventoryPeriodCloser(
    IRepository<InventoryPeriodClosing> closings,
    IRepository<InventoryPeriodClosingLine> lines,
    InventoryPeriodValuer valuer,
    InventoryPeriodLedgerReconciler reconciler,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Closes a warehouse for a period that has ended.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="period">The period ("YYYY-MM").</param>
    /// <param name="userId">The user that closes the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The period is closed already, or the ledger journal cannot be posted.</exception>
    public Task<InventoryPeriodClosing> CloseAsync(Warehouse warehouse, string period, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(period);
        return CloseCoreAsync(warehouse, period, userId, cancellationToken);
    }

    private async Task<InventoryPeriodClosing> CloseCoreAsync(Warehouse warehouse, string period, Guid? userId, CancellationToken cancellationToken)
    {
        var (start, end) = InventoryPeriodRules.Bounds(period);
        var warehouseId = warehouse.Id;
        var existingId = (await closings.ListAsync(c => c.WarehouseId == warehouseId && c.Period == period, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Id;
        var closing = existingId is { } id ? await closings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (closing is { IsClosed: true })
        {
            throw InventoryErrors.PeriodIsClosed(period, warehouse.Name);
        }

        var version = closing is null ? 1 : closing.Version + 1;
        if (closing is null)
        {
            closing = new InventoryPeriodClosing(warehouseId, period);
            closing.AssignCompany(warehouse.CompanyId);
            await closings.AddAsync(closing, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var closingId = closing.Id;
            foreach (var old in await lines.ListAsync(l => l.InventoryPeriodClosingId == closingId, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }

            closings.Update(closing);
        }

        var valuations = await valuer.ValueAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        closing.Close(
            start,
            end,
            new InventoryPeriodFigures(valuations.Count, InventoryMath.Quantity(valuations.Sum(v => v.Quantity)), InventoryMath.Amount(valuations.Sum(v => v.TotalValuation))),
            version,
            userId,
            clock.UtcNow);
        foreach (var valuation in valuations)
        {
            await lines.AddAsync(new InventoryPeriodClosingLine(closing.Id, valuation.StockItemId, valuation.ValuationMethod, valuation.Quantity, valuation.UnitCost, valuation.TotalValuation), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await reconciler.ReconcileAsync(closing, cancellationToken).ConfigureAwait(false);
        return closing;
    }
}
