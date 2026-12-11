// <copyright file="ProcurementInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Records the incoming inspection of a quarantined goods receipt line on the procurement receipts that booked it (Laravel
/// "QualityResolutionService::release"): the released quantity is taken line by line of the procurement receipts, in the order they were
/// booked; a rejection releases nothing. The caller saves the changes.
/// </summary>
/// <param name="purchaseReceipts">The procurement receipts.</param>
/// <param name="purchaseLines">The procurement receipt lines.</param>
/// <param name="inspector">The inspection recorder of the procurement receipts.</param>
public sealed class ProcurementInspection(
    IRepository<PurchaseReceipt> purchaseReceipts,
    IRepository<PurchaseReceiptLine> purchaseLines,
    GoodsReceiptInspector inspector)
{
    /// <summary>
    /// Inspects the procurement lines of a goods receipt line.
    /// </summary>
    /// <param name="line">The goods receipt line.</param>
    /// <param name="released">The quantity released from quarantine.</param>
    /// <param name="notes">The notes of the inspection.</param>
    /// <param name="user">The inspector.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the inspection is recorded (not saved).</returns>
    public Task InspectAsync(GoodsReceivingLine line, decimal released, string? notes, Guid user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return InspectCoreAsync(line, released, notes, user, cancellationToken);
    }

    private async Task InspectCoreAsync(GoodsReceivingLine line, decimal released, string? notes, Guid user, CancellationToken cancellationToken)
    {
        var ids = JsonSerializer.Deserialize<List<Guid>>(line.PurchaseReceiptLineIds ?? "[]") ?? [];
        var rows = (await purchaseLines.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Where(l => l.IsInspectionPending).OrderBy(l => l.Id).ToList();
        var remaining = released;
        var perReceipt = new Dictionary<Guid, List<InspectionResultInput>>();
        foreach (var row in rows)
        {
            var take = Math.Min(remaining, row.InQuarantine);
            remaining -= take;
            if (!perReceipt.TryGetValue(row.PurchaseReceiptId, out var results))
            {
                results = [];
                perReceipt[row.PurchaseReceiptId] = results;
            }

            results.Add(new InspectionResultInput { PurchaseReceiptLineId = row.Id, QuantityReleased = take, Notes = notes });
        }

        foreach (var (receiptId, results) in perReceipt)
        {
            var purchaseReceipt = await purchaseReceipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false);
            if (purchaseReceipt is not null)
            {
                _ = await inspector.InspectAsync(purchaseReceipt, new InspectionInput { Results = results }, user, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
