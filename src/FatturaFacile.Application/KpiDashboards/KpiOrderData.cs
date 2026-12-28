// <copyright file="KpiOrderData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Sales orders with their open value and delivery state, read once per request.</summary>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The order lines.</param>
/// <param name="treasury">The exchange rates.</param>
public sealed class KpiOrderData(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    KpiTreasuryData treasury)
{
    private Task<IReadOnlyList<KpiOrder>>? _orders;

    /// <summary>The sales orders.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiOrder>> OrdersAsync(CancellationToken cancellationToken) => _orders ??= ReadOrdersAsync(cancellationToken);

    private async Task<IReadOnlyList<KpiOrder>> ReadOrdersAsync(CancellationToken cancellationToken)
    {
        var fx = await treasury.FxAsync(cancellationToken).ConfigureAwait(false);
        var rows = await orders.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var lines = (await orderItems.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(l => l.SalesOrderId);
        return
        [
            .. rows.Select(o =>
            {
                var items = lines[o.Id].ToList();
                var ordered = items.Sum(l => l.Quantity);
                var delivered = items.Sum(l => Math.Min(l.QuantityDelivered, l.Quantity));
                var open = items.Sum(l => Math.Max(0m, l.Quantity - l.QuantityDelivered) * l.UnitPrice * (1m - (l.DiscountPercentage / 100m)));
                return new KpiOrder(
                    o.Id,
                    o.OrderNumber,
                    o.Date,
                    o.RequestedDeliveryDate,
                    o.ContactId,
                    o.Currency,
                    o.TotalNet,
                    o.Status,
                    ordered > 0m ? delivered / ordered * 100m : 0m,
                    DateOnly.FromDateTime(o.UpdatedAt ?? o.CreatedAt ?? o.Date.ToDateTime(TimeOnly.MinValue)),
                    fx.ToAccounting(o.Currency, open, o.Date));
            }),
        ];
    }
}
