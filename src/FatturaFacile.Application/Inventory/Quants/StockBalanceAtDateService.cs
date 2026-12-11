// <copyright file="StockBalanceAtDateService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// The stock as it stood at a past moment (the legacy "StockBalanceAtDateService"): today's stock records with every later movement
/// undone. A movement takes a quantity out of its source bin and puts it into its destination bin, so undoing it does the opposite
/// on both sides.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="locator">The bin locator.</param>
public sealed class StockBalanceAtDateService(IRepository<StockQuant> quants, IRepository<StockMovement> movements, BinLocator locator)
{
    /// <summary>
    /// Computes the balances of the bins of a warehouse at a moment.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="moment">The moment (UTC).</param>
    /// <param name="stockItemId">The item to keep, or <see langword="null"/> for every item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance of each bin, item and lot.</returns>
    public Task<IReadOnlyList<StockBalanceAsOfDto>> BalancesAsync(Guid warehouseId, DateTime moment, Guid? stockItemId, CancellationToken cancellationToken) =>
        BalancesCoreAsync(warehouseId, moment, stockItemId, cancellationToken);

    private async Task<IReadOnlyList<StockBalanceAsOfDto>> BalancesCoreAsync(Guid warehouseId, DateTime moment, Guid? stockItemId, CancellationToken cancellationToken)
    {
        var binIds = (await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToHashSet();
        var ledger = new Ledger();
        var current = await quants.ListAsync(q => stockItemId == null || q.StockItemId == stockItemId, cancellationToken).ConfigureAwait(false);
        foreach (var quant in current.Where(q => binIds.Contains(q.WarehouseBinId)).OrderBy(q => q.CreatedAt).ThenBy(q => q.Id))
        {
            ledger.Add(new SlotKey(quant.WarehouseBinId, quant.StockItemId, quant.LotId), quant.QuantityOnHand);
        }

        var later = await movements
            .ListAsync(m => m.ExecutedAt > moment && m.StockItemId != null && (stockItemId == null || m.StockItemId == stockItemId), cancellationToken)
            .ConfigureAwait(false);
        foreach (var movement in later.OrderBy(m => m.ExecutedAt).ThenBy(m => m.Id))
        {
            var item = movement.StockItemId!.Value;
            if (movement.SourceLocationId is { } source && binIds.Contains(source))
            {
                ledger.Add(new SlotKey(source, item, movement.LotId), movement.Quantity);
            }

            if (movement.DestinationLocationId is { } destination && binIds.Contains(destination))
            {
                ledger.Add(new SlotKey(destination, item, movement.LotId), -movement.Quantity);
            }
        }

        return ledger.ToBalances();
    }

    private sealed record SlotKey(Guid Bin, Guid Item, Guid? Lot);

    private sealed class Ledger
    {
        private readonly Dictionary<SlotKey, decimal> _quantities = [];
        private readonly List<SlotKey> _order = [];

        public void Add(SlotKey key, decimal quantity)
        {
            if (_quantities.TryGetValue(key, out var current))
            {
                _quantities[key] = current + quantity;
                return;
            }

            _quantities[key] = quantity;
            _order.Add(key);
        }

        public IReadOnlyList<StockBalanceAsOfDto> ToBalances() =>
            [.. _order.Select(key => new StockBalanceAsOfDto(key.Bin, key.Item, key.Lot, InventoryMath.Quantity(_quantities[key])))];
    }
}
