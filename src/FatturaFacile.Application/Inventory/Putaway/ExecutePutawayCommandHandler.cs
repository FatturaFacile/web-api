// <copyright file="ExecutePutawayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Movements;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="ExecutePutawayCommand"/> (the legacy "PutawayService::putAway"): the stock moves from its receiving or staging
/// bin to the destination bin (or else the best suggestion) as a transfer of type "PUTAWAY". Stock in quarantine, a destination that
/// is locked, does not take putaway, is in another warehouse or lacks the capacity, and missing stock are refused with 422. The
/// freeze of a count is not checked here yet, as for the other stock transfers.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="capacity">The capacity service.</param>
/// <param name="suggester">The putaway suggester.</param>
/// <param name="executor">The executor of the transfer.</param>
public sealed class ExecutePutawayCommandHandler(
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<Warehouse> warehouses,
    BinLocator locator,
    WarehouseCapacityService capacity,
    PutawaySuggester suggester,
    StockTransferExecutor executor)
    : IRequestHandler<ExecutePutawayCommand, StockMovementDto>
{
    /// <summary>
    /// The movement type recorded for a putaway.
    /// </summary>
    public const string PutawayMovementType = "PUTAWAY";

    /// <inheritdoc/>
    public Task<StockMovementDto> Handle(ExecutePutawayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockMovementDto> HandleCoreAsync(ExecutePutawayCommand command, CancellationToken cancellationToken)
    {
        var sourceId = command.SourceBinId.Value!.Value;
        var itemId = command.StockItemId.Value!.Value;
        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        var source = await bins.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), sourceId);
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var destination = command.DestinationBinId.Value is { } destinationId
            ? await bins.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), destinationId)
            : null;

        var sourceLocations = await locator.LocateAsync([sourceId], cancellationToken).ConfigureAwait(false);
        var sourceZone = sourceLocations.TryGetValue(sourceId, out var sourceLocation) ? sourceLocation : throw InventoryErrors.PutawayFromUnlocatedBin();
        if (string.Equals(sourceZone.ZoneType, "quarantine", StringComparison.Ordinal))
        {
            throw InventoryErrors.PutawayOfQuarantine();
        }

        var warehouse = await warehouses.GetByIdAsync(sourceZone.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), sourceZone.WarehouseId);
        destination ??= await BestBinAsync(warehouse, item, quantity, sourceId, cancellationToken).ConfigureAwait(false);
        await EnsureStorableAsync(warehouse, destination, item, quantity, cancellationToken).ConfigureAwait(false);

        var transfer = new StockTransfer(
            item,
            source,
            destination,
            warehouse.Id,
            quantity,
            command.LotId.Value,
            UnitCost: 0m,
            PutawayMovementType,
            ReferenceType: null,
            ReferenceId: null,
            $"Putaway {source.Barcode} -> {destination.Barcode}");
        var movement = await executor.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false);
        return StockMovementDtoFactory.From(movement, item, source, destination);
    }

    private async Task<WarehouseBin> BestBinAsync(Warehouse warehouse, StockItem item, decimal quantity, Guid sourceId, CancellationToken cancellationToken)
    {
        var suggestions = await suggester.SuggestAsync(warehouse, item, quantity, SuggestPutawayQueryValidator.MaximumLimit, PutawayContext.Empty, cancellationToken).ConfigureAwait(false);
        var best = suggestions.FirstOrDefault(s => s.BinId != sourceId)
            ?? throw InventoryErrors.PutawayWithoutBin(warehouse.Name, quantity, item.Sku);
        return await bins.GetByIdAsync(best.BinId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), best.BinId);
    }

    private async Task EnsureStorableAsync(Warehouse warehouse, WarehouseBin destination, StockItem item, decimal quantity, CancellationToken cancellationToken)
    {
        var located = await locator.LocateAsync([destination.Id], cancellationToken).ConfigureAwait(false);
        if (!located.TryGetValue(destination.Id, out var location) || location.WarehouseId != warehouse.Id)
        {
            throw InventoryErrors.PutawayToOtherWarehouse();
        }

        if (destination.IsLocked
            || !PutawayRule.BinTypes.Contains(destination.BinType, StringComparer.Ordinal)
            || WarehouseZone.BlockedTypes.Contains(location.ZoneType, StringComparer.Ordinal))
        {
            throw InventoryErrors.PutawayBinNotStorable(destination.Barcode);
        }

        var described = await capacity.DescribeAsync([destination], cancellationToken).ConfigureAwait(false);
        if (!WarehouseCapacityService.Fits(destination, item, quantity, described[0].Occupancy))
        {
            throw InventoryErrors.PutawayBinFull(destination.Barcode, quantity, item.Sku);
        }
    }
}
