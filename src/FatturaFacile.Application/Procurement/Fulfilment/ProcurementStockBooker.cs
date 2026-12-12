// <copyright file="ProcurementStockBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The stock side of the procurement receive, return and inspection routes (Laravel "ProcurementService" with
/// "SupplierReceiptStockService"): accepted goods of a line with a stock item enter the receiving bin, or the quarantine
/// bin while an inspection is due; a release moves them to the receiving bin and a return takes them out again. A line
/// whose goods were booked keeps its bin, which tells the returns and the inspection that there is stock to move.
/// Receipts of the goods receiving module book their own stock and are left alone. The changes are saved line by line,
/// inside the transaction of the command.
/// </summary>
/// <param name="poster">The stock ledger.</param>
/// <param name="itemIndex">The stock item of the order lines.</param>
/// <param name="lotBook">The lots and serial numbers.</param>
/// <param name="places">The warehouses and bins.</param>
/// <param name="records">The other stock records.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcurementStockBooker(
    StockLedgerPoster poster,
    OrderLineItemIndex itemIndex,
    ReceiptLotBook lotBook,
    ProcurementStockPlaces places,
    ProcurementStockRecords records,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string ReceiptOrigin = "purchase_receipt";
    private const string InspectionOrigin = "purchase_receipt_inspection";
    private const string ReturnOrigin = "purchase_return";

    /// <summary>
    /// Books the accepted goods of a new receipt into stock.
    /// </summary>
    /// <param name="order">The purchase order.</param>
    /// <param name="receipt">The new receipt.</param>
    /// <param name="lines">Its lines, in the order of the request lines.</param>
    /// <param name="input">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stock is booked.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No warehouse can take stocked goods, a bin is not one of the warehouse, or lot and serial numbers are missing (422).</exception>
    public Task ReceiveAsync(PurchaseOrder order, PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, ReceiptInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(input);
        return ReceiveCoreAsync(order, receipt, lines, input, cancellationToken);
    }

    /// <summary>
    /// Takes returned goods out of stock: from the receipt bin while they sit in quarantine, then from the receiving bin.
    /// </summary>
    /// <param name="purchaseReturn">The new return.</param>
    /// <param name="returned">The return lines, each with the receipt line it takes goods from (already counting the return).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stock is booked.</returns>
    public Task ReturnAsync(PurchaseReturn purchaseReturn, IReadOnlyList<(PurchaseReturnLine Line, PurchaseReceiptLine Source)> returned, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(purchaseReturn);
        ArgumentNullException.ThrowIfNull(returned);
        return ReturnCoreAsync(purchaseReturn, returned, cancellationToken);
    }

    /// <summary>
    /// Moves the goods released by an inspection from quarantine to the receiving bin.
    /// </summary>
    /// <param name="receipt">The inspected receipt.</param>
    /// <param name="inspected">The lines inspected now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the stock is booked.</returns>
    public Task ReleaseAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> inspected, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(inspected);
        return ReleaseCoreAsync(receipt, inspected, cancellationToken);
    }

    private static string Field(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static List<string> SerialsOf(PurchaseReceiptLine line) =>
        line.SerialNumbers is { } json ? JsonSerializer.Deserialize<List<string>>(json) ?? [] : [];

    private static void RequireTraceability(StockItem item, PurchaseReceiptLine line, int serialCount, int index)
    {
        if (string.Equals(item.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal) && string.IsNullOrEmpty(line.LotNumber))
        {
            throw ProcurementErrors.RuleViolation(Field(index, "lot_number"), $"Item [{item.Sku}] is received by lot: give the lot number.");
        }

        if (string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal) && serialCount != line.QuantityAccepted)
        {
            throw ProcurementErrors.RuleViolation(Field(index, "serial_numbers"), $"Item [{item.Sku}] is serialized: give one serial number per received unit.");
        }
    }

    private async Task<IReadOnlyDictionary<Guid, StockItem?>> ItemsAsync(IEnumerable<Guid> orderLineIds, CancellationToken cancellationToken)
    {
        var rows = await records.OrderLinesAsync([.. orderLineIds.Distinct()], cancellationToken).ConfigureAwait(false);
        return await itemIndex.ForLinesAsync([.. rows], cancellationToken).ConfigureAwait(false);
    }

    private async Task ReceiveCoreAsync(PurchaseOrder order, PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, ReceiptInput input, CancellationToken cancellationToken)
    {
        var warehouse = await places.WarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        if (warehouse is not null)
        {
            receipt.AssignWarehouse(warehouse.Id);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var items = await ItemsAsync(lines.Select(l => l.PurchaseOrderLineId), cancellationToken).ConfigureAwait(false);

        // Lines of one item share its instance, so the moving average cost accumulates over the lines.
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            if (line.QuantityAccepted <= 0m || items.GetValueOrDefault(line.PurchaseOrderLineId) is not { } item)
            {
                continue;
            }

            if (warehouse is null)
            {
                throw ProcurementErrors.RuleViolation("warehouse_id", "The company has no active warehouse to receive stocked items into.");
            }

            var bin = await BinForAsync(warehouse, receipt.InspectionRequired, input.Lines?[index].WarehouseBinId, index, cancellationToken).ConfigureAwait(false);
            await PutAsync(order, receipt, (line, item, bin), index, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<WarehouseBin> BinForAsync(Warehouse warehouse, bool inspection, Guid? named, int index, CancellationToken cancellationToken) =>
        (inspection, named) switch
        {
            (true, _) => await places.QuarantineAsync(warehouse, cancellationToken).ConfigureAwait(false),
            (false, null) => await places.ReceivingAsync(warehouse, cancellationToken).ConfigureAwait(false),
            (false, { } binId) => await places.NamedAsync(warehouse, binId, cancellationToken).ConfigureAwait(false)
                ?? throw ProcurementErrors.RuleViolation(Field(index, "warehouse_bin_id"), $"The bin of line {(index + 1).ToString(CultureInfo.InvariantCulture)} is not a location of the receiving warehouse."),
        };

    private async Task PutAsync(PurchaseOrder order, PurchaseReceipt receipt, (PurchaseReceiptLine Line, StockItem Item, WarehouseBin Bin) place, int index, CancellationToken cancellationToken)
    {
        var (line, item, bin) = place;
        var serials = SerialsOf(line);
        RequireTraceability(item, line, serials.Count, index);

        StockLot? lot = null;
        if (line.LotNumber is { Length: > 0 } number)
        {
            lot = await lotBook.EnsureAsync(item, order.SupplierId, number, manufacturing: null, expiration: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (receipt.InspectionRequired)
            {
                records.Quarantine(lot);
            }
        }

        var cost = line.UnitCost ?? 0m;
        await records.BlendAverageCostAsync(item, line.QuantityAccepted, cost, cancellationToken).ConfigureAwait(false);
        var notes = receipt.InspectionRequired ? "Received into quarantine pending quality inspection" : null;
        await PostAsync(new StockPosting(item, bin.Id, bin.Barcode, receipt.WarehouseId!.Value, line.QuantityAccepted, cost, lot?.Id, ReceiptOrigin, receipt.Id, notes, StockMovement.GoodsReceiptIn), cancellationToken).ConfigureAwait(false);
        foreach (var serial in serials)
        {
            if (await records.SerialExistsAsync(item.Id, serial, cancellationToken).ConfigureAwait(false))
            {
                throw ProcurementErrors.RuleViolation(Field(index, "serial_numbers"), $"Serial number [{serial}] of item [{item.Sku}] already exists.");
            }

            await lotBook.AddSerialAsync(item.Id, serial, bin.Id, lot?.Id, cancellationToken).ConfigureAwait(false);
        }

        line.Book(bin.Id);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task PostAsync(StockPosting posting, CancellationToken cancellationToken)
    {
        _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ReturnCoreAsync(PurchaseReturn purchaseReturn, IReadOnlyList<(PurchaseReturnLine Line, PurchaseReceiptLine Source)> returned, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var items = await ItemsAsync(returned.Select(r => r.Source.PurchaseOrderLineId), cancellationToken).ConfigureAwait(false);

        // What each receipt line had returned before this document.
        var earlier = returned.GroupBy(r => r.Source.Id).ToDictionary(g => g.Key, g => g.First().Source.QuantityReturned - g.Sum(r => r.Line.QuantityReturned));
        foreach (var (line, source) in returned)
        {
            var before = earlier[source.Id];
            earlier[source.Id] = before + line.QuantityReturned;
            if (source.WarehouseBinId is not { } binId
                || items.GetValueOrDefault(source.PurchaseOrderLineId) is not { } item
                || await places.BinAsync(binId, cancellationToken).ConfigureAwait(false) is not { } receiptBin)
            {
                continue;
            }

            await IssueAsync(purchaseReturn, (line.QuantityReturned, before), source, (item, receiptBin), cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task IssueAsync(PurchaseReturn purchaseReturn, (decimal Quantity, decimal Before) amounts, PurchaseReceiptLine source, (StockItem Item, WarehouseBin Bin) place, CancellationToken cancellationToken)
    {
        var warehouseId = await records.ReceiptWarehouseAsync(source.PurchaseReceiptId, cancellationToken).ConfigureAwait(false);
        var warehouse = warehouseId is null ? null : await places.WarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        if (warehouse is null)
        {
            return;
        }

        var lotId = await records.LotIdAsync(place.Item.Id, source.LotNumber, cancellationToken).ConfigureAwait(false);
        var remaining = amounts.Quantity;
        var bin = place.Bin;
        if (!string.Equals(source.InspectionStatus, PurchaseReceiptLine.NotRequiredInspection, StringComparison.Ordinal))
        {
            var waiting = Math.Min(Math.Max(0m, source.QuantityAccepted - source.QuantityReleased - amounts.Before), remaining);
            if (waiting > 0m)
            {
                await TakeAsync(purchaseReturn, (place.Item, bin, warehouse.Id), (waiting, source.UnitCost ?? 0m, lotId), cancellationToken).ConfigureAwait(false);
                remaining -= waiting;
            }

            if (remaining > 0m)
            {
                bin = await places.ReceivingAsync(warehouse, cancellationToken).ConfigureAwait(false);
            }
        }

        if (remaining > 0m)
        {
            await TakeAsync(purchaseReturn, (place.Item, bin, warehouse.Id), (remaining, source.UnitCost ?? 0m, lotId), cancellationToken).ConfigureAwait(false);
        }
    }

    private Task TakeAsync(PurchaseReturn purchaseReturn, (StockItem Item, WarehouseBin Bin, Guid Warehouse) place, (decimal Quantity, decimal Cost, Guid? Lot) goods, CancellationToken cancellationToken) =>
        PostAsync(new StockPosting(place.Item, place.Bin.Id, place.Bin.Barcode, place.Warehouse, -goods.Quantity, goods.Cost, goods.Lot, ReturnOrigin, purchaseReturn.Id, Notes: null, StockMovement.SupplierReturn), cancellationToken);

    private async Task ReleaseCoreAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> inspected, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var items = await ItemsAsync(inspected.Select(l => l.PurchaseOrderLineId), cancellationToken).ConfigureAwait(false);
        var warehouse = receipt.WarehouseId is { } id ? await places.WarehouseAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (warehouse is null)
        {
            return;
        }

        foreach (var line in inspected)
        {
            if (line.QuantityReleased <= 0m
                || line.WarehouseBinId is not { } binId
                || items.GetValueOrDefault(line.PurchaseOrderLineId) is not { } item
                || await places.BinAsync(binId, cancellationToken).ConfigureAwait(false) is not { } quarantine)
            {
                continue;
            }

            var target = await places.ReceivingAsync(warehouse, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var lotId = await records.LotIdAsync(item.Id, line.LotNumber, cancellationToken).ConfigureAwait(false);
            var cost = line.UnitCost ?? 0m;
            const string Notes = "Released from quarantine after quality inspection";
            await PostAsync(new StockPosting(item, quarantine.Id, quarantine.Barcode, warehouse.Id, -line.QuantityReleased, cost, lotId, InspectionOrigin, receipt.Id, Notes, StockMovement.QualityReleaseOut), cancellationToken).ConfigureAwait(false);
            await PostAsync(new StockPosting(item, target.Id, target.Barcode, warehouse.Id, line.QuantityReleased, cost, lotId, InspectionOrigin, receipt.Id, Notes, StockMovement.QualityReleaseIn), cancellationToken).ConfigureAwait(false);
            await records.ReleaseAsync(item.Id, lotId, (quarantine.Id, target.Id), line.QuantityReleased, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
