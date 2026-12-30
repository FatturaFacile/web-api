// <copyright file="KpiDashboardsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Registers the KPI cockpit services.</summary>
public static class KpiDashboardsRegistration
{
    /// <summary>Adds the KPI cockpit services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddKpiDashboards(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddSingleton<KpiCubeState>()
            .AddScoped<KpiSession>()
            .AddScoped<KpiLedgerData>()
            .AddScoped<KpiTreasuryData>()
            .AddScoped<KpiCommerceData>()
            .AddScoped<KpiOrderData>()
            .AddScoped<KpiPeopleData>()
            .AddScoped<KpiOperationsData>()
            .AddScoped<KpiLedgerMath>()
            .AddScoped<IKpiWidgetCalculator, ExecutiveKpiWidgetCalculator>()
            .AddScoped<IKpiWidgetCalculator, FinanceKpiWidgetCalculator>()
            .AddScoped<IKpiWidgetCalculator, SalesKpiWidgetCalculator>()
            .AddScoped<IKpiWidgetCalculator, OperationsKpiWidgetCalculator>()
            .AddScoped<IKpiWidgetCalculator, HrKpiWidgetCalculator>()
            .AddScoped<KpiCalculators>()
            .AddScoped<KpiLayouts>()
            .AddScoped<KpiAlertEvaluator>()
            .AddScoped<KpiDrillDownSources>();
        return services;
    }
}
