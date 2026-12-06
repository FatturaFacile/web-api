// <copyright file="ReceivablesDashboardBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the receivables dashboard (Laravel "ReceivablesDashboardService::summary"): the aging, the DSO over the default
/// period, the provision, the exposure of the customers with open receivables, the blocked customers and the overrides in force.
/// </summary>
/// <param name="aging">The aging reader.</param>
/// <param name="dso">The DSO reader.</param>
/// <param name="provisions">The provision reader.</param>
/// <param name="exposure">The exposure calculator.</param>
/// <param name="blocked">The blocked customer finder.</param>
/// <param name="overrides">The credit overrides.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceivablesDashboardBuilder(
    ReceivableAgingReader aging,
    DsoReader dso,
    BadDebtProvisionReader provisions,
    CreditExposureCalculator exposure,
    BlockedCustomerFinder blocked,
    IRepository<CustomerCreditOverride> overrides,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the dashboard.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <param name="currency">The currency; the default currency of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    public async Task<ReceivablesDashboardDto> BuildAsync(DateOnly today, string? currency, CancellationToken cancellationToken)
    {
        var snapshot = await aging.AgingAsync(today, customerId: null, currency, cancellationToken).ConfigureAwait(false);
        var days = await dso.CalculateAsync(today, customerId: null, GetReceivablesDsoQueryHandler.DefaultPeriodDays, snapshot.Currency, cancellationToken).ConfigureAwait(false);
        var provision = await provisions.FromAgingAsync(snapshot, cancellationToken).ConfigureAwait(false);
        var blockedCustomers = await blocked.FindAsync(today, cancellationToken).ConfigureAwait(false);
        var totalExposure = 0m;
        foreach (var row in snapshot.Customers)
        {
            var figures = await exposure.CalculateAsync(row.CustomerId, today, excludeOrderId: null, synchronize: false, cancellationToken).ConfigureAwait(false);
            totalExposure += Math.Max(0m, figures.TotalExposure);
        }

        var now = clock.UtcNow;
        var active = await overrides.CountAsync(o => o.RevokedAt == null && (o.ExpiresAt == null || o.ExpiresAt > now), cancellationToken).ConfigureAwait(false);
        var kpis = new ReceivablesKpisDto(
            ReceivablesMath.Round(totalExposure),
            snapshot.TotalOpen,
            snapshot.TotalOverdue,
            snapshot.Over90,
            days.Dso,
            provision.TotalProvision,
            provision.NetRealizableValue,
            blockedCustomers.Count,
            active);
        return new ReceivablesDashboardDto(today, snapshot.Currency, kpis, snapshot, blockedCustomers);
    }
}
