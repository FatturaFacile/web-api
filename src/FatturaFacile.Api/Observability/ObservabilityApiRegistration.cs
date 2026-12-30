// <copyright file="ObservabilityApiRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using Serilog.Core;

namespace FatturaFacile.Api.Observability;

/// <summary>Registers the observability adapters of the web host.</summary>
public static class ObservabilityApiRegistration
{
    /// <summary>Adds the settings, the background failure capture and the probe schedule.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same instance.</returns>
    public static IServiceCollection AddObservabilityApi(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.Configure<ObservabilityOptions>(configuration.GetSection(ObservabilityOptions.SectionName));
        _ = services.AddSingleton<BackgroundFailureSink>();
        _ = services.AddSingleton<ILogEventSink>(provider => provider.GetRequiredService<BackgroundFailureSink>());
        _ = services.AddHostedService<BackgroundFailureHostedService>();
        _ = services.AddHostedService<ConnectorProbeHostedService>();
        _ = services.AddHostedService<AlertingHostedService>();
        return services;
    }
}
