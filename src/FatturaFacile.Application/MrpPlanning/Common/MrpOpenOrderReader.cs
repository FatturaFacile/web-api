// <copyright file="MrpOpenOrderReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Reads the open sales, purchase, transfer and production orders.</summary>
/// <param name="sales">The sales orders.</param>
/// <param name="salesLines">The sales order lines.</param>
/// <param name="purchases">The purchase orders.</param>
/// <param name="purchaseLines">The purchase order lines.</param>
/// <param name="transfers">The transfer orders.</param>
/// <param name="transferLines">The transfer order lines.</param>
/// <param name="production">The production orders.</param>
/// <param name="productionLines">The production order lines.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MrpOpenOrderReader(
    IRepository<SalesOrder> sales,
    IRepository<SalesOrderItem> salesLines,
    IRepository<PurchaseOrder> purchases,
    IRepository<PurchaseOrderItem> purchaseLines,
    IRepository<TransferOrder> transfers,
    IRepository<TransferOrderLine> transferLines,
    IRepository<ManufacturingProductionOrder> production,
    IRepository<ProductionOrderLine> productionLines)
{
    /// <summary>The open quantity of confirmed sales orders.</summary>
    /// <param name="products">The item of each product.</param>
    /// <param name="end">The horizon end.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The demand.</returns>
    public Task<IReadOnlyList<DemandLine>> SalesAsync(IReadOnlyDictionary<Guid, Guid> products, DateOnly end, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(products);
        return SalesCoreAsync(products, end, cancellationToken);
    }

    /// <summary>The open quantity of sent purchase orders.</summary>
    /// <param name="products">The item of each product.</param>
    /// <param name="today">The first day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipts.</returns>
    public Task<IReadOnlyList<SupplyLine>> PurchasesAsync(IReadOnlyDictionary<Guid, Guid> products, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(products);
        return PurchasesCoreAsync(products, today, cancellationToken);
    }

    /// <summary>The shipped and not yet received transfers.</summary>
    /// <param name="items">The planned items.</param>
    /// <param name="today">The first day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipts.</returns>
    public Task<IReadOnlyList<SupplyLine>> TransfersAsync(IReadOnlyList<ManufacturingItem> items, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return TransfersCoreAsync(items, today, cancellationToken);
    }

    /// <summary>The open production orders with their remaining output; the components are null for planned orders.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    public async Task<IReadOnlyList<(ManufacturingProductionOrder Order, decimal Remaining, IReadOnlyList<(Guid ItemId, decimal Quantity)>? Components)>> ProductionAsync(CancellationToken cancellationToken)
    {
        var open = (await production.ListAsync(
            o => o.Status == ManufacturingProductionOrder.Planned || o.Status == ManufacturingProductionOrder.Released || o.Status == ManufacturingProductionOrder.InProgress,
            cancellationToken).ConfigureAwait(false)).Where(o => o.TargetQuantity > o.CompletedQuantity).ToList();
        var ids = open.ConvertAll(o => o.Id);
        var lines = (await productionLines.ListAsync(l => ids.Contains(l.ProductionOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.ProductionOrderId);
        var result = new List<(ManufacturingProductionOrder Order, decimal Remaining, IReadOnlyList<(Guid ItemId, decimal Quantity)>? Components)>();
        foreach (var order in open)
        {
            IReadOnlyList<(Guid ItemId, decimal Quantity)>? components = null;
            if (!string.Equals(order.Status, ManufacturingProductionOrder.Planned, StringComparison.Ordinal))
            {
                components = [.. lines[order.Id].Select(l => (l.ItemId, l.OpenQuantity))];
            }

            result.Add((order, order.TargetQuantity - order.CompletedQuantity, components));
        }

        return result;
    }

    private async Task<IReadOnlyList<DemandLine>> SalesCoreAsync(IReadOnlyDictionary<Guid, Guid> products, DateOnly end, CancellationToken cancellationToken)
    {
        var orders = (await sales.ListAsync(
            o => o.Status == SalesOrderStatus.Confirmed || o.Status == SalesOrderStatus.Approved || o.Status == SalesOrderStatus.InProduction || o.Status == SalesOrderStatus.InFulfillment,
            cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var ids = orders.Keys.ToList();
        var wanted = products.Keys.ToList();
        var lines = await salesLines.ListAsync(l => ids.Contains(l.SalesOrderId) && l.ProductId != null && wanted.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var demand = lines
            .Select(l => (Line: l, Date: orders[l.SalesOrderId].DueDate ?? orders[l.SalesOrderId].Date))
            .Where(r => r.Line.OpenQuantity > 0m && r.Date <= end)
            .Select(r => new DemandLine(MrpVocabulary.DemandSalesOrderLine, r.Line.Id.ToString(), products[r.Line.ProductId!.Value], r.Date, r.Line.OpenQuantity));
        return [.. demand];
    }

    private async Task<IReadOnlyList<SupplyLine>> PurchasesCoreAsync(IReadOnlyDictionary<Guid, Guid> products, DateOnly today, CancellationToken cancellationToken)
    {
        var orders = (await purchases.ListAsync(
            o => o.Status == PurchaseOrderStatus.Sent || o.Status == PurchaseOrderStatus.Confirmed || o.Status == PurchaseOrderStatus.PartiallyReceived,
            cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var ids = orders.Keys.ToList();
        var wanted = products.Keys.ToList();
        var lines = await purchaseLines.ListAsync(l => ids.Contains(l.PurchaseOrderId) && l.ProductId != null && wanted.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var receipts = lines
            .Where(l => l.OpenQuantity > 0m)
            .Select(l => new SupplyLine(MrpVocabulary.SupplyPurchaseOrder, l.Id.ToString(), products[l.ProductId!.Value], orders[l.PurchaseOrderId].DeliveryDueDate ?? today, l.OpenQuantity));
        return [.. receipts];
    }

    private async Task<IReadOnlyList<SupplyLine>> TransfersCoreAsync(IReadOnlyList<ManufacturingItem> items, DateOnly today, CancellationToken cancellationToken)
    {
        var byStock = items.Where(i => i.StockItemId is not null).GroupBy(i => i.StockItemId!.Value).ToDictionary(g => g.Key, g => g.First().Id);
        var orders = (await transfers.ListAsync(o => o.Status == TransferOrder.InTransit || o.Status == TransferOrder.PartiallyReceived, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var ids = orders.Keys.ToList();
        var wanted = byStock.Keys.ToList();
        var lines = await transferLines.ListAsync(l => ids.Contains(l.TransferOrderId) && wanted.Contains(l.StockItemId), cancellationToken).ConfigureAwait(false);
        var shipped = lines
            .Where(l => l.Outstanding > 0m)
            .Select(l => new SupplyLine(MrpVocabulary.SupplyInTransit, l.Id.ToString(), byStock[l.StockItemId], orders[l.TransferOrderId].RequestedDate ?? today, l.Outstanding));
        return [.. shipped];
    }
}
