// <copyright file="OutboundQueueReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the outbound queue of the dashboard (Laravel "WmsDashboardService::outboundQueue"). The waves and the WMS shipments are later
/// slices, so only the sales orders ready to be picked that no pick list covers are counted for now.
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="pickLists">The pick lists.</param>
public sealed class OutboundQueueReader(IRepository<SalesOrder> orders, IRepository<StockPickList> pickLists)
{
    private static readonly string[] ReservableStatuses = [SalesOrderStatus.Confirmed, SalesOrderStatus.Approved, SalesOrderStatus.InProduction, SalesOrderStatus.InFulfillment];
    private static readonly string[] ClosedPickListStatuses = [StockPickList.Cancelled, StockPickList.Shipped];

    /// <summary>Reads the queue.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queue.</returns>
    public Task<OutboundQueueDto> ReadAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        ReadCoreAsync(warehouseId, cancellationToken);

    private async Task<OutboundQueueDto> ReadCoreAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var covered = (await pickLists.ListAsync(p => p.OriginDocumentId != null && !ClosedPickListStatuses.Contains(p.Status), cancellationToken).ConfigureAwait(false))
            .Select(p => p.OriginDocumentId!.Value)
            .ToHashSet();
        var awaiting = (await orders.ListAsync(
                o => ReservableStatuses.Contains(o.Status) && (warehouseId == null || o.WarehouseId == null || o.WarehouseId == warehouseId),
                cancellationToken).ConfigureAwait(false))
            .Count(o => !covered.Contains(o.Id));
        return new OutboundQueueDto(new OutboundTotalsDto(awaiting, 0, 0, 0), [], []);
    }
}
