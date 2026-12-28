// <copyright file="PackagingStockIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Takes the jars, caps and labels of a jarring run (one of each per jar) out of the warehouse through the stock ledger.
/// Nothing moves when the run names no warehouse or the product is not tracked.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="places">The warehouses and bins.</param>
/// <param name="resolver">The stock item of a product.</param>
/// <param name="locations">The bins of a warehouse.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one jarring run, injected.")]
public sealed class PackagingStockIssuer(
    IRepository<CatalogProduct> products,
    ProcurementStockPlaces places,
    ProductStockItemResolver resolver,
    WarehouseLocations locations,
    IRepository<StockQuant> quants,
    StockLedgerPoster poster,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const int MaxBins = 100_000;
    private const string Origin = "bee_jarring_run";
    private const string MovementType = "BEEKEEPING_JARRING_OUT";

    /// <summary>Consumes the packaging of a run; the caller runs it inside a transaction.</summary>
    /// <param name="run">The jarring run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the booked stock movements.</returns>
    public Task<IReadOnlyList<string>> ConsumeAsync(JarringRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ConsumeCoreAsync(run, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> ConsumeCoreAsync(JarringRun run, CancellationToken cancellationToken)
    {
        var movements = new List<string>();
        if (run.WarehouseId is not { } warehouseId || await places.WarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false) is not { } warehouse)
        {
            return movements;
        }

        var bins = (await locations.ListAsync(warehouse.Id, MaxBins, cancellationToken).ConfigureAwait(false))
            .Where(l => l.ZoneType is not "quarantine" and not "transit")
            .Select(l => l.Id)
            .ToList();
        (string Role, Guid? Id)[] packaging = [("jar", run.JarProductId), ("cap", run.CapProductId), ("label", run.LabelProductId)];

        foreach (var (role, id) in packaging)
        {
            if (id is not { } productId
                || await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false) is not { TrackInventory: true } product)
            {
                continue;
            }

            var item = await resolver.ResolveAsync(product, cancellationToken).ConfigureAwait(false);
            var itemId = item.Id;
            var held = (await quants.ListAsync(q => q.StockItemId == itemId && bins.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false))
                .Where(q => q.QuantityAvailable > 0m)
                .OrderBy(q => q.LotId.HasValue)
                .ThenBy(q => q.Id)
                .ToList();
            decimal remaining = run.JarsCount;
            var available = held.Sum(q => q.QuantityAvailable);
            if (available < remaining)
            {
                throw InventoryErrors.NotEnoughStock(warehouse.Code, remaining, available, role + "_product_id");
            }

            foreach (var quant in held.TakeWhile(_ => remaining > 0m))
            {
                var taken = Math.Min(remaining, quant.QuantityAvailable);
                var bin = (await places.BinAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false))!;
                var notes = $"Jarring run {run.JarLotCode} ({role})";
                var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, -taken, 0m, quant.LotId, Origin, run.Id, notes, MovementType);
                var movement = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                movements.Add(movement.Id.ToString());
                remaining -= taken;
            }
        }

        return movements;
    }
}
