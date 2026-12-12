// <copyright file="ListInTransitQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ListInTransitQuery"/>: the lines of the transfers that are shipped, partly received or waiting on a discrepancy,
/// oldest shipment first.
/// </summary>
/// <param name="orders">The transfer orders.</param>
/// <param name="lines">The transfer lines.</param>
/// <param name="items">The stock items.</param>
public sealed class ListInTransitQueryHandler(IRepository<TransferOrder> orders, IRepository<TransferOrderLine> lines, IRepository<StockItem> items)
    : IRequestHandler<ListInTransitQuery, IReadOnlyList<InTransitLineDto>>
{
    private static readonly string[] OpenStatuses = [TransferOrder.InTransit, TransferOrder.PartiallyReceived, TransferOrder.DiscrepancyPending];

    /// <inheritdoc/>
    public Task<IReadOnlyList<InTransitLineDto>> Handle(ListInTransitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InTransitLineDto>> HandleCoreAsync(ListInTransitQuery query, CancellationToken cancellationToken)
    {
        var destination = query.DestinationWarehouseId.Value;
        var open = (await orders.ListAsync(o => OpenStatuses.Contains(o.Status) && (destination == null || o.DestinationWarehouseId == destination), cancellationToken).ConfigureAwait(false))
            .OrderBy(o => o.ShippedAt)
            .ThenBy(o => o.TransferNumber, StringComparer.Ordinal)
            .ToList();
        var orderIds = open.ConvertAll(o => o.Id);
        var rows = (await lines.ListAsync(l => orderIds.Contains(l.TransferOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.TransferOrderId);
        var itemIds = rows.SelectMany(g => g).Select(l => l.StockItemId).Distinct().ToList();
        var skus = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.Sku);

        var result = new List<InTransitLineDto>();
        foreach (var order in open)
        {
            foreach (var line in rows[order.Id].OrderBy(l => l.Id))
            {
                var outstanding = Math.Max(0m, line.QuantityShipped - line.QuantityReceived - line.QuantityDamaged);
                result.Add(new InTransitLineDto(
                    order.Id,
                    order.TransferNumber,
                    order.Status,
                    order.SourceWarehouseId,
                    order.DestinationWarehouseId,
                    order.TransitBinId,
                    line.Id,
                    line.StockItemId,
                    skus.GetValueOrDefault(line.StockItemId),
                    line.LotId,
                    InventoryMath.Quantity(line.QuantityShipped),
                    InventoryMath.Quantity(line.QuantityReceived),
                    InventoryMath.Quantity(line.QuantityDamaged),
                    InventoryMath.Quantity(outstanding),
                    order.ShippedAt));
            }
        }

        return result;
    }
}
