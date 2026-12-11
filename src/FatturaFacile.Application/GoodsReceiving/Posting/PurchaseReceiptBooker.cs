// <copyright file="PurchaseReceiptBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Books the lines of a goods receipt as a procurement receipt of the purchase order (Laravel "GoodsReceiptPostingService::post" calling
/// the procurement service): the order balance and status, the GR/IR accrual and the quarantine flag follow. The changes are saved
/// after each receipt so the next one reads the new balance of the order.
/// </summary>
/// <param name="processor">The procurement receipts.</param>
/// <param name="ledger">The accrual entry of a procurement receipt.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PurchaseReceiptBooker(PurchaseReceiptProcessor processor, IGoodsReceiptJournalPoster ledger, IUnitOfWork unitOfWork)
{
    private const int NotesMaxLength = 2000;

    /// <summary>
    /// Books a group of lines as one procurement receipt.
    /// </summary>
    /// <param name="receipt">The goods receipt.</param>
    /// <param name="order">The tracked purchase order.</param>
    /// <param name="group">The lines of the group: all free stock, or all in quarantine.</param>
    /// <param name="quarantine">Whether the group waits for the incoming inspection.</param>
    /// <param name="user">The receiving user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The procurement receipt, and its lines by purchase order line.</returns>
    public Task<(Guid ReceiptId, IReadOnlyDictionary<Guid, List<Guid>> Lines)> BookAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, IReadOnlyList<ReceivedLine> group, bool quarantine, Guid user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(group);
        return BookCoreAsync(receipt, order, group, quarantine, user, cancellationToken);
    }

    private static string NotesOf(GoodsReceivingReceipt receipt)
    {
        var text = receipt.Notes is { Length: > 0 } notes ? receipt.ReceiptNumber + " - " + notes : receipt.ReceiptNumber;
        return text.Length > NotesMaxLength ? text[..NotesMaxLength] : text;
    }

    private async Task<(Guid ReceiptId, IReadOnlyDictionary<Guid, List<Guid>> Lines)> BookCoreAsync(GoodsReceivingReceipt receipt, PurchaseOrder order, IReadOnlyList<ReceivedLine> group, bool quarantine, Guid user, CancellationToken cancellationToken)
    {
        var input = new ReceiptInput
        {
            SupplierDeliveryNoteRef = receipt.SupplierDdtNumber,
            ReceivedDate = receipt.PhysicalArrivalDate,
            WarehouseId = receipt.WarehouseId,
            InspectionRequired = quarantine,
            Notes = NotesOf(receipt),
            OverToleranceApproved = true,
            Lines = [.. group.SelectMany(g => ProcurementLineBuilder.Build(g.Line, g.Tracking))],
        };
        var (purchaseReceipt, written) = await processor.ProcessAsync(order, input, user, cancellationToken).ConfigureAwait(false);
        _ = await ledger.PostAsync(purchaseReceipt, written, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var booked = new Dictionary<Guid, List<Guid>>();
        foreach (var line in written)
        {
            if (!booked.TryGetValue(line.PurchaseOrderLineId, out var list))
            {
                list = [];
                booked[line.PurchaseOrderLineId] = list;
            }

            list.Add(line.Id);
        }

        return (purchaseReceipt.Id, booked);
    }
}
