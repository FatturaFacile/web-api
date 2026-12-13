// <copyright file="TransferWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Transfers: a bin to bin move ("move") and the shipment and receipt of a transfer order ("ship", "receive").
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="orders">The transfer orders.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="executor">The stock transfer executor.</param>
/// <param name="sender">The command sender.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of three legs.")]
public sealed class TransferWorkflow(
    ScanFlowSupport support,
    IRepository<TransferOrder> orders,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    StockTransferExecutor executor,
    ISender sender,
    IDateTimeProvider clock) : IScanWorkflow
{
    private const string Move = "move";

    private const string Ship = "ship";

    private const string Receive = "receive";

    private const string ReferenceType = "wms_scan";

    private static readonly string[] Legs = [Move, Ship, Receive];

    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.Transfer;

    /// <inheritdoc />
    public Task<ScanVerdict> VerifyAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(scan);
        ArgumentNullException.ThrowIfNull(resolution);
        return VerifyCoreAsync(data, scan, resolution, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ScanVerdict> CommitAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        return Leg(data) switch
        {
            Move => CommitMoveAsync(data, context, cancellationToken),
            Ship => CommitShipAsync(data, cancellationToken),
            _ => CommitReceiveAsync(data, cancellationToken),
        };
    }

    private static string Leg(ScanFlowData data)
    {
        var leg = data.Leg ?? (data.TransferOrderId is null ? Move : null);
        return leg is not null && Legs.Contains(leg, StringComparer.Ordinal) ? leg : throw ScanRefusedException.Because("transfer_leg_invalid");
    }

    private static void AssertLeg(string leg, TransferOrderDto order)
    {
        if (string.Equals(leg, Ship, StringComparison.Ordinal) && !string.Equals(order.Status, TransferOrder.Approved, StringComparison.Ordinal))
        {
            throw ScanRefusedException.Because("transfer_not_shippable", ScanValues.Of(("number", order.TransferNumber), ("status", order.Status)));
        }

        if (string.Equals(leg, Receive, StringComparison.Ordinal) && order.Status is not (TransferOrder.InTransit or TransferOrder.PartiallyReceived))
        {
            throw ScanRefusedException.Because("transfer_not_receivable", ScanValues.Of(("number", order.TransferNumber), ("status", order.Status)));
        }
    }

    private static (decimal Quantity, decimal Damaged, Guid? LotId) Entry(
        string leg,
        ScanFlowData data,
        DecodedScan scan,
        ScanResolution resolution,
        ScannedItemInfo item)
    {
        var quantity = ScanFlowSupport.Quantity(data, scan);
        var damaged = string.Equals(leg, Receive, StringComparison.Ordinal) ? data.DamagedQty ?? 0m : 0m;
        if (quantity + damaged <= 0m)
        {
            throw ScanRefusedException.Because("quantity_invalid");
        }

        var lotId = data.LotId ?? resolution.Lot?.Id;
        if (string.Equals(leg, Move, StringComparison.Ordinal) && lotId is null && string.Equals(item.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal))
        {
            throw ScanRefusedException.Because("lot_required", ScanValues.Of(("sku", item.Sku)));
        }

        if (string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal))
        {
            if (string.Equals(leg, Move, StringComparison.Ordinal) && resolution.Serial is null)
            {
                throw ScanRefusedException.Because("serial_required", ScanValues.Of(("sku", item.Sku)));
            }

            if (quantity + damaged > 1m)
            {
                throw ScanRefusedException.Because("serial_quantity", ScanValues.Of(("sku", item.Sku)));
            }
        }

        return (quantity, damaged, lotId);
    }

    private static (ScannedItemInfo Item, List<string> Warnings) Items(string leg, ScanResolution resolution)
    {
        if (!string.Equals(leg, Move, StringComparison.Ordinal))
        {
            return ScanFlowSupport.Usable(resolution);
        }

        // Expired or quarantined goods may still be moved, towards a quarantine area.
        var item = resolution.Item ?? throw ScanRefusedException.Because("unknown_item");
        return (item, string.Equals(resolution.Expiry.Status, "near_expiry", StringComparison.Ordinal) ? ["near_expiry"] : []);
    }

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var leg = Leg(data);
        switch (data.Step ?? (string.Equals(leg, Move, StringComparison.Ordinal) ? "source" : "order"))
        {
            case "order":
                return await VerifyOrderAsync(leg, scan, cancellationToken).ConfigureAwait(false);
            case "source":
                return await VerifySourceAsync(leg, data, scan, cancellationToken).ConfigureAwait(false);
            case "destination":
                var (bin, place) = await support.BinAsync(scan.Attribute("location") ?? scan.Normalized, cancellationToken).ConfigureAwait(false);
                await AssertDestinationAsync(leg, data, bin, place, cancellationToken).ConfigureAwait(false);
                return ScanVerdict.Success("destination_ok", parameters: ScanValues.Of(("code", bin.Code)), data: ScanValues.Of(("bin", place)));
            default:
                return await VerifyItemAsync(leg, data, scan, resolution, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<TransferOrderDto> OrderAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } orderId && await orders.AnyAsync(o => o.Id == orderId, cancellationToken).ConfigureAwait(false)
            ? await sender.Send(new GetTransferOrderQuery(orderId), cancellationToken).ConfigureAwait(false)
            : throw ScanRefusedException.Because("transfer_order_required");

    private async Task<ScanVerdict> VerifyOrderAsync(string leg, DecodedScan scan, CancellationToken cancellationToken)
    {
        if (string.Equals(leg, Move, StringComparison.Ordinal))
        {
            throw ScanRefusedException.Because("transfer_leg_invalid");
        }

        var code = scan.Normalized;
        var found = (await orders.ListAsync(o => o.TransferNumber == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ScanRefusedException.Because("transfer_order_not_found", ScanValues.Of(("code", code)));
        var order = await OrderAsync(found.Id, cancellationToken).ConfigureAwait(false);
        AssertLeg(leg, order);
        return ScanVerdict.Success(
            "transfer_order_ok",
            string.Equals(leg, Ship, StringComparison.Ordinal) ? "source" : "item",
            ScanValues.Of(("number", order.TransferNumber), ("status", order.Status)),
            ScanValues.Of(("order", order), ("leg", leg)));
    }

    private async Task<ScanVerdict> VerifySourceAsync(string leg, ScanFlowData data, DecodedScan scan, CancellationToken cancellationToken)
    {
        if (string.Equals(leg, Receive, StringComparison.Ordinal))
        {
            throw ScanRefusedException.Because("transfer_leg_invalid");
        }

        var (bin, place) = await support.BinAsync(scan.Attribute("location") ?? scan.Normalized, cancellationToken).ConfigureAwait(false);
        if (string.Equals(leg, Ship, StringComparison.Ordinal))
        {
            var order = await OrderAsync(data.TransferOrderId, cancellationToken).ConfigureAwait(false);
            AssertLeg(leg, order);
            if (place.WarehouseId != order.SourceWarehouseId)
            {
                throw ScanRefusedException.Because("transfer_wrong_source_warehouse", ScanValues.Of(("code", bin.Code)));
            }
        }

        return ScanVerdict.Success("transfer_source_ok", "item", ScanValues.Of(("code", bin.Code)), ScanValues.Of(("bin", place)));
    }

    private async Task<ScanVerdict> VerifyItemAsync(string leg, ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var (item, warnings) = Items(leg, resolution);
        if (string.Equals(leg, Ship, StringComparison.Ordinal) && warnings.Contains("lot_quarantined", StringComparer.Ordinal))
        {
            throw ScanRefusedException.Because("lot_quarantined", details: ScanValues.Of(("expiry", resolution.Expiry)));
        }

        var (quantity, damaged, lotId) = Entry(leg, data, scan, resolution, item);
        var entry = new ScanFlowLine { StockItemId = item.Id, LotId = lotId, Quantity = quantity, DamagedQty = damaged };
        if (string.Equals(leg, Move, StringComparison.Ordinal))
        {
            var (source, _) = await support.BinAsync(data.SourceBinCode, cancellationToken, "source_incomplete").ConfigureAwait(false);
            await AssertStockAsync(source.Id, item.Id, lotId, quantity, resolution.Serial, cancellationToken).ConfigureAwait(false);
            return ScanFlowSupport.Passed(
                "transfer_item_ok",
                warnings,
                "destination",
                ScanValues.Of(("sku", item.Sku), ("scanned", quantity), ("total", quantity)),
                ScanValues.Of(("item", item), ("entry", entry), ("complete", true)));
        }

        var order = await OrderAsync(data.TransferOrderId, cancellationToken).ConfigureAwait(false);
        AssertLeg(leg, order);
        var receiving = string.Equals(leg, Receive, StringComparison.Ordinal);

        // The order's own rules come first (wrong item, wrong lot, too many units), then the stock of the source bin.
        var allocations = TransferLineMatcher.Allocate(order.Lines, [.. data.Lines ?? [], entry], receiving);
        if (!receiving && data.SourceBinCode is not null)
        {
            var (source, _) = await support.BinAsync(data.SourceBinCode, cancellationToken).ConfigureAwait(false);
            await AssertStockAsync(source.Id, item.Id, lotId, quantity, resolution.Serial, cancellationToken).ConfigureAwait(false);
        }

        var mine = order.Lines.Where(l => l.StockItemId == item.Id).Select(l => l.Id).ToHashSet();
        var scanned = allocations.Where(a => mine.Contains(a.LineId)).Sum(a => a.Quantity + a.DamagedQty);
        var total = TransferLineMatcher.Capacity(order.Lines, receiving).Where(c => mine.Contains(c.Key)).Sum(c => c.Value);
        var complete = TransferLineMatcher.Open(order.Lines, allocations, receiving).Count == 0;
        return ScanFlowSupport.Passed(
            "transfer_item_ok",
            warnings,
            complete || receiving ? "destination" : "item",
            ScanValues.Of(("sku", item.Sku), ("scanned", scanned), ("total", total)),
            ScanValues.Of(("item", item), ("entry", entry), ("allocations", allocations), ("progress", ScanValues.Of(("scanned", scanned), ("total", total))), ("complete", complete)));
    }

    private async Task AssertStockAsync(Guid binId, Guid itemId, Guid? lotId, decimal quantity, ScannedSerialInfo? serial, CancellationToken cancellationToken)
    {
        if (serial is not null && serial.WarehouseBinId != binId)
        {
            throw ScanRefusedException.Because("serial_unavailable", ScanValues.Of((nameof(serial), serial.SerialNumber)));
        }

        var onHand = await support.OnHandAsync(binId, itemId, lotId, cancellationToken).ConfigureAwait(false);
        if (onHand < quantity)
        {
            throw ScanRefusedException.Because("not_enough_stock", ScanValues.Of(("available", onHand), (nameof(quantity), quantity)));
        }
    }

    private async Task AssertDestinationAsync(string leg, ScanFlowData data, WarehouseBin bin, ScannedBinInfo place, CancellationToken cancellationToken)
    {
        if (string.Equals(leg, Move, StringComparison.Ordinal))
        {
            var (source, sourcePlace) = await support.BinAsync(data.SourceBinCode, cancellationToken, "source_incomplete").ConfigureAwait(false);
            if (source.Id == bin.Id)
            {
                throw ScanRefusedException.Because("same_bin");
            }

            if (sourcePlace.WarehouseId != place.WarehouseId)
            {
                throw ScanRefusedException.Because("wrong_warehouse");
            }

            return;
        }

        var order = await OrderAsync(data.TransferOrderId, cancellationToken).ConfigureAwait(false);
        var elsewhere = place.WarehouseId != order.DestinationWarehouseId;
        if (string.Equals(leg, Ship, StringComparison.Ordinal))
        {
            if (elsewhere || (!string.Equals(bin.BinType, "transit", StringComparison.Ordinal) && !string.Equals(place.ZoneType, "transit", StringComparison.Ordinal)))
            {
                throw ScanRefusedException.Because("transfer_not_transit_bin", ScanValues.Of(("code", bin.Code)));
            }
        }
        else if (elsewhere || WarehouseZone.BlockedTypes.Contains(place.ZoneType ?? string.Empty, StringComparer.Ordinal))
        {
            throw ScanRefusedException.Because("transfer_wrong_destination", ScanValues.Of(("code", bin.Code)));
        }
    }

    private async Task<ScanVerdict> CommitMoveAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        var (scan, resolution) = await support.ReadAsync(data.Scan, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        var (item, warnings) = Items(Move, resolution);
        var (quantity, _, lotId) = Entry(Move, data, scan, resolution, item);
        var (source, sourcePlace) = await support.BinAsync(data.SourceBinCode, cancellationToken, "source_incomplete").ConfigureAwait(false);
        var (destination, place) = await support.BinAsync(data.DestinationBinCode, cancellationToken, "source_incomplete").ConfigureAwait(false);
        await AssertDestinationAsync(Move, data, destination, place, cancellationToken).ConfigureAwait(false);
        await AssertStockAsync(source.Id, item.Id, lotId, quantity, resolution.Serial, cancellationToken).ConfigureAwait(false);
        await AssertLotMayGoAsync(lotId, destination, place, cancellationToken).ConfigureAwait(false);
        var stockItem = await items.GetByIdAsync(item.Id, cancellationToken).ConfigureAwait(false) ?? throw ScanRefusedException.Because("unknown_item");
        var movement = await executor.ExecuteAsync(
            new StockTransfer(
                stockItem,
                source,
                destination,
                sourcePlace.WarehouseId ?? Guid.Empty,
                InventoryMath.Quantity(quantity),
                lotId,
                UnitCost: 0m,
                StockMovement.InternalTransfer,
                ReferenceType,
                context.EventId,
                string.Format(CultureInfo.InvariantCulture, "Scan {0}", context.ClientEventUuid)),
            cancellationToken).ConfigureAwait(false);
        if (resolution.Serial is { } scanned && await serials.GetByIdAsync(scanned.Id, cancellationToken).ConfigureAwait(false) is { } serial)
        {
            serial.SetBin(destination.Id);
            serials.Update(serial);
        }

        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanFlowSupport.Passed(
            "transfer_moved",
            warnings,
            next: null,
            ScanValues.Of(("quantity", quantity), ("sku", item.Sku), ("code", destination.Code)),
            ScanValues.Of(("movement_id", movement.Id), ("destination_bin_id", destination.Id)));
    }

    private async Task AssertLotMayGoAsync(Guid? lotId, WarehouseBin destination, ScannedBinInfo place, CancellationToken cancellationToken)
    {
        if (lotId is not { } id || await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } lot)
        {
            return;
        }

        var status = lot.EffectiveComplianceStatus(DateOnly.FromDateTime(clock.UtcNow));
        var quarantine = string.Equals(place.ZoneType, "quarantine", StringComparison.Ordinal) || string.Equals(place.ZoneType, "scrap_expired", StringComparison.Ordinal) || string.Equals(destination.BinType, "quarantine", StringComparison.Ordinal);
        if ((lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal)) && !quarantine)
        {
            throw InventoryErrors.RestrictedLot(lot.LotNumber, status);
        }
    }

    private async Task<ScanVerdict> CommitShipAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var order = await OrderAsync(data.TransferOrderId, cancellationToken).ConfigureAwait(false);
        AssertLeg(Ship, order);
        if (data.DestinationBinCode is not null)
        {
            var (bin, place) = await support.BinAsync(data.DestinationBinCode, cancellationToken).ConfigureAwait(false);
            await AssertDestinationAsync(Ship, data, bin, place, cancellationToken).ConfigureAwait(false);
        }

        if (data.Lines is not { Count: > 0 } lines)
        {
            throw ScanRefusedException.Because("transfer_lines_required");
        }

        var allocations = TransferLineMatcher.Allocate(order.Lines, lines, receiving: false);
        var open = TransferLineMatcher.Open(order.Lines, allocations, receiving: false);
        if (open.Count > 0 && data.AllowOverride != true)
        {
            throw ScanRefusedException.Because("transfer_incomplete", ScanValues.Of(("missing", open.Count)), ScanValues.Of(("open_line_ids", open)));
        }

        var shipped = await sender.Send(new ShipTransferOrderCommand(order.Id), cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanVerdict.Success("transfer_shipped", parameters: ScanValues.Of(("number", shipped.TransferNumber)), data: ScanValues.Of(("order", shipped)));
    }

    private async Task<ScanVerdict> CommitReceiveAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var order = await OrderAsync(data.TransferOrderId, cancellationToken).ConfigureAwait(false);
        AssertLeg(Receive, order);
        var (bin, place) = await support.BinAsync(data.DestinationBinCode, cancellationToken, "source_incomplete").ConfigureAwait(false);
        await AssertDestinationAsync(Receive, data, bin, place, cancellationToken).ConfigureAwait(false);
        if (data.Lines is not { Count: > 0 } lines)
        {
            throw ScanRefusedException.Because("transfer_lines_required");
        }

        var receipts = TransferLineMatcher.Allocate(order.Lines, lines, receiving: true)
            .Select(a => new TransferReceiptLineInput(
                new Optional<Guid?>(a.LineId),
                new Optional<decimal?>(a.Quantity),
                new Optional<decimal?>(a.DamagedQty),
                default,
                new Optional<Guid?>(bin.Id)))
            .ToList();
        var received = await sender.Send(
            new ReceiveTransferOrderCommand(order.Id)
            {
                Lines = new Optional<IReadOnlyList<TransferReceiptLineInput>?>(receipts),
                Final = new Optional<bool?>(data.Final == true),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        var outstanding = TransferLineMatcher.Capacity(received.Lines, receiving: true).Values.Sum();
        var result = ScanValues.Of(("order", received));
        var number = ScanValues.Of(("number", received.TransferNumber), ("outstanding", outstanding));
        return received.Status switch
        {
            TransferOrder.DiscrepancyPending => ScanVerdict.Warning("transfer_discrepancy", parameters: number, data: result),
            TransferOrder.PartiallyReceived => ScanVerdict.Success("transfer_received_partial", "item", number, result),
            _ => ScanVerdict.Success("transfer_received", parameters: number, data: result),
        };
    }
}
