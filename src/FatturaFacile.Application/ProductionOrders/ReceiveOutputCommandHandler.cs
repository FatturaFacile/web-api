// <copyright file="ReceiveOutputCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ReceiveOutputCommand"/>: stock receipt at standard cost, out of work in progress.</summary>
/// <param name="store">The orders.</param>
/// <param name="items">The items.</param>
/// <param name="operations">The operations.</param>
/// <param name="movements">The material movements.</param>
/// <param name="consumer">The consumption.</param>
/// <param name="issuer">The warehouses and stock items.</param>
/// <param name="receiver">The stock receipt.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveOutputCommandHandler(
    ProductionOrderStore store,
    IRepository<ManufacturingItem> items,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionMaterialMovement> movements,
    ProductionMaterialConsumer consumer,
    ProductionStockIssuer issuer,
    ProductionStockReceiver receiver,
    ProductionLedger ledger,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveOutputCommand, MaterialMovementDto>
{
    /// <inheritdoc/>
    public Task<MaterialMovementDto> Handle(ReceiveOutputCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaterialMovementDto> HandleCoreAsync(ReceiveOutputCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var quantity = ProductionAmounts.Quantity(request.Quantity.Value!.Value);
        var open = order.TargetQuantity - order.CompletedQuantity;
        if (quantity > open)
        {
            throw ProductionOrderErrors.ReceiptExceeds(open);
        }

        var item = await items.GetByIdAsync(order.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        var warehouse = await issuer.RequireWarehouseAsync(request.WarehouseId.Value ?? order.ReceiptWarehouseId, item, cancellationToken).ConfigureAwait(false);

        // Components not tied to an operation of the order are consumed by the receipt.
        var id = order.Id;
        var sequences = (await operations.ListAsync(o => o.ProductionOrderId == id, cancellationToken).ConfigureAwait(false)).Select(o => o.Sequence).ToHashSet();
        await consumer.BackflushAsync(order, quantity, l => l.OperationSequence is not { } step || !sequences.Contains(step), date, cancellationToken).ConfigureAwait(false);

        var generated = request.GenerateLot.Value == true ? order.OrderNumber : null;
        var lotNumber = string.IsNullOrEmpty(request.LotNumber.Value) ? generated : request.LotNumber.Value;
        var unitCost = order.StandardUnitCost;
        var value = ProductionAmounts.Money(unitCost * quantity);
        var output = new ProductionOutput(quantity, unitCost, date, lotNumber, request.SerialNumbers.Value ?? []);
        var received = await receiver.ReceiveAsync(order, stockItem, warehouse, output, cancellationToken).ConfigureAwait(false);
        var movement = new ProductionMaterialMovement
        {
            ProductionOrderId = id,
            MovementType = ProductionMaterialMovement.Receipt,
            ItemId = item.Id,
            WarehouseId = warehouse.Id,
            Quantity = quantity,
            UnitCost = ProductionAmounts.UnitCost(unitCost),
            TotalCost = value,
            StockMovementId = received.Movements[0].Id,
            LotId = received.LotId,
            SerialNumberIds = received.SerialIds,
            PostingDate = date,
        };
        movement.JournalEntryId = await ledger.PostReceiptAsync(order, value, date, movement.Id, cancellationToken).ConfigureAwait(false);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        if (received.LotId is { } lotId)
        {
            await receiver.LinkAsync(lotId, await ComponentLotsAsync(id, cancellationToken).ConfigureAwait(false), id, cancellationToken).ConfigureAwait(false);
        }

        order.CompletedQuantity += quantity;
        order.ReceivedValue += value;
        store.Touch(order);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaterialMovementDto>(movement);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ComponentLotsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var used = await movements.ListAsync(m => m.ProductionOrderId == orderId && m.MovementType != ProductionMaterialMovement.Receipt && m.LotId != null, cancellationToken).ConfigureAwait(false);
        return used.GroupBy(m => m.LotId!.Value).ToDictionary(g => g.Key, g => g.Sum(m => m.Quantity));
    }
}
