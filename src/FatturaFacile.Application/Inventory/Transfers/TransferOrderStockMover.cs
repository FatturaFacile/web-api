// <copyright file="TransferOrderStockMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Moves the stock of a transfer order between two bins as a double-entry movement (the legacy "DoubleEntryMovementService" for a
/// transfer). Unlike the plain transfer executor it works on the tracked stock records and saves after every movement, so a request that
/// moves the same item and lot several times (two lines of the same item, a receipt in several steps) sees its own earlier movements.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="keeper">The keeper of the cost layers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class TransferOrderStockMover(
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    InventoryCostLayerKeeper keeper,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The movement type of stock that leaves the source warehouse for the transit bin.
    /// </summary>
    public const string TransferOut = "transfer_out";

    /// <summary>
    /// The movement type of stock that leaves the transit bin for the destination warehouse.
    /// </summary>
    public const string TransferIn = "transfer_in";

    /// <summary>
    /// The type of the document the movements refer to.
    /// </summary>
    public const string DocumentType = "transfer_orders";

    /// <summary>
    /// The movement type of stock that goes back from the transit bin to the source warehouse.
    /// </summary>
    public const string TransferReturn = "transfer_return";

    /// <summary>
    /// The movement type of stock that is written off from the transit bin.
    /// </summary>
    public const string TransferWriteOff = "transfer_write_off";

    /// <summary>
    /// The movement type of stock that is claimed from the carrier and leaves the transit bin.
    /// </summary>
    public const string TransferCarrierClaim = "transfer_carrier_claim";

    /// <summary>
    /// Moves a quantity of an item between two bins.
    /// </summary>
    /// <param name="move">The movement.</param>
    /// <param name="order">The order the movement belongs to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot the stock belonged to.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The source bin does not hold the quantity.</exception>
    public Task<Guid?> MoveAsync(TransferOrderMove move, TransferOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(move);
        ArgumentNullException.ThrowIfNull(order);
        return MoveCoreAsync(move, order, cancellationToken);
    }

    /// <summary>
    /// Takes a quantity of an item out of a bin for good (a write-off or a claim against the carrier of stock lost in transit); the cost
    /// layers are consumed.
    /// </summary>
    /// <param name="disposal">The disposal.</param>
    /// <param name="order">The order the movement belongs to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot that was taken.</returns>
    public Task<Guid?> ConsumeAsync(TransferOrderDisposal disposal, TransferOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(disposal);
        ArgumentNullException.ThrowIfNull(order);
        return ConsumeCoreAsync(disposal, order, cancellationToken);
    }

    private async Task<StockQuant> TrackedAsync(Guid id, CancellationToken cancellationToken) =>
        await quants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FatturaFacile.Domain.Exceptions.EntityNotFoundException.For(nameof(StockQuant), id);

    private async Task<Guid?> MoveCoreAsync(TransferOrderMove move, TransferOrder order, CancellationToken cancellationToken)
    {
        var (item, source, destination, warehouseId, quantity, lotId, movementType, note) = move;
        var itemId = item.Id;
        var sourceId = source.Id;
        var destinationId = destination.Id;
        var slot = await quants.ListAsync(q => q.WarehouseBinId == sourceId && q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false);
        var found = slot.OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id).FirstOrDefault();
        if (found is null || found.QuantityAvailable < quantity)
        {
            throw InventoryErrors.NotEnoughStock(source.Barcode, quantity, found?.QuantityAvailable ?? 0m);
        }

        var movedLot = lotId ?? found.LotId;
        var sourceQuant = await TrackedAsync(found.Id, cancellationToken).ConfigureAwait(false);
        sourceQuant.Add(-quantity);
        var targets = await quants.ListAsync(q => q.WarehouseBinId == destinationId && q.StockItemId == itemId && q.LotId == movedLot, cancellationToken).ConfigureAwait(false);
        var target = targets.OrderBy(q => q.Id).FirstOrDefault();
        StockQuant destinationQuant;
        if (target is null)
        {
            destinationQuant = new StockQuant(destinationId, itemId, movedLot);
            destinationQuant.AssignCompany(item.CompanyId);
            await quants.AddAsync(destinationQuant, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            destinationQuant = await TrackedAsync(target.Id, cancellationToken).ConfigureAwait(false);
        }

        destinationQuant.Add(quantity);
        var unitCost = StockLedgerPoster.UnitCostOf(0m, item);
        var movement = new StockMovement(productId: null, StockMovement.Transfer, quantity);
        movement.AssignWarehouse(warehouseId);
        movement.Document(unitCost, DocumentType, order.Id, $"Transfer order {order.TransferNumber}: {note}");
        movement.RecordDoubleEntry(itemId, sourceId, destinationId, movedLot, item.Uom, InventoryMath.ValueOf(quantity, unitCost), movementType);
        movement.Execute(DocumentType, order.Id, currentUser.UserId, clock.UtcNow);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return movedLot;
    }

    private async Task<Guid?> ConsumeCoreAsync(TransferOrderDisposal disposal, TransferOrder order, CancellationToken cancellationToken)
    {
        var (item, source, warehouseId, quantity, lotId, movementType, note) = disposal;
        var itemId = item.Id;
        var sourceId = source.Id;
        var slot = await quants.ListAsync(q => q.WarehouseBinId == sourceId && q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false);
        var found = slot.OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id).FirstOrDefault();
        if (found is null || found.QuantityAvailable < quantity)
        {
            throw InventoryErrors.NotEnoughStock(source.Barcode, quantity, found?.QuantityAvailable ?? 0m);
        }

        var takenLot = lotId ?? found.LotId;
        var sourceQuant = await TrackedAsync(found.Id, cancellationToken).ConfigureAwait(false);
        sourceQuant.Add(-quantity);
        var unitCost = StockLedgerPoster.UnitCostOf(0m, item);
        var movement = new StockMovement(productId: null, StockMovement.Out, quantity);
        movement.AssignWarehouse(warehouseId);
        movement.Document(unitCost, DocumentType, order.Id, $"Transfer order {order.TransferNumber}: {note}");
        movement.RecordDoubleEntry(itemId, sourceId, destinationBinId: null, takenLot, item.Uom, InventoryMath.ValueOf(quantity, unitCost), movementType);
        movement.Execute(DocumentType, order.Id, currentUser.UserId, clock.UtcNow);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        _ = await keeper.ConsumeOutboundAsync(item, movement, warehouseId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return takenLot;
    }
}
