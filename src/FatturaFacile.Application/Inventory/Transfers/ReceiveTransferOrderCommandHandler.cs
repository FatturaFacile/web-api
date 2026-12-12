// <copyright file="ReceiveTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ReceiveTransferOrderCommand"/> (the legacy "TransferOrderService::receive"). Each receipt names a line and gives
/// the good units arriving, moved from the transit bin to the given bin or the default bin of the destination, and optionally the units
/// that arrived damaged, which stay on the transit bin. With the last receipt whatever did not arrive is a shortage and the order moves
/// to "received" or, when something is missing or damaged, to "discrepancy_pending" with one discrepancy per line for a manager.
/// </summary>
/// <param name="loader">The loader of the order.</param>
/// <param name="lines">The lines.</param>
/// <param name="lineLots">The lots shipped for the lines.</param>
/// <param name="discrepancies">The discrepancies.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="binResolver">The resolver of the default bin.</param>
/// <param name="mover">The mover of the stock.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveTransferOrderCommandHandler(
    TransferOrderLoader loader,
    IRepository<TransferOrderLine> lines,
    IRepository<TransferOrderLineLot> lineLots,
    IRepository<TransferDiscrepancy> discrepancies,
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    WarehouseBinResolver binResolver,
    TransferOrderStockMover mover,
    TransferOrderDtoBuilder builder,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ReceiveTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(ReceiveTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<(Guid LineId, decimal Good, decimal Damaged, string? Reason, Guid? Bin)> Receipts(ReceiveTransferOrderCommand command, IEnumerable<TransferOrderLine> orderLines)
    {
        return command.Lines.Value is { Count: > 0 } sent
            ? [.. sent.Select(r => (r.LineId.Value!.Value, InventoryMath.Quantity(r.Quantity.Value!.Value), InventoryMath.Quantity(r.DamagedQuantity.Value ?? 0m), r.DiscrepancyReason.Value, r.DestinationBinId.Value))]
            : [.. orderLines.Where(l => l.Outstanding > 0m).Select(l => (l.Id, l.Outstanding, 0m, (string?)null, (Guid?)null))];
    }

    private async Task<TransferOrderDto> HandleCoreAsync(ReceiveTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await loader.LoadAsync(command.Id, [TransferOrder.InTransit, TransferOrder.PartiallyReceived], cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var orderLines = (await lines.ListAsync(l => l.TransferOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id).ToList();
        var byId = orderLines.ToDictionary(l => l.Id);
        var destination = await warehouses.GetByIdAsync(order.DestinationWarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), order.DestinationWarehouseId);
        WarehouseBin? defaultBin = null;
        foreach (var (lineId, good, damaged, reason, binId) in Receipts(command, orderLines))
        {
            var line = byId.GetValueOrDefault(lineId) ?? throw InventoryTransferErrors.Foreign();
            var outstanding = line.Outstanding;
            if (good + damaged > outstanding)
            {
                throw InventoryTransferErrors.TooLarge(line.Id, outstanding, good, damaged);
            }

            if (good > 0m)
            {
                var target = binId is { } chosen
                    ? await DestinationBinAsync(order, chosen, cancellationToken).ConfigureAwait(false)
                    : defaultBin ??= await binResolver.DefaultAsync(destination, cancellationToken).ConfigureAwait(false);
                await MoveFromTransitAsync(order, line, good, target, cancellationToken).ConfigureAwait(false);
            }

            line.Receive(good, damaged, reason);
            lines.Update(line);
        }

        var userId = currentUser.UserId;
        if (command.Final.Value != true && orderLines.Exists(l => l.Outstanding > 0m))
        {
            order.ReceivePartially(userId);
        }
        else
        {
            await SettleAsync(order, orderLines, userId, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task SettleAsync(TransferOrder order, List<TransferOrderLine> orderLines, Guid? userId, CancellationToken cancellationToken)
    {
        var hasDiscrepancies = false;
        foreach (var line in orderLines)
        {
            var shortage = line.Outstanding;
            var damage = line.QuantityDamaged;
            var variance = shortage + damage;
            line.Settle(variance);
            lines.Update(line);
            if (variance <= 0m)
            {
                continue;
            }

            hasDiscrepancies = true;
            await discrepancies.AddAsync(new TransferDiscrepancy(order.Id, line.Id, line.StockItemId, variance, shortage, damage, line.DiscrepancyReason), cancellationToken).ConfigureAwait(false);
        }

        order.CompleteReceipt(hasDiscrepancies, userId, clock.UtcNow);
    }

    private async Task<WarehouseBin> DestinationBinAsync(TransferOrder order, Guid binId, CancellationToken cancellationToken)
    {
        var bin = await bins.GetByIdAsync(binId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), binId);
        var located = await locator.LocateAsync([binId], cancellationToken).ConfigureAwait(false);
        return located.TryGetValue(binId, out var place) && place.WarehouseId == order.DestinationWarehouseId && !WarehouseZone.BlockedTypes.Contains(place.ZoneType, StringComparer.Ordinal)
            ? bin
            : throw InventoryTransferErrors.DestinationBin(bin.Barcode);
    }

    private async Task MoveFromTransitAsync(TransferOrder order, TransferOrderLine line, decimal quantity, WarehouseBin target, CancellationToken cancellationToken)
    {
        var transitId = order.TransitBinId!.Value;
        var transit = await bins.GetByIdAsync(transitId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), transitId);
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), line.StockItemId);
        var lineId = line.Id;
        var shipped = (await lineLots.ListAsync(l => l.TransferOrderLineId == lineId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id);
        var remaining = quantity;
        foreach (var lot in shipped)
        {
            var take = Math.Min(lot.Open, remaining);
            if (take <= 0m)
            {
                continue;
            }

            _ = await mover.MoveAsync(new TransferOrderMove(item, transit, target, order.DestinationWarehouseId, take, lot.LotId, TransferOrderStockMover.TransferIn, "received from transit"), order, cancellationToken).ConfigureAwait(false);
            lot.MarkReceived(take);
            lineLots.Update(lot);
            remaining -= take;
            if (remaining <= 0m)
            {
                break;
            }
        }
    }
}
