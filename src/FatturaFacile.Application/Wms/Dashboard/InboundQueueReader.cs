// <copyright file="InboundQueueReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the inbound queue of the dashboard (Laravel "DatabaseWmsOperationsFeed::inboundQueue"): the goods receipts still to be posted and
/// the transfer orders on their way, and the supplier shipping notices still to arrive with their logistic units.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="transfers">The transfer orders.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="asns">The shipping notices.</param>
/// <param name="asnUnits">Their logistic units.</param>
/// <param name="clock">The clock.</param>
public sealed class InboundQueueReader(IRepository<GoodsReceivingReceipt> receipts, IRepository<TransferOrder> transfers, IRepository<Warehouse> warehouses, IRepository<SupplierAsn> asns, IRepository<SupplierAsnUnit> asnUnits, TimeProvider clock)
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
        var (asnRows, unitsInTransit) = await ShippingNoticesAsync(cancellationToken).ConfigureAwait(false);
        var totals = new InboundTotalsDto(asnRows.Count, asnRows.Count(a => a.IsOverdue), receiptRows.Count, transferRows.Count, unitsInTransit);
        return new InboundQueueDto(totals, [.. asnRows.Take(limit)], [.. receiptRows.Take(limit)], [.. transferRows.Take(limit)]);
    }

    /// <summary>A notice names no warehouse, so every notice on its way is listed whatever warehouse is chosen.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notices and the number of their logistic units.</returns>
    private async Task<(List<InboundAsnDto> Rows, int Units)> ShippingNoticesAsync(CancellationToken cancellationToken)
    {
        var statuses = SupplierAsnStatuses.InTransit.ToList();
        var open = await asns.ListAsync(a => statuses.Contains(a.Status), cancellationToken).ConfigureAwait(false);
        var ids = open.Select(a => a.Id).ToList();
        var units = await asnUnits.CountAsync(u => ids.Contains(u.AsnId), cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var rows = open
            .OrderBy(a => a.ExpectedArrivalDate ?? DateOnly.MaxValue)
            .ThenBy(a => a.AsnNumber, StringComparer.Ordinal)
            .Select(a => new InboundAsnDto(a.Id, a.AsnNumber, a.SupplierDdtNumber, a.CarrierName, a.TrackingNumber, a.ExpectedArrivalDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), a.PackagesCount, a.Status, a.ExpectedArrivalDate < today))
            .ToList();
        return (rows, units);
    }
}
