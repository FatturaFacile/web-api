// <copyright file="ProcurementAnalyticsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Reads the purchasing analytics: the spend by supplier, category or cost centre, the open orders and the price variance
/// (Laravel "ProcurementAnalyticsService"). The SRM dashboard reuses it.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The purchase order lines.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="categories">The supplier categories.</param>
/// <param name="catalogs">The catalogue entries.</param>
public sealed class ProcurementAnalyticsReader(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> lines,
    IRepository<Supplier> suppliers,
    IRepository<SupplierCategory> categories,
    IRepository<SupplierCatalog> catalogs)
{
    /// <summary>
    /// The dimension that groups the spend by supplier (the default).
    /// </summary>
    public const string SupplierDimension = "supplier";

    /// <summary>
    /// The dimension that groups the spend by supplier category.
    /// </summary>
    public const string CategoryDimension = "category";

    /// <summary>
    /// The dimension that groups the spend by cost centre.
    /// </summary>
    public const string CostCenterDimension = "cost_center";

    private static readonly string[] CommittedStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
        PurchaseOrderStatus.Received,
        PurchaseOrderStatus.Closed,
    ];

    private static readonly string[] OpenStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.PartiallyReceived,
    ];

    /// <summary>
    /// Sums the net value of the committed orders dated in the period, converted with the exchange rate of each order, per
    /// group, the largest first.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="dimension">The grouping: "supplier", "category" or "cost_center"; anything else groups by supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<SpendRowDto>> SpendAsync(ProcurementPeriod period, string? dimension, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return SpendCoreAsync(period, dimension, cancellationToken);
    }

    /// <summary>
    /// Lists the orders that still wait for goods, with the value of the quantity left to receive, by expected delivery day.
    /// </summary>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open orders.</returns>
    public Task<IReadOnlyList<OpenOrderDto>> OpenOrdersAsync(DateOnly today, CancellationToken cancellationToken) =>
        OpenOrdersCoreAsync(today, cancellationToken);

    /// <summary>
    /// Compares the prices ordered in the period with the list prices of the catalogue entries.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per catalogue entry that has orders with a list price.</returns>
    public Task<IReadOnlyList<PriceVarianceRowDto>> PriceVarianceAsync(ProcurementPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return PriceVarianceCoreAsync(period, cancellationToken);
    }

    private static decimal ConvertedNet(PurchaseOrder order) => (order.NetAmount != 0m ? order.NetAmount : order.TotalNet) * order.ExchangeRate;

    private static decimal OpenQuantity(PurchaseOrderLine line) => Math.Max(0m, line.QuantityOrdered - line.QuantityCancelled - line.QuantityReceived);

    private static PriceVarianceRowDto Variance(SupplierCatalog entry, IEnumerable<PurchaseOrderLine> group)
    {
        var rows = group.ToList();
        var ordered = ProcurementDecimal.Round(rows.Sum(l => l.QuantityOrdered * l.UnitPrice));
        var list = ProcurementDecimal.Round(rows.Sum(l => l.QuantityOrdered * (l.ListUnitPrice ?? 0m)));
        var variance = ordered - list;
        return new PriceVarianceRowDto(
            entry.Id,
            entry.SupplierId,
            entry.Name,
            ProcurementDecimal.Text(rows.Sum(l => l.QuantityOrdered), 4),
            ProcurementDecimal.Text(ordered),
            ProcurementDecimal.Text(list),
            ProcurementDecimal.Text(variance),
            ProcurementDecimal.Text(ProcurementDecimal.PercentOf(variance, list)));
    }

    private async Task<IReadOnlyList<SpendRowDto>> SpendCoreAsync(ProcurementPeriod period, string? dimension, CancellationToken cancellationToken)
    {
        var rows = await orders.ListAsync(o => CommittedStatuses.Contains(o.Status) && o.Date >= period.From && o.Date <= period.To, cancellationToken).ConfigureAwait(false);
        var supplierIds = rows.Select(o => o.SupplierId).Distinct().ToList();
        var names = supplierIds.Count == 0
            ? []
            : (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var categoryIds = names.Values.Select(s => s.SupplierCategoryId).OfType<Guid>().Distinct().ToList();
        var categoryNames = categoryIds.Count == 0
            ? []
            : (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.Name);

        (string? Key, string? Label) GroupOf(PurchaseOrder order)
        {
            var supplier = names.GetValueOrDefault(order.SupplierId);
            switch (dimension)
            {
                case CategoryDimension:
                    var categoryId = supplier?.SupplierCategoryId;
                    return (categoryId?.ToString(), categoryId is { } id ? categoryNames.GetValueOrDefault(id) : null);
                case CostCenterDimension:
                    var cost = order.CostCenterId?.ToString();
                    return (cost, cost);
                default:
                    return (order.SupplierId.ToString(), supplier?.CompanyName);
            }
        }

        return
        [
            .. rows
                .GroupBy(GroupOf)
                .Select(g => (g.Key.Key, g.Key.Label, Orders: g.Count(), Spend: ProcurementDecimal.Round(g.Sum(ConvertedNet))))
                .OrderByDescending(r => r.Spend)
                .ThenBy(r => r.Key, StringComparer.Ordinal)
                .Select(r => new SpendRowDto(r.Key, r.Label, r.Orders, ProcurementDecimal.Text(r.Spend))),
        ];
    }

    private async Task<IReadOnlyList<OpenOrderDto>> OpenOrdersCoreAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var open = await orders.ListAsync(o => OpenStatuses.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        if (open.Count == 0)
        {
            return [];
        }

        var ids = open.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId) && !l.IsClosed, cancellationToken).ConfigureAwait(false);
        var value = rows.GroupBy(l => l.PurchaseOrderId).ToDictionary(g => g.Key, g => g.Sum(l => OpenQuantity(l) * l.UnitPrice));
        return
        [
            .. open
                .Where(o => value.ContainsKey(o.Id))
                .OrderBy(o => o.ExpectedDeliveryDate is not null)
                .ThenBy(o => o.ExpectedDeliveryDate)
                .ThenBy(o => o.OrderNumber, StringComparer.Ordinal)
                .Select(o => new OpenOrderDto(
                    o.Id,
                    o.PoNumber ?? o.OrderNumber,
                    o.SupplierId,
                    o.Status,
                    o.ExpectedDeliveryDate,
                    o.Currency,
                    ProcurementDecimal.Text(value[o.Id]),
                    o.ExpectedDeliveryDate is { } day && day < today)),
        ];
    }

    private async Task<IReadOnlyList<PriceVarianceRowDto>> PriceVarianceCoreAsync(ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var committed = await orders.ListAsync(o => CommittedStatuses.Contains(o.Status) && o.Date >= period.From && o.Date <= period.To, cancellationToken).ConfigureAwait(false);
        if (committed.Count == 0)
        {
            return [];
        }

        var ids = committed.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId) && l.SupplierCatalogId != null && l.ListUnitPrice != null, cancellationToken).ConfigureAwait(false);
        var catalogIds = rows.Select(l => l.SupplierCatalogId).OfType<Guid>().Distinct().ToList();
        if (catalogIds.Count == 0)
        {
            return [];
        }

        var entries = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return
        [
            .. rows
                .Where(l => entries.ContainsKey(l.SupplierCatalogId!.Value))
                .GroupBy(l => l.SupplierCatalogId!.Value)
                .Select(g => Variance(entries[g.Key], g))
                .OrderBy(r => r.Description, StringComparer.Ordinal)
                .ThenBy(r => r.SupplierCatalogId),
        ];
    }
}
