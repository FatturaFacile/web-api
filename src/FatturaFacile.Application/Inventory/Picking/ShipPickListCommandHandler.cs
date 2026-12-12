// <copyright file="ShipPickListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Waves;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="ShipPickListCommand"/> (the legacy "ShipmentConfirmationService::confirm"): the delivery note is issued through the
/// sales flow for exactly what was picked, the goods leave the staging bins they were taken to, the packing lists of the pick list are
/// linked to the note, the reservations behind the picks are fulfilled and the wave is completed when all its lists are done.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="orderLines">The sales order line store.</param>
/// <param name="shipper">The service that ships a sales order.</param>
/// <param name="ledger">The stock ledger poster.</param>
/// <param name="reservations">The stock reservations.</param>
/// <param name="packingLists">The packing lists.</param>
/// <param name="waveCloser">The wave closer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ShipPickListCommandHandler(
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    SalesOrderShipper shipper,
    StockLedgerPoster ledger,
    IRepository<StockReservation> reservations,
    IRepository<StockPackingList> packingLists,
    PickWaveCloser waveCloser,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ShipPickListCommand, ShipPickListResultDto>
{
    /// <summary>
    /// The movement type recorded when the staged goods leave with the delivery note.
    /// </summary>
    public const string ShipMovementType = "SHIP";

    /// <inheritdoc/>
    public Task<ShipPickListResultDto> Handle(ShipPickListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, decimal> PickedByProduct(List<StockPickLine> picked, Dictionary<Guid, StockItem> stock)
    {
        var perProduct = new Dictionary<Guid, decimal>();
        foreach (var line in picked)
        {
            var productId = stock[line.StockItemId].ProductId ?? throw InventoryShipmentErrors.ItemIsNoProduct();
            perProduct[productId] = InventoryMath.Quantity(perProduct.GetValueOrDefault(productId) + line.QuantityPicked);
        }

        return perProduct;
    }

    private async Task<ShipPickListResultDto> HandleCoreAsync(ShipPickListCommand command, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), command.Id);
        if (!string.Equals(list.Status, StockPickList.Completed, StringComparison.Ordinal) || list.ShippedAt is not null)
        {
            throw InventoryShipmentErrors.ListNotShippable(list.Status);
        }

        if (!string.Equals(list.OriginDocumentType, SalesOrderStockReserver.ReservedForType, StringComparison.Ordinal) || list.OriginDocumentId is not { } orderId)
        {
            throw InventoryShipmentErrors.ListNotOfSalesOrder();
        }

        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SalesOrder), orderId);
        var listId = list.Id;
        var picked = (await lines.ListAsync(l => l.StockPickListId == listId && l.QuantityPicked > 0m, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.SequenceNumber).ToList();
        if (picked.Count == 0)
        {
            throw InventoryShipmentErrors.NothingPickedOn(list.PickListNumber);
        }

        if (picked.Exists(l => l.DestinationBinId is null))
        {
            throw InventoryShipmentErrors.PicksWithoutStaging();
        }

        var itemIds = picked.Select(l => l.StockItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var plan = ShipmentLinePlanner.Plan(await orderLines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false), PickedByProduct(picked, stock));

        var note = await shipper.ShipAsync(
            order,
            plan.ToDictionary(p => p.Item.Id.ToString(), p => p.Quantity, StringComparer.Ordinal),
            new DeliveryNoteTransport(WarehouseId: list.WarehouseId),
            cancellationToken).ConfigureAwait(false);
        await IssueStagedGoodsAsync(list, picked, stock, note, cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        list.MarkShipped(note.Id, now);
        lists.Update(list);
        await LinkPackingListsAsync(listId, note, cancellationToken).ConfigureAwait(false);
        await FulfilReservationsAsync(picked, cancellationToken).ConfigureAwait(false);
        if (list.PickWaveId is { } waveId)
        {
            _ = await waveCloser.CloseIfDoneAsync(waveId, listId, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ShipPickListResultDto(
            listId,
            StockPickList.Shipped,
            note.Id,
            note.DdtNumber,
            order.Id,
            [.. plan.Select(p => new ShippedLineDto(p.Item.Id, p.Item.ProductId, p.Quantity))]);
    }

    private async Task IssueStagedGoodsAsync(StockPickList list, List<StockPickLine> picked, Dictionary<Guid, StockItem> stock, DeliveryNote note, CancellationToken cancellationToken)
    {
        var binIds = picked.Select(l => l.DestinationBinId!.Value).Distinct().ToArray();
        var barcodes = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.Barcode);
        foreach (var group in picked.GroupBy(l => (l.StockItemId, Bin: l.DestinationBinId!.Value, l.LotId)))
        {
            var quantity = InventoryMath.Quantity(group.Sum(l => l.QuantityPicked));
            _ = await ledger.PostAsync(
                new StockPosting(
                    stock[group.Key.StockItemId],
                    group.Key.Bin,
                    barcodes.GetValueOrDefault(group.Key.Bin, string.Empty),
                    list.WarehouseId,
                    -quantity,
                    0m,
                    group.Key.LotId,
                    DocumentTypes.DeliveryNote,
                    note.Id,
                    string.Format(CultureInfo.InvariantCulture, "Pick list {0}", list.PickListNumber),
                    ShipMovementType),
                currentUser.UserId,
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task LinkPackingListsAsync(Guid listId, DeliveryNote note, CancellationToken cancellationToken)
    {
        foreach (var packing in await packingLists.ListAsync(p => p.StockPickListId == listId && p.DeliveryNoteId == null, cancellationToken).ConfigureAwait(false))
        {
            packing.LinkDeliveryNote(note.Id);
            packingLists.Update(packing);
            note.SetTransportDetails(transportReason: null, goodsAppearance: null, packagesCount: Math.Max(1, packing.TotalPackages));
            note.SetWeights(grossWeightKg: packing.TotalWeightKg, netWeightKg: packing.NetWeightKg);
        }
    }

    private async Task FulfilReservationsAsync(List<StockPickLine> picked, CancellationToken cancellationToken)
    {
        var reservationIds = picked.Where(l => l.StockReservationId is not null).Select(l => l.StockReservationId!.Value).Distinct().ToArray();
        if (reservationIds.Length == 0)
        {
            return;
        }

        foreach (var reservation in await reservations.ListAsync(r => reservationIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
        {
            if (reservation.IsActive)
            {
                reservation.Fulfil();
                reservations.Update(reservation);
            }
        }
    }
}
