// <copyright file="PlatformTaskHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>Runs the background tasks every few seconds unless "PlatformScalability:Worker:Enabled" is false.</summary>
/// <param name="runner">The runner.</param>
/// <param name="configuration">The configuration.</param>
public sealed class PlatformTaskHostedService(PlatformTaskRunner runner, IConfiguration configuration) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromSeconds(10);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (BuildTimeHost.IsDocumentGeneration || !configuration.GetValue("PlatformScalability:Worker:Enabled", defaultValue: true))
        {
            return;
        }

        using var timer = new PeriodicTimer(Period);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            _ = await runner.RunAsync(stoppingToken).ConfigureAwait(false);
        }
    }
}
