// <copyright file="DashboardRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Dashboard.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Registers the home dashboard.
/// </summary>
public static class DashboardRegistration
{
    /// <summary>
    /// Registers the built-in widgets, their registry and the layout presenter.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddDashboard(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DashboardContext>();
        _ = services.AddScoped<IDashboardWidget, RevenueKpiWidget>();
        _ = services.AddScoped<IDashboardWidget, LowStockWidget>();
        _ = services.AddScoped<IDashboardWidget, EcommerceSyncStatusWidget>();
        _ = services.AddScoped<IDashboardWidget, CashFlowTrendWidget>();
        _ = services.AddScoped<IDashboardWidget, TopSellingProductsWidget>();
        _ = services.AddScoped<IDashboardWidget, OverdueInvoicesWidget>();
        _ = services.AddScoped<WidgetRegistry>();
        _ = services.AddScoped<DashboardLayoutPresenter>();
        return services;
    }
}
