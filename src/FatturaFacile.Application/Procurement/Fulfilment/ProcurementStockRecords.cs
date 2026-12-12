// <copyright file="ProcurementStockRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The stock records around the ledger movements of a procurement receipt: the order lines, the moving average cost of
/// the items, the lots and the serial numbers (the record keeping of Laravel "SupplierReceiptStockService").
/// </summary>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="receipts">The goods receipts.</param>
public sealed class ProcurementStockRecords(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<PurchaseReceipt> receipts)
{
    /// <summary>
    /// Gets the warehouse a receipt went to.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse, or <see langword="null"/>.</returns>
    public async Task<Guid?> ReceiptWarehouseAsync(Guid receiptId, CancellationToken cancellationToken) =>
        (await receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false))?.WarehouseId;

    /// <summary>
    /// Gets the order lines of some receipt lines.
    /// </summary>
    /// <param name="ids">Their identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order lines.</returns>
    public Task<IReadOnlyList<PurchaseOrderLine>> OrderLinesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        orderLines.ListAsync(l => ids.Contains(l.Id), cancellationToken);

    /// <summary>
    /// Blends an inbound quantity into the moving average cost of an item, before its movement is posted.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="quantity">The quantity received.</param>
    /// <param name="unitCost">Its unit cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the update; the item is changed, not saved.</returns>
    public Task BlendAverageCostAsync(StockItem item, decimal quantity, decimal unitCost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return BlendCoreAsync(item, quantity, unitCost, cancellationToken);
    }

    /// <summary>
    /// Says whether a serial number of an item is already known.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="serial">The serial number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether it exists.</returns>
    public Task<bool> SerialExistsAsync(Guid itemId, string serial, CancellationToken cancellationToken) =>
        serials.AnyAsync(s => s.StockItemId == itemId && s.SerialNumber == serial, cancellationToken);

    /// <summary>
    /// Finds the lot of an item by number.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="number">The lot number, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot identifier, or <see langword="null"/>.</returns>
    public async Task<Guid?> LotIdAsync(Guid itemId, string? number, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(number))
        {
            return null;
        }

        var found = await lots.ListAsync(l => l.StockItemId == itemId && l.LotNumber == number, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0].Id;
    }

    /// <summary>
    /// Quarantines a lot.
    /// </summary>
    /// <param name="lot">The tracked lot.</param>
    public void Quarantine(StockLot lot)
    {
        ArgumentNullException.ThrowIfNull(lot);
        lot.Classify(isQuarantined: true, complianceStatus: null);
        lots.Update(lot);
    }

    /// <summary>
    /// Moves released serial numbers from the quarantine bin and releases the lot when nothing of it stays there; the
    /// movements must be saved first.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="lotId">The lot, or <see langword="null"/>.</param>
    /// <param name="bins">The quarantine bin and the target bin.</param>
    /// <param name="quantity">The released quantity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the records are changed (not saved).</returns>
    public async Task ReleaseAsync(Guid itemId, Guid? lotId, (Guid Quarantine, Guid Target) bins, decimal quantity, CancellationToken cancellationToken)
    {
        var waiting = await serials.ListAsync(s => s.StockItemId == itemId && s.CurrentWarehouseBinId == bins.Quarantine && (lotId == null || s.LotId == lotId), cancellationToken).ConfigureAwait(false);
        foreach (var serial in waiting.OrderBy(s => s.SerialNumber, StringComparer.Ordinal).Take((int)quantity))
        {
            serial.Place(serial.Status, bins.Target, serial.LotId);
            serial.SetCompliance(StockLot.ComplianceReleased);
            serials.Update(serial);
        }

        if (lotId is { } id
            && !await quants.AnyAsync(q => q.LotId == id && q.WarehouseBinId == bins.Quarantine && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false)
            && await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } lot)
        {
            lot.Classify(isQuarantined: false, complianceStatus: null);
            lots.Update(lot);
        }
    }

    private async Task BlendCoreAsync(StockItem item, decimal quantity, decimal unitCost, CancellationToken cancellationToken)
    {
        var onHand = (await quants.ListAsync(q => q.StockItemId == item.Id, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand);
        var average = onHand > 0m
            ? Math.Round(((onHand * item.CurrentMovingAverageCost) + (quantity * unitCost)) / (onHand + quantity), 4, MidpointRounding.AwayFromZero)
            : unitCost;
        item.SetCostAndSize(item.StandardCost, average, item.WeightKg, item.VolumeM3);
        items.Update(item);
    }
}
