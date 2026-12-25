// <copyright file="AnalyticsDssRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Registers the services of the executive decision support system.</summary>
public static class AnalyticsDssRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddAnalyticsDss(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<DssMasterData>()
            .AddScoped<DssLedgerReader>()
            .AddScoped<DssSalesReader>()
            .AddScoped<DssOperationsReader>()
            .AddScoped<DssBudgetReader>()
            .AddScoped<DssOverviewBuilder>()
            .AddScoped<DssMatrixBuilder>()
            .AddScoped<DssBridgeBuilder>()
            .AddScoped<DssSimulationBuilder>()
            .AddScoped<DssDrillDownBuilder>()
            .AddScoped<DssReconciler>()
            .AddScoped<DssBoardPackRenderer>();
    }
}
