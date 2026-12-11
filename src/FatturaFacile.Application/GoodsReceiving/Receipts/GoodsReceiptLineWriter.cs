// <copyright file="GoodsReceiptLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Writes one received line and its tracking (Laravel "GoodsReceiptService::writeLine"): the quantities, the lot, serial and
/// expiry rules of the item, the delivery tolerance and the quarantine routing.
/// </summary>
/// <param name="receiptLines">The receipt lines.</param>
/// <param name="receiptTracking">The receipt tracking entries.</param>
/// <param name="tolerances">The delivery tolerances.</param>
/// <param name="quality">The quality gate.</param>
/// <param name="tracking">The tracking validator.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class GoodsReceiptLineWriter(
    IRepository<GoodsReceivingLine> receiptLines,
    IRepository<GoodsReceivingTracking> receiptTracking,
    ToleranceResolver tolerances,
    QualityGate quality,
    TrackingValidator tracking,
    ITenantProvider tenants)
{
    /// <summary>
    /// Writes a line of a receipt.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="order">The purchase order.</param>
    /// <param name="orderLine">The order line the goods are received against.</param>
    /// <param name="item">The stock item of the order line, if any.</param>
    /// <param name="input">The line as the request sent it.</param>
    /// <param name="number">The position of the line in the request, from 1.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line, added and not yet saved.</returns>
    public Task<GoodsReceivingLine> WriteAsync(
        GoodsReceivingReceipt receipt,
        PurchaseOrder order,
        PurchaseOrderLine orderLine,
        StockItem? item,
        GoodsReceiptLineInput input,
        int number,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(orderLine);
        ArgumentNullException.ThrowIfNull(input);
        return WriteCoreAsync(receipt, order, orderLine, item, input, number, cancellationToken);
    }

    private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<GoodsReceivingLine> WriteCoreAsync(
        GoodsReceivingReceipt receipt,
        PurchaseOrder order,
        PurchaseOrderLine orderLine,
        StockItem? item,
        GoodsReceiptLineInput input,
        int number,
        CancellationToken cancellationToken)
    {
        var received = ToleranceEvaluator.Round(input.ReceivedQuantity.Value!.Value);
        var rejected = ToleranceEvaluator.Round(input.RejectedQuantity.Value ?? 0m);
        if (received <= 0m || rejected < 0m || rejected > received)
        {
            throw GoodsReceivingErrors.InvalidQuantity(number);
        }

        var sources = input.Tracking.Value ?? [];
        var entries = sources
            .Select(t => new TrackingEntry(t.LotNumber.Value, t.SerialNumber.Value, t.ExpirationDate.Value, ToleranceEvaluator.Round(t.Quantity.Value!.Value)))
            .ToList();
        await tracking.ValidateAsync(item, entries, received - rejected, number, cancellationToken).ConfigureAwait(false);

        var quantities = new DeliveryQuantities(
            ToleranceEvaluator.Round(orderLine.QuantityOrdered - orderLine.QuantityCancelled),
            ToleranceEvaluator.Round(orderLine.QuantityReceived),
            received,
            rejected);
        var final = input.IsFinalDelivery.Value ?? false;
        var tolerance = await tolerances.ResolveAsync(orderLine.Id, item?.Id, order.SupplierId, cancellationToken).ConfigureAwait(false);
        var evaluation = ToleranceEvaluator.Evaluate(quantities, tolerance, final);
        var inspect = await quality.RequiresInspectionAsync(item, order.SupplierId, cancellationToken).ConfigureAwait(false);

        var line = new GoodsReceivingLine(receipt.Id, orderLine.Id, orderLine.LineNumber);
        line.AssignTenant(tenants.TenantId);
        line.SetQuantities(item?.Id, quantities.Ordered, quantities.PreviouslyReceived, received, rejected, inspect, orderLine.Uom);
        line.SetTolerance(evaluation.Status, evaluation.VariancePct, tolerance.Over, tolerance.Under, tolerance.Mode, final);
        line.SetPlacement(input.DestinationLocationId.Value, Text(input.Notes.Value));
        await receiptLines.AddAsync(line, cancellationToken).ConfigureAwait(false);

        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index];
            var part = new GoodsReceivingTracking(line.Id, entry.Quantity);
            part.AssignTenant(tenants.TenantId);
            part.Describe(Text(entry.LotNumber), Text(entry.SerialNumber), entry.ExpirationDate, sources[index].ManufacturingDate.Value, sources[index].StorageLocationId.Value);
            await receiptTracking.AddAsync(part, cancellationToken).ConfigureAwait(false);
        }

        return line;
    }
}
