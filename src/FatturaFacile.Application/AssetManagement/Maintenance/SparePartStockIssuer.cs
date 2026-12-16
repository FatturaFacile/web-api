// <copyright file="SparePartStockIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Takes a spare part out of the stock of a warehouse, bin by bin, through the stock ledger. Quarantine and transit bins are
/// not used; a warehouse without enough stock refuses the issue.
/// </summary>
/// <param name="places">The warehouses.</param>
/// <param name="resolver">The stock item of a product.</param>
/// <param name="locations">The bins of a warehouse.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SparePartStockIssuer(
    ProcurementStockPlaces places,
    ProductStockItemResolver resolver,
    WarehouseLocations locations,
    IRepository<StockQuant> quants,
    StockLedgerPoster poster,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const int MaxBins = 100_000;
    private const string Origin = "eam_maintenance_work_order";
    private const string MovementType = "MAINTENANCE_ISSUE_OUT";

    /// <summary>
    /// Issues the quantity. A product without inventory tracking, or a company without a warehouse, moves no stock.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="warehouseId">The warehouse of the request.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitCost">The unit cost.</param>
    /// <param name="workOrderId">The work order.</param>
    /// <param name="notes">The note of the movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse used and the first movement, if any.</returns>
    public Task<(Guid? WarehouseId, Guid? MovementId)> IssueAsync(
        CatalogProduct product,
        Guid? warehouseId,
        decimal quantity,
        decimal unitCost,
        Guid workOrderId,
        string notes,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(notes);
        return IssueCoreAsync(product, warehouseId, quantity, unitCost, workOrderId, notes, cancellationToken);
    }

    private async Task<(Guid? WarehouseId, Guid? MovementId)> IssueCoreAsync(
        CatalogProduct product,
        Guid? warehouseId,
        decimal quantity,
        decimal unitCost,
        Guid workOrderId,
        string notes,
        CancellationToken cancellationToken)
    {
        if (!product.TrackInventory || await places.WarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false) is not { } warehouse)
        {
            return (warehouseId, null);
        }

        var item = await resolver.ResolveAsync(product, cancellationToken).ConfigureAwait(false);
        var bins = (await locations.ListAsync(warehouse.Id, MaxBins, cancellationToken).ConfigureAwait(false))
            .Where(l => l.ZoneType is not "quarantine" and not "transit")
            .Select(l => l.Id)
            .ToList();
        var itemId = item.Id;
        var held = (await quants.ListAsync(q => q.StockItemId == itemId && bins.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false))
            .Where(q => q.QuantityAvailable > 0m)
            .OrderBy(q => q.LotId.HasValue)
            .ThenBy(q => q.Id)
            .ToList();
        var available = held.Sum(q => q.QuantityAvailable);
        if (available < quantity)
        {
            throw InventoryErrors.NotEnoughStock(warehouse.Code, quantity, available);
        }

        Guid? first = null;
        var remaining = quantity;
        foreach (var quant in held)
        {
            if (remaining <= 0m)
            {
                break;
            }

            var taken = Math.Min(remaining, quant.QuantityAvailable);
            var bin = (await places.BinAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false))!;
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, -taken, unitCost, quant.LotId, Origin, workOrderId, notes, MovementType);
            var movement = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            first ??= movement.Id;
            remaining -= taken;
        }

        return (warehouse.Id, first);
    }
}
