// <copyright file="ForecastingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Insights;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Registers the forecasting services.</summary>
public static class ForecastingRegistration
{
    /// <summary>Adds the forecasting services; the predictive insights get their signals from them.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddForecasting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<ForecastingCompany>()
            .AddScoped<ForecastingLedgerReader>()
            .AddScoped<StatutoryProfileResolver>()
            .AddScoped<LiquidityRunReader>()
            .AddScoped<SalesDemandReader>()
            .AddScoped<SupplierLeadTimeReader>()
            .AddScoped<ProductLabels>()
            .AddScoped<IPredictiveSignals, ForecastingPredictiveSignals>();
        return services;
    }
}
