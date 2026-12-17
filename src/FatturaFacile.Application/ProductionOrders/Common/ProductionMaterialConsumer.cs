// <copyright file="ProductionMaterialConsumer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Consumes components into work in progress: stock issue, movement, journal entry and line totals.</summary>
/// <param name="lines">The order lines.</param>
/// <param name="movements">The material movements.</param>
/// <param name="items">The items.</param>
/// <param name="issuer">The stock issues.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="registered">The registered.</param>
public sealed class ProductionMaterialConsumer(
    IRepository<ProductionOrderLine> lines,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<ManufacturingItem> items,
    ProductionStockIssuer issuer,
    ProductionLedger ledger,
    IRepository<ManufacturingMesConsumption> registered)
{
    /// <summary>Consumes a quantity of a component line.</summary>
    /// <param name="order">The order.</param>
    /// <param name="line">The line.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="posting">The movement type, date and lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The material movement.</returns>
    public Task<ProductionMaterialMovement> ConsumeAsync(ManufacturingProductionOrder order, ProductionOrderLine line, decimal quantity, (string Type, DateOnly Date, Guid? LotId) posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        return ConsumeCoreAsync(order, line, quantity, posting, subcontractWarehouseId: null, cancellationToken);
    }

    /// <summary>Consumes components held at a subcontractor: they were moved there when sent, so no reservation is involved.</summary>
    /// <param name="order">The order.</param>
    /// <param name="line">The component line.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="posting">The warehouse of the subcontractor and the posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The material movement.</returns>
    public Task<ProductionMaterialMovement> ConsumeSubcontractedAsync(ManufacturingProductionOrder order, ProductionOrderLine line, decimal quantity, (Guid WarehouseId, DateOnly Date) posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        return ConsumeCoreAsync(order, line, quantity, (ProductionMaterialMovement.SubcontractConsume, posting.Date, null), posting.WarehouseId, cancellationToken);
    }

    /// <summary>Consumes the backflushed lines chosen by the filter for a processed quantity.</summary>
    /// <param name="order">The order.</param>
    /// <param name="processed">The quantity processed.</param>
    /// <param name="filter">Chooses the lines.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BackflushAsync(ManufacturingProductionOrder order, decimal processed, Func<ProductionOrderLine, bool> filter, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(filter);
        return BackflushCoreAsync(order, processed, filter, date, cancellationToken);
    }

    /// <summary>Lots the operator registered on the MES board were issued then: only the rest is backflushed.</summary>
    /// <param name="lineId">The component line.</param>
    /// <param name="needed">The quantity the backflush needs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity already issued.</returns>
    private async Task<decimal> OffsetRegisteredAsync(Guid lineId, decimal needed, CancellationToken cancellationToken)
    {
        var pending = await registered.ListAsync(c => c.ProductionOrderLineId == lineId, cancellationToken).ConfigureAwait(false);
        var offset = 0m;
        foreach (var consumption in pending.Where(c => c.SettledQuantity < c.Quantity).OrderBy(c => c.ConsumedAt))
        {
            var share = Math.Min(consumption.Quantity - consumption.SettledQuantity, needed - offset);
            if (share <= 0m)
            {
                break;
            }

            consumption.SettledQuantity += share;
            registered.Update(consumption);
            offset += share;
        }

        return offset;
    }

    private async Task<ProductionMaterialMovement> ConsumeCoreAsync(ManufacturingProductionOrder order, ProductionOrderLine line, decimal quantity, (string Type, DateOnly Date, Guid? LotId) posting, Guid? subcontractWarehouseId, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(line.ItemId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        var warehouse = await issuer.RequireWarehouseAsync(subcontractWarehouseId ?? line.WarehouseId ?? order.WarehouseId, item, cancellationToken).ConfigureAwait(false);
        if (subcontractWarehouseId is null)
        {
            await issuer.ReleaseAsync(line.ReservationId, cancellationToken).ConfigureAwait(false);
            line.ReservationId = null;
            line.AllocatedQuantity = 0m;
        }

        var issued = await issuer.IssueAsync(stockItem, warehouse, quantity, posting.LotId, order, cancellationToken).ConfigureAwait(false);
        var cost = ProductionAmounts.Money(issued.Sum(m => m.TotalValuation));
        var usedLots = issued.Select(m => m.LotId).Distinct().ToList();
        var movement = new ProductionMaterialMovement
        {
            ProductionOrderId = order.Id,
            ProductionOrderLineId = line.Id,
            MovementType = posting.Type,
            ItemId = item.Id,
            WarehouseId = warehouse.Id,
            Quantity = quantity,
            UnitCost = ProductionAmounts.UnitCost(cost / quantity),
            TotalCost = cost,
            StockMovementId = issued.Count > 0 ? issued[0].Id : null,
            LotId = usedLots.Count == 1 ? usedLots[0] : null,
            PostingDate = posting.Date,
        };
        movement.JournalEntryId = await ledger.PostIssueAsync(order, cost, posting.Date, movement.Id, cancellationToken).ConfigureAwait(false);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);

        line.ConsumedQuantity = ProductionAmounts.Quantity(line.ConsumedQuantity + quantity);
        line.IssuedCost += cost;
        if (subcontractWarehouseId is null && line.OpenQuantity > 0m)
        {
            (line.ReservationId, line.AllocatedQuantity) = await issuer.ReserveAsync(stockItem, warehouse, line.OpenQuantity, line.Id, cancellationToken).ConfigureAwait(false);
        }

        lines.Update(line);
        order.ActualMaterialCost += cost;
        return movement;
    }

    private async Task BackflushCoreAsync(ManufacturingProductionOrder order, decimal processed, Func<ProductionOrderLine, bool> filter, DateOnly date, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var rows = await lines.ListAsync(l => l.ProductionOrderId == orderId && l.IssueMethod == ProductionOrderLine.Backflush, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows.Where(filter).OrderBy(l => l.Id))
        {
            var needed = ProductionAmounts.Quantity(line.QuantityPerUnit * processed);
            var quantity = needed - await OffsetRegisteredAsync(line.Id, needed, cancellationToken).ConfigureAwait(false);
            if (quantity > 0m)
            {
                _ = await ConsumeAsync(order, line, quantity, (ProductionMaterialMovement.Backflush, date, null), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
