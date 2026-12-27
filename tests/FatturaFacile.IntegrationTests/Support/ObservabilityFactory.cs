// <copyright file="ObservabilityFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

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
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IConnectorProbe>(Probe));
    }
}
