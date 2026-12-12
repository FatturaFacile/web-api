// <copyright file="ShipTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ShipTransferOrderCommand"/> (the legacy "TransferOrderService::ship"): each line is taken from the bins of the
/// source warehouse in the order of the picking strategy, lot by lot, and moved to the transit bin; the lots that travelled are kept per
/// line so the receipt puts back exactly those.
/// </summary>
/// <param name="loader">The loader of the order.</param>
/// <param name="lines">The lines.</param>
/// <param name="lineLots">The lots shipped for the lines.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="planner">The stock allocation planner.</param>
/// <param name="binResolver">The resolver of the transit bin.</param>
/// <param name="mover">The mover of the stock.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ShipTransferOrderCommandHandler(
    TransferOrderLoader loader,
    IRepository<TransferOrderLine> lines,
    IRepository<TransferOrderLineLot> lineLots,
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    StockAllocationPlanner planner,
    WarehouseBinResolver binResolver,
    TransferOrderStockMover mover,
    TransferOrderDtoBuilder builder,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ShipTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(ShipTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(ShipTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await loader.LoadAsync(command.Id, [TransferOrder.Approved], cancellationToken).ConfigureAwait(false);
        var source = await warehouses.GetByIdAsync(order.SourceWarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), order.SourceWarehouseId);
        var destination = await warehouses.GetByIdAsync(order.DestinationWarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), order.DestinationWarehouseId);
        var transit = await binResolver.TransitAsync(destination, cancellationToken).ConfigureAwait(false);
        foreach (var line in (await lines.ListAsync(l => l.TransferOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id))
        {
            await ShipLineAsync(order, line, source, transit, cancellationToken).ConfigureAwait(false);
        }

        order.Ship(transit.Id, currentUser.UserId, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task ShipLineAsync(TransferOrder order, TransferOrderLine line, Warehouse source, WarehouseBin transit, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), line.StockItemId);
        var available = await planner.AvailabilityAsync(item, source, cancellationToken).ConfigureAwait(false);
        var eligible = line.LotId is { } lotId ? available.Where(a => a.LotId == lotId).ToList() : [.. available];
        var perLot = new Dictionary<Guid, decimal>();
        var withoutLot = 0m;
        var remaining = line.Quantity;
        foreach (var share in eligible)
        {
            var take = Math.Min(decimal.Parse(share.QuantityAvailable, CultureInfo.InvariantCulture), remaining);
            if (take <= 0m)
            {
                continue;
            }

            var from = await bins.GetByIdAsync(share.WarehouseBinId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), share.WarehouseBinId);
            _ = await mover.MoveAsync(new TransferOrderMove(item, from, transit, source.Id, take, share.LotId, TransferOrderStockMover.TransferOut, "to transit"), order, cancellationToken).ConfigureAwait(false);
            if (share.LotId is { } shareLot)
            {
                perLot[shareLot] = perLot.GetValueOrDefault(shareLot) + take;
            }
            else
            {
                withoutLot += take;
            }

            remaining -= take;
            if (remaining <= 0m)
            {
                break;
            }
        }

        if (remaining > 0m)
        {
            throw InventoryTransferErrors.NotEnoughStock(item.Sku, source.Name, line.Quantity, line.Quantity - remaining);
        }

        foreach (var (lot, quantity) in perLot)
        {
            await lineLots.AddAsync(new TransferOrderLineLot(line.Id, lot, quantity), cancellationToken).ConfigureAwait(false);
        }

        if (withoutLot > 0m)
        {
            await lineLots.AddAsync(new TransferOrderLineLot(line.Id, lotId: null, withoutLot), cancellationToken).ConfigureAwait(false);
        }

        line.Ship();
        lines.Update(line);
    }
}
