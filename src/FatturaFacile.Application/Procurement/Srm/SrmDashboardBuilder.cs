// <copyright file="SrmDashboardBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Assembles the SRM dashboard from the analytics, the pipeline, the compliance figures and the ranking (Laravel
/// "SrmDashboardService::overview").
/// </summary>
/// <param name="analytics">The purchasing analytics.</param>
/// <param name="ranking">The supplier ranking.</param>
/// <param name="pipeline">The pipeline figures.</param>
/// <param name="compliance">The compliance figures.</param>
/// <param name="suppliers">The suppliers.</param>
public sealed class SrmDashboardBuilder(
    ProcurementAnalyticsReader analytics,
    SupplierRanking ranking,
    SrmPipelineReader pipeline,
    SrmComplianceReader compliance,
    IRepository<Supplier> suppliers)
{
    private const int ListSize = 5;

    /// <summary>
    /// Builds the dashboard.
    /// </summary>
    /// <param name="period">The period of the spend and of the ratings.</param>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    public Task<SrmDashboardDto> BuildAsync(ProcurementPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildCoreAsync(period, today, cancellationToken);
    }

    private static SortedDictionary<string, string> SumByCurrency(IEnumerable<OpenOrderDto> orders)
    {
        var totals = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var group in orders.GroupBy(o => o.Currency, StringComparer.Ordinal))
        {
            totals[group.Key] = ProcurementDecimal.Text(group.Sum(o => decimal.Parse(o.OpenValue, System.Globalization.CultureInfo.InvariantCulture)));
        }

        return totals;
    }

    private async Task<SrmDashboardDto> BuildCoreAsync(ProcurementPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        var rated = (await ranking.RankAsync(period, cancellationToken).ConfigureAwait(false)).Where(r => r.Score is not null).ToList();
        return new SrmDashboardDto(
            new SrmPeriodDto(period.FromText(), period.ToText()),
            await pipeline.RequisitionsAsync(cancellationToken).ConfigureAwait(false),
            await pipeline.RfqsAsync(today, cancellationToken).ConfigureAwait(false),
            await OrdersAsync(today, cancellationToken).ConfigureAwait(false),
            await pipeline.ReceiptsAsync(cancellationToken).ConfigureAwait(false),
            await compliance.BlockedInvoicesAsync(cancellationToken).ConfigureAwait(false),
            new SrmSpendDto(
                [.. (await analytics.SpendAsync(period, ProcurementAnalyticsReader.SupplierDimension, cancellationToken).ConfigureAwait(false)).Take(ListSize)],
                [.. (await analytics.SpendAsync(period, ProcurementAnalyticsReader.CategoryDimension, cancellationToken).ConfigureAwait(false)).Take(ListSize)]),
            await compliance.SuppliersAsync(today, cancellationToken).ConfigureAwait(false),
            new SrmScorecardsDto([.. rated.Take(ListSize)], [.. Enumerable.Reverse(rated).Take(ListSize)]));
    }

    private async Task<SrmOrdersDto> OrdersAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var open = await analytics.OpenOrdersAsync(today, cancellationToken).ConfigureAwait(false);
        var overdue = open.Where(o => o.IsOverdue).ToList();
        var supplierIds = overdue.Select(o => o.SupplierId).Distinct().ToList();
        var names = supplierIds.Count == 0
            ? []
            : (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        return new SrmOrdersDto(
            open.Count,
            SumByCurrency(open),
            overdue.Count,
            SumByCurrency(overdue),
            [
                .. overdue.Take(ListSize).Select(o => new SrmOverdueOrderDto(
                    o.PurchaseOrderId,
                    o.PoNumber,
                    o.SupplierId,
                    o.Status,
                    o.ExpectedDeliveryDate,
                    o.Currency,
                    o.OpenValue,
                    o.IsOverdue,
                    names.GetValueOrDefault(o.SupplierId))),
            ]);
    }
}
