// <copyright file="StockTransferExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Moves stock from a bin to another one of the same warehouse and records the double-entry movement (the legacy
/// "DoubleEntryMovementService::executeTransfer"). The guards that depend on the caller (lots, serials, locations) are the caller's.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="guard">The count freeze and closed period guard.</param>
public sealed class StockTransferExecutor(IRepository<StockQuant> quants, IRepository<StockMovement> movements, ICurrentUserService currentUser, IDateTimeProvider clock, StockMovementGuard guard)
{
    /// <summary>
    /// Executes a transfer.
    /// </summary>
    /// <param name="transfer">The transfer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded movement.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The source bin does not hold the quantity.</exception>
    public Task<StockMovement> ExecuteAsync(StockTransfer transfer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transfer);
        return ExecuteCoreAsync(transfer, cancellationToken);
    }

    private async Task<StockQuant?> TrackedAsync(StockQuant? row, CancellationToken cancellationToken) =>
        // A record an earlier transfer of the same request wrote is tracked: that instance, with its current version, is changed.
        row is null ? null : await quants.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row;

    private async Task<StockMovement> ExecuteCoreAsync(StockTransfer transfer, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync([transfer.Source, transfer.Destination], cancellationToken).ConfigureAwait(false);
        var item = transfer.Item;
        var itemId = item.Id;
        var sourceId = transfer.Source.Id;
        var destinationId = transfer.Destination.Id;
        var quantity = transfer.Quantity;
        var lotId = transfer.LotId;
        var sourceSlot = await quants.ListAsync(q => q.WarehouseBinId == sourceId && q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false);
        var sourceQuant = await TrackedAsync(sourceSlot.OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id).FirstOrDefault(), cancellationToken).ConfigureAwait(false);
        if (sourceQuant is null || sourceQuant.QuantityAvailable < quantity)
        {
            throw InventoryErrors.NotEnoughStock(transfer.Source.Barcode, quantity, sourceQuant?.QuantityAvailable ?? 0m, "quantity");
        }

        var movedLot = lotId ?? sourceQuant.LotId;
        sourceQuant.Add(-quantity);
        quants.Update(sourceQuant);
        var destinationSlot = await quants.ListAsync(q => q.WarehouseBinId == destinationId && q.StockItemId == itemId && q.LotId == movedLot, cancellationToken).ConfigureAwait(false);
        var destinationQuant = await TrackedAsync(destinationSlot.OrderBy(q => q.Id).FirstOrDefault(), cancellationToken).ConfigureAwait(false);
        if (destinationQuant is null)
        {
            destinationQuant = new StockQuant(destinationId, itemId, movedLot);
            destinationQuant.AssignCompany(item.CompanyId);
            await quants.AddAsync(destinationQuant, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            quants.Update(destinationQuant);
        }

        destinationQuant.Add(quantity);

        var unitCost = StockLedgerPoster.UnitCostOf(transfer.UnitCost, item);
        var movement = new StockMovement(productId: null, StockMovement.Transfer, quantity);
        movement.AssignWarehouse(transfer.WarehouseId);
        movement.Document(unitCost, transfer.ReferenceType, transfer.ReferenceId, transfer.Notes);
        movement.RecordDoubleEntry(itemId, sourceId, destinationId, movedLot, item.Uom, InventoryMath.ValueOf(quantity, unitCost), transfer.MovementType);
        movement.Execute(transfer.ReferenceType, transfer.ReferenceId, currentUser.UserId, clock.UtcNow);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        return movement;
    }
}
