// <copyright file="ReceivablesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Application.Sales.Receivables.Items;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Registers the services of the credit management and receivables slice.
/// </summary>
public static class ReceivablesRegistration
{
    /// <summary>
    /// Registers the credit and receivables services (scoped).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddReceivables(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ReceivablesSettings>();
        _ = services.AddScoped<CreditManagerGuard>();
        _ = services.AddScoped<ReceivableReconciler>();
        _ = services.AddScoped<ReceivableItemSynchronizer>();
        _ = services.AddScoped<CustomerLedgerSynchronizer>();
        _ = services.AddScoped<CreditExposureCalculator>();
        _ = services.AddScoped<CreditLimitCatalog>();
        _ = services.AddScoped<CreditEnforcement>();
        _ = services.AddScoped<CreditProfiles>();
        _ = services.AddScoped<CreditFigures>();
        _ = services.AddScoped<OrderHolds>();
        _ = services.AddScoped<CustomerCreditEvaluator>();
        _ = services.AddScoped<CreditStatusReader>();
        _ = services.AddScoped<ReceivableLedgerReader>();
        _ = services.AddScoped<ReceivableAgingReader>();
        _ = services.AddScoped<DsoReader>();
        _ = services.AddCreditManagement();
        _ = services.AddReceivableItems();
        _ = services.AddReceivablesAnalytics();
        return services;
    }
}
