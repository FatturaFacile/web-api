// <copyright file="StockSnapshotBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Builds the stock part of a barcode match: the quants of an item, a bin or a lot with what is on hand, reserved and
/// available in each bin.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
public sealed class StockSnapshotBuilder(IRepository<StockQuant> quants, IRepository<WarehouseBin> bins, BinLocator locator)
{
    /// <summary>
    /// Describes the quants that have stock on hand.
    /// </summary>
    /// <param name="selection">Which quants to describe.</param>
    /// <param name="warehouseId">The warehouse to limit the description to, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per quant, in identifier order.</returns>
    public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> DescribeAsync(Expression<Func<StockQuant, bool>> selection, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return DescribeCoreAsync(selection, warehouseId, cancellationToken);
    }

    private static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> DescribeCoreAsync(Expression<Func<StockQuant, bool>> selection, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var stocked = (await quants.ListAsync(selection, cancellationToken).ConfigureAwait(false)).Where(q => q.QuantityOnHand > 0m).ToList();
        if (stocked.Count == 0)
        {
            return [];
        }

        var binIds = stocked.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var barcodes = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.Barcode);
        var rows = new List<IReadOnlyDictionary<string, object?>>();
        foreach (var quant in stocked.OrderBy(q => q.Id.ToString(), StringComparer.Ordinal))
        {
            _ = located.TryGetValue(quant.WarehouseBinId, out var location);
            if (warehouseId is { } wanted && location?.WarehouseId != wanted)
            {
                continue;
            }

            rows.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["warehouse_id"] = location?.WarehouseId,
                ["warehouse_bin_id"] = quant.WarehouseBinId,
                ["bin_barcode"] = barcodes.GetValueOrDefault(quant.WarehouseBinId),
                ["stock_item_id"] = quant.StockItemId,
                ["lot_id"] = quant.LotId,
                ["on_hand"] = Four(quant.QuantityOnHand),
                ["reserved"] = Four(quant.QuantityReserved),
                ["available"] = Four(quant.QuantityOnHand - quant.QuantityReserved),
            });
        }

        return rows;
    }
}
