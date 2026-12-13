// <copyright file="ReceivingWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Inventory.Terminal;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Receiving: the order, the staging bin, then each item. A step books a goods receipt on the order, or a plain stock receipt
/// without one, and may wrap the goods in a load unit.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="itemIndex">The stock item of the order lines.</param>
/// <param name="sender">The command sender.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one receipt.")]
public sealed class ReceivingWorkflow(
    ScanFlowSupport support,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> lines,
    OrderLineItemIndex itemIndex,
    ISender sender,
    IDateTimeProvider clock) : IScanWorkflow
{
    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.Receiving;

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
        return CommitCoreAsync(data, context, cancellationToken);
    }

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        switch (data.Step ?? "item")
        {
            case "document":
                var order = await OrderAsync(scan.Normalized, cancellationToken).ConfigureAwait(false);
                var rows = await LinesAsync(order.Id, cancellationToken).ConfigureAwait(false);
                return ScanVerdict.Success(
                    "document_ok",
                    "location",
                    ScanValues.Of(("number", order.OrderNumber)),
                    ScanValues.Of(("order", ScanValues.Of(("id", order.Id), ("number", order.OrderNumber), ("supplier_id", order.SupplierId), ("status", order.Status), ("lines", rows)))));
            case "location":
                var (bin, place) = await support.BinAsync(scan.Attribute("location") ?? scan.Normalized, cancellationToken).ConfigureAwait(false);
                return ScanVerdict.Success(
                    "location_ok",
                    "item",
                    ScanValues.Of(("code", bin.Code)),
                    ScanValues.Of(("bin", ScanValues.Of(("id", bin.Id), ("code", bin.Code), ("zone_type", place.ZoneType)))));
            default:
                var check = await CheckAsync(data, scan, resolution, cancellationToken).ConfigureAwait(false);
                return ScanFlowSupport.Passed(
                    "item_ok",
                    check.Warnings,
                    "item",
                    ScanValues.Of(("sku", check.Item.Sku), ("quantity", check.Quantity)),
                    ScanValues.Of(
                        ("item", check.Item),
                        ("lot_number", check.LotNumber),
                        ("expiration_date", check.ExpirationDate),
                        ("serial_number", check.SerialNumber),
                        ("quantity", check.Quantity),
                        ("line", check.Line),
                        ("expiry", resolution.Expiry)));
        }
    }

    private async Task<ScanVerdict> CommitCoreAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        var (scan, resolution) = await support.ReadAsync(data.Scan, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        var (bin, place) = await support.BinAsync(data.BinCode, cancellationToken).ConfigureAwait(false);
        var check = await CheckAsync(data, scan, resolution, cancellationToken).ConfigureAwait(false);
        if (data.WarehouseId is { } warehouse && place.WarehouseId != warehouse)
        {
            throw ScanRefusedException.Because("wrong_warehouse");
        }

        var result = check.Line is null
            ? await ReceiveAsync(data, context, scan, bin, check, cancellationToken).ConfigureAwait(false)
            : await ReceiveOrderAsync(data, context, bin, place.WarehouseId, check, cancellationToken).ConfigureAwait(false);
        if (data.CreateLoadUnit == true)
        {
            var lotId = result.GetValueOrDefault("lot_id") as Guid? ?? resolution.Lot?.Id;
            result["load_unit"] = await WrapAsync(data, bin, place.WarehouseId, check.Item.Id, lotId, check.Quantity, cancellationToken).ConfigureAwait(false);
        }

        return ScanFlowSupport.Passed("received", check.Warnings, "item", ScanValues.Of(("quantity", check.Quantity), ("sku", check.Item.Sku)), result);
    }

    private async Task<Check> CheckAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var (item, warnings) = ScanFlowSupport.Usable(resolution);
        var quantity = ScanFlowSupport.Quantity(data, scan);
        if (quantity <= 0m)
        {
            throw ScanRefusedException.Because("quantity_invalid");
        }

        var lotNumber = data.LotNumber ?? resolution.Lot?.LotNumber;
        var serial = data.SerialNumber ?? scan.Attribute("serial");
        if (string.Equals(item.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal) && string.IsNullOrEmpty(lotNumber))
        {
            throw ScanRefusedException.Because("lot_required", ScanValues.Of(("sku", item.Sku)));
        }

        if (string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal))
        {
            if (string.IsNullOrEmpty(serial))
            {
                throw ScanRefusedException.Because("serial_required", ScanValues.Of(("sku", item.Sku)));
            }

            if (quantity != 1m)
            {
                throw ScanRefusedException.Because("serial_quantity", ScanValues.Of(("sku", item.Sku)));
            }

            if (resolution.Serial is not null)
            {
                throw ScanRefusedException.Because("serial_duplicate", ScanValues.Of(("serial", serial)));
            }
        }

        var expiry = data.ExpirationDate ?? resolution.Expiry.Date;
        var line = data.PurchaseOrderId is { } orderId
            ? await LineAsync(orderId, item.Id, quantity, data.AllowOverReceipt == true, cancellationToken).ConfigureAwait(false)
            : null;
        return new Check(item, warnings, quantity, lotNumber, expiry, serial, line);
    }

    private async Task<PurchaseOrder> OrderAsync(string code, CancellationToken cancellationToken)
    {
        var text = code.Trim();
        Guid? id = Guid.TryParse(text, out var parsed) ? parsed : null;
        var order = (text.Length == 0
            ? null
            : (await orders.ListAsync(o => o.OrderNumber == text || o.PoNumber == text || o.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault())
            ?? throw ScanRefusedException.Because("document_not_found", ScanValues.Of((nameof(code), text)));

        return PurchaseOrderStatus.IsReceivable(order.Status)
            ? order
            : throw ScanRefusedException.Because("document_not_receivable", ScanValues.Of(("number", order.OrderNumber), ("status", order.Status)));
    }

    private async Task<IReadOnlyList<ReceivingOrderLine>> LinesAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = (await lines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var items = await itemIndex.ForLinesAsync(rows, cancellationToken).ConfigureAwait(false);
        var result = new List<ReceivingOrderLine>(rows.Count);
        foreach (var row in rows)
        {
            if (items.GetValueOrDefault(row.Id) is { } item)
            {
                var ordered = row.QuantityOrdered - row.QuantityCancelled;
                result.Add(new ReceivingOrderLine(row.Id, row.LineNumber, item.Id, item.Sku, ordered, row.QuantityReceived, Math.Max(0m, ordered - row.QuantityReceived)));
            }
        }

        return result;
    }

    private async Task<ReceivingOrderLine> LineAsync(Guid orderId, Guid itemId, decimal quantity, bool allowOver, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw ScanRefusedException.Because("document_not_found", ScanValues.Of(("code", orderId)));
        var matching = (await LinesAsync(orderId, cancellationToken).ConfigureAwait(false)).Where(l => l.StockItemId == itemId).ToList();
        if (matching.Count == 0)
        {
            throw ScanRefusedException.Because("wrong_item", ScanValues.Of(("number", order.OrderNumber), ("sku", string.Empty)));
        }

        var line = matching.Find(l => l.Remaining > 0m) ?? matching[0];
        return !allowOver && quantity > line.Remaining
            ? throw ScanRefusedException.Because("over_receipt", ScanValues.Of(("remaining", line.Remaining), ("quantity", quantity)), ScanValues.Of(("line", line)))
            : line;
    }

    private async Task<Dictionary<string, object?>> ReceiveAsync(
        ScanFlowData data,
        ScanCommitContext context,
        DecodedScan scan,
        WarehouseBin bin,
        Check check,
        CancellationToken cancellationToken)
    {
        var answer = await sender.Send(
            new ScanTerminalReceiptCommand
            {
                DeviceId = new Optional<string?>(context.DeviceUid),
                ClientScanId = new Optional<string?>(context.ClientEventUuid),
                ItemCode = new Optional<string?>(scan.Raw),
                BinCode = new Optional<string?>(bin.Barcode),
                Quantity = new Optional<decimal?>(check.Quantity),
                LotNumber = new Optional<string?>(check.LotNumber),
                ExpirationDate = new Optional<DateOnly?>(data.ExpirationDate ?? check.ExpirationDate),
                SerialNumber = new Optional<string?>(check.SerialNumber),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanValues.Of(
            ("movement_id", answer.GetValueOrDefault("movement_id")),
            ("stock_item_id", check.Item.Id),
            ("lot_id", answer.GetValueOrDefault("lot_id")),
            ("warehouse_bin_id", bin.Id),
            ("quantity", check.Quantity));
    }

    private async Task<Dictionary<string, object?>> ReceiveOrderAsync(
        ScanFlowData data,
        ScanCommitContext context,
        WarehouseBin bin,
        Guid? warehouseId,
        Check check,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var tracked = check.LotNumber is not null || check.SerialNumber is not null;
        var input = new GoodsReceiptTrackingInput
        {
            LotNumber = new Optional<string?>(check.LotNumber),
            SerialNumber = new Optional<string?>(check.SerialNumber),
            ExpirationDate = new Optional<DateOnly?>(check.ExpirationDate),
            Quantity = new Optional<decimal?>(check.Quantity),
            StorageLocationId = new Optional<Guid?>(bin.Id),
        };
        IReadOnlyList<GoodsReceiptTrackingInput>? tracking = tracked ? [input] : null;
        var note = data.DeliveryNoteRef ?? ("SCAN-" + today.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
        var receipt = await sender.Send(
            new CreateGoodsReceiptCommand
            {
                PurchaseOrderId = new Optional<Guid?>(data.PurchaseOrderId),
                WarehouseId = new Optional<Guid?>(warehouseId),
                SupplierDdtNumber = new Optional<string?>(note),
                SupplierDdtDate = new Optional<DateOnly?>(today),
                PhysicalArrivalDate = new Optional<DateOnly?>(today),
                PackageCount = new Optional<int?>(1),
                PackageCondition = new Optional<string?>(PackageConditions.Intact),
                Notes = new Optional<string?>("Scan " + context.ClientEventUuid),
                Lines = new Optional<IReadOnlyList<GoodsReceiptLineInput>?>(
                [
                    new GoodsReceiptLineInput
                    {
                        PurchaseOrderLineId = new Optional<Guid?>(check.Line!.LineId),
                        ReceivedQuantity = new Optional<decimal?>(check.Quantity),
                        DestinationLocationId = new Optional<Guid?>(bin.Id),
                        Tracking = new Optional<IReadOnlyList<GoodsReceiptTrackingInput>?>(tracking),
                    },
                ]),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        var posted = await sender.Send(new PostGoodsReceiptCommand(receipt.Id), cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanValues.Of(
            ("purchase_receipt_id", posted.Id),
            ("receipt_status", posted.Status),
            ("purchase_order_id", data.PurchaseOrderId),
            ("stock_item_id", check.Item.Id),
            ("warehouse_bin_id", bin.Id),
            ("quantity", check.Quantity));
    }

    private async Task<Dictionary<string, object?>> WrapAsync(
        ScanFlowData data,
        WarehouseBin bin,
        Guid? warehouseId,
        Guid itemId,
        Guid? lotId,
        decimal quantity,
        CancellationToken cancellationToken)
    {
        var unit = await sender.Send(
            new CreateLoadUnitCommand
            {
                WarehouseId = new Optional<Guid?>(warehouseId),
                BinId = new Optional<Guid?>(bin.Id),
                ContainerType = new Optional<string?>(data.ContainerType ?? WmsContainerTypes.EuroPallet),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        _ = await sender.Send(
            new PackLoadUnitCommand(unit.Id)
            {
                StockItemId = new Optional<Guid?>(itemId),
                LotId = new Optional<Guid?>(lotId),
                Quantity = new Optional<decimal?>(quantity),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanValues.Of(("id", unit.Id), ("lpn", unit.Lpn), ("sscc", unit.Sscc));
    }

    private sealed record Check(
        ScannedItemInfo Item,
        List<string> Warnings,
        decimal Quantity,
        string? LotNumber,
        DateOnly? ExpirationDate,
        string? SerialNumber,
        ReceivingOrderLine? Line);
}
