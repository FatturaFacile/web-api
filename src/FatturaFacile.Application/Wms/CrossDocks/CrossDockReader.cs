// <copyright file="CrossDockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Presents cross-dock orders with their lines, warehouse and ADR assessment.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CrossDockReader(IRepository<CrossDockLine> lines, IRepository<StockItem> items, IRepository<Warehouse> warehouses, IMapper mapper)
{
    /// <summary>Tells how much of the order is matched to the outbound side.</summary>
    /// <param name="status">The status of the order.</param>
    /// <param name="rows">The lines.</param>
    /// <returns>"unmatched", "partial" or "matched".</returns>
    public static string MatchStatus(string status, IReadOnlyList<CrossDockLine> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Sum(l => l.OutboundQuantity) <= 0m)
        {
            return "unmatched";
        }

        var received = string.Equals(status, WmsCrossDockStatuses.Received, StringComparison.Ordinal) || string.Equals(status, WmsCrossDockStatuses.Shipped, StringComparison.Ordinal);
        return rows.All(l => l.OutboundQuantity >= (received ? l.ReceivedQuantity : l.InboundQuantity)) ? "matched" : "partial";
    }

    /// <summary>Presents orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented orders, in the same order.</returns>
    public Task<IReadOnlyList<CrossDockOrderDto>> PresentAsync(IReadOnlyList<CrossDockOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return PresentCoreAsync(orders, cancellationToken);
    }

    private static CrossDockAdrDto Adr(CrossDockOrder order)
    {
        var stored = string.IsNullOrEmpty(order.AdrAssessment) ? AdrAssessment.None : JsonSerializer.Deserialize<AdrAssessment>(order.AdrAssessment) ?? AdrAssessment.None;
        return new CrossDockAdrDto(
            stored.HasDangerousGoods,
            stored.TotalPoints,
            stored.Threshold,
            stored.RequiresFullAdr,
            stored.Blocked,
            stored.Violations,
            stored.Warnings,
            order.AdrCheckedAt);
    }

    private async Task<IReadOnlyList<CrossDockOrderDto>> PresentCoreAsync(IReadOnlyList<CrossDockOrder> orders, CancellationToken cancellationToken)
    {
        if (orders.Count == 0)
        {
            return [];
        }

        var orderIds = orders.Select(o => o.Id).ToList();
        var warehouseIds = orders.Select(o => o.WarehouseId).Distinct().ToList();
        var rows = await lines.ListAsync(l => orderIds.Contains(l.CrossDockOrderId), cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(l => l.StockItemId).Distinct().ToList();
        var itemRows = itemIds.Count == 0 ? [] : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var itemById = itemRows.ToDictionary(i => i.Id, mapper.Map<CrossDockStockItemDto>);
        var warehouseById = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var linesOf = rows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).ToLookup(l => l.CrossDockOrderId);
        return orders.Select(order =>
        {
            var own = linesOf[order.Id].ToList();
            return mapper.Map<CrossDockOrderDto>(order) with
            {
                Warehouse = warehouseById.GetValueOrDefault(order.WarehouseId),
                Lines = own.ConvertAll(l => mapper.Map<CrossDockLineDto>(l) with { StockItem = itemById.GetValueOrDefault(l.StockItemId) }),
                MatchStatus = MatchStatus(order.Status, own),
                Adr = Adr(order),
            };
        }).ToList();
    }
}
