// <copyright file="InboundQueueReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the inbound queue of the dashboard (Laravel "DatabaseWmsOperationsFeed::inboundQueue"): the goods receipts still to be posted and
/// the transfer orders on their way. The supplier advance notices and the load units belong to other modules and slices, so those lists
/// are empty for now.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="transfers">The transfer orders.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class InboundQueueReader(IRepository<GoodsReceivingReceipt> receipts, IRepository<TransferOrder> transfers, IRepository<Warehouse> warehouses)
{
    private static readonly string[] OpenReceiptStatuses = [ReceiptStatuses.Draft, ReceiptStatuses.PendingToleranceApproval, ReceiptStatuses.InQualityInspection];
    private static readonly string[] OpenTransferStatuses = [TransferOrder.InTransit, TransferOrder.PartiallyReceived];

    /// <summary>Reads the queue.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="limit">The most rows of each list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queue.</returns>
    public Task<InboundQueueDto> ReadAsync(Guid? warehouseId, int limit, CancellationToken cancellationToken) =>
        ReadCoreAsync(warehouseId, limit, cancellationToken);

    private async Task<InboundQueueDto> ReadCoreAsync(Guid? warehouseId, int limit, CancellationToken cancellationToken)
    {
        var receiptRows = (await receipts.ListAsync(
                r => OpenReceiptStatuses.Contains(r.Status) && (warehouseId == null || r.WarehouseId == warehouseId || r.WarehouseId == null),
                cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.PhysicalArrivalDate)
            .ThenBy(r => r.ReceiptNumber, StringComparer.Ordinal)
            .Select(r => new InboundReceiptDto(r.Id, r.ReceiptNumber, r.Status, DashboardFormat.Day(r.PhysicalArrivalDate), r.PackageCount, r.CarrierName))
            .ToList();
        var names = (await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        var transferRows = (await transfers.ListAsync(
                t => OpenTransferStatuses.Contains(t.Status) && (warehouseId == null || t.DestinationWarehouseId == warehouseId),
                cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.ShippedAt, Comparer<DateTime?>.Default)
            .ThenBy(t => t.TransferNumber, StringComparer.Ordinal)
            .Select(t => new InboundTransferDto(t.Id, t.TransferNumber, t.Status, names.GetValueOrDefault(t.SourceWarehouseId), names.GetValueOrDefault(t.DestinationWarehouseId), t.ShippedAt))
            .ToList();
        var totals = new InboundTotalsDto(Asns: 0, AsnsOverdue: 0, receiptRows.Count, transferRows.Count, UnitsInTransit: 0);
        return new InboundQueueDto(totals, [], [.. receiptRows.Take(limit)], [.. transferRows.Take(limit)]);
    }
}
