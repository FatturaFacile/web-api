// <copyright file="ObservabilityRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Observability;

/// <summary>Registers the observability services.</summary>
public static class ObservabilityRegistration
{
    /// <summary>Adds the services; the probe, the planner and the statistics come from the outer layers.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same instance.</returns>
    public static IServiceCollection AddObservability(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddSingleton<ProfilerSettingsCache>()
            .AddSingleton<ConnectorCatalog>()
            .AddSingleton<PublicStatusCache>()
            .AddSingleton<MetricsRegistry>()
            .AddScoped<StatusDailyRollup>()
            .AddScoped<ProfilerSettingsStore>()
            .AddScoped<ConnectorStatusService>()
            .AddScoped<CaptureRecorder>()
            .AddSingleton<TrafficCounters>()
            .AddScoped<RetentionPruner>()
            .AddScoped<SnapshotRecorder>()
            .AddScoped<WindowStatsCalculator>()
            .AddScoped<SloCalculator>()
            .AddScoped<AlertNotifier>()
            .AddScoped<AlertRuleEvaluator>();
    }
}
