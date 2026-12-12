// <copyright file="ConfirmPickLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="ConfirmPickLineCommand"/> (the legacy "PickConfirmationService::confirm"): a confirmation frees what the line held
/// and moves what was really picked, to the packing or shipping bin when one is given (the lists of a wave stage their goods in the staging bin
/// of the wave by default) and out of stock otherwise. A short pick leaves the difference free in its bin.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="waves">The pick waves.</param>
/// <param name="hold">The stock hold of a line.</param>
/// <param name="keeper">The keeper of the cost layers.</param>
/// <param name="shelfLife">The shelf-life guard of a pick.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmPickLineCommandHandler(
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots,
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    IRepository<PickWave> waves,
    PickStockHold hold,
    InventoryCostLayerKeeper keeper,
    PickShelfLifeGuard shelfLife,
    StockPickListDtoBuilder dtos,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ConfirmPickLineCommand, StockPickLineDto>
{
    /// <summary>
    /// The movement type recorded for a pick.
    /// </summary>
    public const string PickMovementType = "PICK";

    /// <inheritdoc/>
    public Task<StockPickLineDto> Handle(ConfirmPickLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ShelfLifeOverrideInput? OverrideOf(ShelfLifeOverrideRequest? request) =>
        request is null ? null : new ShelfLifeOverrideInput(request.ReasonCode.Value, request.JustificationNotes.Value, request.AuthorizerId.Value, request.AuthorizerPassword.Value);

    private async Task<StockPickLineDto> HandleCoreAsync(ConfirmPickLineCommand command, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(command.LineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.StockPickListId != command.PickListId)
        {
            throw EntityNotFoundException.For(nameof(StockPickLine), command.LineId);
        }

        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        if (!string.Equals(line.Status, StockPickLine.Pending, StringComparison.Ordinal))
        {
            throw InventoryErrors.PickLineIsClosed();
        }

        if (quantity > line.QuantityToPick)
        {
            throw InventoryErrors.PickedTooMuch();
        }

        await shelfLife.EnforceAsync(line, quantity, OverrideOf(command.Override), (command.SalesChannel.Value, command.IpAddress), cancellationToken).ConfigureAwait(false);
        var list = await lists.GetByIdAsync(line.StockPickListId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), line.StockPickListId);
        var now = clock.UtcNow;
        var source = await hold.FreeAsync(line, cancellationToken).ConfigureAwait(false);
        var destinationBinId = command.DestinationBinId.Value ?? await WaveStagingBinAsync(list, cancellationToken).ConfigureAwait(false);
        if (quantity > 0m)
        {
            await MoveAsync(list, line, source, quantity, destinationBinId, now, cancellationToken).ConfigureAwait(false);
        }

        line.Confirm(quantity, destinationBinId, currentUser.UserId, now);
        lines.Update(line);
        var listId = list.Id;
        var lineId = line.Id;
        var hasPending = await lines.AnyAsync(l => l.StockPickListId == listId && l.Status == StockPickLine.Pending && l.Id != lineId, cancellationToken).ConfigureAwait(false);
        list.Advance(hasPending, now);
        lists.Update(list);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await dtos.BuildLineAsync(line, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> WaveStagingBinAsync(StockPickList list, CancellationToken cancellationToken)
    {
        // Lists of a wave stage their goods in the shipping bin of the wave unless the picker names another bin.
        return list.PickWaveId is { } waveId
            ? (await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false))?.StagingBinId
            : null;
    }

    private async Task MoveAsync(StockPickList list, StockPickLine line, StockQuant source, decimal quantity, Guid? destinationBinId, DateTime now, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), line.StockItemId);
        if (line.LotId is { } lotId && await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) is { } lot)
        {
            var status = lot.EffectiveComplianceStatus(DateOnly.FromDateTime(now));
            if (lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal))
            {
                throw InventoryErrors.PickLotNotUsable(lot.LotNumber, status);
            }
        }

        if (source.QuantityAvailable < quantity)
        {
            var bin = await bins.GetByIdAsync(line.WarehouseBinId, cancellationToken).ConfigureAwait(false);
            throw InventoryErrors.NotEnoughStock(bin?.Barcode ?? string.Empty, quantity, source.QuantityAvailable, nameof(quantity));
        }

        source.Add(-quantity);
        quants.Update(source);
        if (destinationBinId is { } destinationId)
        {
            await AddToBinAsync(item, destinationId, line.LotId, quantity, cancellationToken).ConfigureAwait(false);
        }

        var unitCost = StockLedgerPoster.UnitCostOf(0m, item);
        var movement = new StockMovement(item.ProductId, destinationBinId is null ? StockMovement.Out : StockMovement.Transfer, quantity);
        movement.AssignWarehouse(list.WarehouseId);
        movement.Document(unitCost, list.OriginDocumentType, list.OriginDocumentId, $"Pick list {list.PickListNumber}");
        movement.RecordDoubleEntry(item.Id, line.WarehouseBinId, destinationBinId, line.LotId, item.Uom, InventoryMath.ValueOf(quantity, unitCost), PickMovementType);
        movement.Execute(list.OriginDocumentType, list.OriginDocumentId, currentUser.UserId, now);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        if (destinationBinId is null)
        {
            _ = await keeper.ConsumeOutboundAsync(item, movement, list.WarehouseId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AddToBinAsync(StockItem item, Guid binId, Guid? lotId, decimal quantity, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var found = (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false))
            .OrderBy(q => q.Id)
            .FirstOrDefault();
        if (found is null)
        {
            var created = new StockQuant(binId, itemId, lotId);
            created.AssignCompany(item.CompanyId);
            created.Add(quantity);
            await quants.AddAsync(created, cancellationToken).ConfigureAwait(false);
            return;
        }

        var tracked = await quants.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockQuant), found.Id);
        tracked.Add(quantity);
        quants.Update(tracked);
    }
}
