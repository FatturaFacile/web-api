// <copyright file="LiquidityPlanningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.LiquidityPlanning.Overview;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.LiquidityPlanning;

/// <summary>Registers the services of the liquidity planning module.</summary>
public static class LiquidityPlanningRegistration
{
    /// <summary>Adds the liquidity planning services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddLiquidityPlanning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LiquiditySettingsReader>();
        _ = services.AddScoped<LiquidityTextsLoader>();
        _ = services.AddScoped<LedgerPositionReader>();
        _ = services.AddScoped<OpeningCashReader>();
        _ = services.AddScoped<OpenAlertsReader>();
        _ = services.AddScoped<AlertNotifications>();
        _ = services.AddScoped<IForecastFlowSource, LedgerDueDatesSource>();
        _ = services.AddScoped<IForecastFlowSource, OrdersSource>();
        _ = services.AddScoped<IForecastFlowSource, ContractsSource>();
        _ = services.AddScoped<IForecastFlowSource, PersonnelTaxSource>();
        _ = services.AddScoped<IForecastFlowSource, CapexDebtSource>();
        _ = services.AddScoped<IForecastFlowSource, ManualItemsSource>();
        _ = services.AddScoped<ForecastService>();
        _ = services.AddScoped<OverviewResolver>();
        _ = services.AddScoped<ReportService>();
        _ = services.AddScoped<LiquidityAlertEvaluator>();
        return services;
    }
}
