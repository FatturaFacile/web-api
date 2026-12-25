// <copyright file="AnalyticsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Analytics;

/// <summary>Registers the analytics services.</summary>
public static class AnalyticsRegistration
{
    /// <summary>Adds the analytics services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddAnalytics(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<KpiContext>()
            .AddScoped<IKpiCalculator, SalesKpiCalculator>()
            .AddScoped<IKpiCalculator, PurchasesKpiCalculator>()
            .AddScoped<IKpiCalculator, MarginKpiCalculator>()
            .AddScoped<IKpiCalculator, ReceivablesAgingKpiCalculator>()
            .AddScoped<IKpiCalculator, PayablesAgingKpiCalculator>()
            .AddScoped<IKpiCalculator, StockValueKpiCalculator>()
            .AddScoped<IKpiCalculator, ProjectMarginKpiCalculator>()
            .AddScoped<IKpiCalculator, HeadcountKpiCalculator>()
            .AddScoped<KpiCatalog>()
            .AddScoped<KpiReportService>()
            .AddScoped<IssuedInvoices>()
            .AddScoped<ReportDefinitionAccess>();
        return services;
    }
}
