// <copyright file="ReceivablesAnalyticsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Registers the services of the receivables analytics (dashboard, provision and sales reports). The handlers and validators
/// are discovered by the scan of the application layer registration.
/// </summary>
public static class ReceivablesAnalyticsRegistration
{
    /// <summary>
    /// Adds the services of the receivables analytics.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddReceivablesAnalytics(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<BadDebtProvisionReader>();
        _ = services.AddScoped<BadDebtProvisionPoster>();
        _ = services.AddScoped<IProvisionJournalPoster, LedgerProvisionJournalPoster>();
        _ = services.AddScoped<BlockedCustomerFinder>();
        _ = services.AddScoped<ReceivablesDashboardBuilder>();
        _ = services.AddScoped<ReceivablesAgingReportBuilder>();
        _ = services.AddScoped<SalesRegisterBuilder>();
        return services;
    }
}
