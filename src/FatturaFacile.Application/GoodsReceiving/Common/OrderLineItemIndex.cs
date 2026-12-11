// <copyright file="OrderLineItemIndex.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The stock item every order line delivers, resolved in bulk with the rule of the inventory module (Laravel
/// "OrderLineItemIndex"): an order line names a supplier catalogue entry, whose internal SKU is the SKU of one stock item. A
/// line without exactly one match delivers no stock item (service, non-stock purchase).
/// </summary>
/// <param name="catalogs">The supplier catalogue entries.</param>
/// <param name="items">The stock items.</param>
public sealed class OrderLineItemIndex(IRepository<SupplierCatalog> catalogs, IRepository<StockItem> items)
{
    /// <summary>
    /// Resolves the stock item of order lines.
    /// </summary>
    /// <param name="lines">The order lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item by order line identifier; a missing or null value means no stock item.</returns>
    public Task<IReadOnlyDictionary<Guid, StockItem?>> ForLinesAsync(IReadOnlyCollection<PurchaseOrderLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ForLinesCoreAsync(lines, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, StockItem?>> ForLinesCoreAsync(IReadOnlyCollection<PurchaseOrderLine> lines, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, StockItem?>();
        var catalogIds = lines.Where(l => l.SupplierCatalogId is not null).Select(l => l.SupplierCatalogId!.Value).Distinct().ToList();
        if (catalogIds.Count == 0)
        {
            foreach (var line in lines)
            {
                result[line.Id] = null;
            }

            return result;
        }

        var entries = await catalogs.ListAsync(c => catalogIds.Contains(c.Id) && c.InternalSku != null, cancellationToken).ConfigureAwait(false);
        var skuByCatalog = entries.Where(c => !string.IsNullOrWhiteSpace(c.InternalSku)).ToDictionary(c => c.Id, c => c.InternalSku!);
        var skus = skuByCatalog.Values.Distinct(StringComparer.Ordinal).ToList();
        var found = skus.Count == 0 ? [] : await items.ListAsync(i => skus.Contains(i.Sku), cancellationToken).ConfigureAwait(false);
        var bySku = found.GroupBy(i => i.Sku, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
        foreach (var line in lines)
        {
            StockItem? item = null;
            if (line.SupplierCatalogId is { } catalogId
                && skuByCatalog.TryGetValue(catalogId, out var sku)
                && bySku.TryGetValue(sku, out var matches)
                && matches.Count == 1)
            {
                item = matches[0];
            }

            result[line.Id] = item;
        }

        return result;
    }
}
