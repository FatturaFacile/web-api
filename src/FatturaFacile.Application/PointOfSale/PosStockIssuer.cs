// <copyright file="PosStockIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Takes sold goods out of the till warehouse through the stock ledger. A sale already made at the counter is never refused for
/// missing stock: what is missing is kept as a shortfall, taken out of later stock, and reported to the manager.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="resolver">The stock item of a product.</param>
/// <param name="locations">The bins of a warehouse.</param>
/// <param name="places">The bin lookup.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="shortfalls">The shortfalls.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="problems">The problem texts.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one stock issue of the till, injected.")]
public sealed class PosStockIssuer(
    IRepository<CatalogProduct> products,
    ProductStockItemResolver resolver,
    WarehouseLocations locations,
    ProcurementStockPlaces places,
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<PosStockShortfall> shortfalls,
    StockLedgerPoster poster,
    PosProblemText problems,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const int MaxBins = 100_000;
    private const string Origin = "pos_order";
    private const string MovementType = "POS_SALE_OUT";

    /// <summary>Issues the goods of an order; the caller runs it inside a transaction.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="orderNumber">Its number.</param>
    /// <param name="warehouseId">The warehouse of the till.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="lines">The lines sold.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The things the manager has to look at.</returns>
    public Task<IReadOnlyList<PosConflictDto>> IssueAsync(Guid orderId, string orderNumber, Guid warehouseId, Guid? customerId, IReadOnlyList<PosOrderLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return IssueCoreAsync(orderId, orderNumber, warehouseId, customerId, lines, cancellationToken);
    }

    private async Task<IReadOnlyList<PosConflictDto>> IssueCoreAsync(Guid orderId, string orderNumber, Guid warehouseId, Guid? customerId, IReadOnlyList<PosOrderLine> lines, CancellationToken cancellationToken)
    {
        var ids = lines.Select(l => l.ProductId).Distinct().ToArray();
        var tracked = await products.ListAsync(p => ids.Contains(p.Id) && p.TrackInventory, cancellationToken).ConfigureAwait(false);
        var conflicts = new List<PosConflictDto>();
        if (tracked.Count == 0)
        {
            return conflicts;
        }

        var bins = (await locations.ListAsync(warehouseId, MaxBins, cancellationToken).ConfigureAwait(false))
            .Where(l => l.ZoneType is not "quarantine" and not "transit")
            .Select(l => l.Id)
            .ToList();
        foreach (var product in tracked)
        {
            var item = await resolver.ResolveAsync(product, cancellationToken).ConfigureAwait(false);
            var demand = new PosStockDemand(await SellableAsync(item.Id, bins, cancellationToken).ConfigureAwait(false));
            await SettleAsync(product.Id, warehouseId, demand, cancellationToken).ConfigureAwait(false);

            var wanted = 0m;
            var found = 0m;
            foreach (var line in lines.Where(l => l.ProductId == product.Id))
            {
                var lot = await PickAsync(line, item, customerId, conflicts, cancellationToken).ConfigureAwait(false);
                wanted += line.Quantity;
                found += demand.Take(line.Quantity, lot);
            }

            if (found < wanted)
            {
                await shortfalls.AddAsync(
                    new PosStockShortfall { PosOrderId = orderId, ProductId = product.Id, WarehouseId = warehouseId, Quantity = wanted - found, OpenQuantity = wanted - found },
                    cancellationToken).ConfigureAwait(false);
                conflicts.Add(await problems.ConflictAsync(
                    "pos_insufficient_stock",
                    "The stock does not cover the quantity sold.",
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["sku"] = product.Sku, ["available"] = found, ["needed"] = wanted },
                    product.Id,
                    cancellationToken).ConfigureAwait(false));
            }

            await PostAsync(item, warehouseId, demand, orderId, orderNumber, cancellationToken).ConfigureAwait(false);
        }

        return conflicts;
    }

    private async Task<IReadOnlyList<StockQuant>> SellableAsync(Guid itemId, List<Guid> bins, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var held = (await lots.ListAsync(l => l.StockItemId == itemId && (l.IsQuarantined || (l.ExpirationDate != null && l.ExpirationDate < today)), cancellationToken).ConfigureAwait(false))
            .Select(l => l.Id)
            .ToHashSet();
        return (await quants.ListAsync(q => q.StockItemId == itemId && bins.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false))
            .Where(q => q.QuantityAvailable > 0m && (q.LotId is null || !held.Contains(q.LotId.Value)))
            .OrderBy(q => q.LotId.HasValue)
            .ThenBy(q => q.Id)
            .ToList();
    }

    private async Task SettleAsync(Guid productId, Guid warehouseId, PosStockDemand demand, CancellationToken cancellationToken)
    {
        var open = await shortfalls.ListAsync(s => s.ProductId == productId && s.WarehouseId == warehouseId && s.OpenQuantity > 0m, cancellationToken).ConfigureAwait(false);
        foreach (var row in open.OrderBy(s => s.Id))
        {
            var taken = demand.Take(row.OpenQuantity);
            if (taken > 0m && await shortfalls.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) is { } shortfall)
            {
                shortfall.OpenQuantity -= taken;
            }
        }
    }

    private async Task<Guid?> PickAsync(PosOrderLine line, StockItem item, Guid? customerId, List<PosConflictDto> conflicts, CancellationToken cancellationToken)
    {
        if (line.LotOrSerialId is not { } picked)
        {
            return null;
        }

        var serial = await serials.GetByIdAsync(picked, cancellationToken).ConfigureAwait(false);
        if (serial is null || serial.StockItemId != item.Id)
        {
            return picked;
        }

        if (string.Equals(serial.Status, StockSerialNumber.InStock, StringComparison.Ordinal))
        {
            serial.SetStatus(StockSerialNumber.Delivered);
            serial.SetCustomer(customerId);
        }
        else
        {
            conflicts.Add(await problems.ConflictAsync(
                "pos_serial_unavailable",
                "The serial number is not in stock.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["serial"] = serial.SerialNumber },
                line.ProductId,
                cancellationToken).ConfigureAwait(false));
        }

        return serial.LotId;
    }

    private async Task PostAsync(StockItem item, Guid warehouseId, PosStockDemand demand, Guid orderId, string orderNumber, CancellationToken cancellationToken)
    {
        foreach (var (quant, quantity) in demand.Planned.ToList())
        {
            var bin = (await places.BinAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false))!;
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouseId, -quantity, 0m, quant.LotId, Origin, orderId, orderNumber, MovementType);
            _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
