// <copyright file="ProductionSecondaryOutputReceiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Costing;

/// <summary>Receives a co-product or by-product into stock and takes its value out of work in progress.</summary>
/// <param name="items">The manufacturing items.</param>
/// <param name="movements">The order movements.</param>
/// <param name="issuer">The stock lookups.</param>
/// <param name="receiver">The stock receipt.</param>
/// <param name="ledger">The accounting.</param>
public sealed class ProductionSecondaryOutputReceiver(
    IRepository<ManufacturingItem> items,
    IRepository<ProductionMaterialMovement> movements,
    ProductionStockIssuer issuer,
    ProductionStockReceiver receiver,
    ProductionLedger ledger)
{
    /// <summary>Receives the output; adds its value to the received value of the order. Not saved.</summary>
    /// <param name="order">The order.</param>
    /// <param name="itemId">The received item.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="value">The value of the quantity.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid?> ReceiveAsync(ManufacturingProductionOrder order, Guid itemId, decimal quantity, decimal value, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ReceiveCoreAsync(order, itemId, ProductionAmounts.Quantity(quantity), ProductionAmounts.Money(value), date, cancellationToken);
    }

    private async Task<Guid?> ReceiveCoreAsync(ManufacturingProductionOrder order, Guid itemId, decimal quantity, decimal value, DateOnly date, CancellationToken cancellationToken)
    {
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        var warehouse = await issuer.RequireWarehouseAsync(order.ReceiptWarehouseId, item, cancellationToken).ConfigureAwait(false);
        var unitCost = ProductionAmounts.UnitCost(value / quantity);
        var lot = string.Equals(stockItem.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal) ? order.OrderNumber : null;
        var received = await receiver.ReceiveAsync(order, stockItem, warehouse, new ProductionOutput(quantity, unitCost, date, lot, []), cancellationToken).ConfigureAwait(false);
        var movement = new ProductionMaterialMovement
        {
            ProductionOrderId = order.Id,
            MovementType = ProductionMaterialMovement.Receipt,
            ItemId = item.Id,
            WarehouseId = warehouse.Id,
            Quantity = quantity,
            UnitCost = unitCost,
            TotalCost = value,
            StockMovementId = received.Movements[0].Id,
            LotId = received.LotId,
            PostingDate = date,
        };
        movement.JournalEntryId = await ledger.PostReceiptAsync(order, value, date, movement.Id, cancellationToken).ConfigureAwait(false);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        order.ReceivedValue += value;
        return movement.JournalEntryId;
    }
}
