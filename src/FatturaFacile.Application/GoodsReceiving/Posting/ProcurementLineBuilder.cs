// <copyright file="ProcurementLineBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Builds the procurement receipt lines of a goods receipt line (Laravel "GoodsReceiptPostingService::procurementLines"): one per lot
/// and location, the serial numbers of a group together, the rejected quantity on the first one.
/// </summary>
public static class ProcurementLineBuilder
{
    /// <summary>The reason recorded for the quantity rejected at the dock.</summary>
    public const string DockRejectionReason = "goods_receiving_rejected_at_dock";

    /// <summary>
    /// Builds the procurement lines of a receipt line.
    /// </summary>
    /// <param name="line">The receipt line.</param>
    /// <param name="entries">The tracking entries of the line.</param>
    /// <returns>The procurement lines, at least one.</returns>
    public static IReadOnlyList<ReceiptLineInput> Build(GoodsReceivingLine line, IReadOnlyList<GoodsReceivingTracking> entries)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(entries);
        var rejected = line.RejectedQuantity;
        var groups = new List<Group>();
        foreach (var entry in entries)
        {
            var location = entry.StorageLocationId ?? line.DestinationLocationId;
            var group = groups.Find(g => string.Equals(g.Lot, entry.LotNumber ?? string.Empty, StringComparison.Ordinal) && g.Location == location);
            if (group is null)
            {
                group = new Group(entry.LotNumber ?? string.Empty, location);
                groups.Add(group);
            }

            group.Quantity = ToleranceEvaluator.Round(group.Quantity + entry.Quantity);
            if (!string.IsNullOrEmpty(entry.SerialNumber))
            {
                group.Serials.Add(entry.SerialNumber);
            }
        }

        if (groups.Count == 0)
        {
            groups.Add(new Group(string.Empty, line.DestinationLocationId) { Quantity = ToleranceEvaluator.Round(line.ReceivedQuantity - rejected) });
        }

        var result = new List<ReceiptLineInput>(groups.Count);
        for (var index = 0; index < groups.Count; index++)
        {
            var group = groups[index];
            var first = index == 0;
            result.Add(new ReceiptLineInput
            {
                PurchaseOrderLineId = line.PurchaseOrderLineId,
                QuantityReceived = first ? ToleranceEvaluator.Round(group.Quantity + rejected) : group.Quantity,
                QuantityAccepted = group.Quantity,
                QuantityRejected = first ? rejected : 0m,
                LotNumber = group.Lot.Length == 0 ? null : group.Lot,
                SerialNumbers = [.. group.Serials],
                WarehouseLocationId = group.Location,
                RejectionReason = first && rejected > 0m ? DockRejectionReason : null,
            });
        }

        return result;
    }

    private sealed class Group(string lot, Guid? location)
    {
        public string Lot { get; } = lot;

        public Guid? Location { get; } = location;

        public decimal Quantity { get; set; }

        public List<string> Serials { get; } = [];
    }
}
