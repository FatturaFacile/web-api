// <copyright file="MrpTransitReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Reads the shipped, not yet received transfers, which the shared demand reader does not cover.</summary>
/// <param name="transfers">The transfer orders.</param>
/// <param name="lines">The transfer order lines.</param>
public sealed class MrpTransitReader(IRepository<TransferOrder> transfers, IRepository<TransferOrderLine> lines)
{
    /// <summary>The open quantities in transit.</summary>
    /// <param name="items">The planned items.</param>
    /// <param name="today">The first day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipts.</returns>
    public Task<IReadOnlyList<SupplyLine>> ReadAsync(IReadOnlyCollection<ManufacturingItem> items, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ReadCoreAsync(items, today, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplyLine>> ReadCoreAsync(IReadOnlyCollection<ManufacturingItem> items, DateOnly today, CancellationToken cancellationToken)
    {
        var byStock = items.Where(i => i.StockItemId is not null).GroupBy(i => i.StockItemId!.Value).ToDictionary(g => g.Key, g => g.First().Id);
        var orders = (await transfers.ListAsync(o => o.Status == TransferOrder.InTransit || o.Status == TransferOrder.PartiallyReceived, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var ids = orders.Keys.ToList();
        var wanted = byStock.Keys.ToList();
        var open = await lines.ListAsync(l => ids.Contains(l.TransferOrderId) && wanted.Contains(l.StockItemId), cancellationToken).ConfigureAwait(false);
        var shipped = open
            .Where(l => l.Outstanding > 0m)
            .Select(l => new SupplyLine(MrpVocabulary.SupplyInTransit, l.Id.ToString(), byStock[l.StockItemId], orders[l.TransferOrderId].RequestedDate ?? today, l.Outstanding));
        return [.. shipped];
    }
}
