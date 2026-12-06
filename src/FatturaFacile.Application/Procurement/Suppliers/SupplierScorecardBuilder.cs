// <copyright file="SupplierScorecardBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Builds the quarterly scorecard of a supplier from its purchase orders and goods receipts (Laravel
/// "SupplierEvaluationService::generateQuarterlyScorecard"): an order is on time when its first receipt arrived by the due date
/// of the order (or when the order has no due date), and the scorecard of the same year and quarter is overwritten.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="scorecards">The scorecards.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class SupplierScorecardBuilder(IRepository<PurchaseOrder> orders, IRepository<GoodsReceipt> receipts, IRepository<SupplierScorecard> scorecards, ITenantProvider tenants)
{
    /// <summary>
    /// Builds or refreshes the scorecard of a quarter; the change is saved by the caller.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter as the client sent it; the calendar quarter is derived from it like Laravel does.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked scorecard.</returns>
    public Task<SupplierScorecard> BuildAsync(Supplier supplier, int year, int quarter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return BuildCoreAsync(supplier, year, quarter, cancellationToken);
    }

    private static ProcurementPeriod QuarterPeriod(int year, int quarter)
    {
        var month = (int)Math.Clamp((((long)quarter - 1) * 3) + 1, 1, 12);
        var index = (month - 1) / 3;
        var first = new DateOnly(year, (index * 3) + 1, 1);
        return new ProcurementPeriod(first, first.AddMonths(3).AddDays(-1));
    }

    private async Task<SupplierScorecard> BuildCoreAsync(Supplier supplier, int year, int quarter, CancellationToken cancellationToken)
    {
        var period = QuarterPeriod(year, quarter);
        var supplierId = supplier.Id;
        var quarterOrders = await orders.ListAsync(o => o.SupplierId == supplierId && o.Date >= period.From && o.Date <= period.To, cancellationToken).ConfigureAwait(false);
        List<Guid?> orderIds = [.. quarterOrders.Select(o => o.Id)];
        var quarterReceipts = orderIds.Count == 0
            ? []
            : await receipts.ListAsync(r => orderIds.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var firstReceipt = quarterReceipts
            .GroupBy(r => r.PurchaseOrderId!.Value)
            .ToDictionary(g => g.Key, g => g.Min(r => r.Date));
        var onTime = 0;
        foreach (var order in quarterOrders)
        {
            if (firstReceipt.TryGetValue(order.Id, out var received) && (order.DeliveryDueDate is not { } due || received <= due))
            {
                onTime++;
            }
        }

        var otif = quarterOrders.Count > 0 ? onTime * 100m / quarterOrders.Count : 100m;
        var data = JsonSerializer.Serialize(new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["total_orders"] = quarterOrders.Count,
            ["on_time_orders"] = onTime,
            ["period_start"] = period.FromText(),
            ["period_end"] = period.ToText(),
        });
        var scorecard = await FindOrAddAsync(supplier, year, quarter, cancellationToken).ConfigureAwait(false);
        scorecard.Record(otif, supplier.IsApprovedVendor, data);
        return scorecard;
    }

    private async Task<SupplierScorecard> FindOrAddAsync(Supplier supplier, int year, int quarter, CancellationToken cancellationToken)
    {
        var supplierId = supplier.Id;
        var existing = (await scorecards.ListAsync(s => s.SupplierId == supplierId && s.Year == year && s.Quarter == quarter, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            // The list is untracked: reload the row so that its change is saved.
            return await scorecards.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
        }

        var created = new SupplierScorecard(supplier.Id, year, quarter);
        created.AssignTenant(tenants.TenantId);
        created.AssignCompany(supplier.CompanyId);
        await scorecards.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
