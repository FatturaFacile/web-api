// <copyright file="PutawayLayoutReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Reads the <see cref="PutawayLayout"/> of a warehouse.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="quants">The stock records.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="capacity">The capacity service.</param>
public sealed class PutawayLayoutReader(IRepository<WarehouseBin> bins, IRepository<StockQuant> quants, BinLocator locator, WarehouseCapacityService capacity)
{
    /// <summary>
    /// Reads the layout of a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layout.</returns>
    public Task<PutawayLayout> ReadAsync(Guid warehouseId, CancellationToken cancellationToken) => ReadCoreAsync(warehouseId, cancellationToken);

    private async Task<PutawayLayout> ReadCoreAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var binIds = await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var allBins = await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var skeleton = new PutawayLayout(allBins, located, new Dictionary<Guid, BinOccupancyDto>(), []);
        var storable = skeleton.Storable;
        var storableIds = storable.Select(b => b.Id).ToArray();
        var described = await capacity.DescribeAsync(storable, cancellationToken).ConfigureAwait(false);
        var occupancy = described.ToDictionary(d => d.Id, d => d.Occupancy);
        var stock = await quants.ListAsync(q => storableIds.Contains(q.WarehouseBinId) && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false);
        return new PutawayLayout(allBins, located, occupancy, stock);
    }
}
