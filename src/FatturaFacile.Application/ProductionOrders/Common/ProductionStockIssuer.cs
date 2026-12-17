// <copyright file="ProductionStockIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Reserves and issues components through the inventory services.</summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="planner">The picking order.</param>
/// <param name="allocator">Creates reservations.</param>
/// <param name="releaser">Releases reservations.</param>
/// <param name="poster">Posts stock movements.</param>
/// <param name="guard">Refuses frozen bins and closed periods.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ProductionStockIssuer(
    IRepository<StockItem> stockItems,
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    IRepository<StockReservation> reservations,
    StockAllocationPlanner planner,
    StockReservationAllocator allocator,
    StockReservationReleaser releaser,
    StockLedgerPoster poster,
    StockMovementGuard guard,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>The origin of the stock movements of production orders.</summary>
    public const string OriginType = "mfg_production_order";

    private const string ReservedForType = "mfg_production_order_line";

    /// <summary>The stock item of a manufacturing item.</summary>
    /// <param name="item">The manufacturing item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item.</returns>
    public Task<StockItem> RequireStockItemAsync(ManufacturingItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return RequireStockItemCoreAsync(item, cancellationToken);
    }

    /// <summary>The warehouse given, else the default of the item, else the primary one.</summary>
    /// <param name="warehouseId">The warehouse asked for.</param>
    /// <param name="item">The manufacturing item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    public Task<Warehouse> RequireWarehouseAsync(Guid? warehouseId, ManufacturingItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return RequireWarehouseCoreAsync(warehouseId, item, cancellationToken);
    }

    /// <summary>Reserves up to the quantity, as far as the stock allows.</summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="quantity">The quantity wanted.</param>
    /// <param name="lineId">The order line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reservation, if any, and the quantity it covers.</returns>
    public async Task<(Guid? ReservationId, decimal Quantity)> ReserveAsync(StockItem item, Warehouse warehouse, decimal quantity, Guid lineId, CancellationToken cancellationToken)
    {
        var available = (await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
            .Sum(q => decimal.Parse(q.QuantityAvailable, CultureInfo.InvariantCulture));
        var covered = ProductionAmounts.Quantity(Math.Min(quantity, available));
        if (covered <= 0m)
        {
            return (null, 0m);
        }

        var reservation = await allocator.AllocateAsync(item, warehouse, lotId: null, covered, ReservedForType, lineId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (reservation.Id, covered);
    }

    /// <summary>Releases a reservation, if still active.</summary>
    /// <param name="reservationId">The reservation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ReleaseAsync(Guid? reservationId, CancellationToken cancellationToken)
    {
        if (reservationId is { } id && await reservations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } reservation)
        {
            _ = await releaser.ReleaseAsync(reservation, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Takes the quantity out of the warehouse in picking order, refusing when the stock does not cover it.</summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="lotId">The only lot to take, if any.</param>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    public Task<IReadOnlyList<StockMovement>> IssueAsync(StockItem item, Warehouse warehouse, decimal quantity, Guid? lotId, ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(order);
        return IssueCoreAsync(item, warehouse, quantity, lotId, order, cancellationToken);
    }

    private async Task<StockItem> RequireStockItemCoreAsync(ManufacturingItem item, CancellationToken cancellationToken)
    {
        var stock = item.StockItemId is { } id ? await stockItems.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return stock ?? throw ProductionOrderErrors.ItemWithoutStock(item.ItemCode);
    }

    private async Task<Warehouse> RequireWarehouseCoreAsync(Guid? warehouseId, ManufacturingItem item, CancellationToken cancellationToken)
    {
        if ((warehouseId ?? item.DefaultWarehouseId) is { } id)
        {
            return await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.NoWarehouse();
        }

        var all = await warehouses.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return all.OrderByDescending(w => w.IsPrimary).ThenBy(w => w.CreatedAt).FirstOrDefault() ?? throw ProductionOrderErrors.NoWarehouse();
    }

    private async Task<IReadOnlyList<StockMovement>> IssueCoreAsync(StockItem item, Warehouse warehouse, decimal quantity, Guid? lotId, ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        var shares = (await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
            .Where(q => lotId is null || q.LotId == lotId)
            .ToList();
        var missing = quantity - shares.Sum(q => decimal.Parse(q.QuantityAvailable, CultureInfo.InvariantCulture));
        if (missing > 0m)
        {
            throw ProductionOrderErrors.StockShort(item.Sku, ProductionAmounts.Quantity(missing));
        }

        var moved = new List<StockMovement>();
        var remaining = quantity;
        foreach (var share in shares)
        {
            if (remaining <= 0m)
            {
                break;
            }

            var take = Math.Min(remaining, decimal.Parse(share.QuantityAvailable, CultureInfo.InvariantCulture));
            var bin = await bins.GetByIdAsync(share.WarehouseBinId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.NoWarehouse();
            await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, -take, 0m, share.LotId, OriginType, order.Id, $"Component of production order {order.OrderNumber}", "production_issue");
            moved.Add(await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false));
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            remaining -= take;
        }

        return moved;
    }
}
