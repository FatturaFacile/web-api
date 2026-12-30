// <copyright file="StockLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Posts a stock correction: changes the quant of the bin, item and lot and records the double-entry movement (the legacy
/// "DoubleEntryMovementService" for an adjustment, without the valuation layers, the freeze and period-closing guards and the
/// audit entry, which belong to later inventory slices). The caller saves the changes.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="keeper">The keeper of the cost layers.</param>
/// <param name="clock">The clock.</param>
public sealed class StockLedgerPoster(IRepository<StockQuant> quants, IRepository<StockMovement> movements, InventoryCostLayerKeeper keeper, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the unit cost to value a movement with: the cost given, else the moving average cost of the item, else its standard
    /// cost.
    /// </summary>
    /// <param name="given">The cost given by the caller.</param>
    /// <param name="item">The stock item.</param>
    /// <returns>The unit cost.</returns>
    public static decimal UnitCostOf(decimal given, StockItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var fallback = item.CurrentMovingAverageCost > 0m ? item.CurrentMovingAverageCost : item.StandardCost;
        return InventoryMath.Quantity(given > 0m ? given : fallback);
    }

    /// <summary>
    /// Posts one correction.
    /// </summary>
    /// <param name="posting">The correction.</param>
    /// <param name="userId">The user that executes the movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement that was recorded.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A removal needs more stock than the bin has available.</exception>
    public Task<StockMovement> PostAsync(StockPosting posting, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(posting);
        return PostCoreAsync(posting, userId, cancellationToken);
    }

    private async Task<StockMovement> PostCoreAsync(StockPosting posting, Guid? userId, CancellationToken cancellationToken)
    {
        var item = posting.Item;
        var quantity = InventoryMath.Quantity(Math.Abs(posting.QuantityDelta));
        var inbound = posting.QuantityDelta > 0m;
        var slot = await quants.ListAsync(
            q => q.WarehouseBinId == posting.BinId && q.StockItemId == item.Id && (posting.LotId == null || q.LotId == posting.LotId),
            cancellationToken).ConfigureAwait(false);

        if (inbound)
        {
            var quant = slot.FirstOrDefault(q => q.LotId == posting.LotId);
            if (quant is null)
            {
                quant = new StockQuant(posting.BinId, item.Id, posting.LotId);
                quant.AssignCompany(item.CompanyId);
                quant.Add(quantity);
                await quants.AddAsync(quant, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                // Changed before it is marked: an instance that is already tracked takes the values of this moment.
                quant.Add(quantity);
                quants.Update(quant);
            }
        }
        else
        {
            var quant = slot.OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id).FirstOrDefault();
            if (quant is null || quant.QuantityAvailable < quantity)
            {
                throw InventoryErrors.NotEnoughStock(posting.BinBarcode, quantity, quant?.QuantityAvailable ?? 0m);
            }

            quant.Add(-quantity);
            quants.Update(quant);
        }

        var unitCost = UnitCostOf(posting.UnitCost, item);
        var movement = new StockMovement(item.ProductId, inbound ? StockMovement.In : StockMovement.Out, quantity);
        movement.AssignWarehouse(posting.WarehouseId);
        movement.Document(unitCost, posting.OriginType, posting.OriginId, posting.Notes);
        movement.RecordDoubleEntry(
            item.Id,
            inbound ? null : posting.BinId,
            inbound ? posting.BinId : null,
            posting.LotId,
            item.Uom,
            InventoryMath.ValueOf(quantity, unitCost),
            posting.MovementType ?? (inbound ? StockMovement.AdjustmentIn : StockMovement.AdjustmentOut));
        movement.Execute(posting.OriginType, posting.OriginId, userId, clock.UtcNow);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        // A release from quarantine is a move between bins written as two movements: the cost layers stay as they are.
        if (InventoryCostLayerKeeper.MovesBetweenBins(movement))
        {
            return movement;
        }

        if (inbound)
        {
            _ = await keeper.RecordInboundAsync(item, movement, posting.WarehouseId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _ = await keeper.ConsumeOutboundAsync(item, movement, posting.WarehouseId, cancellationToken).ConfigureAwait(false);
        }

        return movement;
    }
}
