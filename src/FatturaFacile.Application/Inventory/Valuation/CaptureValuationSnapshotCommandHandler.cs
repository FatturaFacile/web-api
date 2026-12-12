// <copyright file="CaptureValuationSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="CaptureValuationSnapshotCommand"/> (the legacy "StockValuationService::capturePeriodicSnapshot"): the warehouse share of
/// the item is valued at the unit cost of the item as a whole, with the chosen method, and stored once per day.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="balances">The stock balances.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="reporter">The valuation reporter.</param>
/// <param name="clock">The clock.</param>
public sealed class CaptureValuationSnapshotCommandHandler(
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IRepository<StockValuationSnapshot> snapshots,
    StockBalanceReader balances,
    BinLocator locator,
    StockValuationReporter reporter,
    IDateTimeProvider clock) : IRequestHandler<CaptureValuationSnapshotCommand, StockValuationSnapshotDto>
{
    /// <inheritdoc/>
    public Task<StockValuationSnapshotDto> Handle(CaptureValuationSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockValuationSnapshotDto> HandleCoreAsync(CaptureValuationSnapshotCommand command, CancellationToken cancellationToken)
    {
        var itemId = command.StockItemId.Value!.Value;
        var warehouseId = command.WarehouseId.Value!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var method = ValuationMethods.Normalize(command.ValuationMethod.Value) ?? ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod).Method;

        var held = (await balances.ReadAsync(asOf: null, cancellationToken).ConfigureAwait(false)).Where(s => s.StockItemId == itemId).ToList();
        var located = await locator.LocateAsync([.. held.Select(s => s.BinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var inWarehouse = InventoryMath.Quantity(held.Where(s => located.TryGetValue(s.BinId, out var place) && place.WarehouseId == warehouseId).Sum(s => s.Quantity));
        var onHand = InventoryMath.Quantity(held.Sum(s => s.Quantity));

        var now = clock.UtcNow;
        var cost = await reporter.UnitCostAtAsync(item, method, now, onHand, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(now);
        var snapshot = (await snapshots.ListAsync(s => s.WarehouseId == warehouseId && s.StockItemId == itemId && s.SnapshotDate == today, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = snapshot is null;
        snapshot ??= new StockValuationSnapshot(warehouseId, itemId, today);
        snapshot.AssignCompany(item.CompanyId);
        snapshot.Record(method, inWarehouse, cost.UnitCost, InventoryMath.ValueOf(inWarehouse, cost.UnitCost));
        if (isNew)
        {
            await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            snapshots.Update(snapshot);
        }

        return new StockValuationSnapshotDto(snapshot.Id, warehouseId, itemId, today, method, inWarehouse, snapshot.UnitCost, snapshot.TotalValuation);
    }
}
