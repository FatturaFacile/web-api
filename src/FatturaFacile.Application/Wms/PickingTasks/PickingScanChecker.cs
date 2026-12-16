// <copyright file="PickingScanChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Checks one scan of the guided sequence of a stop: the bin, then the item or its lot, then the cart compartment.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="slots">The cart compartments.</param>
/// <param name="allocations">The shares of the batch stops.</param>
public sealed class PickingScanChecker(
    IRepository<WarehouseBin> bins,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<PickingCartSlot> slots,
    IRepository<PickingTaskLineAllocation> allocations)
{
    /// <summary>Checks a scan.</summary>
    /// <param name="stop">The stop.</param>
    /// <param name="step">The step: location, item or slot.</param>
    /// <param name="barcode">The scanned text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the scan is right and what to scan next.</returns>
    public Task<PickingScanResultDto> CheckAsync(PickingTaskLine stop, string step, string barcode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stop);
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(barcode);
        return CheckCoreAsync(stop, step, barcode, cancellationToken);
    }

    private static string Fold(string? text) => (text ?? string.Empty).Trim().ToUpperInvariant();

    private async Task<PickingScanResultDto> CheckCoreAsync(PickingTaskLine stop, string step, string barcode, CancellationToken cancellationToken)
    {
        var code = Fold(barcode);
        var slotIds = await SlotIdsAsync(stop, cancellationToken).ConfigureAwait(false);
        var needsSlot = slotIds.Count > 0;
        var matches = step switch
        {
            "location" => await LocationCodesAsync(stop, cancellationToken).ConfigureAwait(false),
            "item" => await ItemCodesAsync(stop, cancellationToken).ConfigureAwait(false),
            "slot" => await SlotCodesAsync(slotIds, cancellationToken).ConfigureAwait(false),
            _ => [],
        };
        var valid = code.Length > 0 && matches.Contains(code, StringComparer.Ordinal);
        var next = step switch
        {
            "location" => "item",
            "item" when needsSlot => "slot",
            _ => null,
        };
        var slotReason = needsSlot ? "wrong_slot" : "slot_not_required";
        var reason = valid
            ? null
            : step switch
            {
                "location" => "wrong_location",
                "item" => "wrong_item",
                "slot" => slotReason,
                _ => "unknown_step",
            };
        return new PickingScanResultDto(valid, step, valid ? next : step, reason);
    }

    private async Task<IReadOnlyList<Guid>> SlotIdsAsync(PickingTaskLine stop, CancellationToken cancellationToken)
    {
        if (stop.TargetCartSlotId is { } own)
        {
            return [own];
        }

        var stopId = stop.Id;
        var shares = await allocations.ListAsync(a => a.PickingTaskLineId == stopId && a.TargetCartSlotId != null, cancellationToken).ConfigureAwait(false);
        return [.. shares.Select(a => a.TargetCartSlotId).OfType<Guid>()];
    }

    private async Task<IReadOnlyList<string>> LocationCodesAsync(PickingTaskLine stop, CancellationToken cancellationToken)
    {
        var bin = await bins.GetByIdAsync(stop.SourceBinId, cancellationToken).ConfigureAwait(false);
        return bin is null ? [] : [Fold(bin.Barcode), Fold(bin.Code)];
    }

    private async Task<IReadOnlyList<string>> ItemCodesAsync(PickingTaskLine stop, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(stop.StockItemId, cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return [];
        }

        var codes = new List<string?> { item.BarcodeEan13, item.BarcodeCustom, item.Sku };
        if (stop.LotId is { } lotId && await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) is { } lot)
        {
            codes.Add(lot.LotNumber);
        }

        return [.. codes.Where(c => !string.IsNullOrEmpty(c)).Select(Fold)];
    }

    private async Task<IReadOnlyList<string>> SlotCodesAsync(IReadOnlyList<Guid> slotIds, CancellationToken cancellationToken)
    {
        var rows = await slots.ListAsync(s => slotIds.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        return [.. rows.SelectMany(s => new[] { Fold(s.Barcode), Fold(s.SlotCode) })];
    }
}
