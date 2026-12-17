// <copyright file="SubcontractStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Moves components between a warehouse and that of a subcontractor: the cost goes with the goods.</summary>
/// <param name="bins">The bins.</param>
/// <param name="binResolver">The default bins.</param>
/// <param name="planner">The available stock.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="guard">The bin guard.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SubcontractStock(
    IRepository<WarehouseBin> bins,
    WarehouseBinResolver binResolver,
    StockAllocationPlanner planner,
    StockLedgerPoster poster,
    StockMovementGuard guard,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string MovementType = "subcontract_transfer";

    /// <summary>Transfers a quantity of an item, lot by lot.</summary>
    /// <param name="item">The stock item.</param>
    /// <param name="route">The source and destination warehouses.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="origin">The production order and the note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value moved and the first stock movement.</returns>
    public Task<(decimal Cost, Guid? MovementId)> TransferAsync(
        StockItem item,
        (Warehouse From, Warehouse To) route,
        decimal quantity,
        (Guid OrderId, string Note) origin,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return TransferCoreAsync(item, route, quantity, origin, cancellationToken);
    }

    private static decimal Quantity(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private async Task<(decimal Cost, Guid? MovementId)> TransferCoreAsync(
        StockItem item,
        (Warehouse From, Warehouse To) route,
        decimal quantity,
        (Guid OrderId, string Note) origin,
        CancellationToken cancellationToken)
    {
        var shares = await planner.AvailabilityAsync(item, route.From, cancellationToken).ConfigureAwait(false);
        var missing = quantity - shares.Sum(q => Quantity(q.QuantityAvailable));
        if (missing > 0m)
        {
            throw ProductionOrderErrors.StockShort(item.Sku, ProductionAmounts.Quantity(missing));
        }

        var destination = await binResolver.DefaultAsync(route.To, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var cost = 0m;
        Guid? first = null;
        var remaining = quantity;
        foreach (var share in shares)
        {
            if (remaining <= 0m)
            {
                break;
            }

            var take = Math.Min(remaining, Quantity(share.QuantityAvailable));
            var source = await bins.GetByIdAsync(share.WarehouseBinId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.NoWarehouse();
            await guard.EnsureAsync([source, destination], cancellationToken).ConfigureAwait(false);
            var output = new StockPosting(item, source.Id, source.Barcode, route.From.Id, -take, 0m, share.LotId, ProductionStockIssuer.OriginType, origin.OrderId, origin.Note, MovementType);
            var taken = await poster.PostAsync(output, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var input = new StockPosting(item, destination.Id, destination.Barcode, route.To.Id, take, taken.TotalValuation / take, share.LotId, ProductionStockIssuer.OriginType, origin.OrderId, origin.Note, MovementType);
            _ = await poster.PostAsync(input, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            cost += taken.TotalValuation;
            first ??= taken.Id;
            remaining -= take;
        }

        return (ProductionAmounts.Money(cost), first);
    }
}
