// <copyright file="BusinessIntelligenceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Registers the business intelligence services.</summary>
public static class BusinessIntelligenceRegistration
{
    /// <summary>Adds the business intelligence services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddBusinessIntelligence(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<BiAccess>()
            .AddScoped<BiResources>()
            .AddScoped<DashboardPresenter>()
            .AddScoped<BiDatasetReader>()
            .AddScoped<BiQueryPlanner>()
            .AddScoped<BiQueryRunner>()
            .AddScoped<SavedQueryPresenter>()
            .AddScoped<WidgetSource>()
            .AddScoped<WidgetDataReader>()
            .AddScoped<DashboardFigures>()
            .AddScoped<BiFailureText>()
            .AddScoped<SnapshotTaker>()
            .AddScoped<SnapshotGuard>();
        return services;
    }
}
