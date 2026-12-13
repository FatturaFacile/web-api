// <copyright file="PickingWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Guided picking: the source bin, then the item, checked against the pick line. A short line needs a reason.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="pickLines">The pick lines.</param>
/// <param name="bins">The bins.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="quants">The stock records.</param>
/// <param name="sender">The command sender.</param>
public sealed class PickingWorkflow(
    ScanFlowSupport support,
    IRepository<StockPickLine> pickLines,
    IRepository<WarehouseBin> bins,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<StockQuant> quants,
    ISender sender) : IScanWorkflow
{
    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.Picking;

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
        return CommitCoreAsync(data, cancellationToken);
    }

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var line = await LineAsync(data, cancellationToken).ConfigureAwait(false);
        if (string.Equals(data.Step ?? "bin", "bin", StringComparison.Ordinal))
        {
            var bin = await AssertBinAsync(line, scan, resolution, cancellationToken).ConfigureAwait(false);
            return ScanVerdict.Success("bin_verified", "item", ScanValues.Of(("code", bin)), ScanValues.Of(("bin_verified", true)));
        }

        var warnings = await AssertItemAsync(line, scan, resolution, cancellationToken).ConfigureAwait(false);
        var total = (data.ScannedQuantity ?? 0m) + ScanFlowSupport.Quantity(data, scan);
        var toPick = line.QuantityToPick;
        if (total > toPick)
        {
            throw ScanRefusedException.Because("over_pick", ScanValues.Of(("quantity", total), ("remaining", toPick)));
        }

        var complete = total == toPick;
        return ScanFlowSupport.Passed(
            complete ? "line_complete" : "item_verified",
            warnings,
            complete ? "confirm" : "item",
            ScanValues.Of(("scanned", total), ("total", toPick)),
            ScanValues.Of(
                ("item_verified", true),
                ("scanned_quantity", total),
                ("quantity_to_pick", toPick),
                ("remaining", toPick - total),
                ("lot", resolution.Lot),
                ("expiry", resolution.Expiry)));
    }

    private async Task<ScanVerdict> CommitCoreAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var line = await LineAsync(data, cancellationToken).ConfigureAwait(false);
        var (scan, resolution) = await support.ReadAsync(data.Scan, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        var (binScan, binResolution) = await support.ReadAsync(data.BinCode, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        _ = await AssertBinAsync(line, binScan, binResolution, cancellationToken).ConfigureAwait(false);
        var warnings = await AssertItemAsync(line, scan, resolution, cancellationToken).ConfigureAwait(false);
        var quantity = data.Quantity ?? ScanFlowSupport.Quantity(data, scan);
        var toPick = line.QuantityToPick;
        if (quantity <= 0m && data.ShortReason is null)
        {
            throw ScanRefusedException.Because("quantity_invalid");
        }

        if (quantity > toPick)
        {
            throw ScanRefusedException.Because("over_pick", ScanValues.Of(("quantity", quantity), ("remaining", toPick)));
        }

        var isShort = quantity < toPick;
        if (isShort && data.ShortReason is null)
        {
            throw ScanRefusedException.Because("short_reason_required", ScanValues.Of(("quantity", quantity), ("remaining", toPick)));
        }

        Guid? destination = data.DestinationBinCode is null
            ? null
            : (await support.BinAsync(data.DestinationBinCode, cancellationToken).ConfigureAwait(false)).Bin.Id;
        var picked = await sender.Send(
            new ConfirmPickLineCommand(line.StockPickListId, line.Id)
            {
                Quantity = new Optional<decimal?>(quantity),
                DestinationBinId = new Optional<Guid?>(destination),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        var result = ScanValues.Of(
            ("pick_line_id", line.Id),
            ("status", picked.Status),
            ("quantity_picked", picked.QuantityPicked),
            ("short_reason", isShort ? data.ShortReason : null));
        var text = ScanValues.Of(("quantity", quantity));
        var outcome = isShort ? "pick_short" : "pick_done";
        return isShort && warnings.Count == 0
            ? ScanVerdict.Warning(outcome, "next_line", text, result, result)
            : ScanFlowSupport.Passed(outcome, warnings, "next_line", text, result);
    }

    private async Task<StockPickLine> LineAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var line = (data.PickLineId is { } id ? await pickLines.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw ScanRefusedException.Because("unknown_pick_line");

        return string.Equals(line.Status, StockPickLine.Pending, StringComparison.Ordinal) ? line : throw ScanRefusedException.Because("line_closed");
    }

    private async Task<string> AssertBinAsync(StockPickLine line, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var expected = await bins.GetByIdAsync(line.WarehouseBinId, cancellationToken).ConfigureAwait(false);
        return resolution.Bin?.Id == line.WarehouseBinId
            ? resolution.Bin.Code
            : throw ScanRefusedException.Because(
                "wrong_bin",
                ScanValues.Of(("code", resolution.Bin?.Code ?? scan.Normalized)),
                ScanValues.Of(("expected_bin", ScanValues.Of(("id", line.WarehouseBinId), ("code", expected?.Code)))),
                "bin");
    }

    private async Task<List<string>> AssertItemAsync(StockPickLine line, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var (item, warnings) = ScanFlowSupport.Usable(resolution);
        var expected = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false);
        var sku = expected?.Sku;
        if (item.Id != line.StockItemId)
        {
            throw ScanRefusedException.Because("wrong_item", ScanValues.Of(("sku", sku), ("number", string.Empty)), ScanValues.Of(("expected_sku", sku)), "item");
        }

        if (line.LotId is { } lotId)
        {
            if (resolution.Lot is null)
            {
                throw ScanRefusedException.Because("lot_required", ScanValues.Of(("sku", sku)), next: "item");
            }

            if (resolution.Lot.Id != lotId)
            {
                var wanted = (await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false))?.LotNumber;
                throw ScanRefusedException.Because("wrong_lot", ScanValues.Of(("lot", wanted)), ScanValues.Of(("expected_lot", wanted)), "item");
            }
        }
        else if (resolution.Lot?.Id is { } scannedLot && await BreaksFefoAsync(line, scannedLot, cancellationToken).ConfigureAwait(false))
        {
            warnings.Add("fefo_violation");
        }

        var serialUnavailable = string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal)
            && (resolution.Serial is null
                || !string.Equals(resolution.Serial.Status, StockSerialNumber.InStock, StringComparison.Ordinal)
                || resolution.Serial.WarehouseBinId != line.WarehouseBinId);
        return serialUnavailable
            ? throw ScanRefusedException.Because(
                "serial_unavailable",
                ScanValues.Of(("serial", resolution.Serial?.SerialNumber ?? scan.Attribute("serial") ?? scan.Normalized)),
                next: "item")
            : warnings;
    }

    private async Task<bool> BreaksFefoAsync(StockPickLine line, Guid scannedLotId, CancellationToken cancellationToken)
    {
        var scanned = await lots.GetByIdAsync(scannedLotId, cancellationToken).ConfigureAwait(false);
        if (scanned?.ExpirationDate is not { } expiry)
        {
            return false;
        }

        var binId = line.WarehouseBinId;
        var itemId = line.StockItemId;
        var others = (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId != null && q.LotId != scannedLotId, cancellationToken).ConfigureAwait(false))
            .Where(q => q.QuantityOnHand > 0m)
            .Select(q => q.LotId!.Value)
            .ToList();
        return await lots.AnyAsync(l => others.Contains(l.Id) && l.ExpirationDate < expiry, cancellationToken).ConfigureAwait(false);
    }
}
