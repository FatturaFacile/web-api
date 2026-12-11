// <copyright file="AddRepairPartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="AddRepairPartCommand"/> (the legacy "RepairOrderService::addPart"): the part leaves its bin as a
/// "repair_consumption" movement and its value is the one of the movement, so stock and repair agree.
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="lines">The spare parts.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="poster">The stock ledger poster.</param>
/// <param name="currentUser">The current user.</param>
public sealed class AddRepairPartCommandHandler(
    IRepository<RepairOrder> repairs,
    IRepository<RepairOrderLine> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    StockLedgerPoster poster,
    ICurrentUserService currentUser)
    : IRequestHandler<AddRepairPartCommand, RepairOrderLineDto>
{
    /// <summary>
    /// The movement type recorded for a spare part.
    /// </summary>
    public const string RepairMovementType = "repair_consumption";

    /// <summary>
    /// The type of the document a repair movement refers to.
    /// </summary>
    public const string RepairDocumentType = "repair_orders";

    /// <inheritdoc/>
    public Task<RepairOrderLineDto> Handle(AddRepairPartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RepairOrderLineDto> HandleCoreAsync(AddRepairPartCommand command, CancellationToken cancellationToken)
    {
        var repair = await repairs.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(RepairOrder), command.Id);
        if (RepairOrder.ClosedForParts.Contains(repair.Status, StringComparer.Ordinal))
        {
            throw InventoryRepairErrors.NoMoreParts(repair.Status);
        }

        var itemId = command.StockItemId.Value!.Value;
        var binId = command.SourceBinId.Value!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var bin = await bins.GetByIdAsync(binId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), binId);
        var located = await locator.LocateAsync([bin.Id], cancellationToken).ConfigureAwait(false);
        if (!located.TryGetValue(bin.Id, out var place))
        {
            throw InventoryRepairErrors.BinUnlocated();
        }

        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        var lotId = command.LotId.Value;
        var posting = new StockPosting(item, bin.Id, bin.Barcode, place.WarehouseId, -quantity, 0m, lotId, RepairDocumentType, repair.Id, Notes: null, RepairMovementType);
        var movement = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        var total = InventoryMath.Amount(quantity * movement.UnitCost);
        var line = new RepairOrderLine(repair.Id, item.Id, lotId, quantity, movement.UnitCost, total, movement.Id);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        repair.AddPartsAmount(total);
        repairs.Update(repair);
        return RepairOrderLineDto.From(line);
    }
}
