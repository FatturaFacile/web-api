// <copyright file="GoodsReceiptPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Posts a goods receipt (Laravel "GoodsReceiptPostingService"). The tolerances are checked again on the live order balance: a delivery
/// held for a buyer stays unposted ("pending_tolerance_approval"). Otherwise the goods enter the procurement receipts (the order
/// balance, the GR/IR accrual and the status of the order) - one receipt for the free stock and one for the goods that wait in
/// quarantine for the incoming inspection - and the stock ledger, and the internal voucher is stamped. The caller saves the changes.
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="references">The records the receipt refers to.</param>
/// <param name="itemIndex">The stock item of the order lines.</param>
/// <param name="assessor">The tolerance and tracking check of a line.</param>
/// <param name="purchaseReceipts">The procurement receipts.</param>
/// <param name="stock">The stock booker.</param>
/// <param name="context">The caller and the clock.</param>
/// <param name="inspections">The inbound inspections.</param>
/// <param name="procurementReceipts">The booked procurement receipts.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GoodsReceiptPoster(
    GoodsReceiptBook book,
    ReceiptReferences references,
    OrderLineItemIndex itemIndex,
    ReceiptAssessor assessor,
    PurchaseReceiptBooker purchaseReceipts,
    ReceiptStockBooker stock,
    FulfilmentContext context,
    InboundInspections inspections,
    IRepository<PurchaseReceipt> procurementReceipts,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Posts a draft receipt, or holds it for a buyer when a line is out of tolerance.
    /// </summary>
    /// <param name="receipt">The tracked draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the receipt is posted or held (not saved).</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The caller created the order or the order cannot receive goods.</exception>
    public Task PostAsync(GoodsReceivingReceipt receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return PostCoreAsync(receipt, cancellationToken);
    }

    private static IEnumerable<(PurchaseOrderLine Line, decimal Quantity, string? LotCode)> Goods(ReceivedLine entry) =>
        entry.Tracking.Any(t => t.LotNumber is not null)
            ? entry.Tracking.Select(t => (entry.OrderLine, t.Quantity, t.LotNumber))
            : [(entry.OrderLine, entry.Line.ReceivedQuantity - entry.Line.RejectedQuantity, null)];

    private async Task PostCoreAsync(GoodsReceivingReceipt receipt, CancellationToken cancellationToken)
    {
        var user = context.UserId ?? throw new UnauthenticatedException();
        var order = await references.OrderAsync(receipt.PurchaseOrderId, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.OrderNotReceivable("missing");
        PurchaseOrderFulfilmentGuard.RequireReceivable(order, user);

        var rows = await book.LinesAsync(receipt.Id, cancellationToken).ConfigureAwait(false);
        var orderLines = (await references.LinesOfOrderAsync(order.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var itemByLine = await itemIndex.ForLinesAsync([.. orderLines.Values], cancellationToken).ConfigureAwait(false);
        var entries = (await book.TrackingAsync([.. rows.Select(l => l.Id)], cancellationToken).ConfigureAwait(false)).ToLookup(t => t.GoodsReceiptLineId);

        var received = new List<ReceivedLine>(rows.Count);
        var warnings = new List<ToleranceWarningDto>();
        foreach (var row in rows)
        {
            var orderLine = orderLines.GetValueOrDefault(row.PurchaseOrderLineId) ?? throw GoodsReceivingErrors.LineNotOnOrder(row.LineNumber);
            _ = itemByLine.TryGetValue(orderLine.Id, out var item);
            var entry = new ReceivedLine(row, item, orderLine, [.. entries[row.Id]]);
            if (await assessor.AssessAsync(receipt, order, entry, cancellationToken).ConfigureAwait(false) is { } warning)
            {
                warnings.Add(warning);
            }

            received.Add(entry);
        }

        receipt.SetWarnings(GoodsReceiptViewBuilder.SerializeWarnings(warnings));
        if (received.Exists(r => ToleranceStatuses.IsBlocked(r.Line.ToleranceStatus)))
        {
            receipt.HoldForToleranceApproval();
            return;
        }

        var ids = new List<Guid>();
        var booked = new Dictionary<Guid, List<Guid>>();
        var receiptOfLine = new Dictionary<Guid, Guid>();
        foreach (var quarantine in new[] { false, true })
        {
            var group = received.Where(r => r.Line.RequiresQualityControl == quarantine).ToList();
            if (group.Count == 0)
            {
                continue;
            }

            var (receiptId, lineIds) = await purchaseReceipts.BookAsync(receipt, order, group, quarantine, user, cancellationToken).ConfigureAwait(false);
            ids.Add(receiptId);
            group.ForEach(r => receiptOfLine[r.Line.Id] = receiptId);
            foreach (var (orderLineId, list) in lineIds)
            {
                booked[orderLineId] = list;
            }
        }

        var bookings = await stock.ReceiveAsync(receipt, order, received, receiptOfLine, cancellationToken).ConfigureAwait(false);
        foreach (var entry in received)
        {
            var place = bookings[entry.Line.Id];
            entry.Line.RecordBooking(JsonSerializer.Serialize(booked.GetValueOrDefault(entry.Line.PurchaseOrderLineId) ?? []), place.Destination, place.Quarantine);
        }

        // The lots must be stored before the inspections can hold them.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var group in received.GroupBy(r => receiptOfLine[r.Line.Id]))
        {
            var booking = await procurementReceipts.GetByIdAsync(group.Key, cancellationToken).ConfigureAwait(false);
            await inspections.OpenAsync(order, booking!, [.. group.SelectMany(Goods)], cancellationToken).ConfigureAwait(false);
        }

        receipt.MarkPosted(received.Exists(r => r.Line.RequiresQualityControl), user, context.UtcNow, JsonSerializer.Serialize(ids));
    }
}
