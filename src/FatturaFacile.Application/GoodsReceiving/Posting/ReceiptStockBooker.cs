// <copyright file="ReceiptStockBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Moves the goods of a receipt on the stock ledger (the stock part of Laravel "GoodsReceiptPostingService" and
/// "QualityResolutionService"): the goods enter the bin of the line, or the quarantine bin of the warehouse when they wait for the
/// incoming inspection, with their lots and serial numbers; a release after the inspection moves them from quarantine to their
/// bin. The caller saves the changes.
/// </summary>
/// <param name="poster">The stock ledger.</param>
/// <param name="locations">The storage bins of a warehouse.</param>
/// <param name="references">The records the receipt refers to.</param>
/// <param name="lotBook">The lots and serial numbers.</param>
/// <param name="currentUser">The caller.</param>
public sealed class ReceiptStockBooker(
    StockLedgerPoster poster,
    WarehouseLocations locations,
    ReceiptReferences references,
    ReceiptLotBook lotBook,
    ICurrentUserService currentUser)
{
    private const int MaxBins = 100_000;

    /// <summary>Laravel books received stock against the purchase receipt, which is what landed costs look the cost layers up by.</summary>
    private const string InboundOriginType = "purchase_receipt";
    private const string OriginType = "goods_receiving_receipt";

    private static readonly string[] SkippedZoneTypes = ["quarantine", "transit", "scrap_expired"];

    /// <summary>
    /// Puts the goods of the lines on the stock ledger.
    /// </summary>
    /// <param name="receipt">The receipt being posted.</param>
    /// <param name="order">The purchase order.</param>
    /// <param name="received">The lines.</param>
    /// <param name="purchaseReceipts">The purchase receipt each goods line was booked on, by line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where the stock of every line was put, by receipt line.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The warehouse has no bin to put the goods in.</exception>
    public Task<IReadOnlyDictionary<Guid, LineBooking>> ReceiveAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, IReadOnlyList<ReceivedLine> received, IReadOnlyDictionary<Guid, Guid> purchaseReceipts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(received);
        ArgumentNullException.ThrowIfNull(purchaseReceipts);
        return ReceiveCoreAsync(receipt, order, received, purchaseReceipts, cancellationToken);
    }

    /// <summary>
    /// Moves a released quantity from the quarantine bin to its bin.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="line">The receipt line.</param>
    /// <param name="released">The released quantity.</param>
    /// <param name="target">The bin the goods go to.</param>
    /// <param name="entries">The tracking entries of the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the movements are recorded (not saved).</returns>
    public Task ReleaseAsync(GoodsReceivingReceipt receipt, GoodsReceivingLine line, decimal released, Guid target, IReadOnlyList<GoodsReceivingTracking> entries, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(entries);
        return ReleaseCoreAsync(receipt, line, released, target, entries, cancellationToken);
    }

    /// <summary>
    /// Requires that a location is a bin of the warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="locationId">The location.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The location, once checked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The location is not a bin of the warehouse.</exception>
    public async Task<Guid> RequireBinAsync(Guid warehouseId, Guid locationId, CancellationToken cancellationToken)
    {
        var valid = await locations.BelongingAsync(warehouseId, [locationId], cancellationToken).ConfigureAwait(false);
        return valid.Count > 0 ? locationId : throw GoodsReceivingErrors.WrongWarehouseLocation(locationId);
    }

    private static Guid? DefaultBin(IReadOnlyList<WarehouseLocation> available)
    {
        var receiving = available.FirstOrDefault(l => string.Equals(l.ZoneType, "receiving", StringComparison.Ordinal));
        var any = available.FirstOrDefault(l => !SkippedZoneTypes.Contains(l.ZoneType, StringComparer.Ordinal));
        return (receiving ?? any ?? available.FirstOrDefault())?.Id;
    }

    private static Guid? QuarantineBin(IReadOnlyList<WarehouseLocation> available) =>
        available.FirstOrDefault(l => string.Equals(l.ZoneType, "quarantine", StringComparison.Ordinal))?.Id;

    private static decimal UnitCostOf(PurchaseOrderLine orderLine, PurchaseOrder order) =>
        ProcurementDecimal.Round(PurchasePricing.PricePerBaseUnit(orderLine.UnitPrice, orderLine.UomConversionFactor) * order.ExchangeRate, 6);

    private static List<StockPart> PartsOf(ReceivedLine entry) =>
        entry.Tracking.Count == 0
            ? [StockPart.Untracked(entry.Line.ReceivedQuantity - entry.Line.RejectedQuantity)]
            : [.. entry.Tracking.Select(t => new StockPart(t.LotNumber, t.SerialNumber, t.ExpirationDate, t.ManufacturingDate, t.Quantity, t.StorageLocationId))];

    private async Task<IReadOnlyDictionary<Guid, LineBooking>> ReceiveCoreAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, IReadOnlyList<ReceivedLine> received, IReadOnlyDictionary<Guid, Guid> purchaseReceipts, CancellationToken cancellationToken)
    {
        var bookings = new Dictionary<Guid, LineBooking>();
        var available = await locations.ListAsync(receipt.WarehouseId!.Value, MaxBins, cancellationToken).ConfigureAwait(false);
        foreach (var entry in received)
        {
            var net = entry.Line.ReceivedQuantity - entry.Line.RejectedQuantity;
            if (entry.Item is null || net <= 0m)
            {
                bookings[entry.Line.Id] = new LineBooking(entry.Line.DestinationLocationId, Quarantine: null);
                continue;
            }

            var free = entry.Line.DestinationLocationId ?? DefaultBin(available) ?? throw GoodsReceivingErrors.NoLocation();
            var quarantine = entry.Line.RequiresQualityControl ? QuarantineBin(available) ?? free : (Guid?)null;
            await PutAsync(receipt, order, entry, purchaseReceipts[entry.Line.Id], (quarantine ?? free, quarantine is not null), cancellationToken).ConfigureAwait(false);
            bookings[entry.Line.Id] = new LineBooking(free, quarantine);
        }

        return bookings;
    }

    private async Task PutAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, ReceivedLine entry, Guid purchaseReceiptId, (Guid Bin, bool Quarantine) place, CancellationToken cancellationToken)
    {
        var item = entry.Item!;
        var cost = UnitCostOf(entry.OrderLine, order);
        foreach (var part in PartsOf(entry))
        {
            var target = place.Quarantine ? place.Bin : part.Location ?? place.Bin;
            var lot = part.Lot is { Length: > 0 } number
                ? await lotBook.EnsureAsync(item, order.SupplierId, number, part.Manufacturing, part.Expiration, cancellationToken).ConfigureAwait(false)
                : null;
            var quantity = PurchasePricing.ToBase(part.Quantity, entry.OrderLine.UomConversionFactor);
            await PostAsync(new Movement(item, target, receipt.WarehouseId!.Value, quantity, cost, lot?.Id, purchaseReceiptId, StockMovement.GoodsReceiptIn, receipt.ReceiptNumber) { Origin = InboundOriginType }, cancellationToken).ConfigureAwait(false);
            if (part.Serial is { Length: > 0 } serial)
            {
                await lotBook.AddSerialAsync(item.Id, serial, target, lot?.Id, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task PostAsync(Movement movement, CancellationToken cancellationToken)
    {
        if (movement.Quantity == 0m)
        {
            return;
        }

        var bin = await references.BinAsync(movement.Bin, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.WrongWarehouseLocation(movement.Bin);
        var posting = new StockPosting(movement.Item, bin.Id, bin.Barcode, movement.Warehouse, movement.Quantity, movement.Cost, movement.Lot, movement.Origin, movement.OriginId, movement.Notes, movement.Type);
        _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReleaseCoreAsync(GoodsReceivingReceipt receipt, GoodsReceivingLine line, decimal released, Guid target, IReadOnlyList<GoodsReceivingTracking> entries, CancellationToken cancellationToken)
    {
        if (line.ItemId is not { } itemId || line.QuarantineLocationId is not { } quarantine || released <= 0m || quarantine == target)
        {
            return;
        }

        var item = await references.ItemAsync(itemId, cancellationToken).ConfigureAwait(false);
        var orderLine = await references.OrderLineAsync(line.PurchaseOrderLineId, cancellationToken).ConfigureAwait(false);
        var order = orderLine is null ? null : await references.OrderAsync(orderLine.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        if (item is null || orderLine is null || order is null)
        {
            return;
        }

        var cost = UnitCostOf(orderLine, order);
        var remaining = released;
        var parts = entries.Count == 0
            ? [StockPart.Untracked(line.QuarantinedQuantity)]
            : entries.Select(t => new StockPart(t.LotNumber, t.SerialNumber, t.ExpirationDate, t.ManufacturingDate, t.Quantity, t.StorageLocationId)).ToList();
        foreach (var part in parts)
        {
            var take = Math.Min(remaining, part.Quantity);
            if (take <= 0m)
            {
                continue;
            }

            remaining -= take;
            var lot = part.Lot is { Length: > 0 } number ? await lotBook.FindAsync(item.Id, number, cancellationToken).ConfigureAwait(false) : null;
            var quantity = PurchasePricing.ToBase(take, orderLine.UomConversionFactor);
            var notes = line.Id.ToString();
            await PostAsync(new Movement(item, quarantine, receipt.WarehouseId!.Value, -quantity, cost, lot?.Id, receipt.Id, StockMovement.QualityReleaseOut, notes), cancellationToken).ConfigureAwait(false);
            await PostAsync(new Movement(item, target, receipt.WarehouseId.Value, quantity, cost, lot?.Id, receipt.Id, StockMovement.QualityReleaseIn, notes), cancellationToken).ConfigureAwait(false);
            if (part.Serial is { Length: > 0 } serial)
            {
                await lotBook.PlaceSerialAsync(item.Id, serial, target, lot?.Id, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private sealed record StockPart(string? Lot, string? Serial, DateOnly? Expiration, DateOnly? Manufacturing, decimal Quantity, Guid? Location)
    {
        public static StockPart Untracked(decimal quantity) => new(Lot: null, Serial: null, Expiration: null, Manufacturing: null, quantity, Location: null);
    }

    private sealed record Movement(StockItem Item, Guid Bin, Guid Warehouse, decimal Quantity, decimal Cost, Guid? Lot, Guid OriginId, string Type, string Notes)
    {
        public string Origin { get; init; } = OriginType;
    }
}
