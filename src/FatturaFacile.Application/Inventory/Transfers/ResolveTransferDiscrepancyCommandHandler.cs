// <copyright file="ResolveTransferDiscrepancyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ResolveTransferDiscrepancyCommand"/> (the legacy "TransferOrderService::resolveDiscrepancy"): the stock that is
/// still on the transit bin is written off, claimed from the carrier or returned to the default bin of the source warehouse, lot by lot,
/// and the discrepancy gets its resolution. The order is closed when no discrepancy of it is pending any more.
/// </summary>
/// <param name="discrepancies">The discrepancies.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="lineLots">The shipped lots of the lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="binResolver">The resolver of the default bin.</param>
/// <param name="mover">The mover of the stock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one resolution: the discrepancy, its order, line and lots, the bins and the stock mover.")]
public sealed class ResolveTransferDiscrepancyCommandHandler(
    IRepository<TransferDiscrepancy> discrepancies,
    IRepository<TransferOrder> orders,
    IRepository<TransferOrderLine> lines,
    IRepository<TransferOrderLineLot> lineLots,
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    WarehouseBinResolver binResolver,
    TransferOrderStockMover mover,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ResolveTransferDiscrepancyCommand, TransferDiscrepancyDto>
{
    /// <inheritdoc/>
    public Task<TransferDiscrepancyDto> Handle(ResolveTransferDiscrepancyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferDiscrepancyDto> HandleCoreAsync(ResolveTransferDiscrepancyCommand command, CancellationToken cancellationToken)
    {
        var discrepancy = await discrepancies.GetByIdAsync(command.DiscrepancyId, cancellationToken).ConfigureAwait(false);
        if (discrepancy is null || (command.TransferOrderId is { } orderScope && discrepancy.TransferOrderId != orderScope))
        {
            throw EntityNotFoundException.For(nameof(TransferDiscrepancy), command.DiscrepancyId);
        }

        if (!string.Equals(discrepancy.Status, TransferDiscrepancy.PendingApproval, StringComparison.Ordinal))
        {
            throw InventoryTransferErrors.DiscrepancyResolved();
        }

        var resolution = command.Resolution.Value!;
        var order = await orders.GetByIdAsync(discrepancy.TransferOrderId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(TransferOrder), discrepancy.TransferOrderId);
        await CorrectStockAsync(order, discrepancy, resolution, cancellationToken).ConfigureAwait(false);
        discrepancy.Resolve(resolution, currentUser.UserId, clock.UtcNow);
        var orderId = order.Id;
        var discrepancyId = discrepancy.Id;
        var stillPending = await discrepancies.AnyAsync(d => d.TransferOrderId == orderId && d.Id != discrepancyId && d.Status == TransferDiscrepancy.PendingApproval, cancellationToken).ConfigureAwait(false);
        if (!stillPending)
        {
            order.Close(clock.UtcNow);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TransferDiscrepancyDto.From(discrepancy);
    }

    private async Task CorrectStockAsync(TransferOrder order, TransferDiscrepancy discrepancy, string resolution, CancellationToken cancellationToken)
    {
        var transitId = order.TransitBinId ?? throw EntityNotFoundException.For(nameof(WarehouseBin), Guid.Empty);
        var transit = await bins.GetByIdAsync(transitId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), transitId);
        var item = await items.GetByIdAsync(discrepancy.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), discrepancy.StockItemId);
        var line = await lines.GetByIdAsync(discrepancy.TransferOrderLineId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(TransferOrderLine), discrepancy.TransferOrderLineId);
        var lineId = line.Id;
        var shipped = (await lineLots.ListAsync(l => l.TransferOrderLineId == lineId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id);
        var returnBin = string.Equals(resolution, TransferDiscrepancy.ReturnedToOrigin, StringComparison.Ordinal)
            ? await SourceBinAsync(order, cancellationToken).ConfigureAwait(false)
            : null;
        var remaining = discrepancy.DiscrepancyQty;
        foreach (var lot in shipped)
        {
            var take = Math.Min(lot.Open, remaining);
            if (take <= 0m)
            {
                continue;
            }

            await MoveAsync(order, (item, transit, returnBin), (take, lot.LotId, resolution), cancellationToken).ConfigureAwait(false);
            var tracked = await lineLots.GetByIdAsync(lot.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(TransferOrderLineLot), lot.Id);
            tracked.MarkResolved(take);
            remaining -= take;
            if (remaining <= 0m)
            {
                break;
            }
        }
    }

    private async Task<WarehouseBin> SourceBinAsync(TransferOrder order, CancellationToken cancellationToken)
    {
        var source = await warehouses.GetByIdAsync(order.SourceWarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), order.SourceWarehouseId);
        return await binResolver.DefaultAsync(source, cancellationToken).ConfigureAwait(false);
    }

    private async Task MoveAsync(TransferOrder order, (StockItem Item, WarehouseBin Transit, WarehouseBin? ReturnBin) place, (decimal Quantity, Guid? LotId, string Resolution) what, CancellationToken cancellationToken)
    {
        var (item, transit, returnBin) = place;
        var (quantity, lotId, resolution) = what;
        if (returnBin is not null)
        {
            var move = new TransferOrderMove(item, transit, returnBin, order.SourceWarehouseId, quantity, lotId, TransferOrderStockMover.TransferReturn, "returned to origin");
            _ = await mover.MoveAsync(move, order, cancellationToken).ConfigureAwait(false);
            return;
        }

        var type = string.Equals(resolution, TransferDiscrepancy.CarrierClaim, StringComparison.Ordinal) ? TransferOrderStockMover.TransferCarrierClaim : TransferOrderStockMover.TransferWriteOff;
        _ = await mover.ConsumeAsync(new TransferOrderDisposal(item, transit, order.DestinationWarehouseId, quantity, lotId, type, "discrepancy resolved"), order, cancellationToken).ConfigureAwait(false);
    }
}
