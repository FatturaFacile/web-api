// <copyright file="InventoryBookCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Loads the master data an inventory book prints: the items with the valuation method of their category, the lot numbers and the
/// warehouse codes.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The item categories.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class InventoryBookCatalog(IRepository<StockItem> items, IRepository<StockItemCategory> categories, IRepository<StockLot> lots, IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// Loads the master data of some items, lots and warehouses.
    /// </summary>
    /// <param name="itemIds">The items.</param>
    /// <param name="lotIds">The lots.</param>
    /// <param name="warehouseIds">The warehouses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The master data.</returns>
    public Task<InventoryBookMasterData> LoadAsync(Guid[] itemIds, Guid[] lotIds, Guid[] warehouseIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(lotIds);
        ArgumentNullException.ThrowIfNull(warehouseIds);
        return LoadCoreAsync(itemIds, lotIds, warehouseIds, cancellationToken);
    }

    private async Task<InventoryBookMasterData> LoadCoreAsync(Guid[] itemIds, Guid[] lotIds, Guid[] warehouseIds, CancellationToken cancellationToken)
    {
        var itemRows = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var categoryIds = itemRows.Values.Select(i => i.CategoryId).Distinct().ToArray();
        var methods = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.ValuationMethod);
        var lotNumbers = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.LotNumber);
        var codes = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Code);
        return new InventoryBookMasterData(itemRows, methods, lotNumbers, codes);
    }
}
