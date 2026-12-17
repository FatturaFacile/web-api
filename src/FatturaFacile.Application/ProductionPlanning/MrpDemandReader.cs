// <copyright file="MrpDemandReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Reads the demand, the expected receipts and the free stock of a run.</summary>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesLines">The sales order lines.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="purchaseLines">The purchase order lines.</param>
/// <param name="forecasts">The forecasts.</param>
/// <param name="orders">The production orders.</param>
/// <param name="orderLines">The production order lines.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="quants">The stock.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="exploder">The effective BOM.</param>
/// <param name="items">The items.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read, injected.")]
public sealed class MrpDemandReader(
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesLines,
    IRepository<PurchaseOrder> purchaseOrders,
    IRepository<PurchaseOrderItem> purchaseLines,
    IRepository<ManufacturingDemandForecast> forecasts,
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderLine> orderLines,
    IRepository<StockItem> stockItems,
    IRepository<StockQuant> quants,
    IRepository<StockReservation> reservations,
    IRepository<BillOfMaterials> boms,
    BomExploder exploder,
    IRepository<ManufacturingItem> items)
{
    /// <summary>Reservations of production order lines are not deducted: their open quantity is already demand.</summary>
    private const string ProductionReservation = "mfg_production_order_line";

    private const int MaxDepth = 25;

    /// <summary>Fills the inputs of a run.</summary>
    /// <param name="inputs">The inputs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReadAsync(MrpInputs inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return ReadCoreAsync(inputs, cancellationToken);
    }

    /// <summary>Lists the direct component requirements of a bill, phantoms replaced by their own components.</summary>
    /// <param name="bom">The bill.</param>
    /// <param name="quantity">The parent quantity.</param>
    /// <param name="date">The date the phantom revisions are effective on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The component items and quantities.</returns>
    public Task<IReadOnlyList<(Guid ItemId, decimal Quantity)>> ComponentsAsync(BillOfMaterials bom, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        return ComponentsCoreAsync(bom, quantity, date, cancellationToken);
    }

    private async Task<IReadOnlyList<(Guid ItemId, decimal Quantity)>> ComponentsCoreAsync(BillOfMaterials bom, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = new List<(Guid ItemId, decimal Quantity)>();
        await WalkAsync(bom, quantity, date, 1, rows, cancellationToken).ConfigureAwait(false);
        return rows;
    }

    private async Task WalkAsync(BillOfMaterials bom, decimal quantity, DateOnly date, int level, List<(Guid ItemId, decimal Quantity)> rows, CancellationToken cancellationToken)
    {
        var ratio = quantity / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
        foreach (var line in await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } item)
            {
                continue;
            }

            var gross = ProductionAmounts.Quantity(line.GrossQuantity(ratio));
            var phantom = line.IsPhantom || string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);
            var child = phantom && level < MaxDepth ? await exploder.FindEffectiveAsync(item.Id, date, cancellationToken).ConfigureAwait(false) : null;
            if (child is null)
            {
                rows.Add((item.Id, gross));
            }
            else
            {
                await WalkAsync(child, gross, date, level + 1, rows, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task ReadCoreAsync(MrpInputs inputs, CancellationToken cancellationToken)
    {
        var stockIds = inputs.Items.Values.Where(i => i.StockItemId is not null).Select(i => i.StockItemId!.Value).Distinct().ToList();
        var stockProducts = (await stockItems.ListAsync(s => stockIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.ProductId);
        var byProduct = new Dictionary<Guid, Guid>();
        foreach (var item in inputs.Items.Values)
        {
            var product = item.ProductId ?? (item.StockItemId is { } stock ? stockProducts.GetValueOrDefault(stock) : null);
            if (product is { } productId)
            {
                byProduct[productId] = item.Id;
            }
        }

        var salesByMonth = await SalesAsync(inputs, byProduct, cancellationToken).ConfigureAwait(false);
        await ForecastsAsync(inputs, salesByMonth, cancellationToken).ConfigureAwait(false);
        await ProductionAsync(inputs, cancellationToken).ConfigureAwait(false);
        await PurchasesAsync(inputs, byProduct, cancellationToken).ConfigureAwait(false);
        await StockAsync(inputs, stockIds, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Dictionary<(Guid Item, int Month), decimal>> SalesAsync(MrpInputs inputs, Dictionary<Guid, Guid> byProduct, CancellationToken cancellationToken)
    {
        var months = new Dictionary<(Guid Item, int Month), decimal>();
        var products = byProduct.Keys.ToList();
        var open = (await salesOrders.ListAsync(o => o.Status == SalesOrderStatus.Confirmed || o.Status == SalesOrderStatus.InProduction, cancellationToken).ConfigureAwait(false))
            .ToDictionary(o => o.Id);
        var orderIds = open.Keys.ToList();
        var lines = await salesLines.ListAsync(l => orderIds.Contains(l.SalesOrderId) && l.ProductId != null && products.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            var order = open[line.SalesOrderId];
            var quantity = line.Quantity - line.QuantityDelivered;
            var date = inputs.Clamp(order.DueDate ?? order.Date);
            if (quantity <= 0m || date > inputs.End)
            {
                continue;
            }

            var item = byProduct[line.ProductId!.Value];
            inputs.Require(item, new(date, quantity, "sales_order_line", line.Id));
            var key = (item, (date.Year * 12) + date.Month);
            months[key] = months.GetValueOrDefault(key) + quantity;
        }

        return months;
    }

    private async Task ForecastsAsync(MrpInputs inputs, Dictionary<(Guid Item, int Month), decimal> salesByMonth, CancellationToken cancellationToken)
    {
        var start = inputs.Start;
        var end = inputs.End;
        var rows = await forecasts.ListAsync(f => f.ForecastDate >= start && f.ForecastDate <= end, cancellationToken).ConfigureAwait(false);
        foreach (var forecast in rows.OrderBy(f => f.ForecastDate).ThenBy(f => f.Id))
        {
            var key = (forecast.ItemId, (forecast.ForecastDate.Year * 12) + forecast.ForecastDate.Month);
            var consumed = Math.Min(forecast.Quantity, salesByMonth.GetValueOrDefault(key));
            salesByMonth[key] = salesByMonth.GetValueOrDefault(key) - consumed;
            inputs.Require(forecast.ItemId, new(forecast.ForecastDate, forecast.Quantity - consumed, "forecast", forecast.Id));
        }
    }

    private async Task ProductionAsync(MrpInputs inputs, CancellationToken cancellationToken)
    {
        var open = await orders.ListAsync(
            o => o.Status == ManufacturingProductionOrder.Planned || o.Status == ManufacturingProductionOrder.Released || o.Status == ManufacturingProductionOrder.InProgress,
            cancellationToken).ConfigureAwait(false);
        foreach (var order in open)
        {
            var remaining = order.TargetQuantity - order.CompletedQuantity;
            inputs.Expect(order.ItemId, new(order.PlannedEndDate, remaining, "open_production_order", order.Id));
            var needed = inputs.Clamp(order.PlannedStartDate);
            if (string.Equals(order.Status, ManufacturingProductionOrder.Planned, StringComparison.Ordinal))
            {
                if (remaining > 0m && await boms.GetByIdAsync(order.BomId, cancellationToken).ConfigureAwait(false) is { } bom)
                {
                    foreach (var (component, quantity) in await ComponentsAsync(bom, remaining, order.PlannedStartDate, cancellationToken).ConfigureAwait(false))
                    {
                        inputs.Require(component, new(needed, quantity, "production_order", order.Id));
                    }
                }

                continue;
            }

            var orderId = order.Id;
            foreach (var line in await orderLines.ListAsync(l => l.ProductionOrderId == orderId, cancellationToken).ConfigureAwait(false))
            {
                inputs.Require(line.ItemId, new(needed, line.OpenQuantity, "production_order", order.Id));
            }
        }
    }

    private async Task PurchasesAsync(MrpInputs inputs, Dictionary<Guid, Guid> byProduct, CancellationToken cancellationToken)
    {
        var products = byProduct.Keys.ToList();
        var open = (await purchaseOrders.ListAsync(
            o => o.Status == PurchaseOrderStatus.Sent || o.Status == PurchaseOrderStatus.Confirmed || o.Status == PurchaseOrderStatus.PartiallyReceived,
            cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var orderIds = open.Keys.ToList();
        var lines = await purchaseLines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId) && l.ProductId != null && products.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            var order = open[line.PurchaseOrderId];
            inputs.Expect(byProduct[line.ProductId!.Value], new(order.DeliveryDueDate ?? order.Date, line.Quantity - line.QuantityReceived, "open_purchase_order", line.Id));
        }
    }

    private async Task StockAsync(MrpInputs inputs, List<Guid> stockIds, CancellationToken cancellationToken)
    {
        var onHand = (await quants.ListAsync(q => stockIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false))
            .ToLookup(q => q.StockItemId, q => q.QuantityOnHand);
        var reserved = (await reservations.ListAsync(
            r => stockIds.Contains(r.StockItemId) && r.Status == StockReservation.Active && r.ReservedForType != ProductionReservation,
            cancellationToken).ConfigureAwait(false)).ToLookup(r => r.StockItemId, r => r.Quantity);
        foreach (var item in inputs.Items.Values)
        {
            if (item.StockItemId is { } stock)
            {
                inputs.OnHand[item.Id] = onHand[stock].Sum() - reserved[stock].Sum();
            }
        }
    }
}
