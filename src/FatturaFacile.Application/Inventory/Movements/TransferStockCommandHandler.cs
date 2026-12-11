// <copyright file="TransferStockCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Handles <see cref="TransferStockCommand"/> (the legacy "DoubleEntryMovementService@executeTransfer" for a move between two
/// bins). The inventory freeze of a count, the closing of an inventory period, the valuation layers and the audit entry belong
/// to later inventory slices, and a serial number is only checked, not moved.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="quants">The stock records.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class TransferStockCommandHandler(
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    BinLocator locator,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<TransferStockCommand, StockMovementDto>
{
    private static readonly string[] QuarantineZones = ["quarantine", "scrap_expired"];

    /// <inheritdoc/>
    public Task<StockMovementDto> Handle(TransferStockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsQuarantineArea(BinLocation location, WarehouseBin bin) =>
        QuarantineZones.Contains(location.ZoneType, StringComparer.Ordinal) || QuarantineZones.Contains(bin.BinType, StringComparer.Ordinal);

    private async Task<StockMovementDto> HandleCoreAsync(TransferStockCommand command, CancellationToken cancellationToken)
    {
        var itemId = command.StockItemId.Value!.Value;
        var warehouseId = command.WarehouseId.Value!.Value;
        var sourceId = command.SourceBinId.Value!.Value;
        var destinationId = command.DestinationBinId.Value!.Value;
        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var locations = await locator.LocateAsync([sourceId, destinationId], cancellationToken).ConfigureAwait(false);
        if (!locations.TryGetValue(sourceId, out var sourceLocation) || !locations.TryGetValue(destinationId, out var destinationLocation)
            || sourceLocation.WarehouseId != warehouseId || destinationLocation.WarehouseId != warehouseId)
        {
            throw InventoryErrors.TransferBinsOutside();
        }

        var source = await bins.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), sourceId);
        var destination = await bins.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), destinationId);
        var quarantineArea = IsQuarantineArea(destinationLocation, destination);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        await CheckLotAsync(command.StockLotId.Value, quarantineArea, today, cancellationToken).ConfigureAwait(false);
        await CheckSerialAsync(command.StockSerialNumberId.Value, quarantineArea, today, cancellationToken).ConfigureAwait(false);

        var lotId = command.StockLotId.Value;
        var sourceSlot = await quants.ListAsync(q => q.WarehouseBinId == sourceId && q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false);
        var sourceQuant = sourceSlot.OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id).FirstOrDefault();
        if (sourceQuant is null || sourceQuant.QuantityAvailable < quantity)
        {
            throw InventoryErrors.NotEnoughStock(source.Barcode, quantity, sourceQuant?.QuantityAvailable ?? 0m, "quantity");
        }

        var movedLot = lotId ?? sourceQuant.LotId;
        sourceQuant.Add(-quantity);
        quants.Update(sourceQuant);
        var destinationSlot = await quants.ListAsync(q => q.WarehouseBinId == destinationId && q.StockItemId == itemId && q.LotId == movedLot, cancellationToken).ConfigureAwait(false);
        var destinationQuant = destinationSlot.OrderBy(q => q.Id).FirstOrDefault();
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

        var unitCost = StockLedgerPoster.UnitCostOf(command.UnitCost.Value ?? 0m, item);
        var movement = new StockMovement(productId: null, StockMovement.Transfer, quantity);
        movement.AssignWarehouse(warehouseId);
        movement.Document(unitCost, command.ReferenceType.Value, command.ReferenceId.Value, command.Notes.Value);
        movement.RecordDoubleEntry(itemId, sourceId, destinationId, movedLot, item.Uom, InventoryMath.ValueOf(quantity, unitCost), StockMovement.InternalTransfer);
        movement.Execute(command.ReferenceType.Value, command.ReferenceId.Value, currentUser.UserId, clock.UtcNow);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        return StockMovementDtoFactory.From(movement, item, source, destination);
    }

    private async Task CheckLotAsync(Guid? lotId, bool quarantineArea, DateOnly today, CancellationToken cancellationToken)
    {
        if (lotId is not { } id || await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } lot)
        {
            return;
        }

        var status = lot.EffectiveComplianceStatus(today);
        if ((lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal)) && !quarantineArea)
        {
            throw InventoryErrors.RestrictedLot(lot.LotNumber, status);
        }
    }

    private async Task CheckSerialAsync(Guid? serialId, bool quarantineArea, DateOnly today, CancellationToken cancellationToken)
    {
        if (serialId is not { } id || await serials.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } serial)
        {
            return;
        }

        var status = string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus;
        var scrapped = string.Equals(serial.Status, "scrapped", StringComparison.Ordinal);
        if ((scrapped || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal)) && !quarantineArea)
        {
            throw InventoryErrors.RestrictedSerial(serial.SerialNumber, scrapped ? "scrapped" : status);
        }

        await CheckLotAsync(serial.LotId, quarantineArea, today, cancellationToken).ConfigureAwait(false);
    }
}
