// <copyright file="OrdersSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The highly probable orders (Laravel "OrdersSource"): the confirmed sales orders and the approved purchase orders, for the part
/// not yet invoiced, on the delivery date plus the payment term.
/// </summary>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The sales order lines.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="purchaseOrderLines">The purchase order lines.</param>
public sealed class OrdersSource(
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    IRepository<PurchaseOrder> purchaseOrders,
    IRepository<PurchaseOrderLine> purchaseOrderLines) : IForecastFlowSource
{
    private static readonly string[] SalesStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
        "partially_delivered",
        SalesOrderStatus.Shipped,
    ];

    private static readonly string[] PurchaseStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
    ];

    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        List<ForecastFlow> flows = [];
        flows.AddRange(await SalesAsync(context, cancellationToken).ConfigureAwait(false));
        flows.AddRange(await PurchasesAsync(context, cancellationToken).ConfigureAwait(false));
        return flows;
    }

    private async Task<List<ForecastFlow>> SalesAsync(FlowContext context, CancellationToken cancellationToken)
    {
        var currency = context.Currency;
        var statuses = SalesStatuses;
        var orders = await salesOrders.ListAsync(o => o.Currency == currency && statuses.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        if (orders.Count == 0)
        {
            return [];
        }

        var ids = orders.Select(o => o.Id).ToList();
        var items = (await salesOrderItems.ListAsync(i => ids.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.SalesOrderId)
            .ToDictionary(g => g.Key, g => (Ordered: g.Sum(i => i.Quantity), Invoiced: g.Sum(i => i.QuantityInvoiced)));
        List<ForecastFlow> flows = [];
        foreach (var order in orders)
        {
            var invoicedShare = items.TryGetValue(order.Id, out var quantities) && quantities.Ordered > 0m
                ? Math.Clamp(quantities.Invoiced / quantities.Ordered, 0m, 1m)
                : 0m;
            var remaining = LiquidityFormat.Round2(order.TotalGross * (1m - invoicedShare));
            if (remaining <= 0m)
            {
                continue;
            }

            var due = context.OnOrAfterStart(order.RequestedDeliveryDate ?? order.Date).AddDays(FlowContext.TermDays(order.PaymentTerms));
            if (due <= context.End)
            {
                flows.Add(new ForecastFlow(due, ForecastFlow.Inflow, ForecastFlow.Probable, "sales_order", order.OrderNumber, remaining, "lpApi.category.sales_order"));
            }
        }

        return flows;
    }

    private async Task<List<ForecastFlow>> PurchasesAsync(FlowContext context, CancellationToken cancellationToken)
    {
        var currency = context.Currency;
        var statuses = PurchaseStatuses;
        var orders = await purchaseOrders.ListAsync(o => o.Currency == currency && statuses.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        if (orders.Count == 0)
        {
            return [];
        }

        var ids = orders.Select(o => o.Id).ToList();
        var lines = (await purchaseOrderLines.ListAsync(l => ids.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.PurchaseOrderId)
            .ToDictionary(g => g.Key, g => (Ordered: g.Sum(l => l.QuantityOrdered), Invoiced: g.Sum(l => l.QuantityInvoiced)));
        List<ForecastFlow> flows = [];
        foreach (var order in orders)
        {
            var openShare = lines.TryGetValue(order.Id, out var quantities) && quantities.Ordered > 0m
                ? 1m - (Math.Min(quantities.Invoiced, quantities.Ordered) / quantities.Ordered)
                : 1m;
            var gross = order.TotalGross != 0m ? order.TotalGross : order.TotalAmount;
            var remaining = LiquidityFormat.Round2(gross * openShare);
            if (remaining <= 0m)
            {
                continue;
            }

            var delivery = order.PromisedDeliveryDate ?? order.ExpectedDeliveryDate ?? order.DeliveryDueDate ?? order.Date;
            var due = context.OnOrAfterStart(delivery).AddDays(FlowContext.TermDays(order.PaymentTermsCode));
            if (due <= context.End)
            {
                flows.Add(new ForecastFlow(due, ForecastFlow.Outflow, ForecastFlow.Probable, "purchase_order", order.OrderNumber, remaining, "lpApi.category.purchase_order"));
            }
        }

        return flows;
    }
}
