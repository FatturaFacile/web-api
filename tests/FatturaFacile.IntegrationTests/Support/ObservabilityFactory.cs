// <copyright file="ObservabilityFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A host that profiles every request and probes no real service.</summary>
public sealed class ObservabilityFactory : ApiFactory
{
    /// <summary>Gets the probe that answers instead of the institutional services.</summary>
    public FakeConnectorProbe Probe { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Observability:CaptureEnabled"] = "true";
        settings["Observability:MetricsToken"] = "scrape-test-token";
        settings["Observability:EndpointSampleRatio"] = "1";
        settings["Observability:SlowQueryThresholdMs"] = "0";
        settings["Observability:NPlusOneThreshold"] = "2";
        settings["Observability:NoisyNeighborMinRequests"] = "1";
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IConnectorProbe>(Probe);

            // The loggers of this host keep their own pipeline: the static one is replaced by every host that starts in
            // parallel, which would hand a background failure to the sink of another host
            _ = services.AddSerilog((provider, logger) => logger.MinimumLevel.Warning().ReadFrom.Services(provider), preserveStaticLogger: true);
        });
    }
}
